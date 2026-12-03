using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;

using Dock.Avalonia.Controls;
using Dock.Model.Avalonia.Controls;
using Dock.Model.Core;

using Projectional.Avalonia;
using Projectional.Core;
using Projectional.Editing;
using Projectional.CSharp.Checks;
using Projectional.CSharp.Intentions;
using Projectional.Expressions;
using Projectional.Expressions.Intentions;
using Projectional.Intentions;
using Projectional.Language;
using Projectional.LanguageDocs;
using Projectional.LanguageExport;
using Projectional.Languages;
using Projectional.Persistence;
using Projectional.Projection;
using Projectional.Samples;
using Projectional.Samples.HttpFlow;
using Projectional.Samples.Checks;
using Projectional.Samples.Intentions;
using Projectional.Semantics;
using Projectional.Structures.Intentions;
using Projectional.Testing;

namespace Projectional.Workbench;

/// <summary>
/// The workbench shell: a menu, a document tab strip and a status bar around the editor.
/// </summary>
/// <remarks>
/// <para>
/// It is a control and not a window, because the desktop and the browser are two hosts of the same shell
/// ([ADR 0015](../../../docs/adr/0015-shell-is-a-library.md)): <see cref="MainWindow"/> adds a caption and
/// a close request on the desktop, and the browser head puts the control in the single view Avalonia's
/// browser backend offers.
/// </para>
/// <para>
/// The view is wiring and nothing else. It owns the shell-level decisions a host cannot make - which
/// documents are open, which one is in front, what the status bar says, when a session is disposed - and
/// every one of them is expressed through the public API a host would use. There is no reach into the
/// projection or editing layers here, which is the point of shipping an app at all: anything this shell
/// cannot do is a gap in the public surface rather than a private convenience.
/// </para>
/// <para>
/// A session belongs to a document, so closing a document disposes it and closing the shell disposes
/// whatever is still open. That rule is the one hosts get wrong most often, so the shell demonstrates
/// it rather than describing it.
/// </para>
/// <para>
/// Each tab carries its own editor control rather than one control shared by all of them, because a
/// control draws the caret, the selection and the scroll offset of the session it shows; a shared
/// control would have to be reset on every switch and would forget where the user was reading.
/// </para>
/// </remarks>
public sealed partial class WorkbenchView : UserControl, IDisposable
{
    /// <summary>The size documents are drawn at until the user zooms.</summary>
    private const double DefaultFontSize = 14;

    private const double MinimumFontSize = 6;
    private const double MaximumFontSize = 48;
    private const double FontSizeStep = 1;

    /// <summary>What the window is called when no document decides it, and the half that stays.</summary>
    private const string WindowTitle = "Projectional Workbench";

    private readonly DocumentSet _documents = new();

    /// <summary>What this window may offer; the one statement the menus, the panels and the commands read.</summary>
    private readonly ShellCapability _capabilities;
    private readonly WorkbenchLanguage _language = new();

    /// <summary>The open documents, each with the docked view that shows it.</summary>
    private readonly Dictionary<DocumentTab, Document> _tabs = [];

    /// <summary>The window's areas: which tools exist, where they stand, and which document is in front.</summary>
    private readonly ShellLayout _layout;

    // The panels are views of their own and the layout composes them, so they are built here rather than declared in
    // markup: a dockable's content is a control the layout owns, and a control declared in the window's xaml would
    // already have a parent.
    private readonly ProjectPanelView ProjectView = new();
    private readonly OutlinePanelView OutlineView = new();
    private readonly OutputPanelView OutputView = new();
    private readonly ProblemsPanelView ProblemsView = new();
    private readonly UsagesPanelView UsagesView = new();
    private readonly TerminalPanelView TerminalPanel = new();

    /// <summary>
    /// The one clipboard every tab reads and writes.
    /// </summary>
    /// <remarks>
    /// Shared on purpose: a copied subtree has to be pasteable into another document, and the resource is the
    /// window's platform clipboard rather than something per tab. It is also the adapter the controls refresh,
    /// so a session on a different one would paste text the platform has already replaced.
    /// </remarks>
    private readonly AvaloniaClipboard _clipboard;
    private readonly IShellStorage _storage;
    private readonly Action? _downloadPackage;
    private readonly IShellDialogs _dialogs;
    private readonly TextRecentFilesStore _recentStore;

    /// <summary>Every command this shell can run, and the one place its capabilities are enforced.</summary>
    /// <remarks>
    /// The window's own code goes through this as well as its menus: ADR 0015 names a shortcut that still fires as
    /// the symptom of a capability that only hid a menu entry, so "the shell always calls its own handlers" is the
    /// habit that has to be broken rather than one extra check to remember.
    /// </remarks>
    private readonly CommandRegistry _commands;

    private RecentFiles _recent = RecentFiles.Empty;

    private SyntaxTheme _theme = SyntaxTheme.Light;
    private ThemeVariant _themeChoice = ThemeVariant.Default;
    private bool _showLineNumbers;
    private double _fontSize = DefaultFontSize;
    private string? _error;
    private NodeId? _usageTarget;
    private NodeId? _renameTarget;
    private bool _closeConfirmed;
    private bool _disposed;

    // The panel area keeps two things apart: what the content allows and what the user asked for. A panel
    // closed by the user must not come back because the document changed, which is what re-deriving the rows
    // alone would do on every keystroke.
    // Which nodes of the project explorer are drawn shut, by key. View state, so it lives here and not in the rows:
    // a rebuilt list asks this set what is open rather than remembering it itself.
    private readonly HashSet<string> _collapsed = new(StringComparer.Ordinal);

    // The outline's own view state, by node, and the document it belongs to: a node id means nothing in another model,
    // so switching documents starts the tree open again rather than folding rows that may not exist.
    private readonly HashSet<NodeId> _outlineCollapsed = [];
    private Model? _outlineModel;
    private bool _outlineRevealing;
    private bool _outlineToggling;
    private bool _outputClosed;
    private bool _problemsClosed;
    private bool _usagesClosed;
    private bool _terminalClosed;

    // A panel is a view of its own, so the shell reaches the list through it rather than through a name the window's
    // markup used to declare. The view owns what a panel shows; the shell owns what a row means.
    //
    // The two tree lists are internal for the screenshot harness: a chevron is only known to work by pressing one, and
    // the press has to reach the button the list's handler is attached to. A picture of a tree cannot show that.
    internal ListBox ProjectList => ProjectView.List;

    internal ListBox OutlineList => OutlineView.List;

    private ListBox Problems => ProblemsView.List;

    private ListBox Usages => UsagesView.List;

    private ListBox RunOutput => OutputView.List;

    /// <summary>
    /// What the output panel's inputs line holds, which a run reads when it starts.
    /// </summary>
    /// <remarks>
    /// Internal for the screenshot harness: a picture of a run has to say what the run was given, and the field itself
    /// belongs to the panel's view rather than to the window.
    /// </remarks>
    internal string RunInputs
    {
        get => OutputView.Inputs.Text ?? string.Empty;
        set => OutputView.Inputs.Text = value;
    }

    /// <summary>Creates the shell with every module - the standalone editor.</summary>
    public WorkbenchView() : this(new ShellOptions())
    {
    }

    /// <summary>Creates the shell over <paramref name="options"/>, which is what a host decides.</summary>
    /// <param name="options">The modules this shell may offer and where it keeps what it persists.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
    /// <remarks>
    /// Public because the browser head composes the same control the desktop window hosts, and a host that supplies
    /// its own storage, dialogs and capability set is what the shell exists for. The suite of options travels as one
    /// value rather than as three arguments, so the M6 move into the library is a move and not a rewrite.
    /// </remarks>
    public WorkbenchView(ShellOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        _capabilities = options.Capabilities;
        _storage = options.Storage;
        _downloadPackage = options.DownloadPackage;

        // Resolved when the shell asks, not when it is constructed: a control has no top level until it is attached,
        // and the desktop window it will be hosted in is the one that owns the pickers.
        _dialogs = options.Dialogs ?? new WindowShellDialogs(() => TopLevel.GetTopLevel(this) as Window);
        _commands = new CommandRegistry(_capabilities);
        _recentStore = new TextRecentFilesStore(
            _storage,
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Projectional",
                "recent.txt"));

        InitializeComponent();

        // The layout composes only the panels the capabilities grant, so a host's shell cannot end up with half a
        // module: a tool that is not passed is not built, not merely hidden.
        _layout = new ShellLayout(
            new EmptyStateView(),
            Allows(ShellCapability.ProjectExplorer) ? ProjectView : null,
            Allows(ShellCapability.Outline) ? OutlineView : null,
            Allows(ShellCapability.Run) ? OutputView : null,
            Allows(ShellCapability.Problems) ? ProblemsView : null,
            Allows(ShellCapability.FindUsages) ? UsagesView : null,
            Allows(ShellCapability.Terminal) ? TerminalPanel : null,
            OnNewDocumentFromStrip);

        Dock.Factory = _layout.Factory;
        Dock.Layout = _layout.Root;

        // A panel's view is a list; what a press on a row means is the shell's answer, so the handlers are attached
        // here rather than written into the view's markup - which is also what lets the same view be docked anywhere.
        ProjectView.List.DoubleTapped += OnProjectChosen;
        ProjectView.List.KeyDown += OnProjectKeyDown;
        ProjectView.List.AddHandler(Button.ClickEvent, OnProjectToggle);

        // A right press picks the row it lands on before the menu opens, so a command is about what the user pointed at
        // rather than about whatever happened to be selected - which is how a tree behaves everywhere else.
        ProjectView.List.AddHandler(PointerPressedEvent, OnProjectPointerPressed, RoutingStrategies.Tunnel);
        ProjectView.ModuleSettings.Click += OnModuleSettings;
        OutlineView.List.SelectionChanged += OnOutlineChosen;

        // A press that lands on a chevron folds, it does not navigate: the row would otherwise select on the way to the
        // button, and selecting a row in a browser moves the caret.
        OutlineView.List.AddHandler(PointerPressedEvent, OnOutlinePointerPressed, RoutingStrategies.Tunnel);
        OutlineView.List.AddHandler(PointerReleasedEvent, OnOutlinePointerReleased, RoutingStrategies.Tunnel);
        OutlineView.List.AddHandler(Button.ClickEvent, OnOutlineToggle);
        OutlineView.RevealButton.Click += OnOutlineReveal;
        OutlineView.MoreButton.Click += OnOutlineMore;
        ProblemsView.List.DoubleTapped += OnProblemChosen;
        ProblemsView.List.KeyDown += OnProblemKeyDown;
        UsagesView.List.DoubleTapped += OnUsageChosen;
        UsagesView.List.KeyDown += OnUsageKeyDown;
        OutputView.List.DoubleTapped += OnRunRowChosen;
        OutputView.List.KeyDown += OnRunRowKeyDown;
        OutputView.Inputs.KeyDown += OnRunInputsKeyDown;
        OutputView.RunButton.Click += OnRunDocument;

        // The layout decides which document is in front and which tool the user closed, so it is the notification the
        // window listens to - one place, instead of a tab strip the window had to watch as well.
        _layout.Factory.ActiveDockableChanged += OnActiveDockableChanged;
        _layout.Factory.DockableClosing += OnDockableClosing;

        Compose();
        RegisterCommands();

        // The registry knows the commands; the menu needs the entries. Both come from WorkbenchLanguage.Definitions,
        // so there is one statement of what the shell can start.
        UpdateDefinitionMenu();

        // The examples are data beside the executable, so their submenu is filled from the catalogue the same way.
        UpdateExampleMenu();

        // A session takes its clipboard when it is created.
        _clipboard = new AvaloniaClipboard(() => TopLevel.GetTopLevel(this)?.Clipboard);

        // Following the desktop is the choice the window starts with: opening light on a dark system looks
        // broken before the user has done anything.
        ApplyThemeChoice(ThemeVariant.Default);

        // Tunnelling, because the editor control would otherwise see the key first and could claim it:
        // zoom is a property of the shell, not of one document.
        AddHandler(KeyDownEvent, OnPreviewKeyDown, RoutingStrategies.Tunnel);

        ThemeScope.ActualThemeVariantChanged += OnActualThemeVariantChanged;
        AttachedToVisualTree += (_, _) => FocusActiveDocument();

        // A file dragged in from the desktop is the shortest way to open it. The window is the target, so the
        // gesture works wherever the pointer happens to be - over a panel, the outline or the page.
        DragDrop.SetAllowDrop(this, true);
        AddHandler(DragDrop.DragOverEvent, OnDragOver);
        AddHandler(DragDrop.DropEvent, OnDrop);

        // Read once at startup: a list read per opening would be a list the menu and the shell could disagree about,
        // and a broken file must cost one empty menu rather than an exception on every open.
        _recent = RecentFiles.From(_recentStore.Read());
        RebuildRecentMenu();
    }

    /// <summary>Re-projects every open document, so a change that is not in the model shows up.</summary>
    /// <remarks>
    /// A session rebuilds its tree from the model, never from text: what this catches is a document whose language
    /// changed underneath it - a notation or a concept edited in the same shell - which the model cannot record as an
    /// edit to the document. All tabs are refreshed, because a language change is not about one document.
    /// </remarks>
    private void RefreshEditors()
    {
        foreach (var (document, tab) in _tabs)
        {
            if (EditorOf(tab) is not { } editor)
            {
                continue;
            }

            editor.Refresh();
            PublishFindings(document, editor);
        }

        UpdateStatus();
    }

    /// <summary>Whether closing now would lose a document the user has not dealt with.</summary>
    /// <remarks>
    /// The window asks this before it cancels a close, because a control has no closing event of its own: the
    /// browser has no close at all, and the desktop window is the one that has to be interrupted.
    /// </remarks>
    internal bool NeedsCloseConfirmation => !_closeConfirmed && _documents.AnyUnsaved;

    /// <summary>Raised when the shell asks its host to close it: File ▸ Exit, or the end of the close prompt.</summary>
    internal event EventHandler? CloseRequested;

    /// <summary>
    /// Raised after the shell wrote text to a file, with the path it wrote.
    /// </summary>
    /// <remarks>
    /// A host whose file system is not the one the user sees - a browser that downloads a file instead of writing a
    /// disk - hears about the write here. It is an observation, not a redirect: the shell has already saved, and a host
    /// that does nothing loses nothing.
    /// </remarks>
    public event EventHandler<string>? FileSaved;

    /// <summary>Asks about every unsaved document, one at a time, and asks the host to close when all are settled.</summary>
    internal async void ConfirmClose()
    {
        foreach (var document in _documents.Unsaved)
        {
            if (!await ResolveUnsavedAsync(document))
            {
                return;
            }
        }

        _closeConfirmed = true;
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>The caption a hosting window shows, derived from the document in front.</summary>
    public string ShellTitle { get; private set; } = WindowTitle;

    /// <summary>Raised when <see cref="ShellTitle"/> changes, so a window can follow it.</summary>
    public event EventHandler? TitleChanged;

    /// <summary>Closes every open document and disposes its session.</summary>
    /// <remarks>
    /// The session, not the control, owns the undo history, so the window disposes the sessions of the
    /// documents still open when it closes. It is idempotent because a host that embeds the window may
    /// dispose it explicitly as well as closing it.
    /// </remarks>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        // Before the documents, because a running program may be writing to a document's language: the window owns the
        // child process, and nothing else will end it.
        TerminalPanel.Stop();

        _documents.Dispose();
        _tabs.Clear();
    }

    /// <summary>Composes the window from the capability set: a module it does not grant is not built at all.</summary>
    /// <remarks>
    /// <para>
    /// Removing a module where it is *composition* - a menu, a tab, a whole column - and refusing it where it is a
    /// *command*: both halves are needed, because a hidden entry is presentation and a refusal is the guarantee
    /// (ADR 0015). This is the one place that reads the set for composition, so a host's shell cannot end up with
    /// half of a module.
    /// </para>
    /// <para>
    /// The side column and the panel area are taken apart by the same code that hides them when they are empty, so a
    /// shell without the project explorer gets its width back rather than an empty strip.
    /// </para>
    /// </remarks>
    private void Compose()
    {
        FileMenu.IsVisible = true;
        RunMenu.IsVisible = _capabilities.Allows(ShellCapability.Run) || _capabilities.Allows(ShellCapability.Tests);

        OpenDocumentItem.IsVisible = _capabilities.Allows(ShellCapability.OpenFiles);
        OpenLanguageItem.IsVisible = _capabilities.Allows(ShellCapability.OpenFiles);

        // The examples are a folder beside the executable. A publish does not ship it, so the entry goes rather than
        // offering a submenu with nothing in it.
        OpenExamplesItem.IsVisible = _capabilities.Allows(ShellCapability.OpenFiles);
        DownloadPackageItem.IsVisible = _downloadPackage is not null;
        NewDocumentItem.IsVisible = _capabilities.Allows(ShellCapability.CreateModels);
        ImportDocumentItem.IsVisible = _capabilities.Allows(ShellCapability.Import);
        ExportLanguageItem.IsVisible = _capabilities.Allows(ShellCapability.Export);
        DocumentationItem.IsVisible = _capabilities.Allows(ShellCapability.Export);
        PackageItem.IsVisible = _capabilities.Allows(ShellCapability.Export);
        RecentFilesItem.IsVisible = _capabilities.Allows(ShellCapability.OpenFiles);
        SaveDocumentItem.IsVisible = _capabilities.Allows(ShellCapability.Save);
        SaveAsItem.IsVisible = _capabilities.Allows(ShellCapability.Save);
        SaveGeneratedItem.IsVisible = _capabilities.Allows(ShellCapability.Save);

        EditMenu.IsVisible = _capabilities.Allows(ShellCapability.EditModels);
        FindItem.IsVisible = _capabilities.Allows(ShellCapability.Find);
        ReplaceItem.IsVisible = _capabilities.Allows(ShellCapability.Find);
        FindUsagesItem.IsVisible = _capabilities.Allows(ShellCapability.FindUsages);
        ViewFindItem.IsVisible = _capabilities.Allows(ShellCapability.Find);
        ViewFindUsagesItem.IsVisible = _capabilities.Allows(ShellCapability.FindUsages);

        RunDocumentItem.IsVisible = _capabilities.Allows(ShellCapability.Run);
        RunTestsItem.IsVisible = _capabilities.Allows(ShellCapability.Tests);
        ClearOutputItem.IsVisible = _capabilities.Allows(ShellCapability.Run);
        GenerateItem.IsVisible = _capabilities.Allows(ShellCapability.Run);

        // The definition entries are "create a model" like Document, so a host that does not grant it sees no submenu
        // rather than an entry the registry would refuse.
        NewDefinitionItem.IsVisible = _capabilities.Allows(ShellCapability.CreateModels);

        // The panels, the same way: no problems module, no problems tab and no count. A panel the capabilities do not
        // grant was never handed to the layout, so there is no tab to hide - only the flags the menu reads remain.
        _problemsClosed = !_capabilities.Allows(ShellCapability.Problems);
        _outputClosed = !_capabilities.Allows(ShellCapability.Run);
        _usagesClosed = !_capabilities.Allows(ShellCapability.FindUsages);

        // A terminal is something a user opens: it is a program of their choosing, not a view of the document, so the
        // shell does not spend a third of the bottom area on one nobody asked to run.
        _terminalClosed = _capabilities.Allows(ShellCapability.Terminal);

        // A panel the capabilities do not grant has no tab to hide, so its menu entry goes too.
        TerminalPanelItem.IsVisible = _capabilities.Allows(ShellCapability.Terminal);

        // Said out loud rather than left to the flag: a tool handed to the layout is in the area, and only the layout can
        // take it out again - which is why the picture of an unrelated panel showed a terminal nobody had opened.
        ShowTerminal();
    }

    /// <summary>Whether this shell may offer <paramref name="capability"/>.</summary>
    private bool Allows(ShellCapability capability) => _capabilities.Allows(capability);

    /// <summary>The document in front is editable, or the shell was declared read-only.</summary>
    private bool CanEdit => Allows(ShellCapability.EditModels);

    /// <summary>Declares every action this shell has, with the capability that decides whether it may run.</summary>
    /// <remarks>
    /// <para>
    /// The list is the shell's action surface rather than its whole menu: a menu entry that opens a bar or toggles a
    /// theme is one of these, while a selection-changed notification is not a command and must not become one. What
    /// the split buys is that every entry which can be refused by a capability appears here once, so the answer to
    /// "what can this shell not do" is this method rather than a grep for <c>Allows</c>.
    /// </para>
    /// <para>
    /// The bodies deliberately carry no capability check of their own. One check, in the registry, is what makes a
    /// keyboard path and a menu entry agree; a second check in the body would be harmless today and would rot into a
    /// disagreement the first time a capability is renamed.
    /// </para>
    /// </remarks>
    private void RegisterCommands()
    {
        AddAction("new", "New", ShellCapability.CreateModels, () =>
        {
            NewDocument();

            return ValueTask.CompletedTask;
        });

        // One command per kind of definition document, because the registry is the one place that decides whether an
        // entry may run. The menu is built from the same list, so an entry and its capability cannot be two statements.
        foreach (var definition in WorkbenchLanguage.Definitions)
        {
            AddAction("new-" + definition.Id, "New " + definition.Label, ShellCapability.CreateModels, () =>
            {
                OpenDefinition(definition);

                return ValueTask.CompletedTask;
            });
        }

        AddAsync("open", "Open", ShellCapability.OpenFiles, OpenDocumentAsync);
        AddAsync("open-language", "Open Language", ShellCapability.OpenFiles, OpenLanguageAsync);
        AddCommand("open-example", "Open Example", ShellCapability.OpenFiles, target =>
        {
            OpenExample((ExampleProject)target!);

            return ValueTask.CompletedTask;
        });
        AddAction("open-httpflow", "Open HTTPFlow demo", ShellCapability.OpenFiles, () =>
        {
            OpenHttpFlowDemo();

            return ValueTask.CompletedTask;
        });
        AddAsync("import", "Import", ShellCapability.Import, ImportDocumentAsync);

        // Opening a path is its own command because the picker is not the only way in: a file dropped on the window
        // and a row in File > Recent both reach a path without a dialog, and both used to arrive after the entry that
        // hides the menu had already been consulted. Declaring the path itself is what makes the drop and the menu
        // agree with the picker instead of trusting that each one remembered to ask.
        AddCommand("open-path", "Open", ShellCapability.OpenFiles, target =>
        {
            TryOpenPath((string)target!);

            return ValueTask.CompletedTask;
        });
        AddCommand("import-path", "Import", ShellCapability.Import, target =>
        {
            ImportPathCore((string)target!);

            return ValueTask.CompletedTask;
        });
        AddCommand("generate", "Generate", ShellCapability.Run, target =>
        {
            RunGenerator((Projectional.Language.TextGenerator)target!);

            return ValueTask.CompletedTask;
        });
        AddCommand("export", "Export Language", ShellCapability.Export, async target => await ExportLanguageAsync((LanguageProject)target!));
        AddCommand("documentation", "Export Documentation", ShellCapability.Export, async target => await ExportDocumentationAsync((LanguageProject)target!));

        // Two commands rather than one with a question, because the answer is what the menu entry already says: the
        // sources and the assemblies are handed to different people, and the archive holds one or the other.
        AddCommand("package-sources", "Package Sources", ShellCapability.Export, async target => await PackageLanguageAsync((LanguageProject)target!, PackageContent.Sources, AssemblyLayout.PerLanguage));
        AddCommand("package-assemblies", "Package Assemblies", ShellCapability.Export, async target => await PackageLanguageAsync((LanguageProject)target!, PackageContent.Assemblies, AssemblyLayout.PerLanguage));
        AddCommand("package-combined", "Package One Assembly", ShellCapability.Export, async target => await PackageLanguageAsync((LanguageProject)target!, PackageContent.Assemblies, AssemblyLayout.Combined));
        AddAsync("save", "Save", ShellCapability.Save, SaveActiveAsync);
        AddAsync("save-as", "Save As", ShellCapability.Save, SaveActiveAsAsync);
        AddAsync("save-generated", "Save Generated Text", ShellCapability.Save, SaveGeneratedTextAsync);
        AddAction("find", "Find", ShellCapability.Find, () =>
        {
            OpenFindBar(withReplace: false);

            return ValueTask.CompletedTask;
        });
        AddAction("replace", "Replace", ShellCapability.Find, () =>
        {
            OpenFindBar(withReplace: true);

            return ValueTask.CompletedTask;
        }, new KeyGesture(Key.H, KeyModifiers.Control));
        AddAction("find-usages", "Find Usages", ShellCapability.FindUsages, () =>
        {
            ShowActiveUsages();

            return ValueTask.CompletedTask;
        }, new KeyGesture(Key.F7, KeyModifiers.Alt));
        AddAction("run", "Run", ShellCapability.Run, () =>
        {
            RunActiveDocument();

            return ValueTask.CompletedTask;
        }, new KeyGesture(Key.F5));
        AddAction("run-tests", "Run Tests", ShellCapability.Tests, () =>
        {
            RunActiveTests();

            return ValueTask.CompletedTask;
        });
        AddAction("clear-output", "Clear Output", ShellCapability.Run, () =>
        {
            ClearOutput();

            return ValueTask.CompletedTask;
        });
        AddAction("step", "Step", ShellCapability.Run, () =>
        {
            Step(forward: true);

            return ValueTask.CompletedTask;
        }, new KeyGesture(Key.F10));
        AddAction("step-back", "Step Back", ShellCapability.Run, () =>
        {
            Step(forward: false);

            return ValueTask.CompletedTask;
        });

        void AddAction(
            string name,
            string label,
            ShellCapability capability,
            Func<ValueTask> execute,
            KeyGesture? gesture = null) =>
            AddCommand(name, label, capability, _ => execute(), gesture);

        void AddAsync(string name, string label, ShellCapability capability, Func<Task> execute) =>
            AddCommand(name, label, capability, async _ => await execute());

        void AddCommand(
            string name,
            string label,
            ShellCapability capability,
            Func<object?, ValueTask> execute,
            KeyGesture? gesture = null) =>
            _commands.Add(new ShellCommand
            {
                Name = name,
                Label = label,
                Capability = capability,
                Gesture = gesture,
                Execute = execute,
            });
    }

    /// <summary>Runs a command by name, the way the shell's own code and its menus both do.</summary>
    /// <param name="name">The identifier declared in <see cref="RegisterCommands"/>.</param>
    /// <param name="target">What the command acts on, for the one that takes a subject.</param>
    /// <remarks>
    /// A refusal is not reported here: a menu entry the capability removed was never shown, so the only way to reach
    /// this with a refusal is a path that should not exist, and the outcome is a no-op rather than a message about a
    /// module the user cannot see. <c>async void</c> on purpose - an exception inside a command has to surface the way
    /// it did when the handler was the entry point.
    /// </remarks>
    private async void RunCommand(string name, object? target = null) => await _commands.ExecuteAsync(name, target);

    /// <summary>Opens <paramref name="model"/> in a new tab, or brings its tab forward when it is already open.</summary>
    /// <remarks>
    /// Internal rather than private because the screenshot tool drives the shell through this seam: a picture of a
    /// shell feature needs a document the shell's own sample does not hold, and a file picker cannot be driven from a
    /// test harness. It is not public because the shell is a library only once M6 extracts it (ADR 0015); until then,
    /// the app is the only place a caller of this method may live.
    /// </remarks>
    internal void OpenDocument(
        Model model,
        NotationRegistry notations,
        string? filePath = null,
        ICellEmphasis? emphasis = null,
        ITypingRules? typing = null,
        TypeRegistry? types = null,
        ConstraintSet? constraints = null,
        IScopeProvider? scopes = null,
        IValueProvider? values = null,
        IIntentionProvider? intentions = null,
        IReadOnlyList<TextGenerator>? generators = null,
        Projectional.Checks.CheckSet? checks = null)
    {
        if (_documents.Find(model) is { } alreadyOpen)
        {
            Select(alreadyOpen);

            return;
        }

        var editor = new ProjectionalEditorControl();

        // The shell's own entry in the document's context menu: a language definition can change while its documents
        // are open, and re-projecting them is a shell decision rather than an editor one.
        editor.ExtraMenuEntries =
        [
            EditorMenuItem.Run(
                "Refresh editors",
                RefreshEditors,
                description: "Rebuilds every open document's projection, so a change to its language shows up."),
        ];

        // Before the tab is built, not after: the session takes its measure from the control, so a size
        // applied afterwards would have to rebuild a layout that was already laid out at 14.
        editor.FontSize = _fontSize;
        editor.Clipboard = _clipboard;

        // The interpreter is derived from the model rather than passed in, because "can this document run" is a fact
        // about the language it is written in - a caller cannot forget it and cannot hand a document someone else's
        // semantics either.
        var document = new DocumentTab(
            model,
            notations,
            editor.TextMeasure,
            filePath,
            emphasis,
            typing,
            types,
            constraints,
            scopes,
            values,
            intentions,
            WorkbenchLanguage.InterpreterFor(model),
            generators ?? WorkbenchLanguage.GeneratorsFor(model),
            checks,
            _clipboard);
        editor.Session = document.Session;
        ApplyThemeTo(editor, _theme);
        editor.ShowLineNumbers = _showLineNumbers;

        // Once per document, not per change: a provider is a source, not a snapshot, and registering it
        // again on every edit would list its entries twice.
        RegisterIntentions(document);
        PublishFindings(document, editor);

        // The header has to say "modified" without the user saving to find out, so the model itself
        // is the notification: an edit anywhere in it changes the dirty state.
        model.Changed += OnDocumentChanged;

        // The status bar says where the caret is, so the control has to say when it moved.
        editor.SelectionChanged += OnCaretMoved;

        var tab = _layout.CreateDocument(document.Title, ScrollSurface(editor));
        _documents.Add(document);
        _tabs.Add(document, tab);
        _layout.Open(tab);

        foreach (var tabStrip in Dock.GetVisualDescendants().OfType<DocumentTabStrip>())
        {
            if (tabStrip.ItemsSource is { } itemsSource)
            {
                tabStrip.SetCurrentValue(ItemsControl.ItemsSourceProperty, null);
                tabStrip.SetCurrentValue(ItemsControl.ItemsSourceProperty, itemsSource);
            }

            tabStrip.InvalidateMeasure();
        }

        ShowProblems();
        ShowOutput();
        ShowOutline();
        ShowProject();
        SyncUsages();
        SyncRename();
        UpdateStatus();
    }

    /// <summary>Puts <paramref name="editor"/> behind platform scroll bars.</summary>
    /// <remarks>
    /// <para>
    /// The editor implements the logical scroll protocol and owns no bar of its own, so this is the one
    /// place the app decides that a document is scrollable and how a bar looks: the bar is drawn by the
    /// toolkit, in the host's theme, which is right - a bar in the document's palette would be chrome
    /// pretending to be content.
    /// </para>
    /// <para>
    /// <c>Focusable = false</c> on the wrapper because the keyboard belongs to the editor. A focusable
    /// <c>ScrollViewer</c> takes the Tab key for itself, which would stop the caret moving between slots,
    /// and the editor already answers every scrolling gesture a bar could offer.
    /// </para>
    /// </remarks>
    private static ScrollViewer ScrollSurface(ProjectionalEditorControl editor) => new()
    {
        Content = editor,
        HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        Focusable = false,
    };

    /// <summary>The editor inside <paramref name="document"/>, or nothing when the document holds something else.</summary>
    /// <remarks>
    /// A document's content is the scroll wrapper, not the editor, so every one of the six places that need the editor
    /// goes through this rather than repeating the cast - a second shape of wrapper would otherwise have to be found
    /// and understood in each of them.
    /// </remarks>
    private static ProjectionalEditorControl? EditorOf(Document document) =>
        document.Content is ScrollViewer { Content: ProjectionalEditorControl editor } ? editor : null;

    private async void CloseActiveDocument()
    {
        if (_documents.Active is not { } document)
        {
            return;
        }

        if (!await ResolveUnsavedAsync(document))
        {
            return;
        }

        Close(document);
    }

    /// <summary>Closes the document a tab's own close button belongs to, asking about unsaved changes first.</summary>
    /// <param name="document">The document whose tab was clicked shut.</param>
    private async void CloseFromTab(DocumentTab document)
    {
        if (!await ResolveUnsavedAsync(document))
        {
            return;
        }

        Close(document);
    }

    private void Close(DocumentTab document)
    {
        document.Model.Changed -= OnDocumentChanged;
        _tabs.Remove(document, out var tab);
        _documents.Remove(document);

        if (tab is not null)
        {
            if (EditorOf(tab) is { } editor)
            {
                editor.SelectionChanged -= OnCaretMoved;
            }

            _layout.Remove(tab);
        }

        if (_documents.Active is { } next)
        {
            Select(next);
        }

        ShowProblems();
        ShowOutput();
        ShowOutline();
        ShowProject();
        SyncUsages();
        SyncRename();
        UpdateStatus();
    }

    /// <summary>
    /// Asks what to do about <paramref name="document"/>'s unsaved changes.
    /// </summary>
    /// <param name="document">The document about to be closed.</param>
    /// <returns>Whether the caller may carry on; <see langword="false"/> means the user cancelled.</returns>
    /// <remarks>
    /// A save that fails answers "do not carry on": the user asked to keep the changes and they are
    /// still only in memory, so closing would lose exactly what they said to keep.
    /// </remarks>
    private async Task<bool> ResolveUnsavedAsync(DocumentTab document)
    {
        if (!document.IsDirty)
        {
            return true;
        }

        Select(document);

        return await _dialogs.AskUnsavedAsync(document.Title) switch
        {
            UnsavedChoice.Save => await SaveAsync(document),
            UnsavedChoice.Discard => true,
            _ => false,
        };
    }

    private void Select(DocumentTab document)
    {
        _documents.Activate(document);

        if (_tabs.TryGetValue(document, out var tab))
        {
            _layout.Activate(tab);
        }
    }

    /// <summary>Follows the layout's own idea of which dockable is in front.</summary>
    /// <remarks>
    /// The layout owns the tab strip, the dragging and the closing, so "which document is in front" is answered there and
    /// read back here. Only a document moves the shell's active document: activating a tool is not a document switch, and
    /// treating it as one would re-derive every panel because the user clicked a tool's tab.
    /// </remarks>
    private void OnActiveDockableChanged(object? sender, Dock.Model.Core.Events.ActiveDockableChangedEventArgs e)
    {
        if (e.Dockable is not Document activated)
        {
            return;
        }

        foreach (var (document, tab) in _tabs)
        {
            if (ReferenceEquals(tab, activated))
            {
                _documents.Activate(document);
                break;
            }
        }

        RefreshPanels();
    }

    /// <summary>Notes what the user closed, and asks about unsaved changes before a document goes.</summary>
    /// <remarks>
    /// The close is cancelled and re-issued after the question, because a prompt cannot be awaited inside a closing
    /// handler: cancelling is what keeps the tab on screen until the answer is known.
    /// </remarks>
    private void OnDockableClosing(object? sender, Dock.Model.Core.Events.DockableClosingEventArgs e)
    {
        switch (e.Dockable)
        {
            case Document document when DocumentOf(document) is { } tab:
                e.Cancel = true;
                Dispatcher.UIThread.Post(() => CloseFromTab(tab));
                break;
            case Tool tool:
                _layout.NoteClosed(tool);
                MarkClosed(tool);
                break;
        }
    }

    /// <summary>The document a docked view stands for, or <see langword="null"/> when it is not one of ours.</summary>
    private DocumentTab? DocumentOf(Document document)
    {
        foreach (var (candidate, tab) in _tabs)
        {
            if (ReferenceEquals(tab, document))
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>Remembers that the user put a tool away, so a re-derived panel does not bring it back.</summary>
    private void MarkClosed(Tool tool)
    {
        if (ReferenceEquals(tool, _layout.Output))
        {
            _outputClosed = true;
        }
        else if (ReferenceEquals(tool, _layout.Problems))
        {
            _problemsClosed = true;
        }
        else if (ReferenceEquals(tool, _layout.Usages))
        {
            _usagesClosed = true;
        }
        else if (ReferenceEquals(tool, _layout.Terminal))
        {
            _terminalClosed = true;
        }

        UpdatePanelCommands();
        UpdateStatus();
    }

    /// <summary>Re-derives everything that describes the document in front.</summary>
    private void RefreshPanels()
    {
        ShowProblems();
        ShowOutput();
        ShowOutline();
        ShowProject();
        SyncUsages();
        SyncRename();
        UpdateStatus();
    }

    private void OnDocumentChanged(object? sender, ModelChangedEventArgs e)
    {
        // Findings are a function of the model, so the model is the notification. A host that had to
        // remember to re-run its checks would leave the squiggles describing the document as it was
        // before the edit - which is the one moment they are certainly wrong.
        if (sender is Model model
            && _documents.Find(model) is { } document
            && _tabs.TryGetValue(document, out var tab)
            && EditorOf(tab) is { } editor)
        {
            PublishFindings(document, editor);

            // A run is a snapshot of the document as it was, so an edit drops it. Findings can be derived again
            // from the new model; a run cannot, because the variables came from the user. A test run is a snapshot
            // of the same kind: it was true of the document before the edit.
            document.Output = null;
            document.Generated = null;
            document.Tests = null;
        }

        ShowProblems();
        ShowOutput();
        ShowOutline();
        ShowProject();
        SyncUsages();
        SyncRename();
        UpdateStatus();
    }

    /// <summary>Hands the editor what the checks found in a document, and what repairs they offer.</summary>
    /// <remarks>
    /// <para>
    /// Two checks, both of them the app's own: the shell's placeholder names and the sample language's
    /// duplicated rule names. Both answer with fixes, and a fix carries the finding it repairs, so the
    /// marker set is derived from the repairs rather than collected a second time - the two sets cannot
    /// describe different models because they are the same list.
    /// </para>
    /// <para>
    /// The editor resolves nothing: it draws the diagnostics it is given and offers the repairs it is
    /// given, so the shell decides what to report and a host that wants different checks replaces this
    /// call with its own.
    /// </para>
    /// </remarks>
    private static void PublishFindings(DocumentTab document, ProjectionalEditorControl editor)
    {
        // A document whose language brings checks or constraints of its own is checked with them, and with nothing
        // else: the shell's two rules are about names, and a language that declares findings of its own has said what
        // it wants a name to be. A declared language has no check set - what it states are constraints - so asking
        // only for `Checks` made the pair run beside them, and a stage of the pipeline sample reported the same hint
        // twice: once from SHELL001 and once from the language's own rule. A document that brings neither keeps the
        // shell's pair, so every document the app has always opened is checked exactly as before.
        List<DiagnosticFix> fixes =
            document.Checks is { } checks ? [.. checks.Find(document.Model)] :
            document.Constraints is not null ? [] :
            [.. DefaultNames.Of(document.Model), .. DuplicateRuleNames.Of(document.Model)];

        // The join itself lives beside the control, because a host owes its users the same one list. The
        // session's scope provider, not the default one: a language may have replaced a level of the chain,
        // and a finding about a name has to be about the scope the editor actually uses. A control with no
        // session yet passes null, which the engine reads as the default chain. The rules are the document's
        // own when its language declares any - the sample's when it does not, which keeps every document the
        // shell has always opened checked exactly as before. The base language's rules are added on top of
        // whichever of the two applies, because a base language's constraints are in force wherever its
        // concepts appear: a DSL that holds a C# method is told when that method has no body.
        var findings = DocumentFindings.Of(
            document.Model,
            fixes,
            (document.Constraints ?? SampleConstraints.All).With(CSharpConstraints.All).With(ExpressionsLanguage.Constraints),
            document.Types ?? ExpressionsLanguage.Types,
            editor.Session?.Scopes,
            GenerationCoverage.Of(document.Model, document.Generators));

        editor.Markers = findings.Markers;
        editor.Fixes = findings.Fixes;

        // The panel reads the same list the squiggles are drawn from, so the two cannot disagree about
        // what was found - one of them would otherwise have to run the checks again.
        document.Problems = ProblemList.Of(document.Model, findings.Diagnostics);
    }

    /// <summary>Undoes one step of the document in front.</summary>
    private void OnUndo(object? sender, RoutedEventArgs e) => RunShellEdit(session => session.Undo());

    /// <summary>Redoes one step of the document in front.</summary>
    private void OnRedo(object? sender, RoutedEventArgs e) => RunShellEdit(session => session.Redo());

    private void OnCut(object? sender, RoutedEventArgs e) =>
        RunShellEdit(session => session.Apply(new CutAction()).Changed);

    private void OnCopy(object? sender, RoutedEventArgs e) =>
        RunShellEdit(session => session.Apply(new CopyAction()).Changed);

    private void OnSelectAll(object? sender, RoutedEventArgs e) =>
        RunShellEdit(session => session.Apply(new SelectAllAction()).Changed);

    /// <summary>Pastes what the platform clipboard holds into the document in front.</summary>
    /// <remarks>
    /// The clipboard is read first: another application may have filled it since this one last wrote, and
    /// the session's cache would otherwise paste what the user no longer has.
    /// </remarks>
    private async void OnPaste(object? sender, RoutedEventArgs e)
    {
        if (ActiveEditor() is not { } editor || editor.Session is not { } session)
        {
            return;
        }

        await _clipboard.RefreshAsync();

        if (session.Apply(new PasteAction()).Outcome == EditOutcome.Rejected)
        {
            _error = "The clipboard's text does not fit the place the caret is in.";
            UpdateStatus();
        }

        editor.Refresh();
        editor.ScrollToCaret();
    }

    /// <summary>Runs one editing command against the document in front and repaints it.</summary>
    /// <remarks>
    /// An undo, a copy and a selection move change nothing the control can observe on its own - none of them is
    /// a model change - so the host repaints, the same rule the representation menu follows.
    /// </remarks>
    private void RunShellEdit(Func<EditorSession, bool> edit)
    {
        if (ActiveEditor() is not { } editor || editor.Session is not { } session)
        {
            return;
        }

        edit(session);

        editor.Refresh();
        editor.ScrollToCaret();
    }

    /// <summary>Opens the find bar and puts the caret in it.</summary>
    private void OnFindText(object? sender, RoutedEventArgs e) => RunCommand("find");

    /// <summary>Opens the find bar with the replace row, for a user who came to replace.</summary>
    private void OnFindReplace(object? sender, RoutedEventArgs e) => RunCommand("replace");

    private void OpenFindBar(bool withReplace)
    {
        FindBar.IsVisible = true;
        ReplaceToggle.IsChecked = withReplace;
        ReplaceRow.IsVisible = withReplace;

        if (withReplace)
        {
            ReplaceInput.Focus();
            ReplaceInput.SelectAll();
        }
        else
        {
            FindInput.Focus();
            FindInput.SelectAll();
        }

        UpdateFindCount();
    }

    /// <summary>Shows the replace row while the toggle is on, and hides it again when it is off.</summary>
    private void OnReplaceToggle(object? sender, RoutedEventArgs e) =>
        ReplaceRow.IsVisible = ReplaceToggle.IsChecked == true;

    /// <summary>Re-counts the matches as the query changes.</summary>
    /// <remarks>
    /// The count is asked of <see cref="Finder"/> rather than kept from the last search, because the query and the
    /// document both change: a number that outlived either would be a number nobody can act on.
    /// </remarks>
    private void OnFindQueryChanged(object? sender, RoutedEventArgs e) => UpdateFindCount();

    /// <summary>Enter searches forward, Shift+Enter backward, Escape leaves the bar.</summary>
    private void OnFindKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Enter when e.KeyModifiers.HasFlag(KeyModifiers.Shift):
                FindStep(FindDirection.Backward);
                break;

            case Key.Enter:
                FindStep(FindDirection.Forward);
                break;

            case Key.Escape:
                CloseFind();
                break;

            default:
                return;
        }

        e.Handled = true;
    }

    private void OnFindNext(object? sender, RoutedEventArgs e) => FindStep(FindDirection.Forward);

    private void OnFindPrevious(object? sender, RoutedEventArgs e) => FindStep(FindDirection.Backward);

    /// <summary>Replaces the selected occurrence, or finds the next one when nothing is selected.</summary>
    /// <remarks>
    /// A button that is dead until the user has searched would be a button they cannot use to start: so the press
    /// either replaces what is selected - when that is exactly an occurrence - or moves to the next occurrence, which
    /// is also what the user wants when the first press came before the first search.
    /// </remarks>
    private void OnReplace(object? sender, RoutedEventArgs e)
    {
        if (Query is not { } query
            || _documents.Active is not { } document
            || !_tabs.TryGetValue(document, out var tab)
            || EditorOf(tab) is not { } editor)
        {
            return;
        }

        var replacement = ReplaceInput.Text ?? string.Empty;
        var matches = Finder.Find(document.Session, query);
        var selected = document.Session.Selection;

        foreach (var match in matches)
        {
            if (!match.Address.Equals(selected.Caret.Address)
                || match.Offset != selected.Start
                || match.Length != selected.End - selected.Start)
            {
                continue;
            }

            document.Session.Apply(new ReplaceMatchAction(match, replacement));
            break;
        }

        FindStep(FindDirection.Forward);

        editor.Refresh();
    }

    /// <summary>Replaces every occurrence of the query, as one undo step.</summary>
    private void OnReplaceAll(object? sender, RoutedEventArgs e)
    {
        if (Query is not { } query
            || _documents.Active is not { } document
            || !_tabs.TryGetValue(document, out var tab)
            || EditorOf(tab) is not { } editor)
        {
            return;
        }

        document.Session.Apply(new ReplaceAllAction(query, ReplaceInput.Text ?? string.Empty));

        editor.Refresh();
        editor.ScrollToCaret();

        UpdateFindCount();
    }

    /// <summary>Selects the next occurrence and tells the user where it is.</summary>
    private void FindStep(FindDirection direction)
    {
        if (Query is not { } query
            || _documents.Active is not { } document
            || !_tabs.TryGetValue(document, out var tab)
            || EditorOf(tab) is not { } editor)
        {
            return;
        }

        document.Session.Apply(new FindNextAction(query, direction));

        // The session changes nothing the control can observe, so the host repaints - the same rule the
        // representation menu follows.
        editor.Refresh();
        editor.ScrollToCaret();

        UpdateFindCount();
    }

    /// <summary>Fills in the match count for the active document.</summary>
    private void UpdateFindCount()
    {
        if (Query is not { } query)
        {
            FindCount.Text = string.Empty;
            return;
        }

        var matches = _documents.Active is { } document ? Finder.Find(document.Session, query) : [];

        FindCount.Text = matches.Count switch
        {
            0 => "no matches",
            1 => "1 match",
            _ => $"{matches.Count} matches",
        };
    }

    /// <summary>Hides the bar and gives the keyboard back to the document.</summary>
    private void CloseFind()
    {
        FindBar.IsVisible = false;
        FocusActiveDocument();
    }

    /// <summary>The query the bar describes, or <see langword="null"/> while it holds no text.</summary>
    private FindQuery? Query =>
        FindInput.Text is { Length: > 0 } text ? new FindQuery(text, FindCase.IsChecked == true) : null;

    /// <summary>Opens the rename bar for the node the caret names.</summary>
    /// <remarks>
    /// The target is the same node find usages asks about: a caret on a reference names what it points at, a caret
    /// anywhere else names the node whose cell it is in. A node of another model is refused because this document's
    /// undo history is what would have to take the rename back.
    /// </remarks>
    private void OnRename(object? sender, RoutedEventArgs e) => OpenRenameBar();

    private void OpenRenameBar()
    {
        if (_documents.Active is not { } document)
        {
            return;
        }

        var target = FindUsages.TargetOf(document.Session);

        if (target is null)
        {
            _error = "Nothing to rename: the caret is not on a node or a resolved reference.";
            UpdateStatus();

            return;
        }

        if (!ReferenceEquals(target.Model, document.Model))
        {
            _error = "That node belongs to another document; open it to rename it.";
            UpdateStatus();

            return;
        }

        if (target.Concept.NameSlot is not { } nameSlot)
        {
            _error = $"'{target.Concept.Key}' declares no name slot, so it cannot be renamed.";
            UpdateStatus();

            return;
        }

        _error = null;
        _renameTarget = target.Id;
        RenameBar.IsVisible = true;
        RenameInput.Text = target.GetOrNull(nameSlot.Name) ?? string.Empty;
        RenameInput.Focus();
        RenameInput.SelectAll();
        UpdateStatus();
    }

    /// <summary>Enter renames, Escape cancels.</summary>
    private void OnRenameKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Enter:
                ApplyRename();
                break;

            case Key.Escape:
                CloseRename();
                break;

            default:
                return;
        }

        e.Handled = true;
    }

    private void OnRenameApply(object? sender, RoutedEventArgs e) => ApplyRename();

    private void OnRenameCancel(object? sender, RoutedEventArgs e) => CloseRename();

    /// <summary>Applies the typed name as one edit and closes the bar.</summary>
    /// <remarks>
    /// A refused rename leaves the bar open with the reason in the status bar: the value came from the user, and
    /// correcting it is one keystroke away. Everything the action touches - the name and every fallback of this
    /// model - is one undo step.
    /// </remarks>
    private void ApplyRename()
    {
        if (_documents.Active is not { } document || _renameTarget is not { } id)
        {
            return;
        }

        var result = document.Session.Apply(new RenameNodeAction(id, RenameInput.Text ?? string.Empty));

        if (result.Outcome == EditOutcome.Rejected)
        {
            _error = result.Reason;
            UpdateStatus();

            return;
        }

        _error = null;
        CloseRename();

        if (_tabs.TryGetValue(document, out var tab) && EditorOf(tab) is { } editor)
        {
            editor.Refresh();
            editor.ScrollToCaret();
        }

        UpdateStatus();
    }

    /// <summary>Closes the bar and gives the keyboard back to the document.</summary>
    private void CloseRename()
    {
        HideRename();
        FocusActiveDocument();
    }

    /// <summary>Closes the bar without moving the focus, as a tab switch needs.</summary>
    private void HideRename()
    {
        _renameTarget = null;
        RenameBar.IsVisible = false;
    }

    /// <summary>Closes a bar whose target left the document or the document in front.</summary>
    private void SyncRename()
    {
        if (!RenameBar.IsVisible)
        {
            return;
        }

        if (_renameTarget is not { } id
            || _documents.Active is not { } document
            || document.Model.Project.FindNode(id) is null)
        {
            HideRename();
        }
    }

    /// <summary>Fills the project explorer from the open documents and the opened languages.</summary>
    /// <remarks>
    /// Rebuilt wherever the outline is, and for the same reason: it describes what is open, so a stale list would
    /// name a document that was closed. The language half is read from disk per build, which is a handful of small
    /// folders - a language is a few dozen documents, not a solution.
    /// </remarks>
    private void ShowProject()
    {
        var rows = ProjectExplorer.Of(_documents.Documents, _language.ForProjectExplorer(_documents.Documents), _collapsed);

        ProjectList.ItemsSource = rows;

        // The row of the document in front is selected, which is how the panel says which one it is - the tab
        // strip's own selection is one place, and the two must not be able to disagree.
        ProjectList.SelectedItem = rows.FirstOrDefault(row => ReferenceEquals(row.Document, _documents.Active));

        // Nothing to configure when no module is open: the entry says so rather than opening a dialog about nothing.
        ProjectView.ModuleSettings.IsEnabled = CommandModule() is { Directory.Length: > 0 };
    }

    /// <summary>Closes every aspect folder of every opened language, so the tree lists what a language is made of.</summary>
    /// <remarks>
    /// Internal for the screenshot harness: a picture of the explorer is about the aspect icons, and the definition
    /// files of three projects would push the folders a picture is meant to show out of the window.
    /// </remarks>
    internal void CollapseProjectFolders()
    {
        _collapsed.Clear();

        foreach (var language in _language.Opened)
        {
            foreach (var key in ProjectExplorer.FolderKeysOf(language))
            {
                _collapsed.Add(key);
            }
        }

        ShowProject();
    }

    /// <summary>Opens one aspect folder in every opened language, so the rows below the folders are listed too.</summary>
    /// <param name="folder">The aspect folder's name on disk.</param>
    internal void ExpandProjectFolder(string folder)
    {
        foreach (var language in _language.Opened)
        {
            _collapsed.Remove(ProjectExplorer.FolderKey(language.Directory, folder));
        }

        ShowProject();
    }

    /// <summary>Selects the row a right press landed on, before its menu opens.</summary>
    /// <remarks>
    /// A tree's context menu is about the row under the pointer. Without this, right-clicking a second module would offer
    /// the first one's settings, because a right press does not move a list's selection on its own.
    /// </remarks>
    private void OnProjectPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(ProjectList).Properties.IsRightButtonPressed)
        {
            return;
        }

        if ((e.Source as Visual)?.FindAncestorOfType<ListBoxItem>(includeSelf: true) is { DataContext: ProjectEntry entry })
        {
            ProjectList.SelectedItem = entry;
        }
    }

    /// <summary>Opens the settings dialog of the module the project explorer is pointed at.</summary>
    private async void OnModuleSettings(object? sender, RoutedEventArgs e)
    {
        if (CommandModule() is not { } module)
        {
            _error = "No language module is open; File \u25b8 Open language\u2026 opens one.";
            UpdateStatus();

            return;
        }

        if (TopLevel.GetTopLevel(this) is not Window owner)
        {
            _error = "module settings open in a window, which this host does not have.";
            UpdateStatus();

            return;
        }

        await ModuleSettingsDialog.ShowAsync(owner, module);

        // The dialog writes files beside the module's definitions, which is a change the next build of the tree has to
        // see: the settings are part of what a module is made of.
        ShowProject();
    }

    /// <summary>The module a command on the project explorer is about, or <see langword="null"/> when none is open.</summary>
    /// <remarks>
    /// The row the user pointed at decides: a project, folder or file row carries its module, and a document row carries
    /// the language its model was written in. Only when nothing usable is selected does the single opened module stand in
    /// - which is the case a window with one language opened is in almost all of the time.
    /// </remarks>
    private LanguageProject? CommandModule()
    {
        if (ProjectList.SelectedItem is ProjectEntry entry)
        {
            if (entry.Module is { } module)
            {
                return module;
            }

            if (entry.Document is { } document && _language.ProjectFor(document.Model) is { } fromDocument)
            {
                return fromDocument;
            }
        }

        return _language.Opened.Count > 0 ? _language.Opened[0] : null;
    }

    /// <summary>Opens or closes a node of the project explorer.</summary>
    /// <remarks>
    /// The rows are rebuilt rather than mutated: a row is a value, and a collapsed node's children are not part of the
    /// list at all, so flipping the key and deriving again is what keeps the panel and its state from drifting.
    /// </remarks>
    private void OnProjectToggle(object? sender, RoutedEventArgs e)
    {
        // The source, not the sender: the handler is attached to the list, so `sender` is the list itself and the row
        // lives on the button that was pressed. Reading the sender here is why the chevron did nothing at all.
        if ((e.Source as Control)?.DataContext is not ProjectEntry { Key: { } key })
        {
            return;
        }

        if (!_collapsed.Remove(key))
        {
            _collapsed.Add(key);
        }

        ShowProject();
        e.Handled = true;
    }

    /// <summary>Opens or activates what a project row stands for.</summary>
    private void OnProjectChosen(object? sender, RoutedEventArgs e)
    {
        if (ProjectList.SelectedItem is not ProjectEntry entry)
        {
            return;
        }

        if (entry.Document is { } document)
        {
            Select(document);

            return;
        }

        if (entry.Path is { } path)
        {
            OpenProjectFile(path);
        }
    }

    private void OnProjectKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        e.Handled = true;

        OnProjectChosen(sender, e);
    }

    /// <summary>Opens a file of an opened language, the way the language itself opens its definitions.</summary>
    /// <param name="path">The file the row named.</param>
    /// <remarks>
    /// A definition document is drawn with the shell's combined notations rather than with the rules language's
    /// alone - the same registries <see cref="OpenLanguage"/> uses - because a concept file borrows its notation from
    /// the editor aspects it declares.
    /// </remarks>
    private void OpenProjectFile(string path)
    {
        if (_documents.Find(path) is { } open)
        {
            Select(open);

            return;
        }

        _error = null;

        if (DocumentFile.TryLoad(path, _language.NewProject(), out var error) is not { } model)
        {
            _error = $"Could not open {Path.GetFileName(path)}: {error}";
            UpdateStatus();

            return;
        }

        RememberRecent(path);

        // A document of an opened language is typed and annotated by that language, exactly like one created from
        // the menu: opening a file was the one path that still handed the shell's own rules to everything.
        var language = _language.ProjectFor(model);

        OpenDocument(
            model,
            _language.Notations,
            path,
            WorkbenchLanguage.Emphasis,
            language is null ? WorkbenchLanguage.Typing : WorkbenchLanguage.TypingFor(language),
            types: language?.Types,
            constraints: language?.Constraints,
            scopes: language?.Scopes,
            intentions: language?.Intentions);
    }

    /// <summary>Fills the model browser from the active document.</summary>
    /// <remarks>
    /// Rebuilt on every model change, like the findings: the outline describes the document, so a stale one would list
    /// nodes that were renamed or deleted. The cost is a walk of the active model per change, which is the same order
    /// as the checks that already run there - a browser that had to be refreshed by a command would be one the user
    /// forgets to refresh.
    /// </remarks>
    private void ShowOutline()
    {
        if (_documents.Active is { } document)
        {
            // A node id belongs to one model, so a document switch starts the tree open rather than folding rows that
            // belong to the model that was in front a moment ago.
            if (!ReferenceEquals(_outlineModel, document.Model))
            {
                _outlineCollapsed.Clear();
                _outlineModel = document.Model;
            }

            OutlineList.ItemsSource = Outline.Of(document.Model, _outlineCollapsed);
        }
        else
        {
            _outlineCollapsed.Clear();
            _outlineModel = null;
            OutlineList.ItemsSource = Array.Empty<OutlineEntry>();
        }

        OutlineList.SelectedItem = null;

        // The tool window's own header names the document the rows describe, and the tab above it names the tool: a
        // header that repeated "Outline" would be the same word twice, and one that said nothing would describe a tree
        // nobody knows the owner of.
        OutlineView.Title.Text = _documents.Active is { } active ? active.Title : "Outline";
        SetPanelTitle(_layout.Outline, "Outline");
    }

    /// <summary>Notes that the press about to arrive is aimed at a row's chevron rather than at the row.</summary>
    /// <remarks>
    /// Set on the way down and cleared on the way up, because the list selects on the press and the button fires on the
    /// release: the selection change that lands between the two is the one that must not navigate.
    /// </remarks>
    private void OnOutlinePointerPressed(object? sender, PointerPressedEventArgs e) =>
        _outlineToggling = (e.Source as Visual)?.FindAncestorOfType<Button>(includeSelf: true) is not null;

    private void OnOutlinePointerReleased(object? sender, PointerReleasedEventArgs e) =>
        _outlineToggling = false;

    /// <summary>Opens or shuts the node a browser row's chevron belongs to.</summary>
    private void OnOutlineToggle(object? sender, RoutedEventArgs e)
    {
        // Attached to the list, so the row is on the source rather than on the sender - the same correction the project
        // explorer's chevron needed.
        if ((e.Source as Control)?.DataContext is not OutlineEntry entry)
        {
            return;
        }

        if (!_outlineCollapsed.Remove(entry.Id))
        {
            _outlineCollapsed.Add(entry.Id);
        }

        ShowOutline();
        e.Handled = true;
    }

    /// <summary>Moves the tree to the node the caret is in, opening the nodes above it.</summary>
    /// <remarks>
    /// A collapsed parent is the one case where the row a user is looking for is not in the list at all, so the tree has
    /// to be opened from the model - the ancestors of the caret's node - rather than from what it is showing.
    /// </remarks>
    private void OnOutlineReveal(object? sender, RoutedEventArgs e)
    {
        if (_documents.Active is not { } document)
        {
            return;
        }

        var id = document.Session.Selection.Caret.Address.Owner;

        if (document.Model.Project.FindNode(id) is not { } node)
        {
            return;
        }

        for (var ancestor = node.Parent; ancestor is not null; ancestor = ancestor.Parent)
        {
            _outlineCollapsed.Remove(ancestor.Id);
        }

        ShowOutline();

        // Selecting the row must not move the caret: revealing is "show me where I am", and the row selection is the
        // browser's own navigation. The flag keeps the two apart.
        if (OutlineList.ItemsSource is IEnumerable<OutlineEntry> rows
            && rows.FirstOrDefault(row => row.Id == id) is { } found)
        {
            _outlineRevealing = true;

            try
            {
                OutlineList.SelectedItem = found;
                OutlineList.ScrollIntoView(found);
            }
            finally
            {
                _outlineRevealing = false;
            }
        }
    }

    /// <summary>Offers the commands that act on the whole tree.</summary>
    private void OnOutlineMore(object? sender, RoutedEventArgs e)
    {
        var expand = new MenuItem { Header = "Expand all" };
        var collapse = new MenuItem { Header = "Collapse all", IsEnabled = _documents.Active is not null };

        expand.Click += (_, _) =>
        {
            _outlineCollapsed.Clear();
            ShowOutline();
        };

        collapse.Click += (_, _) =>
        {
            if (_documents.Active is { } document)
            {
                _outlineCollapsed.Clear();
                _outlineCollapsed.UnionWith(Outline.NodesWithChildren(document.Model));
                ShowOutline();
            }
        };

        var menu = new ContextMenu { ItemsSource = new[] { expand, collapse } };

        menu.Open(OutlineView.MoreButton);
    }

    /// <summary>Puts the caret on the node a browser row stands for.</summary>
    /// <remarks>
    /// A row names a node, so the address is the node's own: the caret resolves it to the first place that node draws,
    /// which is the same place a node selection starts at.
    /// </remarks>
    private void OnOutlineChosen(object? sender, SelectionChangedEventArgs e)
    {
        if (_outlineRevealing
            || _outlineToggling
            || OutlineList.SelectedItem is not OutlineEntry entry
            || _documents.Active is not { } document
            || !_tabs.TryGetValue(document, out var tab)
            || EditorOf(tab) is not { } editor)
        {
            return;
        }

        document.Session.Select(Selection.At(new CellAddress(entry.Id)));
        editor.Refresh();
        editor.ScrollToCaret();
        editor.Focus();
    }

    /// <summary>Fills the problems tab from the active document, and shows it while there is something to report.</summary>
    private void ShowProblems()
    {
        var rows = _documents.Active?.Problems ?? [];

        Problems.ItemsSource = rows;
        Problems.SelectedItem = null;
        SetPanelTitle(_layout.Problems, rows.Count > 0 ? $"Problems ({rows.Count})" : "Problems");
        ShowPanel(_layout.Problems, rows.Count > 0 && !_problemsClosed);
    }

    /// <summary>Fills the output tab from the active document's last run, and shows it while there is one.</summary>
    /// <remarks>
    /// The headline is the answer, so it goes in the header rather than in a row: a first row that says
    /// <c>Accept</c> would read as one more step of the trace, and the trace is exactly what must stay
    /// comparable across runs.
    /// </remarks>
    private void ShowOutput()
    {
        var report = _documents.Active?.Output;

        RunOutput.ItemsSource = report?.Rows;
        RunOutput.SelectedItem = null;
        SetPanelTitle(_layout.Output, report is null ? "Output" : $"Output - {report.Headline}");
        ShowPanel(_layout.Output, report is not null && !_outputClosed);
    }

    /// <summary>Puts the caret on what a chosen row is about.</summary>
    /// <remarks>
    /// The caret is the app's one answer to "show me this": selecting the place scrolls it into view, focuses the
    /// editor and leaves the user where the row pointed - so the next keystroke, or Alt+Enter for the fix, acts on the
    /// finding rather than on wherever the caret happened to be.
    /// </remarks>
    private void OnProblemChosen(object? sender, RoutedEventArgs e)
    {        if (Problems.SelectedItem is not ProblemEntry entry
            || _documents.Active is not { } document
            || !_tabs.TryGetValue(document, out var tab)
            || EditorOf(tab) is not { } editor)
        {
            return;
        }

        // A row is a snapshot, so it can name a node the user has since deleted: say so rather than selecting an
        // address that draws nothing, which looks like the click being ignored.
        if (PlaceResolver.Resolve(document.Session, entry.Place) is not { } place)
        {
            _error = "That problem's node is no longer in the document.";
            UpdateStatus();

            return;
        }

        document.Session.Select(Selection.At(place));
        editor.ScrollToCaret();
        editor.Focus();
    }

    /// <summary>Finds what points at the node the caret names, or at the reference it stands on.</summary>
    private void OnFindUsages(object? sender, RoutedEventArgs e) => RunCommand("find-usages");

    private void ShowActiveUsages()
    {
        if (_documents.Active is not { } document)
        {
            return;
        }

        _error = null;

        var report = FindUsages.ReportOf(document.Session);

        if (report.Target is null)
        {
            _error = "Nothing to find usages of: the caret is not on a node or a resolved reference.";
            HideUsages();
            UpdateStatus();

            return;
        }

        // Asking again is what brings a tab the user closed back: the gesture is the question.
        _usagesClosed = false;
        ShowUsages(report);

        if (_layout.Usages is { } usages)
        {
            _layout.Activate(usages);
        }

        UpdateStatus();
    }

    /// <summary>Fills the usages tab from a report and opens it.</summary>
    private void ShowUsages(UsageReport report)
    {
        if (report.Target is not { } target)
        {
            HideUsages();

            return;
        }

        _usageTarget = target.Id;

        var rows = UsageList.Of(report);

        Usages.ItemsSource = rows;
        Usages.SelectedItem = null;
        SetPanelTitle(_layout.Usages, $"Usages of {UsageList.LabelOf(target)} ({rows.Count})");
        ShowPanel(_layout.Usages, true);
    }

    /// <summary>Closes the tab and forgets which node it was answering about.</summary>
    private void HideUsages()
    {
        _usageTarget = null;
        Usages.ItemsSource = null;
        Usages.SelectedItem = null;
        ShowPanel(_layout.Usages, false);
    }

    /// <summary>
    /// Closes the usages tab without forgetting the question, so View ▸ Panels can bring the answer back.
    /// </summary>
    private void OnCloseUsages(object? sender, RoutedEventArgs e)
    {
        _usagesClosed = true;
        ShowPanel(_layout.Usages, false);
        UpdateStatus();
    }

    /// <summary>Closes the output tab; the next run is what brings it back.</summary>
    private void OnCloseOutput(object? sender, RoutedEventArgs e)
    {
        _outputClosed = true;
        ShowOutput();
        UpdateStatus();
    }

    /// <summary>Closes the problems tab; View ▸ Panels is what brings it back.</summary>
    private void OnCloseProblems(object? sender, RoutedEventArgs e)
    {
        _problemsClosed = true;
        ShowProblems();
        UpdateStatus();
    }

    private void OnToggleOutputPanel(object? sender, RoutedEventArgs e)
    {
        _outputClosed = !_outputClosed;
        ShowOutput();
        UpdateStatus();
    }

    private void OnToggleProblemsPanel(object? sender, RoutedEventArgs e)
    {
        _problemsClosed = !_problemsClosed;
        ShowProblems();
        UpdateStatus();
    }

    private void OnToggleTerminalPanel(object? sender, RoutedEventArgs e)
    {
        _terminalClosed = !_terminalClosed;

        ShowTerminal();

        UpdateStatus();
    }

    /// <summary>Whether the terminal is on screen.</summary>
    private bool TerminalShown => _layout.IsShown(_layout.Terminal);

    /// <summary>Shows or puts away the terminal, which is the one panel whose content is not derived from a document.</summary>
    /// <remarks>
    /// Every other panel is re-derived after each edit and reappears when it has something to say. The terminal has
    /// nothing to derive: it is a program the user started, so what it shows survives a document switch and only the
    /// user puts it away.
    /// </remarks>
    private void ShowTerminal() => ShowPanel(_layout.Terminal, !_terminalClosed);

    /// <summary>Brings the problems tab back from the status bar's count.</summary>
    private void OnShowProblemsPanel(object? sender, RoutedEventArgs e)
    {
        _problemsClosed = false;
        ShowProblems();

        if (_layout.Problems is { } problems)
        {
            _layout.Activate(problems);
        }

        UpdateStatus();
    }

    /// <summary>Enter on a chosen row does what a double click does, so a list is usable without a pointer.</summary>
    private void OnProblemKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        e.Handled = true;

        OnProblemChosen(sender, e);
    }

    private void OnUsageKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        e.Handled = true;

        OnUsageChosen(sender, e);
    }

    private void OnRunRowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        e.Handled = true;

        OnRunRowChosen(sender, e);
    }

    private void OnToggleUsagesPanel(object? sender, RoutedEventArgs e)
    {
        _usagesClosed = !_usagesClosed;

        if (_usagesClosed)
        {
            ShowPanel(_layout.Usages, false);
        }
        else
        {
            SyncUsages();
        }

        UpdateStatus();
    }

    /// <summary>Re-asks the open question, or closes the tab when it can no longer be answered.</summary>
    /// <remarks>
    /// The node id is what keeps the question the one the user asked: re-deriving from the caret would silently turn
    /// a keystroke somewhere else into a new search. The tab closes when its target is gone or belongs to a
    /// document that is no longer in front, because a list of usages of a node the user can no longer see is a list
    /// they cannot act on - and a question the user closed stays closed until it is asked again.
    /// </remarks>
    private void SyncUsages()
    {
        if (_usageTarget is not { } id)
        {
            // No question, no tab: the panel is only there while there is an answer to show.
            if (_layout.IsShown(_layout.Usages))
            {
                ShowPanel(_layout.Usages, false);
            }

            return;
        }

        if (_documents.Active is not { } document || document.Model.Project.FindNode(id) is not { } target)
        {
            HideUsages();

            return;
        }

        if (_usagesClosed)
        {
            return;
        }

        ShowUsages(FindUsages.Of(target));
    }

    /// <summary>Shows or puts away one panel, and the layout decides what that means.</summary>
    /// <param name="tool">The panel's tool, or <see langword="null"/> when the shell has no such panel.</param>
    /// <param name="visible">Whether it belongs on screen right now.</param>
    private void ShowPanel(Tool? tool, bool visible) => _layout.Show(tool, visible);

    /// <summary>Sets what a panel's tab says, or says nothing when the shell has no such panel.</summary>
    /// <param name="tool">The panel's tool, or <see langword="null"/>.</param>
    /// <param name="title">What the tab should say.</param>
    /// <remarks>
    /// A panel's title is where a count or a headline goes now: the tab strip belongs to the layout, so the shell's
    /// answer to "which panel is this and what is in it" is the dockable's own title rather than a control beside it.
    /// </remarks>
    private static void SetPanelTitle(Tool? tool, string title)
    {
        if (tool is not null)
        {
            tool.Title = title;
        }
    }

    /// <summary>Shows the output panel with the answer a command just produced, and brings it forward.</summary>
    /// <remarks>
    /// A run is a question the user asked, so the answer is shown even if the panel was closed earlier - unlike a
    /// re-derived problem list, which must not reopen a panel the user closed.
    /// </remarks>
    private void RevealOutput()
    {
        _outputClosed = false;
        ShowOutput();

        if (_layout.Output is { } output)
        {
            _layout.Activate(output);
        }
    }

    /// <summary>Opens a document from the strip's own new-document button.</summary>
    /// <param name="dock">Where the layout would have put a document it created itself.</param>
    /// <remarks>
    /// The button is Dock's, so the document it asks for is created by the shell's own command and the layout is told to
    /// keep none: <see cref="OnNewDocument"/> is the same command File &#x25B8; New runs, which is what keeps the strip's
    /// button and the menu from drifting apart.
    /// </remarks>
    private IDockable? OnNewDocumentFromStrip()
    {
        OnNewDocument(this, new RoutedEventArgs());

        return null;
    }

    /// <summary>Puts the caret on a chosen usage, opening the document that holds it first.</summary>
    /// <remarks>
    /// A reference the notation hides has no cell, so the row falls back to the owner's node: the nearest place a
    /// reader can be sent to, rather than a press that does nothing. A row whose node has been deleted says so, because
    /// the list is a snapshot and the model is not - both halves are <see cref="PlaceResolver"/>'s now, since the
    /// problems panel asks the same question of the same kind of address.
    /// </remarks>
    private void OnUsageChosen(object? sender, RoutedEventArgs e)
    {
        if (Usages.SelectedItem is not UsageEntry entry)
        {
            return;
        }

        if (_documents.Find(entry.Model) is not { } document)
        {
            _error = "That usage is in a document that is not open.";
            UpdateStatus();

            return;
        }

        _error = null;
        Select(document);

        if (PlaceResolver.Resolve(document.Session, entry.Place) is not { } place)
        {
            _error = "That usage's owner is no longer in the document.";
            UpdateStatus();

            return;
        }

        document.Session.Select(Selection.At(place));

        if (_tabs.TryGetValue(document, out var tab) && EditorOf(tab) is { } editor)
        {
            editor.ScrollToCaret();
            editor.Focus();
        }

        UpdateStatus();
    }

    /// <summary>Runs the document in front and shows what came out.</summary>
    /// <remarks>
    /// The variables are read from the panel's line at the moment of the run, so a keystroke in that box is not a
    /// command: a user who is half way through typing <c>amount=1500</c> must not see a failure about <c>amoun</c>.
    /// </remarks>
    private void OnRunDocument(object? sender, RoutedEventArgs e) => RunCommand("run");

    private void OnRunTests(object? sender, RoutedEventArgs e) => RunCommand("run-tests");

    /// <summary>Runs the tests folder of the active document's language and shows the rows in the panel.</summary>
    /// <remarks>
    /// <para>
    /// The language is the project whose root concept the document's root is, which is why a document of the shell's
    /// own languages has no tests to run: those languages are compiled code, and their tests are C# in this
    /// repository.
    /// </para>
    /// <para>
    /// The runner is the same one CI uses, so a row here and a row in the build are the same fact. The evaluation
    /// rules come from the document's own tab, because a language project carries no evaluation aspect and the tab
    /// already resolved which registry belongs to this language.
    /// </para>
    /// </remarks>
    private void RunActiveTests()
    {
        _error = null;

        if (_documents.Active is not { } document)
        {
            return;
        }

        if (_language.ProjectFor(document.Model) is not { } project)
        {
            _error = "This document's language is not a project opened from a folder, so it has no tests folder.";

            UpdateStatus();

            return;
        }

        TestReport tests;

        try
        {
            tests = TestRunner.Run(project, document.Evaluation);
        }
        catch (Exception exception) when (exception is ConceptDefinitionException or ModelFormatException)
        {
            // A tests folder that holds something which is not a test is a broken suite rather than a result, so it
            // is reported as the command's answer instead of being turned into a row.
            _error = exception.Message;

            UpdateStatus();

            return;
        }

        document.Tests = tests;
        document.Output = TestOutput.Report(tests, project);

        RevealOutput();
        UpdateStatus();
    }

    private void OnRunInputsKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        e.Handled = true;
        RunCommand("run");
    }

    private void RunActiveDocument()
    {
        if (_documents.Active is not { } document)
        {
            return;
        }

        // A language that defines no interpreter cannot be run at all, and saying so is better than running it
        // against another language's rules and reporting a missing rule for every concept.
        if (document.Evaluation is not { } rules)
        {
            _error = "This document's language defines no interpreter, so it cannot be run.";
            UpdateStatus();

            return;
        }

        _error = null;
        document.Output = DocumentRun.Of(document.Root, rules, RunInputs);

        RevealOutput();
        UpdateStatus();
    }

    /// <summary>Generates the document in front with <paramref name="generator"/> and shows the text.</summary>
    private void RunGenerator(Projectional.Language.TextGenerator generator)
    {
        if (_documents.Active is not { } document)
        {
            return;
        }

        _error = null;

        var generated = DocumentGenerate.Generate(document.Root, generator);

        document.Generated = generated.Text;
        document.Output = DocumentGenerate.Report(generated, generator);

        RevealOutput();
        UpdateStatus();
    }

    private void OnClearOutput(object? sender, RoutedEventArgs e) => RunCommand("clear-output");

    private void ClearOutput()
    {
        if (_documents.Active is { } document)
        {
            document.Output = null;
            document.Tests = null;
        }

        ShowOutput();
        UpdateStatus();
    }

    /// <summary>Moves one step forward through the run's trace and shows where that landed.</summary>
    private void OnStepForward(object? sender, RoutedEventArgs e) => RunCommand("step");

    /// <summary>Moves one step back through the run's trace and shows where that landed.</summary>
    private void OnStepBack(object? sender, RoutedEventArgs e) => RunCommand("step-back");

    /// <summary>Takes one step in <paramref name="forward"/>'s direction and marks the row it landed on.</summary>
    /// <remarks>
    /// A step is a <em>replay</em>, so nothing is executed: the cursor moves over a trace a finished run left behind,
    /// and the shell's whole job is to put the caret where that step happened. The selection is the mark, which is why
    /// it is not cleared here - unlike a chosen row, which is cleared as soon as the caret has moved, a stepped row is
    /// a place the user is standing and the next step reads as a move from it.
    /// </remarks>
    private void Step(bool forward)
    {
        if (_documents.Active is not { } document)
        {
            return;
        }

        if (document.Output?.Steps is not { } cursor)
        {
            _error = "There is no run to step through; run the document first.";
            UpdateStatus();

            return;
        }

        if (!(forward ? cursor.Step() : cursor.Back()))
        {
            // Nothing to say: a step at either end is a no-op rather than a mistake, which is why the cursor answers
            // instead of throwing. Only the caret and the mark are already where the user wanted them.
            return;
        }

        ShowStep(document, cursor);
    }

    /// <summary>Puts the caret on the current step's node and marks its row in the panel.</summary>
    private void ShowStep(DocumentTab document, TraceCursor cursor)
    {
        if (cursor.Current is not { } step
            || !_tabs.TryGetValue(document, out var tab)
            || EditorOf(tab) is not { } editor)
        {
            return;
        }

        document.Session.Select(Selection.At(new CellAddress(step.Node)));
        editor.ScrollToCaret();

        // The rows are the trace rendered, index for index, so the cursor's position is the row to mark. Selecting it
        // is also what scrolls the panel, which matters because a long trace does not fit beside the document.
        RunOutput.SelectedIndex = cursor.Position;
        RunOutput.ScrollIntoView(cursor.Position);

        _error = null;
        UpdateStatus();
    }

    /// <summary>Puts the caret on the node a trace line came from.</summary>
    /// <remarks>
    /// The pick is cleared afterwards, so the same row is clickable twice: a trace is something a user reads back
    /// and forth between the document and the panel, unlike a problem, which is a state they are working through.
    /// </remarks>
    private void OnRunRowChosen(object? sender, RoutedEventArgs e)
    {
        if (_documents.Active is not { } document)
        {
            return;
        }

        if (document.Tests is { } tests)
        {
            OpenChosenTest(tests);

            return;
        }

        if (RunOutput.SelectedItem is not RunRow { Place: { } place }
            || !_tabs.TryGetValue(document, out var tab)
            || EditorOf(tab) is not { } editor)
        {
            return;
        }

        document.Session.Select(Selection.At(place));
        editor.ScrollToCaret();
        editor.Focus();

        RunOutput.SelectedItem = null;
    }

    /// <summary>Opens the test document whose row the user chose.</summary>
    /// <remarks>
    /// <para>
    /// A test row has no address to jump to: it is about a document, and the document it names is not the one in
    /// front. What a row is worth clicking for is the failing test itself, which is written in the test language -
    /// so it is opened with that language's project and notations rather than the shell's, exactly as a language's
    /// own documents are opened with their project's.
    /// </para>
    /// <para>
    /// The row is resolved by position, which is the contract <see cref="TestOutput"/> keeps: one row per result, in
    /// the runner's order.
    /// </para>
    /// </remarks>
    private void OpenChosenTest(TestReport tests)
    {
        var index = RunOutput.SelectedIndex;

        if (index < 0 || index >= tests.Results.Count)
        {
            return;
        }

        var result = tests.Results[index];

        RunOutput.SelectedItem = null;

        if (_documents.Active is not { } document || _language.ProjectFor(document.Model) is not { } project)
        {
            return;
        }

        var path = Path.Combine(project.Directory, TestRunner.Folder, result.Test + DocumentFile.Extension);

        _error = null;

        if (DocumentFile.TryLoad(path, TestingLanguage.NewProject(), out var error) is not { } model)
        {
            _error = error;

            UpdateStatus();

            return;
        }

        OpenDocument(model, TestingNotations.Registry, path);
    }

    /// <summary>Registers the framework's catalogue and the intentions the document's languages ship with.</summary>
    /// <param name="document">The document whose session gains them.</param>
    /// <remarks>
    /// <para>
    /// This is the whole of what a host writes: four providers, registered once. The first is the framework's own
    /// catalogue, which derives rename, duplicate, delete, the moves, the two sorts of insertion, sorting, the two
    /// selections, wrap, replace and reset from the shape of the caret's place, so a document gains them without its
    /// language doing anything. The other three are the languages' answers to "what is meaningful here": the
    /// expression vocabulary's negation, the rules language's "accept this rule", and the structure language's
    /// "make abstract".
    /// </para>
    /// <para>
    /// The catalogue is registered as the <em>host's</em> rather than as a language's, because the app is what chose
    /// it: the list keeps host entries in front of a language's, which puts the generic operations above the
    /// language-specific ones. That order is also why the expression package no longer ships "wrap in parentheses" -
    /// the catalogue's own search offers <c>Wrap in "Parenthesized"</c> for every language, and one operation must not
    /// appear twice.
    /// </para>
    /// <para>
    /// The three language providers are registered as <see cref="IntentionSource.Language"/>, because that is what
    /// they are. A provider that is not about the open document answers <see cref="IntentionAvailability.Absent"/> at
    /// every caret, so registering all three for every document is how a mixed set of languages is spelled.
    /// </para>
    /// </remarks>
    private static void RegisterIntentions(DocumentTab document)
    {
        document.Session.AddIntentions(StandardIntentions.Provider);
        document.Session.AddIntentions(ExpressionsIntentions.Provider, IntentionSource.Language);
        document.Session.AddIntentions(RulesIntentions.Provider, IntentionSource.Language);
        document.Session.AddIntentions(StructureIntentions.Provider, IntentionSource.Language);
        document.Session.AddIntentions(CSharpIntentions.Provider, IntentionSource.Language);
    }

    /// <summary>Applies a theme choice to the window, its chrome and every tab's control.</summary>
    /// <param name="choice">
    /// <see cref="ThemeVariant.Default"/> to follow the operating system, or a variant to pin.
    /// </param>
    /// <remarks>
    /// <para>
    /// The variant is <em>requested</em> rather than assumed, so picking light on a dark desktop gives a
    /// light window rather than a light document inside a dark frame - the palette and the tab strip are
    /// painted from the same variant, which is why one call does both.
    /// </para>
    /// <para>
    /// A request may be resolved later than this call, which is what
    /// <see cref="OnActualThemeVariantChanged"/> is for. That handler only acts while the choice is
    /// <see cref="ThemeVariant.Default"/>, and this method never re-raises the event by applying colours,
    /// so the two cannot chase each other.
    /// </para>
    /// </remarks>
    private void ApplyThemeChoice(ThemeVariant choice)
    {
        _themeChoice = choice;
        ThemeScope.RequestedThemeVariant = choice;

        ApplyTheme(SyntaxTheme.Of(ThemeScope.ActualThemeVariant));

        FollowSystemItem.IsChecked = choice == ThemeVariant.Default;
        LightThemeItem.IsChecked = choice == ThemeVariant.Light;
        DarkThemeItem.IsChecked = choice == ThemeVariant.Dark;

        UpdateStatus();
    }

    /// <summary>Repaints the window when the desktop switches between light and dark.</summary>
    /// <remarks>
    /// Only while the window follows the system: a user who pinned a theme keeps it when the desktop
    /// changes, which is the whole difference between the three menu entries. Colours are all that is
    /// applied here - the request is already the one the user made - so this cannot re-enter itself.
    /// </remarks>
    private void OnActualThemeVariantChanged(object? sender, EventArgs e)
    {
        if (_themeChoice != ThemeVariant.Default)
        {
            return;
        }

        ApplyTheme(SyntaxTheme.Of(ThemeScope.ActualThemeVariant));
        UpdateStatus();
    }

    private void ApplyTheme(SyntaxTheme theme)
    {
        _theme = theme;

        // The window chrome follows the document rather than the operating system, because the shell
        // offers a theme switch: asking for a dark palette and getting a white tab strip would be a
        // bug the user can see.
        Background = theme.Chrome;

        foreach (var tab in _tabs.Values)
        {
            if (EditorOf(tab) is { } editor)
            {
                ApplyThemeTo(editor, theme);
            }
        }
    }

    private static void ApplyThemeTo(ProjectionalEditorControl editor, SyntaxTheme theme)
    {
        // Ten properties rather than one, because the control refuses to guess what surface its
        // palette is meant for: a dark palette is only readable on a dark background.
        editor.Palette = theme.Palette;
        editor.Background = theme.Background;
        editor.CaretBrush = theme.Caret;
        editor.HighlightBrush = theme.Highlight;
        editor.GutterBackground = theme.Gutter;
        editor.LineNumberBrush = theme.LineNumber;
        editor.MarkerColors = theme.Markers;

        // The overlays as well, or a dark page gets white boxes on it: the completion list, the quick-fix
        // list, the marker tooltip and the bulb are painted over the document and are read against it.
        editor.ListPalette = theme.Lists;
        editor.ImagePalette = theme.Images;
        editor.TipPalette = theme.Tip;
        editor.BulbBrush = theme.Bulb;
    }

    private void UpdateStatus()
    {
        // The tab carries the dirty mark, and the layout draws the tab, so the title it draws is what says "modified" -
        // there is no header control of ours to ask any more.
        foreach (var (document, tab) in _tabs)
        {
            tab.Title = document.IsDirty ? $"{document.Title} *" : document.Title;
        }

        StatusDocument.Text = _documents.Active is not { } active
            ? "No document open"
            : $"{active.Title}{FormatFile(active.FilePath)} | {(_documents.AnyUnsaved ? "unsaved changes" : "saved")}";

        // The task bar and Alt-Tab are part of the shell too, and they said "Projectional Workbench" whatever
        // was open - including whether it had unsaved changes.
        var title = _documents.Active is { } shown
            ? $"{(shown.IsDirty ? "*" : string.Empty)}{shown.Title} - {WindowTitle}"
            : WindowTitle;

        if (!string.Equals(title, ShellTitle, StringComparison.Ordinal))
        {
            ShellTitle = title;
            TitleChanged?.Invoke(this, EventArgs.Empty);
        }

        // The message goes last and is not cleared here: it is the answer to the command the user just
        // ran, and the next command clears it, so it cannot go stale while the user reads it. It is also
        // trimmed when it is long, so the tooltip is where the whole sentence lives.
        StatusText.Text = _error ?? string.Empty;
        ToolTip.SetTip(StatusText, string.IsNullOrEmpty(_error) ? null : _error);

        UpdateStatusDetail();

        UpdateCommands();
        UpdatePanelCommands();
        UpdateRepresentations();
        UpdateRunCommand();
        UpdateGenerators();
        UpdateExportCommand();
    }

    /// <summary>
    /// Fills the right-hand end of the status line: where the caret stands, which language this is, the theme
    /// and the size - each part only when it has something to say.
    /// </summary>
    private void UpdateStatusDetail()
    {
        var parts = new List<string>(4);

        if (_documents.Active is { } document)
        {
            if (CaretSpot.Of(document.Session) is { } spot)
            {
                parts.Add(spot.ToString());
            }

            parts.Add(LanguageNameOf(document));
        }

        parts.Add(ThemeText());
        parts.Add($"{_fontSize:0} px");

        StatusDetail.Text = string.Join("  |  ", parts);
    }

    /// <summary>Says where the caret went, as the control of the document in front reported it.</summary>
    private void OnCaretMoved(object? sender, EventArgs e) => UpdateStatusDetail();

    /// <summary>What language the document in front is written in, as the status bar names it.</summary>
    /// <param name="document">The document in front.</param>
    /// <remarks>
    /// An opened language project answers with its own name. The shell's built-in languages have no project to
    /// ask, so the root concept's key prefix stands in - <c>Rules</c> for the sample ruleset, <c>Json</c> for an
    /// imported file - which is the key the language declared its concepts under, not a guess.
    /// </remarks>
    private string LanguageNameOf(DocumentTab document)
    {
        if (_language.ProjectFor(document.Model) is { } project)
        {
            return project.Name;
        }

        var key = document.Root.Concept.Key;
        var dot = key.IndexOf('.', StringComparison.Ordinal);

        return dot > 0 ? key[..dot] : key;
    }

    /// <summary>Says which editing commands the document in front can carry out.</summary>
    /// <remarks>
    /// Undo and redo are facts of the history rather than of the document, so they follow it: an entry that is
    /// always enabled teaches the user that pressing it does nothing.
    /// </remarks>
    private void UpdateCommands()
    {
        var session = _documents.Active?.Session;

        UndoItem.IsEnabled = session?.History.CanUndo == true;
        RedoItem.IsEnabled = session?.History.CanRedo == true;
        CutItem.IsEnabled = session is not null;
        CopyItem.IsEnabled = session is not null;
        PasteItem.IsEnabled = session is not null;
        SelectAllItem.IsEnabled = session is not null;
        RenameDocumentItem.IsEnabled = session is not null;
    }

    /// <summary>Says which panels are in the area, and which ones could be.</summary>
    private void UpdatePanelCommands()
    {
        var problems = _documents.Active?.Problems ?? [];

        OutputPanelItem.IsEnabled = _documents.Active?.Output is not null;
        OutputPanelItem.IsChecked = _layout.IsShown(_layout.Output);

        ProblemsPanelItem.IsEnabled = problems.Count > 0;
        ProblemsPanelItem.IsChecked = _layout.IsShown(_layout.Problems);

        UsagesPanelItem.IsEnabled = _usageTarget is not null;
        UsagesPanelItem.IsChecked = _layout.IsShown(_layout.Usages);

        // The terminal has no state to be missing, so its entry is always offered - checked while it is on screen, which
        // is how the user finds their way back to a program that is still running.
        TerminalPanelItem.IsEnabled = _layout.Terminal is not null;
        TerminalPanelItem.IsChecked = _layout.IsShown(_layout.Terminal);

        // The count is shown while the tab is not: a user who closed it still has to know the document is not
        // clean, and the status bar is where the rest of the document's state lives.
        StatusProblems.IsVisible = problems.Count > 0 && !_layout.IsShown(_layout.Problems);
        StatusProblems.Content = problems.Count == 1 ? "1 problem" : $"{problems.Count} problems";
    }

    /// <summary>How many documents are open, which is what a harness closing them one by one needs.</summary>
    internal int DocumentCount => _documents.Count;

    /// <summary>The editor of the document in front, or <see langword="null"/> when there is none.</summary>
    /// <remarks>
    /// Internal for the screenshot harness: a picture of a shell feature needs the session behind the tab, and the tab
    /// strip belongs to the docking layout, so asking the window is the only way in.
    /// </remarks>
    internal ProjectionalEditorControl? ActiveEditor() =>
        _documents.Active is { } document && _tabs.TryGetValue(document, out var tab) ? EditorOf(tab) : null;

    /// <summary>Brings the model browser forward, which is how a picture of it is taken.</summary>
    internal void ShowOutlineTool()
    {
        if (_layout.Outline is { } outline)
        {
            _layout.Show(outline, true);
            _layout.Activate(outline);
        }
    }

    /// <summary>Shows the terminal, which is how a picture of it is taken.</summary>
    /// <remarks>
    /// Internal for the screenshot harness, like <see cref="ShowOutlineTool"/>. It is separate from
    /// <see cref="RunInTerminal"/> because the order matters to the emulator: the screen is resized when the panel is
    /// first arranged, and a resize reflows what is already on it - so a command started before the panel was laid out
    /// printed its answer into a screen nobody was going to see.
    /// </remarks>
    internal void ShowTerminalTool()
    {
        _terminalClosed = false;

        ShowTerminal();

        if (_layout.Terminal is { } terminal)
        {
            _layout.Activate(terminal);
        }
    }

    /// <summary>Runs <paramref name="command"/> in the terminal, which is the command the box's Start button runs.</summary>
    /// <param name="command">The command line to run.</param>
    internal void RunInTerminal(string command) => TerminalPanel.Run(command);



    /// <summary>Says whether the document in front can be run, and why not when it cannot.</summary>
    /// <remarks>
    /// A disabled entry states a fact the user cannot otherwise see - that the language in front defines no
    /// interpreter - so the reason goes on the tooltip as well as into the status bar when F5 is pressed: the command
    /// is refused rather than offered, and "why" must have an answer somewhere.
    /// </remarks>
    private void UpdateRunCommand()
    {
        var runnable = _documents.Active?.Evaluation is not null;
        var project = _documents.Active is { } active ? _language.ProjectFor(active.Model) : null;

        RunDocumentItem.IsEnabled = runnable;
        RunTestsItem.IsEnabled = project is not null;
        ClearOutputItem.IsEnabled = _documents.Active?.Output is not null;

        // Stepping is offered exactly when the report in front is a run's: a generated text arrives as a report too,
        // and there is no order of evaluation in it to replay.
        var cursor = _documents.Active?.Output?.Steps;

        StepItem.IsEnabled = cursor is { IsAtEnd: false };
        StepBackItem.IsEnabled = cursor is { IsAtStart: false };
        ToolTip.SetTip(
            RunDocumentItem,
            runnable
                ? "Runs the document with its language's interpreter."
                : "This document's language defines no interpreter.");
        ToolTip.SetTip(
            RunTestsItem,
            project is null
                ? "Only a document of a language opened from a folder can run that language's tests."
                : $"Runs the tests folder of '{project.Name}' and reports one row per test.");
    }

    /// <summary>Fills the generate submenu from the active document's generators, and says whether saving is possible.</summary>
    /// <remarks>
    /// A language decides how many generators it has, so the menu is built from the document rather than written in
    /// XAML - the same rule the representation submenu follows, and the reason there is no "the" generate command. It
    /// is rebuilt whenever the status bar is, which is whenever anything about the document changed.
    /// </remarks>
    private void UpdateGenerators()
    {
        var generators = _documents.Active?.Generators ?? [];

        GenerateItem.IsEnabled = generators.Count > 0;
        GenerateItem.ItemsSource = generators
            .Select(generator => new MenuItem { Header = generator.Name, Command = new RunGeneratorCommand(this, generator) })
            .ToList();

        SaveGeneratedItem.IsEnabled = _documents.Active?.Generated is not null;
    }

    /// <summary>Offers one export command per language that came from a folder.</summary>
    /// <remarks>
    /// Only languages opened from a folder can be exported: the built-in ones are already code, so exporting them
    /// would generate what the repository already compiles. Which language a document belongs to cannot be read off
    /// the document - a document may borrow concepts - so the menu names the languages instead of guessing one.
    /// </remarks>
    private void UpdateExportCommand()
    {
        var opened = _language.Opened;

        ExportLanguageItem.IsEnabled = opened.Count > 0;
        ExportLanguageItem.ItemsSource = opened
            .Select(language => new MenuItem { Header = language.Name, Command = new ExportLanguageCommand(this, language) })
            .ToList();

        PackageItem.IsEnabled = opened.Count > 0;
        PackageItem.ItemsSource = opened
            .Select(language => new MenuItem
            {
                Header = language.Name,
                ItemsSource = new MenuItem[]
                {
                    new()
                    {
                        Header = "Sources (.zip)",
                        Command = new PackageLanguageCommand(this, language, PackageContent.Sources, AssemblyLayout.PerLanguage),
                    },
                    new()
                    {
                        Header = "Assemblies, one per language (.zip)",
                        Command = new PackageLanguageCommand(this, language, PackageContent.Assemblies, AssemblyLayout.PerLanguage),
                    },
                    new()
                    {
                        Header = "Assemblies, one for all (.zip)",
                        Command = new PackageLanguageCommand(this, language, PackageContent.Assemblies, AssemblyLayout.Combined),
                    },
                },
            })
            .ToList();

        ToolTip.SetTip(
            PackageItem,
            opened.Count > 0
                ? "Packs a language and the languages it stands on into one zip: the generated sources, or the assemblies they compile to."
                : "No language has been opened from a folder.");

        ToolTip.SetTip(
            ExportLanguageItem,
            opened.Count > 0
                ? "Writes the generated C# and the compiled assembly of a language opened from a folder."
                : "No language has been opened from a folder.");

        DocumentationItem.IsEnabled = opened.Count > 0;
        DocumentationItem.ItemsSource = opened
            .Select(language => new MenuItem { Header = language.Name, Command = new ExportDocumentationCommand(this, language) })
            .ToList();

        ToolTip.SetTip(
            DocumentationItem,
            opened.Count > 0
                ? "Writes a folder of pages about a language and the languages it stands on."
                : "No language has been opened from a folder.");
    }

    /// <summary>A menu entry that exports one opened language.</summary>
    private sealed class ExportLanguageCommand : System.Windows.Input.ICommand
    {
        private readonly WorkbenchView _window;
        private readonly LanguageProject _language;

        internal ExportLanguageCommand(WorkbenchView window, LanguageProject language)
        {
            _window = window;
            _language = language;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => _window.RunCommand("export", _language);
    }

    /// <summary>A menu entry that writes the documentation of one opened language.</summary>
    private sealed class ExportDocumentationCommand : System.Windows.Input.ICommand
    {
        private readonly WorkbenchView _window;
        private readonly LanguageProject _language;

        internal ExportDocumentationCommand(WorkbenchView window, LanguageProject language)
        {
            _window = window;
            _language = language;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => _window.RunCommand("documentation", _language);
    }

    /// <summary>Writes one opened language as a folder of pages a reader can walk.</summary>
    /// <remarks>
    /// It offers the folder rather than a file because the output is a tree - one page per concept, one folder per
    /// language of the chain - and because the pages link to each other with relative paths, which only resolves when
    /// the tree stays together. The answer counts files rather than languages: what a reader checks first is that
    /// something was written.
    /// </remarks>
    private async Task ExportDocumentationAsync(LanguageProject language)
    {
        _error = null;

        var directory = await _dialogs.ChooseFolderAsync($"Choose where to write the documentation of {language.Name}");

        if (directory is null)
        {
            return;
        }

        try
        {
            var files = LanguageDocumentation.Write(language, directory);

            _error = $"{language.Name} documented: {files} pages written to {directory}.";
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            _error = $"Could not write the documentation of {language.Name}: {exception.Message}";
        }

        UpdateStatus();
    }

    /// <summary>Writes one opened language as the C# a package is made of, compiling it on the way.</summary>
    /// <remarks>
    /// The shell compiles rather than offering the source alone, because this command's whole purpose is shipping a
    /// language that was prototyped in the editor; a caller that wanted only the source has the library. A compilation
    /// failure is a message rather than a crash - it means the export cannot spell something this language declares,
    /// which is exactly what the user has to read.
    /// </remarks>
    private async Task ExportLanguageAsync(LanguageProject language)
    {
        _error = null;

        var directory = await _dialogs.ChooseFolderAsync($"Choose where to write {language.Name}");

        if (directory is null)
        {
            return;
        }

        try
        {
            var result = LanguageExporter.Export(
                language,
                LanguageExporter.NamespaceFor(language.Name),
                ExportOutput.Assembly);

            var written = LanguageExportWriter.Write(result, directory);

            _error = result.Assemblies.Count > 1
                ? $"{language.Name} exported with the {result.Assemblies.Count - 1} language(s) it stands on: {written.Count} files written to {directory}."
                : $"{language.Name} exported: {written.Count} files written to {directory}.";
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ExportCompilationException)
        {
            _error = $"Could not export {language.Name}: {exception.Message}";
        }

        UpdateStatus();
    }

    /// <summary>A menu entry that opens one example language project.</summary>
    private sealed class OpenExampleCommand : System.Windows.Input.ICommand
    {
        private readonly WorkbenchView _window;
        private readonly ExampleProject _example;

        internal OpenExampleCommand(WorkbenchView window, ExampleProject example)
        {
            _window = window;
            _example = example;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => _window.RunCommand("open-example", _example);
    }

    /// <summary>A menu entry that starts one kind of definition document.</summary>
    private sealed class NewDefinitionCommand : System.Windows.Input.ICommand
    {
        private readonly WorkbenchView _window;
        private readonly DefinitionKind _definition;

        internal NewDefinitionCommand(WorkbenchView window, DefinitionKind definition)
        {
            _window = window;
            _definition = definition;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => _window.RunCommand("new-" + _definition.Id);
    }

    /// <summary>Packs one opened language into a zip archive the user picks a place for.</summary>
    /// <remarks>
    /// The archive always covers the whole chain, because the export answers one package per language: a zip of only
    /// the dependent's file would be the one archive that cannot be handed on. The command is one per content rather
    /// than one that asks, because the menu entry already says which - and the two are for different people.
    /// </remarks>
    private async Task PackageLanguageAsync(LanguageProject language, PackageContent content, AssemblyLayout layout)
    {
        _error = null;

        var name = LanguageExporter.NamespaceFor(language.Name);
        var named = name + LanguageExporter.VersionSuffix(language.Version);
        var assemblies = content == PackageContent.Assemblies;

        var suffix = !assemblies
            ? "sources"
            : layout == AssemblyLayout.Combined ? "combined" : "assemblies";

        var path = await _dialogs.ChooseFileToSaveAsync(
            assemblies ? $"Package the assemblies of {language.Name}" : $"Package the sources of {language.Name}",
            $"{named}-{suffix}.zip",
            new ShellFileType("Zip archive", ["*.zip"]));

        if (path is null)
        {
            return;
        }

        try
        {
            var result = LanguageExporter.Export(
                language,
                name,
                assemblies ? ExportOutput.Assembly : ExportOutput.Source,
                layout);

            // The documentation goes in beside the code, in both halves: a reader of a binary is the one who needs the
            // pages most, and an archive holding the language and its pages is the one file a colleague can be handed.
            var (documentation, complaint) = DocumentationOf(language);

            File.WriteAllBytes(path, LanguagePackage.Zip(result, content, documentation));

            var packed = assemblies ? result.Assemblies.Count : result.Files.Count;

            _error = documentation.Count == 0
                ? $"{language.Name} packaged: {packed} files in {path}.{complaint}"
                : $"{language.Name} packaged: {packed} files and {documentation.Count} documentation pages in {path}.{complaint}";
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ExportCompilationException or InvalidOperationException)
        {
            _error = $"Could not package {language.Name}: {exception.Message}";
        }

        UpdateStatus();
    }

    /// <summary>The documentation of <paramref name="language"/> as archive entries under <c>docs/</c>.</summary>
    /// <remarks>
    /// The prefix is the shell's decision rather than the generator's: the pages link to each other with relative paths,
    /// so they only work as a tree that keeps its shape - and an archive that put one language's <c>index.html</c> at the
    /// top would collide with the next one's. The bytes are the same UTF-8 without a BOM the exporter writes, because a
    /// package is one artefact and its parts should not disagree about an encoding.
    /// </remarks>
    private static (IReadOnlyList<PackageFile> Files, string Complaint) DocumentationOf(LanguageProject language)
    {
        IReadOnlyList<DocumentationPage> pages;

        try
        {
            pages = LanguageDocumentation.Generate(language);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // A package without pages is still a package: refusing to pack the language over one unreadable document
            // would hide the code as well. The complaint rides on the answer instead of a console nobody is reading.
            return ([], $" The documentation was left out: {exception.Message}");
        }

        var encoding = new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        return
        (
            [.. pages.Select(page => new PackageFile($"docs/{page.Path}", encoding.GetBytes(page.Text)))],
            string.Empty
        );
    }

    /// <summary>A menu entry that packs one opened language into a zip archive.</summary>
    private sealed class PackageLanguageCommand : System.Windows.Input.ICommand
    {
        private readonly WorkbenchView _window;
        private readonly LanguageProject _language;
        private readonly PackageContent _content;
        private readonly AssemblyLayout _layout;

        internal PackageLanguageCommand(WorkbenchView window, LanguageProject language, PackageContent content, AssemblyLayout layout)
        {
            _window = window;
            _language = language;
            _content = content;
            _layout = layout;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => _window.RunCommand(
            _content == PackageContent.Sources
                ? "package-sources"
                : _layout == AssemblyLayout.Combined ? "package-combined" : "package-assemblies",
            _language);
    }

    /// <summary>A menu entry that generates one document with one generator.</summary>
    private sealed class RunGeneratorCommand : System.Windows.Input.ICommand
    {
        private readonly WorkbenchView _window;
        private readonly Projectional.Language.TextGenerator _generator;

        internal RunGeneratorCommand(WorkbenchView window, Projectional.Language.TextGenerator generator)
        {
            _window = window;
            _generator = generator;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => _window.RunCommand("generate", _generator);
    }

    /// <summary>Writes the last generated text to a file the user picks.</summary>
    /// <remarks>
    /// The framework returns text and the host decides where it goes (open question 12), so writing the file is the
    /// shell's job and not the generator's: a language component that wrote files would have to guess a path, an
    /// encoding and a newline convention, and a host that embeds it could not decline.
    /// </remarks>
    private void OnSaveGenerated(object? sender, RoutedEventArgs e) => RunCommand("save-generated");

    private async Task SaveGeneratedTextAsync()
    {
        if (_documents.Active is not { Generated: { } text } document)
        {
            return;
        }

        var path = await _dialogs.ChooseFileToSaveAsync(
            "Save generated text",
            $"{document.Title}.txt",
            new ShellFileType("Text", ["*.txt"]));

        if (path is null)
        {
            return;
        }

        try
        {
            await File.WriteAllTextAsync(path, text);
            _error = $"Generated text written to {Path.GetFileName(path)}.";
            FileSaved?.Invoke(this, path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _error = exception.Message;
        }

        UpdateStatus();
    }

    /// <summary>The theme as the status bar names it, saying so when the desktop chose it.</summary>
    /// <remarks>
    /// "dark theme (system)" and "dark theme" describe different states: the first will follow the
    /// desktop when it changes, the second will not. Without the suffix the user cannot tell which one
    /// they are looking at, and picking dark by hand while the desktop is dark would look like nothing
    /// happened.
    /// </remarks>
    private string ThemeText() =>
        _themeChoice == ThemeVariant.Default
            ? $"{(_theme.IsDark ? "dark" : "light")} theme (system)"
            : $"{(_theme.IsDark ? "dark" : "light")} theme";

    /// <summary>Fills the representation submenu from the active document's alternatives.</summary>
    /// <remarks>
    /// <para>
    /// The list comes from <see cref="EditorMenu.Representations"/> rather than from the session
    /// directly: the context menu offers the same choice, and a concept's variants may only be offered
    /// one way. The window contributes only the location.
    /// </para>
    /// <para>
    /// It is rebuilt rather than data-bound because the alternatives depend on the document in front
    /// and on its model: an edit can introduce a concept that declares a second notation, and the menu
    /// has to offer it without the shell having to notice that on its own. It is refreshed with the
    /// status bar, which is the one place that already runs whenever any of those things change.
    /// </para>
    /// </remarks>
    private void UpdateRepresentations()
    {
        var entries = _documents.Active is { } document
            ? EditorMenu.Representations(document.Session)
            : [];

        var items = EditorMenuPresenter.Items(entries, AfterRepresentation);

        // No alternative means nothing to choose from, which is a different thing from a document whose
        // one concept can be drawn a single way: disabling says so instead of offering an empty menu.
        Representations.IsEnabled = items.Count > 0;
        Representations.ItemsSource = items;
    }

    private void AfterRepresentation()
    {
        RefreshActive();

        // Posted, not called: this runs from the click of an item whose menu is still closing, and
        // rebuilding the list now would replace that item underneath the click.
        Dispatcher.UIThread.Post(UpdateStatus);
    }

    private void RefreshActive()
    {
        if (_documents.Active is { } document
            && _tabs.TryGetValue(document, out var tab)
            && EditorOf(tab) is { } editor)
        {
            editor.Refresh();
        }
    }

    /// <summary>Opens the documents the user dragged onto the window.</summary>
    /// <remarks>
    /// A saved model opens as a document; anything else is offered to the importers, which is the same command
    /// the File menu runs and speaks its own refusal when it cannot read the file. Which of the two applies is
    /// the file's extension and not a guess: a <c>.mps</c> file is a model this app wrote.
    /// </remarks>
    private void OnDrop(object? sender, DragEventArgs e)
    {
        if (e.DataTransfer.TryGetFiles() is not { Length: > 0 } files)
        {
            return;
        }

        e.Handled = true;

        foreach (var file in files)
        {
            if (file.TryGetLocalPath() is not { } path)
            {
                _error = "A dropped file has no path this app can read.";
                continue;
            }

            if (path.EndsWith(DocumentFile.Extension, StringComparison.OrdinalIgnoreCase))
            {
                RunCommand("open-path", path);
            }
            else
            {
                RunCommand("import-path", path);
            }
        }

        UpdateStatus();
    }

    /// <summary>Says "copy" while files are dragged over the window, so the gesture looks possible before it is tried.</summary>
    private void OnDragOver(object? sender, DragEventArgs e) =>
        e.DragEffects = e.DataTransfer.TryGetFiles() is { Length: > 0 }
            ? DragDropEffects.Copy
            : DragDropEffects.None;

    private static string FormatFile(string? filePath) =>
        filePath is null ? string.Empty : $" ({Path.GetFileName(filePath)})";

    private void FocusActiveDocument()
    {
        if (_documents.Active is { } document && _tabs.TryGetValue(document, out var tab))
        {
            EditorOf(tab)?.Focus();
        }
    }

    /// <summary>Opens a new document of the language this window is working in.</summary>
    /// <remarks>
    /// A new document belongs to the language the user has open, not to the sample the shell ships: a window that has
    /// opened a folder is working in that language, so Ctrl+N creates one of its documents - with its types,
    /// constraints, scopes and intentions, exactly like the dedicated entry for an opened language. The sample is the
    /// answer only while no language is open, which is the state the shell starts in.
    /// </remarks>
    private void OnNewDocument(object? sender, RoutedEventArgs e) => NewDocumentCommand();

    /// <summary>Opens a new document of the language this window is working in, or the sample's when none is open.</summary>
    /// <remarks>
    /// Internal for the screenshot harness, which presses this the way the menu does: a command that opens the wrong
    /// language still opens a document, so the picture cannot show it and the gesture has to be checked. It goes
    /// through the registry rather than around it, so the harness exercises the same refusal the menu does.
    /// </remarks>
    internal void NewDocumentCommand() => RunCommand("new");

    /// <summary>Opens a new document, having already been found allowed.</summary>
    private void NewDocument()
    {
        _error = null;

        if (CommandModule() is { } module)
        {
            OpenNewDocumentOf(module);

            return;
        }

        OpenDocument(
            PayrollSample.NewEmptyModel(),
            _language.Notations,
            typing: WorkbenchLanguage.Typing,
            scopes: WorkbenchLanguage.Scopes);
    }

    /// <summary>Opens an empty document of <paramref name="module"/>, with the aspects that language declares.</summary>
    /// <remarks>
    /// A document is typed, constrained, scoped and offered its intentions by the language it is written in, so the
    /// registries travel with it - the same ones <see cref="OnOpenLanguage"/> hands a loaded document. A language
    /// that names no concept a document could start with says so instead of opening the sample's document in its tab.
    /// </remarks>
    private void OpenNewDocumentOf(LanguageProject module)
    {
        ArgumentNullException.ThrowIfNull(module);

        if (WorkbenchLanguage.NewDocument(module) is not { } model)
        {
            _error = $"'{module.Name}' declares no concept that can start a document.";
            UpdateStatus();

            return;
        }

        OpenDocument(
            model,
            _language.Notations,
            typing: WorkbenchLanguage.TypingFor(module),
            types: module.Types,
            constraints: module.Constraints,
            scopes: module.Scopes,
            intentions: module.Intentions,
            checks: module.Checks);
    }

    /// <summary>Fills the menu's definition submenu with one entry per kind of definition document.</summary>
    /// <remarks>
    /// Built from <see cref="WorkbenchLanguage.Definitions"/> rather than written into the markup, because the command
    /// registry is filled from the same list: markup entries would be a second statement of what the shell can start,
    /// and the two drifting apart is what left four kinds startable out of the ten a language declares.
    /// </remarks>
    private void UpdateDefinitionMenu()
    {
        NewDefinitionItem.ItemsSource = WorkbenchLanguage.Definitions
            .Select(definition => new MenuItem
            {
                Header = definition.Label,
                Command = new NewDefinitionCommand(this, definition),
            })
            .ToList();
    }

    /// <summary>Opens one empty definition document, ready to be written.</summary>
    /// <remarks>
    /// The document is a model of the language the aspect is written in, so it is edited and saved by the same editor
    /// as everything else: saved into a language project's aspect folder it becomes part of that language, and
    /// <see cref="OnOpenLanguage"/> on the same folder is what reads it back.
    /// </remarks>
    private void OpenDefinition(DefinitionKind definition)
    {
        _error = null;

        OpenDocument(
            _language.NewDefinition(definition),
            _language.Notations,
            typing: WorkbenchLanguage.Typing);
    }

    /// <summary>Opens a folder as a language and takes it into this shell's set.</summary>
    /// <remarks>
    /// The language's own two models open as documents afterwards, which is where the user edits them; new
    /// documents of the language can then be created from the same registries. A refused language leaves the shell
    /// exactly as it was and says why, because a folder is user input.
    /// </remarks>
    private void OnOpenLanguage(object? sender, RoutedEventArgs e) => RunCommand("open-language");

    private async Task OpenLanguageAsync()
    {
        _error = null;

        var directory = await _dialogs.ChooseFolderAsync("Open a language project");

        if (directory is null)
        {
            return;
        }

        if (LanguageProject.Open(directory, _language, out var error) is not { } language)
        {
            _error = error;
            UpdateStatus();

            return;
        }

        _error = null;

        OpenLanguage(language);

        UpdateStatus();
    }

    /// <summary>Takes <paramref name="language"/> into the shell and opens every document that defines it.</summary>
    /// <param name="language">The project, already loaded from its folder.</param>
    /// <returns>Whether the shell can now show documents of that language.</returns>
    /// <remarks>
    /// <para>
    /// Every definition document of the folder opens, because that is where the user edits the language: one concept
    /// or enumeration per file, one notation per file, one rule or named type per file. The folders are
    /// <see cref="LanguageProject.AspectFolders"/>, the same one list the project explorer draws, so an aspect the
    /// framework gains is opened by the shell without a second list to remember - which is how <c>generator</c> came
    /// to be shown in the explorer and never opened as a tab.
    /// </para>
    /// <para>
    /// Internal rather than private because the screenshot harness drives the shell through this seam: a folder
    /// picker cannot be driven from a harness, and leaving the rest inline would mean a picture of "the tests ran"
    /// arranged by hand rather than reached through the command. It is not public for the same reason
    /// <see cref="OpenDocument"/> is not - the shell is a library only once M6 extracts it.
    /// </para>
    /// </remarks>
    internal bool OpenLanguage(LanguageProject language)
    {
        ArgumentNullException.ThrowIfNull(language);

        if (!_language.TryAdd(language, out var error))
        {
            _error = error;

            return false;
        }

        ShowDefinitions(language);

        // A language whose folders hold no definition document opens no tab, so the project list is the only
        // place that learns it joined.
        ShowProject();

        return true;
    }

    /// <summary>Opens the models <paramref name="language"/> owns, which are the documents a user works in.</summary>
    /// <param name="language">The project, already taken into the shell's set.</param>
    /// <remarks>
    /// A language project's root holds its documents beside the aspect folders and <c>language.mps</c>, which is the
    /// language itself rather than a document of it. Those are what an example is opened for; its definitions are what
    /// <see cref="ShowDefinitions"/> opens, when the user asked to edit the language rather than to read it.
    /// </remarks>
    private void ShowDocuments(LanguageProject language)
    {
        if (language.Directory.Length == 0)
        {
            return;
        }

        foreach (var file in System.IO.Directory
            .EnumerateFiles(language.Directory, "*.mps", SearchOption.TopDirectoryOnly)
            .Where(file => !string.Equals(Path.GetFileName(file), LanguageProject.LanguageFile, StringComparison.OrdinalIgnoreCase))
            .OrderBy(file => Path.GetFileName(file), StringComparer.Ordinal))
        {
            if (DocumentFile.TryLoad(file, language.NewProject(), out _) is { } model)
            {
                // The project's own aspects, with what the shell supplies beside them: a document opened from a folder
                // has to behave exactly like one created from the menu, and a scope a rule cannot state is installed
                // here rather than left to whichever command opened the file.
                OpenDocument(
                    model,
                    language.Notations,
                    file,
                    WorkbenchLanguage.Emphasis,
                    WorkbenchLanguage.Typing,
                    language.Types,
                    language.Constraints,
                    WorkbenchLanguage.ScopesOf(language),
                    values: language.Values,
                    intentions: language.Intentions,
                    generators: language.Generators,
                    checks: language.Checks);
            }
        }
    }

    /// <summary>Opens every definition document of <paramref name="language"/> as a tab.</summary>
    /// <param name="language">The project, already taken into the shell's set.</param>
    private void ShowDefinitions(LanguageProject language)
    {
        foreach (var folder in LanguageProject.AspectFolders)
        {
            var path = Path.Combine(language.Directory, folder);

            if (!System.IO.Directory.Exists(path))
            {
                continue;
            }

            foreach (var file in System.IO.Directory
                .EnumerateFiles(path, "*.mps", SearchOption.TopDirectoryOnly)
                .OrderBy(file => Path.GetFileName(file), StringComparer.Ordinal))
            {
                if (DocumentFile.TryLoad(file, _language.NewProject(), out _) is { } model)
                {
                    // The language project, not the shell's registry, is what answers the one list no declared type
                    // can: a behaviour written in C# names an enumeration of this language, so `enum/` offers the
                    // enumerations `structure` declares and `/.` the symbols of the one that was chosen.
                    OpenDocument(
                        model,
                        _language.Notations,
                        file,
                        WorkbenchLanguage.Emphasis,
                        WorkbenchLanguage.Typing,
                        values: language.Values);
                }
            }
        }
    }

    /// <summary>Opens <paramref name="example"/> and the examples it stands on.</summary>
    /// <remarks>
    /// The dependencies open first, because a declared language refuses to load without them - <c>declared-invoice</c>
    /// extends <c>declared-units</c> - and their definition documents open with them, since a language the example
    /// stands on is part of what the user came to look at.
    /// </remarks>
    private void OpenExample(ExampleProject example)
    {
        _error = null;

        var needed = ExampleProjects.Needed(example, Examples);
        var opened = ExampleProjects.Load(_language, needed, out var refused);

        // A sample is a language to look at, not a language to rewrite: its own documents open, its definition files
        // do not. Opening an aspect folder's documents is what "Open language" does, and a sample that arrived with
        // forty definition tabs would bury the two documents it exists for.
        foreach (var project in opened)
        {
            ShowDocuments(project);
        }

        ShowProject();

        if (refused.Count > 0)
        {
            _error = string.Join(" ", refused);
        }
        else
        {
            var standsOn = opened.Count > 1 ? $" with {(opened.Count == 2 ? "the language" : "the languages")} it stands on" : string.Empty;

            _error = $"Opened the {example.Name} example{standsOn}.";
        }

        UpdateStatus();
    }

    private void OpenHttpFlowDemo()
    {
        _error = null;

        // The demo is a language project now, so it opens the folder rather than building a model by hand: its
        // concepts, its notation and its intentions are documents a user reads and edits, the way the other examples
        // are. Only the scope a chain needs is C# beside the folder.
        var example = Examples.FirstOrDefault(
            candidate => string.Equals(candidate.Name, HttpFlowScopes.Name, StringComparison.Ordinal));

        if (example is null)
        {
            _error = $"The {HttpFlowScopes.Name} example is not beside this build, so there is no project to open.";

            UpdateStatus();

            return;
        }

        OpenExample(example);
    }

    /// <summary>Fills the examples submenu with one entry per example a build placed beside the executable.</summary>
    /// <remarks>
    /// One entry per example rather than one command that opens all of them, and an example opens its own documents
    /// rather than its definition files: the list comes from <see cref="ExampleProjects.Catalogue"/>, so the menu and
    /// the folder cannot disagree about what ships.
    /// </remarks>
    private void UpdateExampleMenu()
    {
        List<MenuItem> items = [];

        if (Examples.Count == 0)
        {
            // A single-file publish has no sample folder, but compiled language demos remain available.
            items.Add(new MenuItem { Header = "No folder-based sample languages are available", IsEnabled = false });
        }
        else
        {
            items.AddRange(
                Examples.Select(example =>
                {
                    var item = new MenuItem
                    {
                        Header = example.Name,
                        Command = new OpenExampleCommand(this, example),
                    };

                    // What the folder says it is for, where the decision is made: a name alone says which language this
                    // is, not whether it is the one being looked for.
                    if (ExampleTip(example) is { } tip)
                    {
                        ToolTip.SetTip(item, tip);
                    }

                    return item;
                }));
        }

        var httpFlow = new MenuItem { Header = "HTTPFlow request-chain demo" };
        httpFlow.Click += (_, _) => RunCommand("open-httpflow");
        ToolTip.SetTip(httpFlow, "Opens a structured HTTPFlow model. Use Run > Generate text to create httpyac.");
        items.Add(httpFlow);
        OpenExamplesItem.ItemsSource = items;
    }

    /// <summary>What a menu entry says on hover, or <see langword="null"/> when the example says nothing.</summary>
    private static string? ExampleTip(ExampleProject example)
    {
        var standsOn = example.StandsOn.Count == 0
            ? null
            : $"Stands on {string.Join(", ", example.StandsOn)}.";

        return (example.Description, standsOn) switch
        {
            ({ Length: > 0 } description, { } dependencies) => $"{description}{Environment.NewLine}{Environment.NewLine}{dependencies}",
            ({ Length: > 0 } description, null) => description,
            (_, { } dependencies) => dependencies,
            _ => null,
        };
    }

    /// <summary>The examples a build placed beside the executable, read once.</summary>
    private static IReadOnlyList<ExampleProject> Examples { get; } =
        ExampleProjects.Catalogue(Path.Combine(AppContext.BaseDirectory, ExampleProjects.Folder));

    /// <summary>Creates a document of one of the languages this shell knows.</summary>
    /// <param name="sender">The menu entry.</param>
    /// <param name="e">The event.</param>
    /// <remarks>
    /// Only the languages that have joined the set are offered, so the menu cannot create a document of a language
    /// the shell would then be unable to load.
    /// </remarks>
    private void OnNewLanguageDocument(object? sender, RoutedEventArgs e)
    {
        _error = null;

        // The module the explorer points at, which is what "an opened language" means once more than one is open.
        var opened = CommandModule() ?? _language.Opened.FirstOrDefault(language => WorkbenchLanguage.Rootable(language) is not null);

        if (opened is null)
        {
            _error = _language.Opened.Count == 0
                ? "No language is open; File \u25b8 Open language\u2026 opens one."
                : "No opened language declares a concept a document could start with.";
            UpdateStatus();

            return;
        }

        OpenNewDocumentOf(opened);
    }

    private void OnOpenDocument(object? sender, RoutedEventArgs e) => RunCommand("open");

    private async Task OpenDocumentAsync()
    {
        _error = null;

        var path = await _dialogs.ChooseFileToOpenAsync("Open a model", ModelFileType());

        if (path is null)
        {
            return;
        }

        RunCommand("open-path", path);
    }

    /// <summary>Imports a file as a new document, using whichever language in this window can read it.</summary>
    /// <remarks>
    /// Import is not open: the model that comes out is not linked to the file it came from, so it opens as an untitled
    /// document that is already clean - nothing has been edited - and saving writes a <c>.mps</c> document or the
    /// generated text, never the original.
    /// </remarks>
    private void OnImportDocument(object? sender, RoutedEventArgs e) => RunCommand("import");

    private async Task ImportDocumentAsync()
    {
        _error = null;

        var path = await _dialogs.ChooseFileToOpenAsync("Import a file", TextFileType());

        if (path is null)
        {
            return;
        }

        RunCommand("import-path", path);
    }

    /// <summary>Imports the file at <paramref name="path"/>, reporting the importer's place when it refuses.</summary>
    /// <remarks>
    /// <para>
    /// A refusal points at a line and a column of the file the user picked, not at a node: there is no model to point
    /// at yet. That is why the message is built from the diagnostic rather than from the model, and why a refused file
    /// leaves no tab behind at all.
    /// </para>
    /// <para>
    /// Internal rather than private because the screenshot harness drives it, the same way it drives
    /// <see cref="OpenLanguage"/>: a file picker cannot be clicked from a harness, and the alternative would be a
    /// picture of an imported document arranged by hand rather than reached through the command. It goes through the
    /// registry rather than around it, so the harness exercises the same refusal the menu does.
    /// </para>
    /// </remarks>
    internal void ImportPath(string path) => RunCommand("import-path", path);

    /// <summary>Imports the file at <paramref name="path"/>, having already been found allowed.</summary>
    private void ImportPathCore(string path)
    {
        _error = null;

        string text;

        try
        {
            text = File.ReadAllText(path);
        }
        catch (IOException failure)
        {
            _error = $"Could not read {Path.GetFileName(path)}: {failure.Message}";
            UpdateStatus();
            return;
        }
        catch (UnauthorizedAccessException)
        {
            _error = $"Could not read {Path.GetFileName(path)}: the file is not readable.";
            UpdateStatus();
            return;
        }

        if (_language.TryImport(Path.GetFileNameWithoutExtension(path), text, out var reason) is { } imported)
        {
            _error = ImportSummary.Of(Path.GetFileName(path), imported.Language.Name, imported.Result);

            OpenImported(imported);

            return;
        }

        if (ReferenceLanguages.Detect(path, text) is not { } language)
        {
            _error = reason is not null
                ? $"No language in this window could read {Path.GetFileName(path)}: {reason}."
                : $"{Path.GetFileName(path)} is neither JSON nor XML, so there is no importer for it.";

            UpdateStatus();

            return;
        }

        var outcome = ReferenceImport.Import(language, Path.GetFileNameWithoutExtension(path), text);

        if (!outcome.Succeeded)
        {
            _error = outcome.Refusal is { } refusal
                ? $"{language.Name} refused {Path.GetFileName(path)} at {refusal.Line}:{refusal.Column} - {refusal.Message}"
                : $"{language.Name} refused {Path.GetFileName(path)}.";

            UpdateStatus();

            return;
        }

        _error = ImportSummary.Of(Path.GetFileName(path), language.Name, outcome.Result);

        OpenDocument(
            outcome.Model,
            language.Notations,
            constraints: ConstraintSet.Empty,
            intentions: language.Intentions,
            generators: language.Generators,
            checks: language.Checks);
    }

    /// <summary>Opens <paramref name="imported"/> with the aspects of the language that read it.</summary>
    /// <param name="imported">The document, and the opened project whose importer produced it.</param>
    /// <remarks>
    /// The aspects are that language's own - its types, constraints, scopes, typing rules, intentions and
    /// generators - because an imported document must behave exactly like one created from the menu. The notations
    /// are the shell's combined registry for the reason a new document of an opened language uses it: a document may
    /// draw its own concepts and the definitions it borrows.
    /// </remarks>
    private void OpenImported(ImportedDocument imported)
    {
        ArgumentNullException.ThrowIfNull(imported);

        OpenDocument(
            imported.Model,
            _language.Notations,
            typing: WorkbenchLanguage.TypingFor(imported.Language),
            types: imported.Language.Types,
            constraints: imported.Language.Constraints,
            scopes: imported.Language.Scopes,
            intentions: imported.Language.Intentions,
            generators: imported.Language.Generators,
            checks: imported.Language.Checks);
    }

    /// <summary>Opens the model at <paramref name="path"/>, reporting why it could not when it cannot.</summary>
    /// <remarks>
    /// The picker and the recent-files menu both end here, so "open a file" has one implementation: a second one would
    /// be a second place where a missing file, an already-open document and a language mismatch are handled.
    /// </remarks>
    private void TryOpenPath(string path)
    {
        _error = null;

        if (_documents.Find(path) is { } alreadyOpen)
        {
            Select(alreadyOpen);
            UpdateStatus();

            return;
        }

        if (DocumentFile.TryLoad(path, _language.NewProject(), out var error) is not { } model)
        {
            _error = $"Could not open {Path.GetFileName(path)}: {error}";

            // A file that can no longer be opened is exactly what a recent list must forget, or the menu keeps
            // offering a click that fails.
            ForgetRecent(path);
            UpdateStatus();

            return;
        }

        RememberRecent(path);
        OpenDocument(model, RulesLanguage.CreateNotations(model.Concepts), filePath: path, emphasis: RulesLanguage.Emphasis, typing: RulesLanguage.TypingRules);
    }

    /// <summary>Puts <paramref name="path"/> at the top of the recent list and remembers it.</summary>
    private void RememberRecent(string path)
    {
        _recent = _recent.With(path);

        _recentStore.Write(_recent.Paths);
        RebuildRecentMenu();
    }

    /// <summary>Drops <paramref name="path"/> from the recent list, for a file that can no longer be opened.</summary>
    private void ForgetRecent(string path)
    {
        if (_recent.Paths.Count == 0)
        {
            return;
        }

        _recent = _recent.Without(path);

        _recentStore.Write(_recent.Paths);
        RebuildRecentMenu();
    }

    /// <summary>Rebuilds File ▸ Recent from the list.</summary>
    /// <remarks>
    /// Rebuilt rather than bound, because the entries carry a path each and a menu is the cheapest place to keep that:
    /// an item per path, closing over the path it was made for. An empty list disables the parent entry instead of
    /// hiding it, so the menu does not change shape depending on what the user did last.
    /// </remarks>
    private void RebuildRecentMenu()
    {
        RecentFilesItem.Items.Clear();
        RecentFilesItem.IsEnabled = !_recent.IsEmpty;

        foreach (var path in _recent.Paths)
        {
            var item = new MenuItem { Header = Path.GetFileName(path) };

            // The header is the file name, so the full path is what the tooltip is for.
            ToolTip.SetTip(item, path);

            item.Click += (_, _) => RunCommand("open-path", path);

            RecentFilesItem.Items.Add(item);
        }
    }

    private void OnSaveDocument(object? sender, RoutedEventArgs e) => RunCommand("save");

    private void OnSaveDocumentAs(object? sender, RoutedEventArgs e) => RunCommand("save-as");

    private async Task SaveActiveAsync()
    {
        _error = null;

        if (_documents.Active is { } document)
        {
            await SaveAsync(document);
        }
    }

    private async Task SaveActiveAsAsync()
    {
        _error = null;

        if (_documents.Active is { } document && await PickSavePathAsync(document) is { } path)
        {
            SaveTo(document, path);
        }
    }

    /// <summary>Writes <paramref name="document"/> where it came from, asking for a place the first time.</summary>
    /// <param name="document">The document to write.</param>
    /// <returns>Whether the document reached the disk.</returns>
    private async Task<bool> SaveAsync(DocumentTab document)
    {
        if (document.FilePath is { } known)
        {
            return SaveTo(document, known);
        }

        if (await PickSavePathAsync(document) is not { } chosen)
        {
            return false;
        }

        return SaveTo(document, chosen);
    }

    private bool SaveTo(DocumentTab document, string path)
    {
        if (DocumentFile.TrySave(document, path, out var error))
        {
            // A file that has just been written is a file worth offering again next time.
            RememberRecent(path);
            UpdateStatus();
            FileSaved?.Invoke(this, path);

            return true;
        }

        _error = $"Could not save {Path.GetFileName(path)}: {error}";
        UpdateStatus();

        return false;
    }

    private Task<string?> PickSavePathAsync(DocumentTab document) =>
        _dialogs.ChooseFileToSaveAsync(
            "Save the model",
            document.Title,
            ModelFileType(),
            DocumentFile.Extension.TrimStart('.'));

    private static ShellFileType ModelFileType() => new("Projectional model", [$"*{DocumentFile.Extension}"]);

    /// <summary>The filter for importing: the built-in formats, and then every file.</summary>
    /// <remarks>
    /// All files are offered beside the built-in formats, because a declared importer names no extension: the file a
    /// language can read is decided by its rules, not by three letters a dialog would have to know in advance.
    /// </remarks>
    private static ShellFileType TextFileType() => new(
        "JSON, XML, TOML, HOCON, YAML or a file a language reads",
        [
            .. ReferenceLanguages.All.SelectMany(language => language.Extensions.Select(extension => $"*{extension}")),
            "*",
        ]);

    private void OnCloseDocument(object? sender, RoutedEventArgs e) => CloseActiveDocument();

    private void OnLightTheme(object? sender, RoutedEventArgs e) => ApplyThemeChoice(ThemeVariant.Light);

    private void OnDarkTheme(object? sender, RoutedEventArgs e) => ApplyThemeChoice(ThemeVariant.Dark);

    private void OnFollowSystemTheme(object? sender, RoutedEventArgs e) =>
        ApplyThemeChoice(ThemeVariant.Default);

    private void OnToggleLineNumbers(object? sender, RoutedEventArgs e)
    {
        _showLineNumbers = LineNumbersItem.IsChecked;

        foreach (var tab in _tabs.Values)
        {
            if (EditorOf(tab) is { } editor)
            {
                editor.ShowLineNumbers = _showLineNumbers;
            }
        }
    }

    private void OnExit(object? sender, RoutedEventArgs e) => CloseRequested?.Invoke(this, EventArgs.Empty);

    private void OnDownloadPackage(object? sender, RoutedEventArgs e) => _downloadPackage?.Invoke();

    private void OnIncreaseFontSize(object? sender, RoutedEventArgs e) => ApplyFontSize(_fontSize + FontSizeStep);

    private void OnDecreaseFontSize(object? sender, RoutedEventArgs e) => ApplyFontSize(_fontSize - FontSizeStep);

    private void OnResetFontSize(object? sender, RoutedEventArgs e) => ApplyFontSize(DefaultFontSize);

    /// <summary>Puts every table column in the active document back to the width its content asks for.</summary>
    /// <remarks>
    /// Column widths are view state, so this is not an edit: it opens no transaction, creates no undo
    /// step and does not mark the document modified. It is here rather than on the control because a
    /// reader who has dragged a column too wide needs a way back that does not require aiming at the
    /// boundary again.
    /// </remarks>
    private void OnResetColumnWidths(object? sender, RoutedEventArgs e)
    {
        if (_documents.Active is not { } document
            || !_tabs.TryGetValue(document, out var tab)
            || EditorOf(tab) is not { } editor)
        {
            return;
        }

        document.Session.ResetColumnWidths();

        editor.InvalidateMeasure();
        editor.InvalidateVisual();
    }

    /// <summary>Routes the zoom gestures that a <c>MenuItem.HotKey</c> cannot express.</summary>
    /// <remarks>
    /// On a normal keyboard "+" is <see cref="Key.OemPlus"/> pressed <em>with</em> Shift, so a single
    /// registered gesture would either miss the shifted press or require the user to hold Shift for a
    /// key that is printed as "=". Matching here accepts both, and the numpad keys as well. Ctrl+0 is
    /// included because the top-row zero and the numpad zero are different keys to Avalonia.
    /// </remarks>
    private void OnPreviewKeyDown(object? sender, KeyEventArgs e)
    {
        // A gesture the registry declares is answered from the registry, so a shortcut cannot run a command the menu
        // would have refused, and a renamed capability cannot leave a key path behind. F5 (run), F10 (step), Alt+F7
        // (find usages) and Ctrl+H (replace) come from there. Step *back* declares no gesture on purpose: Shift+F10
        // is the Windows context-menu key, and claiming it globally would take the context menu away from every
        // control in the application, so going back is a menu entry.
        if (e.Key is not Key.None
            && _commands.FindByGesture(new KeyGesture(e.Key, e.KeyModifiers)) is { } command)
        {
            e.Handled = true;
            RunCommand(command.Name);

            return;
        }

        // F2 opens the rename bar; Shift+F6 remains available for MPS users. Renaming is not a registry command
        // because it is not a capability: it is part of editing, which the editor control already refuses as a whole.
        if ((e.Key == Key.F2 && e.KeyModifiers == KeyModifiers.None)
            || (e.Key == Key.F6 && e.KeyModifiers == KeyModifiers.Shift))
        {
            e.Handled = true;
            OpenRenameBar();

            return;
        }

        if ((e.KeyModifiers & ~KeyModifiers.Shift) != KeyModifiers.Control)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.OemPlus or Key.Add:
                ApplyFontSize(_fontSize + FontSizeStep);
                break;
            case Key.OemMinus or Key.Subtract:
                ApplyFontSize(_fontSize - FontSizeStep);
                break;
            case Key.D0 or Key.NumPad0:
                ApplyFontSize(DefaultFontSize);
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    /// <summary>Applies one font size to every open document.</summary>
    /// <remarks>
    /// The size belongs to the shell, not to a document: a user who zooms to read one tab expects the
    /// next one to open at the same size. It is clamped rather than refused, so holding the gesture
    /// down stops at the limit instead of failing silently.
    /// </remarks>
    private void ApplyFontSize(double size)
    {
        var clamped = Math.Clamp(size, MinimumFontSize, MaximumFontSize);

        if (clamped == _fontSize)
        {
            return;
        }

        _fontSize = clamped;

        foreach (var tab in _tabs.Values)
        {
            if (EditorOf(tab) is { } editor)
            {
                editor.FontSize = _fontSize;
            }
        }

        UpdateStatus();
    }
}
