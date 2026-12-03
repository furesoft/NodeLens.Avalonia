namespace Projectional.Projection;

/// <summary>The add-node affordance shown in a table's row slot.</summary>
public sealed class AddRowCell : AddNodeCell
{
    public AddRowCell(CellAddress address, string slot, string text)
        : base(address, slot, text)
    {
    }
}
