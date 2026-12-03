namespace Projectional.Language;

/// <summary>A property's value, with the current indentation added after each embedded line break.</summary>
/// <remarks>
/// This is for block scalars and other formats where the value itself spans lines. The first line is already at the
/// template's current indentation; subsequent lines receive that same indentation from the generator.
/// </remarks>
public sealed record IndentedPropertyPart : TemplatePart
{
    /// <summary>Creates a part that emits the value of <paramref name="slot"/> with continuation indentation.</summary>
    /// <param name="slot">The property slot to read.</param>
    /// <exception cref="ArgumentException"><paramref name="slot"/> is empty.</exception>
    public IndentedPropertyPart(string slot)
    {
        ArgumentException.ThrowIfNullOrEmpty(slot);

        Slot = slot;
    }

    /// <summary>The property slot to read.</summary>
    public string Slot { get; }

    public override string ToString() => $"indented property {Slot}";
}
