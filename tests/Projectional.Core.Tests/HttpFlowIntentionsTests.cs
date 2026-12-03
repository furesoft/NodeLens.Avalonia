using Projectional.Core;
using Projectional.Editing;
using Projectional.Languages;
using Projectional.Projection;
using Xunit;

namespace Projectional.Core.Tests;

/// <summary>
/// The intentions the HTTPFlow folder declares: one per assertion kind, offered in a request and in a header inside it,
/// each appending an assertion of its kind in the one edit it is - so a wrong pick is undone the same way.
/// </summary>
public sealed class HttpFlowIntentionsTests
{
    private static readonly string[] Labels =
    [
        "Add status assertion",
        "Add contains assertion",
        "Add does not contain assertion",
        "Add starts with assertion",
        "Add ends with assertion",
        "Add equals assertion",
    ];

    [Fact]
    public void ARequestIsOfferedOneIntentionPerAssertionKind()
    {
        var language = HttpFlowSample.Open();
        var request = HttpFlowSample.Request(HttpFlowSample.Demo(language), "Login");

        using var session = Session(language, request, request);

        Assert.Equal(Labels.Order(), IntentionList.For(session).Select(offer => offer.Label).Order());
    }

    [Fact]
    public void AHeaderInsideARequestIsOfferedTheSameIntentions()
    {
        var language = HttpFlowSample.Open();
        var request = HttpFlowSample.Request(HttpFlowSample.Demo(language), "Login");
        var header = request.GetChildren("headers")[0];

        // The rules name the request, and a caret in one of its headers is still a caret in it.
        using var session = Session(language, request, header);

        Assert.Equal(Labels.Order(), IntentionList.For(session).Select(offer => offer.Label).Order());
    }

    [Fact]
    public void AnIntentionAppendsAnAssertionOfItsKindAsOneUndoStep()
    {
        var language = HttpFlowSample.Open();
        var request = HttpFlowSample.Request(HttpFlowSample.Demo(language), "Login");
        var before = request.GetChildren("assertions").Select(assertion => assertion.Id).ToArray();

        using var session = Session(language, request, request);

        var offer = IntentionList.For(session).Single(intention => intention.Label == "Add starts with assertion");
        var result = session.Apply(offer);
        var assertions = request.GetChildren("assertions");

        // Appended after the two the request already holds, which the old empty-slot insertion refused outright.
        Assert.Equal(EditOutcome.Applied, result.Outcome);
        Assert.Equal(before, assertions.Take(before.Length).Select(assertion => assertion.Id));
        Assert.Equal(before.Length + 1, assertions.Count);
        Assert.Equal("HTTPFlow.Assertion", assertions[^1].Concept.Key);
        Assert.Equal("Starts with", assertions[^1].GetOrNull("type"));

        // The kind travels with the insertion rather than following it, so one undo takes both away.
        Assert.True(session.Undo());
        Assert.Equal(before, request.GetChildren("assertions").Select(assertion => assertion.Id));
    }

    [Fact]
    public void ARequestWithoutAssertionsGetsItsFirstOne()
    {
        var language = HttpFlowSample.Open();
        var request = HttpFlowSample.Request(HttpFlowSample.Demo(language), "Login");

        using (var transaction = request.Model.BeginTransaction())
        {
            foreach (var assertion in request.GetChildren("assertions").ToArray())
            {
                request.RemoveChild("assertions", assertion);
            }

            transaction.Complete();
        }

        using var session = Session(language, request, request);

        var offer = IntentionList.For(session).Single(intention => intention.Label == "Add status assertion");

        Assert.Equal(EditOutcome.Applied, session.Apply(offer).Outcome);
        Assert.Equal("Status", Assert.Single(request.GetChildren("assertions")).GetOrNull("type"));
    }

    /// <summary>A session over <paramref name="root"/> with the language's intentions and the caret in <paramref name="at"/>.</summary>
    private static EditorSession Session(LanguageProject language, Node root, Node at)
    {
        var session = new EditorSession(root, language.Notations);

        session.AddIntentions(language.Intentions, IntentionSource.Language);

        var place = CaretPlaces.Of(session.Tree).First(each => each.Address.Owner == at.Id);

        session.Select(Selection.At(CaretPosition.At(place, 0)));

        return session;
    }
}
