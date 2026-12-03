using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Projectional.Editing;
using Projectional.Languages;
using Projectional.Persistence;
using Projectional.Samples;
using Projectional.Semantics;

namespace Projectional.Workbench;

/// <summary>
/// The check the single-file build runs on itself, so a broken bundle fails in CI instead of on a
/// user's machine.
/// </summary>
/// <remarks>
/// <para>
/// A self-contained single file is only useful if everything it needs is inside it. The failure mode
/// that matters is a missing assembly or a missing language package, and neither shows up until
/// something asks for it - which for a GUI application means the first time a user opens a document.
/// This asks for it deliberately: it builds the shell's language registry, which composes the sample
/// language with both definition languages, and projects a document through it.
/// </para>
/// <para>
/// It runs before Avalonia starts, so it needs no display and can run on a build agent. That is the
/// whole reason it is a command-line switch rather than a menu entry.
/// </para>
/// </remarks>
internal static class SelfCheck
{
    /// <summary>The switch that asks for the check.</summary>
    internal const string Switch = "--self-check";

    /// <summary>The document a language project holds its own definitions in, which is not an example document.</summary>
    private const string LanguageDocument = "language.mps";

    /// <summary>Whether <paramref name="args"/> asks for the check.</summary>
    internal static bool IsRequested(string[] args) =>
        Array.Exists(args, argument => string.Equals(argument, Switch, StringComparison.Ordinal));

    /// <summary>
    /// Runs the check and answers the process exit code: zero when the bundle is whole, one when it is
    /// not.
    /// </summary>
    internal static int Run() => Run(Path.Combine(AppContext.BaseDirectory, ExampleProjects.Folder));

    /// <summary>
    /// Runs the check against the examples in <paramref name="examples"/> and answers the process exit
    /// code.
    /// </summary>
    /// <param name="examples">The folder a build filled from <c>samples/</c>.</param>
    /// <remarks>
    /// The folder is a parameter rather than read from the base directory inside, so a test can run the check over a
    /// folder it controls and prove what the check catches.
    /// </remarks>
    internal static int Run(string examples)
    {
        try
        {
            Report(Framework());
            Report(Examples(examples));

            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"self-check failed: {exception}");
            return 1;
        }
    }

    /// <summary>Builds the shell's registry and projects a document, which is what a missing framework would break.</summary>
    private static string Framework()
    {
        var language = new WorkbenchLanguage();
        var model = language.NewProject().NewModel("self-check");
        var document = model.NewNode(RulesConceptKeys.Ruleset);

        using var session = new EditorSession(document, language.Notations);

        return string.Create(
            CultureInfo.InvariantCulture,
            $"frameworks ok: {language.Concepts.Concepts.Count} concept(s), {session.Tree.Cells().Count()} cell(s)");
    }

    /// <summary>Opens every example the build placed beside itself, checks each document has a notation and runs its generators.</summary>
    /// <remarks>
    /// <para>
    /// A document with no template is skipped rather than refused: a language may ship a document its generator does not
    /// cover, and that is the language's choice. What is not a choice is a generator that covers no document at all - a
    /// missing <c>generator/</c> folder looks exactly like that from here, and it is the failure this check exists for.
    /// </para>
    /// <para>
    /// The notation is checked the same way and for the same reason: a document with no notation for its root concept
    /// draws nothing, which is what a <c>editor/</c> folder that was not copied looks like - the folder is there, the
    /// file is there, and the picture is empty. Asking the shipped registry rather than laying the document out keeps
    /// this check free of the projection layer, which the application does not reference.
    /// </para>
    /// </remarks>
    private static string Examples(string root)
    {
        var language = new WorkbenchLanguage();
        var catalogue = ExampleProjects.Catalogue(root);

        if (catalogue.Count == 0)
        {
            throw new InvalidOperationException(
                $"No example is beside this build in '{root}', so the Examples menu would offer nothing.");
        }

        var needed = catalogue
            .SelectMany(example => ExampleProjects.Needed(example, catalogue))
            .DistinctBy(example => example.Name, StringComparer.Ordinal)
            .ToArray();

        var opened = ExampleProjects.Load(language, needed, out var refused);

        if (refused.Count > 0)
        {
            throw new InvalidOperationException(
                $"A language these examples stand on was refused: {string.Join(", ", refused)}.");
        }

        List<string> lines = [];
        var documents = 0;

        foreach (var project in opened)
        {
            var examples = DocumentsOf(project);

            foreach (var document in examples)
            {
                var model = ModelFile.Load(project.NewProject(), document);
                var concept = model.Roots[0].Concept;

                if (project.Notations.FindFor(concept) is null)
                {
                    throw new InvalidOperationException(
                        $"'{Path.GetFileName(document)}' of {project.Name} has no notation for '{concept.Key}', so it would draw nothing.");
                }

                documents++;
            }

            var generated = 0;

            foreach (var generator in project.Generators)
            {
                var covered = 0;

                foreach (var document in examples)
                {
                    var model = ModelFile.Load(project.NewProject(), document);

                    if (generator.Templates.TemplateFor(model.Roots[0].Concept) is null)
                    {
                        continue;
                    }

                    if (new Generator().Generate(model.Roots[0], generator).Text.Length == 0)
                    {
                        throw new InvalidOperationException(
                            $"Generator '{generator.Name}' of {project.Name} wrote nothing for '{Path.GetFileName(document)}'.");
                    }

                    covered++;
                }

                if (covered == 0)
                {
                    throw new InvalidOperationException(
                        $"Generator '{generator.Name}' of {project.Name} covers none of its {examples.Count} document(s), so its templates were not shipped.");
                }

                generated += covered;
            }

            if (examples.Count > 0)
            {
                lines.Add(string.Create(
                    CultureInfo.InvariantCulture,
                    $"  {project.Name}: {project.Concepts.Concepts.Count} concept(s), {project.Notations.Notations.Count} notation(s), {project.Generators.Count} generator(s), {examples.Count} document(s) drawn, {generated} generated"));
            }
        }

        lines.Insert(0, string.Create(
            CultureInfo.InvariantCulture,
            $"examples ok: {catalogue.Count} example(s) in '{root}', {documents} document(s)"));

        return string.Join(Environment.NewLine, lines);
    }

    /// <summary>The documents of <paramref name="project"/>, which are its root-level files other than its definitions.</summary>
    private static IReadOnlyList<string> DocumentsOf(LanguageProject project) =>
    [
        .. Directory.EnumerateFiles(project.Directory, "*.mps")
            .Where(file => !string.Equals(Path.GetFileName(file), LanguageDocument, StringComparison.Ordinal))
            .Order(StringComparer.Ordinal),
    ];

    /// <summary>Writes one line of the report to stdout, where a build log keeps it.</summary>
    private static void Report(string line) => Console.WriteLine(line);
}
