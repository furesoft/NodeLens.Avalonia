using Projectional.Core;
using Projectional.Editing;

namespace Projectional.IntentionRules;

/// <summary>Turns written intention rules into the <see cref="IIntentionProvider"/> a session registers.</summary>
/// <remarks>
/// <para>
/// This is the half that makes the declared path equal rather than weaker (ADR 0014): a rule becomes an
/// <see cref="Intention"/> whose <c>Create</c> answers the very action a hand-written package would answer, so there
/// is no second apply path and no declared-only behaviour.
/// </para>
/// <para>
/// It checks what a compiler would have checked: the concept exists, the body is one of the two kinds, a wrapper
/// exists and has the single-child slot the rule names, that slot accepts the node's concept (when the rule named
/// one), every preset names a property of the wrapper, and a written property exists on the concept. What it cannot
/// know - whether this particular node stands where the wrapper fits - is the action's refusal, which is the same
/// refusal the C# entry gets.
/// </para>
/// </remarks>
public static class IntentionLowering
{
    /// <summary>The intentions a language's intention documents declare.</summary>
    /// <param name="documents">
    /// The roots of those documents: one <see cref="IntentionConceptKeys.Rule"/> per document, in file order.
    /// </param>
    /// <param name="concepts">The concepts those rules may name, which is the language's own registry.</param>
    /// <returns>The provider a host registers with <c>session.AddIntentions(..., IntentionSource.Language)</c>.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    /// <exception cref="ConceptDefinitionException">A document cannot be lowered.</exception>
    public static IIntentionProvider CreateProvider(IEnumerable<Node> documents, ConceptRegistry concepts)
    {
        ArgumentNullException.ThrowIfNull(documents);
        ArgumentNullException.ThrowIfNull(concepts);

        var entries = new List<DeclaredIntention>();
        var ids = new HashSet<string>(StringComparer.Ordinal);

        foreach (var rule in documents)
        {
            if (rule.Concept.Key != IntentionConceptKeys.Rule)
            {
                throw new ConceptDefinitionException(
                    $"'{rule.Concept.Key}' is not an intention; an intentions document holds one '{IntentionConceptKeys.Rule}'.");
            }

            var label = Required(rule, IntentionLanguage.LabelSlot, "An intention has to say what the list shows.");
            var conceptKey = Optional(rule, IntentionLanguage.ConceptKeySlot);

            Concept? subject = null;

            if (conceptKey is not null && !concepts.TryGet(conceptKey, out subject))
            {
                throw new ConceptDefinitionException(
                    $"An intention names '{conceptKey}', which is not a concept of this language; leave the concept empty to offer it on every node.");
            }

            var id = $"intent.{conceptKey ?? "any"}.{label.Replace(' ', '-')}";

            if (!ids.Add(id))
            {
                throw new ConceptDefinitionException(
                    $"Two intentions are called '{label}' on '{conceptKey ?? "any node"}'; one entry per label and concept.");
            }

            var description = Optional(rule, IntentionLanguage.DescriptionSlot)
                ?? $"Runs '{label}'.";

            var action = Single(rule, IntentionLanguage.ActionSlot);

            var safety = action.Concept.Key is IntentionConceptKeys.Delete or IntentionConceptKeys.Replace or IntentionConceptKeys.Inline
                ? EditSafety.Destructive
                : EditSafety.Plain;

            // An insert either fills the empty slot at the caret, or - when it names one - the slot of the node the
            // caret stands in. In the second case the rule's concept names that holder rather than the caret's own
            // node, so the entry is offered everywhere and the place decides - otherwise a caret on a request's
            // header, which is a caret in that request, would be filtered out before the place is ever asked.
            var insertSlot = action.Concept.Key == IntentionConceptKeys.Insert
                ? Optional(action, IntentionLanguage.InsertSlot)
                : null;

            Func<IntentionContext, bool>? place = action.Concept.Key switch
            {
                IntentionConceptKeys.Insert when insertSlot is not null
                    => InsertPlace(action, insertSlot, subject, concepts),
                IntentionConceptKeys.Insert => context => context.Place is { } at && at.IsEmptySlot,
                IntentionConceptKeys.Extract => Extractable(action),
                _ => null,
            };

            entries.Add(new DeclaredIntention(
                new Intention(id, label, description, Create(action, label, subject, concepts), safety: safety),
                insertSlot is null ? conceptKey : null,
                place));
        }

        return new DeclaredIntentions(entries);
    }

    /// <summary>The action a body stands for, built when the intention runs.</summary>
    private static Func<IntentionContext, EditAction?> Create(
        Node action,
        string label,
        Concept? subject,
        ConceptRegistry concepts) => action.Concept.Key switch
        {
            IntentionConceptKeys.Wrap => Wrap(action, subject, concepts),
            IntentionConceptKeys.Set => Set(action, subject),
            IntentionConceptKeys.InsertSibling => InsertSibling(action),
            IntentionConceptKeys.Delete => Delete(),
            IntentionConceptKeys.Move => Move(action),
            IntentionConceptKeys.Replace => Replace(action, subject, concepts),
            IntentionConceptKeys.Inline => Inline(action, subject),
            IntentionConceptKeys.Extract => Extract(action, subject, concepts),
            IntentionConceptKeys.Insert => Insert(action, subject?.Key, concepts),
            var other => throw new ConceptDefinitionException(
                $"'{other}' is not an intention body; an intention wraps or sets."),
        };

    private static Func<IntentionContext, EditAction?> Wrap(Node action, Concept? subject, ConceptRegistry concepts)
    {
        var wrapperKey = Required(action, IntentionLanguage.WrapperSlot, "A wrap has to name the wrapper concept.");
        var childSlot = Required(action, IntentionLanguage.WrapperChildSlot, $"A wrap has to name the slot of '{wrapperKey}' that receives the node.");

        if (!concepts.TryGet(wrapperKey, out var wrapper))
        {
            throw new ConceptDefinitionException(
                $"A wrap names '{wrapperKey}', which is not a concept of this language.");
        }

        if (!wrapper.Slots.OfType<ChildSlot>().Any(slot => slot.Name == childSlot && slot.Cardinality == Cardinality.One))
        {
            throw new ConceptDefinitionException(
                $"'{wrapperKey}' declares no single-child slot named '{childSlot}'; a wrapper has one place for the node.");
        }

        var receiving = wrapper.Slots.OfType<ChildSlot>().First(slot => slot.Name == childSlot);

        if (subject is not null && !subject.IsKindOf(receiving.ChildConceptKey))
        {
            throw new ConceptDefinitionException(
                $"'{wrapperKey}.{childSlot}' does not accept '{subject.Key}', so the wrap could never run.");
        }

        var presets = Presets(action, wrapper, $"a wrap of '{wrapperKey}'");

        // The wrapper's own key is resolved when the intention runs: a rule names concepts, and the node it wraps is
        // whatever the caret stands on, which no rule can know at load.
        return context => context.Node is { } node
            ? new WrapInAction(node.Id, wrapperKey, childSlot, presets)
            : null;
    }

    private static Func<IntentionContext, EditAction?> Insert(Node action, string? subjectKey, ConceptRegistry concepts)
    {
        var conceptKey = Required(action, IntentionLanguage.ConceptSlot, "An insert has to name the concept to add in the slot.");

        if (!concepts.TryGet(conceptKey, out var concept))
        {
            throw new ConceptDefinitionException($"An insert names '{conceptKey}', which is not a concept of this language.");
        }

        var presets = Presets(action, concept, $"an insert of '{conceptKey}'");

        if (Optional(action, IntentionLanguage.InsertSlot) is { } slot)
        {
            // A named slot is the slot of the node around the caret: "add one of these to the request I am in" is
            // about the holder, so a caret on any of its children still means the same thing. The node goes after the
            // ones already there, which is what "add" means in a list and is also the empty slot's only position -
            // `AddChildAction` is deliberately for an empty slot alone, so it cannot be the action that appends.
            return context => HolderOf(context, subjectKey, slot, concept) is { } holder
                ? new InsertNamedNodeAction(holder.Id, slot, holder.GetChildren(slot).Count, conceptKey, presets)
                : null;
        }

        // Without one the slot is the caret's, not the rule's: "put one of these here" is about the empty place the
        // user is in.
        return context => context.Place is { } place && place.IsEmptySlot
            ? new AddChildAction(place.Address.Owner, place.Address.Slot!, conceptKey, presets)
            : null;
    }

    /// <summary>Whether the caret stands in a node of the rule's concept that can take one of its concept in the named slot.</summary>
    /// <remarks>
    /// The concept the rule names is the <em>holder</em> here, not the caret's own node: a caret on a request's header is
    /// still a caret in that request, which is the meaning the compiled HTTPFlow provider had and the one the rules state.
    /// </remarks>
    private static Func<IntentionContext, bool> InsertPlace(
        Node action,
        string slot,
        Concept? subject,
        ConceptRegistry concepts)
    {
        var conceptKey = Required(action, IntentionLanguage.ConceptSlot, "An insert has to name the concept to add in the slot.");

        if (!concepts.TryGet(conceptKey, out var concept))
        {
            throw new ConceptDefinitionException($"An insert names '{conceptKey}', which is not a concept of this language.");
        }

        return context => HolderOf(context, subject?.Key, slot, concept) is not null;
    }

    /// <summary>The nearest node around the caret whose concept is <paramref name="subjectKey"/> and which can hold one.</summary>
    /// <remarks>
    /// Only <see cref="Cardinality.One"/> asks whether the slot is free: a list takes another child whatever it already
    /// holds, while a slot that already holds a node would make the insertion a refusal the offer could have predicted.
    /// </remarks>
    private static Node? HolderOf(IntentionContext context, string? subjectKey, string slot, Concept concept)    {
        for (var node = context.Node; node is not null; node = node.Parent)
        {
            if (subjectKey is not null && !node.Concept.IsKindOf(subjectKey))
            {
                continue;
            }

            if (node.Concept.FindChild(slot) is not { } declared || !concept.IsKindOf(declared.ChildConceptKey))
            {
                continue;
            }

            if (declared.Cardinality == Cardinality.One && node.GetChildren(slot).Count > 0)
            {
                continue;
            }

            return node;
        }

        return null;
    }

    /// <summary>The values <paramref name="action"/>'s presets name, checked against the concept they set on.</summary>
    /// <remarks>
    /// A wrap and an insert both create a node the rule cannot address, so both let the rule say what the node starts
    /// with. One reader keeps "a preset names a property the concept has and a value its type accepts" in one place; a
    /// second copy would eventually let one body accept a value the other refuses.
    /// </remarks>
    private static Dictionary<string, string>? Presets(Node action, Concept concept, string owner)
    {
        IReadOnlyList<Node> declared = action.GetChildren(IntentionLanguage.PresetSlot);
        var presets = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var preset in declared)
        {
            var property = Required(preset, IntentionLanguage.PresetPropertySlot, "A preset has to name a property.");
            var value = Required(
                preset,
                IntentionLanguage.PresetValueSlot,
                $"The preset '{property}' of {owner} has to say what the node starts with.");

            if (concept.Slots.OfType<PropertySlot>().All(slot => slot.Name != property))
            {
                throw new ConceptDefinitionException(
                    $"'{concept.Key}' declares no property named '{property}', so {owner} cannot set it.");
            }

            if (!presets.TryAdd(property, value))
            {
                throw new ConceptDefinitionException(
                    $"Two presets of {owner} set '{property}'; the node starts with one value.");
            }
        }

        return presets.Count == 0 ? null : presets;
    }

    private static Func<IntentionContext, EditAction?> Replace(Node action, Concept? subject, ConceptRegistry concepts)
    {
        var conceptKey = Required(
            action,
            IntentionLanguage.WithSlot,
            "A replace has to name the concept that takes the place of the node.");

        if (!concepts.TryGet(conceptKey, out var replacement))
        {
            throw new ConceptDefinitionException($"A replace names '{conceptKey}', which is not a concept of this language.");
        }

        if (subject is not null && replacement.Key == subject.Key)
        {
            throw new ConceptDefinitionException(
                $"A replace of '{subject.Key}' names the same concept, so the replacement would be the node again.");
        }

        return context => context.Node is { } node
            ? new ReplaceNodeAction(node.Id, replacement.Key)
            : null;
    }

    /// <summary>Replaces the node with a copy of what its own reference points at.</summary>
    /// <remarks>
    /// <para>
    /// The declaration names the reference slot, because only the language knows which of a node's slots is the one that
    /// stands for "the definition of what I mean". The rest is the framework's: the node at the caret is the use, its
    /// slot names the definition, and the use's own place receives a copy of it - a copy rather than a move, so the
    /// definition stays for every other use.
    /// </para>
    /// <para>
    /// It does <em>not</em> delete a definition nobody references any more. That is an open question of the refactoring
    /// plan, not a detail of this body: deleting is destructive, and a body that quietly tidied up would be the one
    /// place in the framework where an edit removes something the user did not point at.
    /// </para>
    /// </remarks>
    private static Func<IntentionContext, EditAction?> Inline(Node action, Concept? subject)
    {
        var slot = Required(
            action,
            IntentionLanguage.ReferenceSlot,
            "An inline has to name the reference slot that points at the definition.");

        if (subject is not null && !subject.Slots.OfType<ReferenceSlot>().Any(reference => reference.Name == slot))
        {
            throw new ConceptDefinitionException(
                $"An inline of '{subject.Key}' names the reference slot '{slot}', which that concept does not declare.");
        }

        return context =>
        {
            if (context.Node is not { } node
                || node.GetReferenceTarget(slot) is not { } target
                || node.Parent is not { } parent
                || node.ParentSlot is not { } place)
            {
                return null;
            }

            // The use leaves first, because it may be the only child its slot holds: a copy into a full single-valued
            // slot is refused, and the slot is only free once the node that stood there is gone. The place it occupied
            // is the index the copy goes to, which the delete does not change - every sibling after it shifts down by
            // one and the copy takes its place.
            return EditProgram.Of(
                new DeleteNodeAction(node.Id),
                new InsertCopyAction(target.Id, parent.Id, place, node.IndexInParent));
        };
    }

    /// <summary>Takes the node out into the place a rule names, and leaves a use of it behind.</summary>
    /// <remarks>
    /// <para>
    /// The three facts only the language knows: which ancestor receives the node, what stands where it stood, and
    /// which of that node's references points back at it. The framework supplies the edit itself, which is one
    /// action rather than a program - a program cannot name the node an earlier step creates, and the reference has
    /// to name exactly that node.
    /// </para>
    /// <para>
    /// Checked here is what a declaration can be asked without a document: the concepts exist, the destination holds
    /// the subject's concept, the use is a kind of the subject so it fits wherever that fits, the reference accepts
    /// the subject, and the name property can hold text. Where the node actually stands is the caret's answer, and
    /// that is the action's refusal.
    /// </para>
    /// </remarks>
    private static Func<IntentionContext, EditAction?> Extract(Node action, Concept? subject, ConceptRegistry concepts)
    {
        var intoKey = Required(
            action,
            IntentionLanguage.IntoConceptSlot,
            "An extract has to name the concept that receives the node.");

        var intoSlot = Required(
            action,
            IntentionLanguage.IntoChildSlot,
            $"An extract has to name the child slot of '{intoKey}' that holds the node.");

        var useKey = Required(
            action,
            IntentionLanguage.AsConceptSlot,
            "An extract has to name the concept of the node left in its place.");

        var reference = Required(
            action,
            IntentionLanguage.ReferenceSlot,
            "An extract has to name the reference slot that points back at the node.");

        var nameSlot = Optional(action, IntentionLanguage.ExtractNameSlot);

        if (!concepts.TryGet(intoKey, out var into))
        {
            throw new ConceptDefinitionException(
                $"An extract names '{intoKey}', which is not a concept of this language.");
        }

        if (into.FindChild(intoSlot) is not { } destination)
        {
            throw new ConceptDefinitionException(
                $"'{intoKey}' declares no child slot '{intoSlot}', so nothing could be extracted into it.");
        }

        if (subject is not null && !subject.IsKindOf(destination.ChildConceptKey))
        {
            throw new ConceptDefinitionException(
                $"'{intoKey}.{intoSlot}' does not accept '{subject.Key}', so the extract could never run.");
        }

        if (!concepts.TryGet(useKey, out var use))
        {
            throw new ConceptDefinitionException(
                $"An extract names '{useKey}', which is not a concept of this language.");
        }

        // A use takes the node's place, so it has to be able to stand wherever the node stands - which is exactly
        // "a kind of the subject". A rule that leaves the concept empty is offered on every node and lets the action
        // decide instead.
        if (subject is not null && !use.IsKindOf(subject.Key))
        {
            throw new ConceptDefinitionException(
                $"'{useKey}' is not a '{subject.Key}', so it could not stand where one stands.");
        }

        if (use.FindReference(reference) is not { } targets)
        {
            throw new ConceptDefinitionException(
                $"'{useKey}' declares no reference named '{reference}', so the use could not point at what it stands for.");
        }

        if (subject is not null && !subject.IsKindOf(targets.TargetConceptKey))
        {
            throw new ConceptDefinitionException(
                $"Reference '{reference}' of '{useKey}' cannot point at a '{subject.Key}', so the extract could never run.");
        }

        if (nameSlot is not null)
        {
            if (use.FindProperty(nameSlot) is not { } nameProperty)
            {
                throw new ConceptDefinitionException(
                    $"'{useKey}' declares no property named '{nameSlot}', so the name has nowhere to go.");
            }

            if (!nameProperty.Type.Equals(PropertyType.String))
            {
                throw new ConceptDefinitionException(
                    $"'{useKey}.{nameSlot}' holds {nameProperty.Type.Name}, and an extract writes text into it.");
            }
        }

        return context => context.Node is { } node
            ? new ExtractNodeAction(node.Id, intoKey, intoSlot, useKey, reference, nameSlot)
            : null;
    }

    /// <summary>Whether the caret is somewhere an extract could run: an ancestor exists and the node is not there yet.</summary>
    /// <remarks>
    /// A declaration with no <c>into</c> or no slot answers "yes here" and never reaches a user, because lowering the
    /// body itself refuses it while the language loads.
    /// </remarks>
    private static Func<IntentionContext, bool> Extractable(Node action)
    {
        var into = Optional(action, IntentionLanguage.IntoConceptSlot);
        var slot = Optional(action, IntentionLanguage.IntoChildSlot);

        return context =>
        {
            if (into is null || slot is null || context.Node is not { } node)
            {
                return true;
            }

            for (var above = node.Parent; above is not null; above = above.Parent)
            {
                if (above.Concept.IsKindOf(into))
                {
                    return !(ReferenceEquals(node.Parent, above)
                        && string.Equals(node.ParentSlot, slot, StringComparison.Ordinal));
                }
            }

            return false;
        };
    }

    private static Func<IntentionContext, EditAction?> Delete() =>
        context => context.Node is null ? null : new DeleteNodeAction();

    private static Func<IntentionContext, EditAction?> Move(Node action)
    {
        var move = Optional(action, IntentionLanguage.MoveSlot) switch
        {
            null or IntentionMoves.Up => NodeMove.Up,
            IntentionMoves.Down => NodeMove.Down,
            IntentionMoves.ToFront => NodeMove.ToFront,
            IntentionMoves.ToBack => NodeMove.ToBack,
            var other => throw new ConceptDefinitionException(
                $"'{other}' is not a direction; a move sends the node {IntentionMoves.Up}, {IntentionMoves.Down}, {IntentionMoves.ToFront} or {IntentionMoves.ToBack}."),
        };

        return context => context.Node is null ? null : new MoveNodeAction(move);
    }

    private static Func<IntentionContext, EditAction?> InsertSibling(Node action)
    {
        var place = Optional(action, IntentionLanguage.SideSlot) switch
        {
            null or IntentionSiblings.After => SiblingPlace.After,
            IntentionSiblings.Before => SiblingPlace.Before,
            var other => throw new ConceptDefinitionException(
                $"'{other}' is not a side; an insert puts the sibling {IntentionSiblings.Before} or {IntentionSiblings.After}."),
        };

        return context => context.Node is { } node
            ? new InsertSiblingAction(node.Id, place)
            : null;
    }

    private static Func<IntentionContext, EditAction?> Set(Node action, Concept? subject)
    {
        var slot = Required(action, IntentionLanguage.SetSlot, "A set has to name the property it writes.");
        var value = Required(action, IntentionLanguage.SetValueSlot, $"Writing '{slot}' has to say what to write.");

        if (subject is not null && !subject.Slots.OfType<PropertySlot>().Any(property => property.Name == slot))
        {
            throw new ConceptDefinitionException(
                $"'{subject.Key}' declares no property named '{slot}', so the intention could never write it.");
        }

        return context => context.Node is { } node
            ? new SetNodePropertyAction(node.Id, slot, value)
            : null;
    }

    private static string Required(Node node, string slot, string message) =>
        Optional(node, slot) ?? throw new ConceptDefinitionException(message);

    private static string? Optional(Node node, string slot) =>
        node.GetOrNull(slot) is { Length: > 0 } value ? value : null;

    private static Node Single(Node node, string slot)
    {
        var children = node.GetChildren(slot);

        return children.Count == 1
            ? children[0]
            : throw new ConceptDefinitionException(
                $"An intention needs exactly one body in '{slot}'; it has {children.Count}.");
    }
}
