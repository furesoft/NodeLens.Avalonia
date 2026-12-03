using Projectional.Core;
using Projectional.Editing;
using Projectional.Projection;
using Projectional.Samples.HttpFlow;
using Projectional.Samples.HttpFlow.Intentions;
using Xunit;

namespace Projectional.Core.Tests;

public sealed class HttpFlowIntentionsTests
{
    [Fact]
    public void RequestCaretOffersEachAssertionKind()
    {
        var model = HttpFlowLanguage.NewDemoModel();
        var request = model.Roots[0].GetChildren(HttpFlowLanguage.RequestsSlot)[0];
        using var session = new EditorSession(
            model.Roots[0],
            HttpFlowLanguage.CreateNotations(HttpFlowLanguage.Concepts));
        session.AddIntentions(HttpFlowLanguage.Intentions, IntentionSource.Language);
        SelectNode(session, request);

        var offers = IntentionList.For(session);

        Assert.Equal(6, offers.Count);
        Assert.Contains(offers, offer => offer.Id == HttpFlowIntentions.AddStatusAssertionId);
        Assert.Contains(offers, offer => offer.Id == HttpFlowIntentions.AddStartsWithAssertionId);
        Assert.Contains(offers, offer => offer.Id == HttpFlowIntentions.AddEndsWithAssertionId);
    }

    [Fact]
    public void AddingAnAssertionSetsItsKindInOneUndoableEdit()
    {
        var model = HttpFlowLanguage.NewDemoModel();
        var root = model.Roots[0];
        var request = root.GetChildren(HttpFlowLanguage.RequestsSlot)[0];
        using var session = new EditorSession(
            root,
            HttpFlowLanguage.CreateNotations(HttpFlowLanguage.Concepts));
        session.AddIntentions(HttpFlowLanguage.Intentions, IntentionSource.Language);
        SelectNode(session, request);
        var offer = IntentionList.For(session).Single(
            intention => intention.Id == HttpFlowIntentions.AddStartsWithAssertionId);

        var result = session.Apply(offer);
        var added = request.GetChildren(HttpFlowLanguage.AssertionsSlot)[^1];

        Assert.Equal(EditOutcome.Applied, result.Outcome);
        Assert.Equal(HttpFlowConceptKeys.Assertion, added.Concept.Key);
        Assert.Equal(HttpFlowLanguage.AssertionStartsWith, added.GetOrNull("type"));
        Assert.True(session.Undo());
        Assert.Equal(2, request.GetChildren(HttpFlowLanguage.AssertionsSlot).Count);
    }

    [Fact]
    public void RequestIntentionsAreAlsoAvailableFromAHeaderCell()
    {
        var model = HttpFlowLanguage.NewDemoModel();
        var root = model.Roots[0];
        var request = root.GetChildren(HttpFlowLanguage.RequestsSlot)[0];
        var header = request.GetChildren(HttpFlowLanguage.HeadersSlot)[0];
        using var session = new EditorSession(
            root,
            HttpFlowLanguage.CreateNotations(HttpFlowLanguage.Concepts));
        session.AddIntentions(HttpFlowLanguage.Intentions, IntentionSource.Language);
        SelectNode(session, header);

        Assert.Equal(6, IntentionList.For(session).Count);
    }

    private static void SelectNode(EditorSession session, Node node)
    {
        var place = CaretPlaces.Of(session.Tree).First(each => each.Address.Owner == node.Id);
        session.Select(Selection.At(CaretPosition.At(place, 0)));
    }
}
