namespace Projectional.Projection;

/// <summary>A visible affordance for adding a child to a slot.</summary>
public class AddNodeCell : TextCell
{
    public AddNodeCell(CellAddress address, string slot, string label)
        : base(address, Label(label))
    {
        ArgumentException.ThrowIfNullOrEmpty(slot);
        Slot = slot;
    }

    /// <summary>The child slot that receives the new node.</summary>
    public string Slot { get; }

    internal static string Label(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (text.StartsWith('+'))
        {
            return text;
        }

        return text.Length == 0 ? "+ Add" : $"+ {text}";
    }

    internal override string Describe() => $"add node {Slot}";
}
