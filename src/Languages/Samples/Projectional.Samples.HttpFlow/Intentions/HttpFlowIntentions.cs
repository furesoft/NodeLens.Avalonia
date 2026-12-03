using Projectional.Core;
using Projectional.Editing;

namespace Projectional.Samples.HttpFlow.Intentions;

/// <summary>Offers the assertion kinds HTTPFlow can add to a request.</summary>
public sealed class HttpFlowIntentions : IIntentionProvider
{
    public const string AddStatusAssertionId = "httpflow.add-status-assertion";
    public const string AddContainsAssertionId = "httpflow.add-contains-assertion";
    public const string AddNotContainsAssertionId = "httpflow.add-not-contains-assertion";
    public const string AddStartsWithAssertionId = "httpflow.add-starts-with-assertion";
    public const string AddEndsWithAssertionId = "httpflow.add-ends-with-assertion";
    public const string AddEqualsAssertionId = "httpflow.add-equals-assertion";

    private static readonly Intention[] Assertions =
    [
        Create(AddStatusAssertionId, "Add status assertion", "Adds an expected HTTP status to this request.", HttpFlowLanguage.AssertionStatus),
        Create(AddContainsAssertionId, "Add contains assertion", "Checks that the response contains the given text.", HttpFlowLanguage.AssertionContains),
        Create(AddNotContainsAssertionId, "Add does-not-contain assertion", "Checks that the response does not contain the given text.", HttpFlowLanguage.AssertionNotContains),
        Create(AddStartsWithAssertionId, "Add starts-with assertion", "Checks that the response starts with the given text.", HttpFlowLanguage.AssertionStartsWith),
        Create(AddEndsWithAssertionId, "Add ends-with assertion", "Checks that the response ends with the given text.", HttpFlowLanguage.AssertionEndsWith),
        Create(AddEqualsAssertionId, "Add equals assertion", "Checks that the response equals the given text.", HttpFlowLanguage.AssertionEquals),
    ];

    public static HttpFlowIntentions Provider { get; } = new();

    public IReadOnlyList<Intention> At(IntentionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var applies = RequestOf(context.Node) is { } request
            && request.Concept.FindChild(HttpFlowLanguage.AssertionsSlot) is not null;

        return
        [
            .. Assertions.Select(assertion => assertion.With(
                applies ? IntentionAvailability.Applies : IntentionAvailability.Absent)),
        ];
    }

    private static Intention Create(string id, string label, string description, string type) =>
        new(
            id,
            label,
            description,
            context => RequestOf(context.Node) is { } request
                ? new AddHttpFlowAssertionAction(request.Id, type)
                : null);

    private static Node? RequestOf(Node? node)
    {
        while (node is not null && !node.Concept.IsKindOf(HttpFlowConceptKeys.Request))
        {
            node = node.Parent;
        }

        return node;
    }
}
