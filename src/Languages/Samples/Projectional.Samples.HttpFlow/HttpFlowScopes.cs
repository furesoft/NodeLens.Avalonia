using Projectional.Semantics;

namespace Projectional.Samples.HttpFlow;

/// <summary>
/// The one part of HTTPFlow this framework cannot declare: where the names a chain's header may point at come from.
/// </summary>
/// <remarks>
/// <para>
/// Everything else of the language is a language project in <c>samples/declared-httpflow</c> - its concepts, its
/// notation, its intentions and its generators are models, so an author reads and edits them the way they edit any
/// other document. A scope is the exception, and it is the exception [ADR
/// 0014](../../../docs/adr/0014-both-authoring-paths-are-permanent.md) names: a declared rule says one of the five
/// places and a target concept, which is everything a scope usually is, but not "what the items before this one
/// exported". No place reaches across an item's neighbours, so the provider that does is this C# beside the project.
/// </para>
/// <para>
/// <b>The keys are written out here rather than read from the folder.</b> A host does not read a project's definitions
/// to install a behaviour - the folder is data and this is code, and the two meet at the one seam the shell owns
/// (<c>WorkbenchLanguage.ScopesOf</c>). They are the same spellings the folder declares, which is the price of the
/// seam and the reason it is exactly one file.
/// </para>
/// </remarks>
public static class HttpFlowScopes
{
    /// <summary>What the language calls itself, which is how the shell recognises the project.</summary>
    public const string Name = "HTTPFlow";

    /// <summary>The concept carrying the reference this provider answers for.</summary>
    /// <remarks>
    /// A registry is keyed by concept, not by slot: the provider then says which of that concept's slots it answers
    /// for, and every other slot falls through to the default chain. Registering it under the slot name would leave
    /// the concept unanswered - and the default chain would offer the whole project, which is exactly the future
    /// export the chain must not see.
    /// </remarks>
    public const string VariableHeader = "HTTPFlow.VariableHeader";

    /// <summary>The reference slot that provider answers for.</summary>
    public const string VariableSlot = "variable";

    /// <summary>The registry a document of the language resolves its references with.</summary>
    public static ScopeProviderRegistry Registry { get; } =
        ScopeProviderRegistry.Empty.Add(VariableHeader, new HttpFlowVariableScopeProvider());
}
