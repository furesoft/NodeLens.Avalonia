using Projectional.Core;

namespace Projectional.Editing;

/// <summary>The values a node created by an insertion is born with, checked and written in one place.</summary>
/// <remarks>
/// Two insertions take presets - the one that fills an empty slot and the one that adds to a list - because a node the
/// action creates cannot be addressed before it exists, so "add a starts-with assertion" has to carry its kind with the
/// edit to stay one undo step. One reader keeps "a preset names a property the concept has and a value its type
/// accepts" a single rule; a second copy would eventually let one insertion accept a value the other refuses.
/// </remarks>
internal static class NodePresets
{
    /// <summary>Why <paramref name="presets"/> cannot be written on a node of <paramref name="concept"/>, or <see langword="null"/>.</summary>
    /// <remarks>Asked before anything is created: a refused value has to be a refusal, not a node left with its default.</remarks>
    internal static string? Refusal(Concept concept, IReadOnlyDictionary<string, string>? presets)
    {
        if (presets is null)
        {
            return null;
        }

        foreach (var (slot, value) in presets)
        {
            if (concept.FindProperty(slot) is not { } property)
            {
                return $"Concept '{concept.Key}' declares no property named '{slot}'.";
            }

            if (!property.Type.IsValid(value))
            {
                return $"\"{value}\" is not a valid {property.Type.Name} value for '{slot}'.";
            }
        }

        return null;
    }

    /// <summary>Writes <paramref name="presets"/> on <paramref name="node"/>, which <see cref="Refusal"/> has accepted.</summary>
    internal static void Write(Node node, IReadOnlyDictionary<string, string>? presets)
    {
        if (presets is null)
        {
            return;
        }

        foreach (var (slot, value) in presets)
        {
            node.Set(slot, value);
        }
    }
}
