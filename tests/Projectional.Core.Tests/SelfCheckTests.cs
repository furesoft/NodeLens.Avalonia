using System.IO;
using Projectional.Workbench;
using Xunit;

namespace Projectional.Core.Tests;

/// <summary>
/// The check a build runs on itself: it opens the examples that were actually shipped and fails when one is absent.
/// </summary>
/// <remarks>
/// The check exists because a missing example folder shows up in no code path at all - the catalogue beside the build
/// holds nothing, the menu offers nothing, and only the status bar says so. A test that only ran the check over a
/// complete folder would prove it runs, not that it catches anything, so the failing cases come first.
/// </remarks>
public sealed class SelfCheckTests
{
    [Fact]
    public void TheExamplesBesideTheBuildAllOpen()
    {
        Assert.Equal(0, SelfCheck.Run(Path.Combine(AppContext.BaseDirectory, ExamplesFolder)));
    }

    [Fact]
    public void AFolderWithNoExampleIsAFailure()
    {
        using var folder = new TemporaryDirectory();

        Assert.Equal(1, SelfCheck.Run(folder.Root));
    }

    [Fact]
    public void AnExampleThatIsMissingOneOfItsAspectsIsAFailure()
    {
        using var folder = new TemporaryDirectory();
        var examples = Path.Combine(AppContext.BaseDirectory, ExamplesFolder);

        // Everything the build shipped, except the whole `editor/` folder of one example: the language still loads and
        // its documents still parse, and not one of them can be drawn - the partial copy this check can see from the
        // bundle alone. A missing `generator/` folder cannot be seen the same way, because a language may have no
        // generators at all (Invoice, Workflow and Units have none), so an absent folder and a language that never had
        // one look identical. That case belongs to the project-file guard, not here.
        foreach (var source in Directory.EnumerateDirectories(examples))
        {
            var name = Path.GetFileName(source);

            foreach (var file in Directory.EnumerateFiles(source, "*.mps", SearchOption.AllDirectories))
            {
                var relative = Path.GetRelativePath(examples, file);

                if (name == HttpFlow
                    && relative.Contains(EditorFolder + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                {
                    continue;
                }

                var target = Path.Combine(folder.Root, relative);

                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(file, target);
            }
        }

        Assert.Equal(1, SelfCheck.Run(folder.Root));
    }

    private const string ExamplesFolder = "Examples";

    private const string HttpFlow = "declared-httpflow";

    private const string EditorFolder = "editor";
}
