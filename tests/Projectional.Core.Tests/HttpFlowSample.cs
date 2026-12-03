using Projectional.Editing;
using Projectional.Languages;
using Projectional.Persistence;
using Projectional.Projection;
using Projectional.Semantics;
using Projectional.Workbench;
using Xunit;

namespace Projectional.Core.Tests;

/// <summary>The HTTPFlow sample folder, opened the way the shell opens it, and the two documents the tests share.</summary>
/// <remarks>
/// The language is a project under <c>samples/declared-httpflow</c> rather than a class, so every test starts by
/// opening the folder through the same catalogue the example menu uses: the concepts, the notation, the intentions and
/// the generators it holds are what the host gets, and a test that built them itself would prove a language nobody
/// runs.
/// </remarks>
internal static class HttpFlowSample
{
    /// <summary>The folder the language lives in, which is the name the menu shows.</summary>
    public const string FolderName = "declared-httpflow";

    /// <summary>The httpyac generator, by the name the folder gives it.</summary>
    public const string Httpyac = "Httpyac";

    /// <summary>The Bruno generator, by the name the folder gives it.</summary>
    public const string Bruno = "Bruno OpenCollection";

    /// <summary>The folder as the shell opens it, which is the language the tests then ask about.</summary>
    public static LanguageProject Open()
    {
        var workbenchLanguage = new WorkbenchLanguage();
        var catalogue = ExampleProjects.Catalogue(Path.Combine(AppContext.BaseDirectory, ExampleProjects.Folder));
        var example = catalogue.Single(candidate => Path.GetFileName(candidate.Directory) == FolderName);
        var opened = ExampleProjects.Load(workbenchLanguage, ExampleProjects.Needed(example, catalogue), out var refused);

        Assert.Empty(refused);

        return opened[^1];
    }

    /// <summary>The demo document, loaded against the language the folder declares.</summary>
    public static Node Demo(LanguageProject language) =>
        ModelFile.Load(language.NewProject(), Path.Combine(language.Directory, "customer-api.mps")).Roots[0];

    public static Node Request(Node document, string name) =>
        document.GetChildren("requests").Single(request => request.GetOrNull("name") == name);

    public static void Set(Node node, string slot, string value)
    {
        using var transaction = node.Model.BeginTransaction();

        node.Set(slot, value);
        transaction.Complete();
    }

    public static void Add(Node parent, string slot, string conceptKey, params (string Slot, string Value)[] values)
    {
        using var transaction = parent.Model.BeginTransaction();

        var node = parent.Model.NewChild(parent, slot, conceptKey);

        foreach (var (key, value) in values)
        {
            node.Set(key, value);
        }

        transaction.Complete();
    }

    public static string Project(LanguageProject language, Node node) =>
        LayoutSnapshot.Render(node, language.Notations, width: 240);

    /// <summary>The generated text of one of the language's generators.</summary>
    public static string Generate(LanguageProject language, Node node, string generatorName) =>
        new Projectional.Semantics.Generator()
            .Generate(node, language.Generators.Single(generator => generator.Name == generatorName)).Text;
}

