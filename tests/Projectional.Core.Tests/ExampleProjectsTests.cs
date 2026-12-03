using Projectional.CSharp;
using Projectional.Core;
using Projectional.Editors;
using Projectional.EvaluationRules;
using Projectional.Language;
using Projectional.Languages;
using Projectional.Persistence;
using Projectional.Semantics;
using Projectional.Structures;
using Projectional.Workbench;
using Xunit;

namespace Projectional.Core.Tests;

/// <summary>
/// The examples a build places beside the executable: which folders count, what they are called, and what has to be
/// opened before one of them can be.
/// </summary>
/// <remarks>
/// The catalogue is asserted headlessly because the menu is a one-line caller. What can go wrong is a folder that is
/// not a language, an order, a name nobody declared - and the dependency: <c>declared-invoice</c> extends
/// <c>Units</c>, whose example sorts after it.
/// </remarks>
public sealed class ExampleProjectsTests
{
    [Theory]
    [InlineData(@"src\Projectional.Workbench\Projectional.Workbench.csproj")]
    [InlineData(@"samples\web-app\Projectional.Browser.csproj")]
    public void EveryHostShipsEverySampleFolder(string host)
    {
        // The catalogue only sees what a build placed beside it, and every other test here runs against this test
        // project's own copy - so a sample the app forgot to copy was green everywhere and missing on the menu, with the
        // status bar the only place that said so. Each host lists the folders it ships by name; the list has to be the
        // folders that exist.
        var root = RepositoryRoot();
        var project = File.ReadAllText(Path.Combine(root, host));

        var samples = Directory.GetDirectories(Path.Combine(root, "samples"), "declared-*")
            .Where(folder => Directory.Exists(Path.Combine(folder, LanguageProject.StructureFolder)))
            .Select(Path.GetFileName)
            .Order(StringComparer.Ordinal);

        Assert.All(
            samples,
            sample => Assert.True(
                project.Contains($@"samples\{sample}\**\*.mps", StringComparison.Ordinal),
                $"{host} does not ship samples/{sample}, so its Examples menu cannot open it."));
    }

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Projectional.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("The repository root was not found.");
    }

    [Fact]
    public void OnlyAFolderThatHoldsAStructureIsAnExample()
    {
        using var folder = new TemporaryDirectory();

        Directory.CreateDirectory(Path.Combine(folder.Root, "a-language", LanguageProject.StructureFolder));
        Directory.CreateDirectory(Path.Combine(folder.Root, "not-a-language"));
        File.WriteAllText(Path.Combine(folder.Root, "README.md"), "not an example");

        var example = Assert.Single(ExampleProjects.Catalogue(folder.Root));

        Assert.Equal(Path.Combine(folder.Root, "a-language"), example.Directory);
    }

    [Fact]
    public void TheExamplesComeInOrdinalOrderOfTheirFolders()
    {
        using var folder = new TemporaryDirectory();

        CreateExample(folder.Root, "b");
        CreateExample(folder.Root, "a");
        CreateExample(folder.Root, "c");

        Assert.Equal(
            ["a", "b", "c"],
            ExampleProjects.Catalogue(folder.Root).Select(example => Path.GetFileName(example.Directory)));
    }

    [Fact]
    public void NoFolderIsNoExamples()
    {
        // A publish ships none of them, and the menu asks this before it decides whether to show itself.
        using var folder = new TemporaryDirectory();

        Assert.Empty(ExampleProjects.Catalogue(Path.Combine(folder.Root, "missing")));
    }

    [Fact]
    public void AnExampleIsNamedByItsLanguageRoot()
    {
        var catalogue = SampleCatalogue();

        Assert.Equal("Pipeline", Name(catalogue, "Declared"));
        Assert.Equal("DeclaredExpressions", Name(catalogue, "Expressions"));
        Assert.Equal("Invoice", Name(catalogue, "Invoice"));
        Assert.Equal("Units", Name(catalogue, "Units"));
        Assert.Equal("Workflow", Name(catalogue, "Workflow"));
    }

    [Fact]
    public void AnExampleCarriesWhatItsRootSaysItIsFor()
    {
        // The menu shows the sentence on hover, which is the one place a user decides whether this is the language
        // they were looking for.
        var catalogue = SampleCatalogue();

        Assert.Equal("A build pipeline, as the steps it runs.", Example(catalogue, "Declared").Description);

        // A root that writes no sentence leaves the menu with nothing to show, rather than an empty tooltip.
        Assert.Null(Example(catalogue, "Units").Description);
    }

    [Fact]
    public void AnExampleWithoutARootIsNamedByItsFolder()
    {
        // The fallback, and the reason it exists: a folder is a language the moment it holds a `structure` folder, and
        // the prefix the samples share is not part of the name a reader wants to meet.
        using var folder = new TemporaryDirectory();

        CreateExample(folder.Root, "declared-demo");

        var example = Assert.Single(ExampleProjects.Catalogue(folder.Root));

        Assert.Equal("Demo", example.Name);
        Assert.Empty(example.StandsOn);
    }

    [Fact]
    public void TheDeclarationSaysWhichExampleStandsOnWhich()
    {
        var catalogue = SampleCatalogue();

        Assert.Contains("Units", Example(catalogue, "Invoice").StandsOn);
        Assert.Empty(Example(catalogue, "Units").StandsOn);
        Assert.Empty(Example(catalogue, "Expressions").StandsOn);
    }

    [Fact]
    public void AnExampleBringsWhatItStandsOn()
    {
        // Dependencies first, because `LanguageProject.Open` resolves a declared language through the set: invoice
        // cannot load before units is in it.
        var catalogue = SampleCatalogue();
        var needed = ExampleProjects.Needed(Example(catalogue, "Invoice"), catalogue);

        Assert.Equal(["Units", "Invoice"], needed.Select(example => example.Name));

        var language = new WorkbenchLanguage();
        var opened = ExampleProjects.Load(language, needed, out var refused);

        Assert.Empty(refused);
        Assert.Equal(2, opened.Count);

        var invoice = opened.Single(project => project.Name == "Invoice");
        var units = opened.Single(project => project.Name == "Units");

        Assert.Contains(invoice.Inherited, inherited => inherited.Name == units.Name);

        // The vocabulary of the base is in the set, which is what makes the dependent usable and not merely loaded.
        Assert.True(language.Concepts.TryGet("Units.Quantity", out _));
    }

    [Fact]
    public void AnExampleWithoutItsBaseIsRefused()
    {
        // The user-visible half of the ordering: a catalogue that does not hold units has to leave invoice refusing to
        // load, and say which language it is missing rather than throwing.
        var catalogue = SampleCatalogue();
        var invoice = Example(catalogue, "Invoice");

        var needed = ExampleProjects.Needed(invoice, [invoice]);
        var opened = ExampleProjects.Load(new WorkbenchLanguage(), needed, out var refused);

        Assert.Empty(opened);
        var reason = Assert.Single(refused);

        Assert.Contains("Units", reason, StringComparison.Ordinal);
    }

    [Fact]
    public void EverySampleDeclaresAnAccessoryDocument()
    {
        // An accessory document is a model of the language itself - the vocabulary a reader of the documentation meets as
        // an example, and the one thing a language can show without a document of its syntax. Every sample ships one, so
        // a new sample that forgets arrives with a failing test instead of with a documentation page that is empty.
        var catalogue = SampleCatalogue();
        var language = new WorkbenchLanguage();

        var needed = catalogue
            .SelectMany(example => ExampleProjects.Needed(example, catalogue))
            .DistinctBy(example => example.Name, StringComparer.Ordinal)
            .ToArray();

        var opened = ExampleProjects.Load(language, needed, out var refused);

        Assert.Empty(refused);
        Assert.NotEmpty(opened);

        // C# is shipped rather than sampled: the shell builds it from its declarations (`LanguageProject.Shipped`, with no
        // accessory), and the folder the C# package ships holds its definitions, not a sample of a language someone
        // wrote. It is the one language the rule does not reach.
        var samples = opened
            .Where(sample => !string.Equals(sample.Name, CSharpLanguage.Name, StringComparison.Ordinal))
            .ToArray();

        Assert.NotEmpty(samples);

        foreach (var sample in samples)
        {
            Assert.True(
                sample.Accessory.Count > 0,
                $"{sample.Name} declares no accessory document; it needs an 'accessory' folder with a model of itself");
        }
    }

    /// <summary>The example folders this test build copied, which is the set the app ships.</summary>
    [Fact]
    public void AnExampleInheritsTheMeaningsOfTheLanguageItExtends()
    {
        // The payoff of a record, and of inheriting meanings through `extends`: a quantity answers with an amount and its unit,
        // and an invoice line that holds one answers with the amount alone - through the base language's rule, which this
        // language never states.
        var catalogue = SampleCatalogue();
        var opened = ExampleProjects.Load(
            new WorkbenchLanguage(),
            ExampleProjects.Needed(Example(catalogue, "Invoice"), catalogue),
            out var refused);

        Assert.Empty(refused);

        var invoice = opened.Single(project => project.Name == "Invoice");
        var rules = Assert.IsType<EvaluationRegistry>(invoice.Evaluation);
        var line = ModelFile.Load(invoice.NewProject(), Path.Combine(AppContext.BaseDirectory, "Invoice", "invoice.mps")).Roots[0];
        var quantity = line.GetChildren("quantity")[0];

        Assert.Equal(
            new RecordValue([new("value", new IntValue(12)), new("unit", new StringValue(" kg "))]),
            Evaluate(rules, quantity));
        Assert.Equal(new IntValue(12), Evaluate(rules, line));
    }

    [Fact]
    public void AnExampleSumsTheLinesOfItsDocument()
    {
        // A total, written as the fold it is: each line's quantity is a record the base language answers with, the amount is
        // one field of it, and the sum adds the three - twelve and five and thirty, with the units left alone.
        var catalogue = SampleCatalogue();
        var opened = ExampleProjects.Load(
            new WorkbenchLanguage(),
            ExampleProjects.Needed(Example(catalogue, "Invoice"), catalogue),
            out var refused);

        Assert.Empty(refused);

        var invoice = opened.Single(project => project.Name == "Invoice");
        var rules = Assert.IsType<EvaluationRegistry>(invoice.Evaluation);
        var bill = ModelFile.Load(invoice.NewProject(), Path.Combine(AppContext.BaseDirectory, "Invoice", "bill.mps")).Roots[0];

        Assert.Equal(new IntValue(47), Evaluate(rules, bill));
    }
    [Fact]
    public void TheInvoicesDefinitionsSaveBackByteIdentically()
    {
        // The invoice folder never had this test and now carries a concept, a notation, a document and two rules, every one of
        // them hand-written in the file format: a writer that reorders a slot or drops an empty property shows up here rather
        // than in a reader that silently accepts its own output.
        var catalogue = SampleCatalogue();
        var opened = ExampleProjects.Load(
            new WorkbenchLanguage(),
            ExampleProjects.Needed(Example(catalogue, "Invoice"), catalogue),
            out var refused);

        Assert.Empty(refused);

        var directory = Example(catalogue, "Invoice").Directory;
        var temporary = Directory.CreateTempSubdirectory("invoice-definitions");

        try
        {
            foreach (var (folder, concepts) in new (string Folder, ConceptRegistry Concepts)[]
            {
                (LanguageProject.StructureFolder, StructureLanguage.Concepts),
                (LanguageProject.EditorFolder, EditorLanguage.Concepts),
                (LanguageProject.EvaluationFolder, EvaluationRuleLanguage.Concepts),
            })
            {
                foreach (var file in Directory.EnumerateFiles(Path.Combine(directory, folder), "*.mps"))
                {
                    AssertRoundTrips(file, new Project(concepts), temporary.FullName);
                }
            }
        }
        finally
        {
            temporary.Delete(recursive: true);
        }
    }

    /// <summary>Loads <paramref name="file"/> and requires saving it again to produce the same bytes.</summary>
    private static void AssertRoundTrips(string file, Project project, string directory)
    {
        var saved = Path.Combine(directory, $"{Guid.NewGuid():N}.mps");

        ModelFile.Save(ModelFile.Load(project, file), saved);

        Assert.Equal(File.ReadAllBytes(file), File.ReadAllBytes(saved));
    }
    /// <summary>What <paramref name="rules"/> answer for <paramref name="node"/>.</summary>
    private static Value Evaluate(EvaluationRegistry rules, Node node)
    {
        var result = new Interpreter(rules).Run(node, cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(result.Failure is null, result.Failure?.Message);

        return result.Value!;
    }

    private static IReadOnlyList<ExampleProject> SampleCatalogue() => ExampleProjects.Catalogue(AppContext.BaseDirectory);

    private static ExampleProject Example(IReadOnlyList<ExampleProject> catalogue, string folder) =>
        catalogue.Single(example => Path.GetFileName(example.Directory) == folder);

    private static string Name(IReadOnlyList<ExampleProject> catalogue, string folder) => Example(catalogue, folder).Name;

    private static void CreateExample(string root, string name) =>
        Directory.CreateDirectory(Path.Combine(root, name, LanguageProject.StructureFolder));
}
