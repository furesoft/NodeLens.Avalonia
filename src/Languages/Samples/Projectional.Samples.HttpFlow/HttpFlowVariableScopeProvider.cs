using Projectional.Core;
using Projectional.Semantics;

namespace Projectional.Samples.HttpFlow;

internal sealed class HttpFlowVariableScopeProvider : IScopeProvider
{
    public IScope ScopeOf(Node node, string referenceSlot)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentException.ThrowIfNullOrEmpty(referenceSlot);

        if (referenceSlot != HttpFlowLanguage.VariableSlot)
        {
            return DefaultScopeProvider.Instance.ScopeOf(node, referenceSlot);
        }

        var request = node.Parent;
        var collection = request?.Parent;

        if (request?.Concept.Key != HttpFlowConceptKeys.Request
            || collection?.Concept.Key != HttpFlowConceptKeys.ApiCollection)
        {
            return Scope.Empty;
        }

        List<ScopeEntry> entries = [];

        foreach (var earlierRequest in collection.GetChildren(HttpFlowLanguage.RequestsSlot))
        {
            if (ReferenceEquals(earlierRequest, request))
            {
                break;
            }

            foreach (var variable in earlierRequest.GetChildren(HttpFlowLanguage.ExportsSlot))
            {
                if (variable.Name is { Length: > 0 } name)
                {
                    entries.Add(new ScopeEntry(name, variable.Id, variable.Concept.Key));
                }
            }
        }

        return Scope.Of(entries);
    }
}
