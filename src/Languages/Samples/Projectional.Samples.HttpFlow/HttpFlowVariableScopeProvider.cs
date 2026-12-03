using Projectional.Core;
using Projectional.Semantics;

namespace Projectional.Samples.HttpFlow;

/// <summary>The variables a header may point at: what the requests written before it exported.</summary>
/// <remarks>
/// <para>
/// A chain reads forward and never back - the second request sends the token the first one stored - so a reference in
/// a request sees the exports of the requests before it and none of its own or of a later one. That is a fact about
/// the model's shape rather than a filter a rule could apply, which is why the answer lives here and not in the
/// language's <c>scopes</c> folder.
/// </para>
/// <para>
/// A header that stands nowhere near a chain answers with nothing rather than with everything: the reference is only
/// meaningful inside a request, and offering the project's exports there would name nodes that are not part of what
/// the user is writing.
/// </para>
/// </remarks>
internal sealed class HttpFlowVariableScopeProvider : IScopeProvider
{
    private const string ApiCollection = "HTTPFlow.ApiCollection";
    private const string Request = "HTTPFlow.Request";
    private const string RequestsSlot = "requests";
    private const string ExportsSlot = "exports";
    private const string VariableExport = "HTTPFlow.VariableExport";

    public IScope ScopeOf(Node node, string referenceSlot)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentException.ThrowIfNullOrEmpty(referenceSlot);

        if (referenceSlot != HttpFlowScopes.VariableSlot)
        {
            return DefaultScopeProvider.Instance.ScopeOf(node, referenceSlot);
        }

        // The reference stands inside a header, the header inside a request, the request inside a chain. A node
        // anywhere else has no earlier exports to offer, and inventing the whole project there would name nodes that
        // are not part of what the user is writing.
        var header = node.Parent;
        var request = header?.Parent;
        var collection = request?.Parent;

        if (request?.Concept.Key != Request || collection?.Concept.Key != ApiCollection)
        {
            return Scope.Empty;
        }

        List<ScopeEntry> entries = [];

        foreach (var earlier in collection.GetChildren(RequestsSlot))
        {
            if (ReferenceEquals(earlier, request))
            {
                break;
            }

            foreach (var export in earlier.GetChildren(ExportsSlot))
            {
                if (export.Concept.Key == VariableExport && export.Name is { Length: > 0 } name)
                {
                    entries.Add(new ScopeEntry(name, export.Id, export.Concept.Key));
                }
            }
        }

        return Scope.Of(entries);
    }
}
