using Projectional.Core;
using Projectional.Editing;
using Projectional.Projection;

namespace Projectional.Samples.HttpFlow.Intentions;

/// <summary>Adds a typed assertion to a request in one editor transaction.</summary>
public sealed class AddHttpFlowAssertionAction : EditAction
{
    private readonly NodeId _request;
    private readonly string _type;

    public AddHttpFlowAssertionAction(NodeId request, string type)
    {
        if (request.IsEmpty)
        {
            throw new ArgumentException("An assertion needs a request.", nameof(request));
        }

        ArgumentException.ThrowIfNullOrEmpty(type);
        _request = request;
        _type = type;
    }

    public override EditResult Apply(EditContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var selection = context.Selection;
        if (context.Document.Model.Project.FindNode(_request) is not { } request
            || !request.Concept.IsKindOf(HttpFlowConceptKeys.Request))
        {
            return EditResult.Rejected(selection, "The request this assertion belongs to is no longer in the document.");
        }

        if (request.Concept.FindChild(HttpFlowLanguage.AssertionsSlot) is null)
        {
            return EditResult.Rejected(selection, $"Concept '{request.Concept.Key}' has no assertions slot.");
        }

        if (!context.Concepts.TryGet(HttpFlowConceptKeys.Assertion, out var assertion)
            || assertion.FindProperty("type") is not { } type
            || !type.Type.IsValid(_type))
        {
            return EditResult.Rejected(selection, $"'{_type}' is not a supported HTTPFlow assertion.");
        }

        var created = context.AddChild(
            request,
            HttpFlowLanguage.AssertionsSlot,
            HttpFlowConceptKeys.Assertion,
            "type",
            _type);

        return EditResult.Applied(
            Selection.At(CellAddress.OfElement(request.Id, HttpFlowLanguage.AssertionsSlot, created.IndexInParent)));
    }
}
