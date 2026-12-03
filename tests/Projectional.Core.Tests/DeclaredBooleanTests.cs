using Projectional.Core;
using Projectional.Editing;
using Projectional.Expressions;
using Projectional.Language;
using Projectional.Projection;
using Projectional.Samples;
using Projectional.Samples.FeatureModel;
using Projectional.Samples.StateMachine;
using Projectional.Semantics;
using Projectional.Structures;
using Xunit;

namespace Projectional.Core.Tests;

/// <summary>
/// A declared Boolean is read through the type that validated it, so every value that type parses means what it says -
/// <c>&lt;isFinal&gt;True&lt;/isFinal&gt;</c> is final, not "a value nobody recognised".
/// </summary>
/// <remarks>
/// The readers compared with the one spelling <c>"true"</c> before, which read a valid <c>True</c> as false without a
/// word: a request list that declared itself stacked was drawn flat and its <c>gaps</c> never applied. Nothing in the
/// corpus spells it that way, so no test saw it - every fixture here sets the value with a <c>bool</c>, and
/// <see cref="BooleanPropertyType.Format"/> writes <c>true</c>. These cases set the literal spelling a hand-written file
/// may hold, which is the value the type accepts.
/// </remarks>
public sealed class DeclaredBooleanTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public void AStructureFlagIsReadThroughItsType()
    {
        var lowered = LoweredConcept(isRoot: "True", allowOwnSubtree: "TRUE");

        var reference = Assert.IsType<ReferenceSlot>(lowered.FindReference("next"));

        Assert.True(lowered.IsRoot);
        Assert.True(reference.AllowOwnSubtree);
    }

    [Fact]
    public void AnAbsentStructureFlagKeepsTheDefaultItAlwaysHad()
    {
        var lowered = LoweredConcept();

        var reference = Assert.IsType<ReferenceSlot>(lowered.FindReference("next"));

        // Absent means true for the root flag and false for the subtree: a value nobody wrote is not a value, so the
        // default of each flag stands rather than a spelling deciding it.
        Assert.True(lowered.IsRoot);
        Assert.False(reference.AllowOwnSubtree);
    }

    [Fact]
    public void AFlagWrittenFalseIsFalseWhateverItWasBefore()
    {
        var lowered = LoweredConcept(isRoot: "False", allowOwnSubtree: "False");

        var reference = Assert.IsType<ReferenceSlot>(lowered.FindReference("next"));

        // The case the absent read must not swallow: `False` is a value, and a root flag written `False` is a concept
        // that may not start a document - not one nobody said anything about, which is the one thing `isRoot` defaults
        // to true for. Comparing the spelling read this as true; so did the inverse read that guards against it.
        Assert.False(lowered.IsRoot);
        Assert.False(reference.AllowOwnSubtree);
    }

    [Fact]
    public void AFinalStateDeclaredWithACapitalIsFinal()
    {
        var model = StateMachineLanguage.NewProject().NewModel("Machine");
        var machine = model.NewNode(SmConceptKeys.Machine);

        model.AddRoot(machine);
        machine.Set("name", "Machine");

        var idle = State(model, machine, "Idle", isFinal: false);
        var done = State(model, machine, "Done", isFinal: false);

        // The spelling a hand-written file may hold, set over the default `false` the helper wrote.
        done.Set("isFinal", "True");

        machine.SetReference(StateMachineLanguage.InitialSlot, idle);

        var transition = model.NewChild(machine, StateMachineLanguage.TransitionsSlot, SmConceptKeys.Transition);

        transition.Set("event", "go");
        transition.SetReference("source", idle);
        transition.SetReference("target", done);

        Dictionary<string, Value> bindings = new(StringComparer.Ordinal) { ["attempts"] = new IntValue(0) };

        var result = new Interpreter(StateMachineEvaluation.Registry).Run(machine, bindings, cancellationToken: Token);

        // A final state with no way out is where the walk stops, and the trace says it arrived there.
        Assert.True(result.Succeeded, result.Failure?.Message);
        Assert.Equal(new StringValue("Idle -> Done"), result.Value);
    }

    [Fact]
    public void ASelectedFeatureDeclaredWithACapitalIsSelected()
    {
        var model = FeatureModelLanguage.NewProject().NewModel("Release");
        var root = model.NewNode(FmConceptKeys.Model);

        model.AddRoot(root);
        root.Set("name", "Release");

        var core = Feature(model, root, "Core");
        Feature(model, root, "Safe");

        // The spelling a hand-written file may hold, set over the default `false` the helper wrote.
        core.Set(FeatureModelLanguage.SelectedSlot, "True");

        var result = new Interpreter(FeatureModelEvaluation.Registry).Run(root, cancellationToken: Token);

        Assert.True(result.Succeeded, result.Failure?.Message);
        Assert.Equal(new StringValue("Core"), result.Value);
    }

    /// <summary>A concept whose flags are spelt the way a hand-written structure document may spell them.</summary>
    /// <param name="isRoot">The spelling for <c>isRoot</c>, or <see langword="null"/> to leave the slot unset.</param>
    /// <param name="allowOwnSubtree">The spelling for the reference's <c>allowOwnSubtree</c>, or unset.</param>
    private static Concept LoweredConcept(string? isRoot = null, string? allowOwnSubtree = null)
    {
        var model = new Project(StructureLanguage.Concepts).NewModel("structure");
        var concept = model.NewNode(StructureConceptKeys.Concept);

        model.AddRoot(concept);
        concept.Set("key", "Demo.Route");

        if (isRoot is not null)
        {
            concept.Set(StructureLanguage.IsRootProperty, isRoot);
        }

        var slot = model.NewChild(concept, StructureLanguage.ReferencesSlot, StructureConceptKeys.ReferenceDecl);

        slot.Set("name", "next");
        slot.Set("targetConceptKey", "Demo.Route");

        if (allowOwnSubtree is not null)
        {
            slot.Set("allowOwnSubtree", allowOwnSubtree);
        }

        return StructureLowering.CreateRegistry([concept]).Concepts.Single(lowered => lowered.Key == "Demo.Route");
    }

    private static Node State(Model model, Node machine, string name, bool isFinal)
    {
        var state = model.NewChild(machine, StateMachineLanguage.StatesSlot, SmConceptKeys.State);

        state.Set("name", name);
        state.Set("isFinal", isFinal);

        return state;
    }

    private static Node Feature(Model model, Node root, string name)
    {
        var feature = model.NewChild(root, FeatureModelLanguage.FeaturesSlot, FmConceptKeys.Feature);

        feature.Set("name", name);
        feature.Set(FeatureModelLanguage.SelectedSlot, false);

        return feature;
    }
}
