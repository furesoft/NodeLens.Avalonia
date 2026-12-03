using Projectional.Core;
using Projectional.Editing;
using Projectional.Languages;
using Projectional.Persistence;
using Projectional.Projection;
using Projectional.Semantics;
using Projectional.Workbench;
using Xunit;

namespace Projectional.Core.Tests;

/// <summary>
/// HTTPFlow as the sample project declares it: the notation draws the chain, the body is there only for the methods that
/// take one, the status is an enumeration with a phrase and a code, a header's name is one of the thirteen names the
/// language declares, and a header's variable resolves to an earlier request's export rather than to a later one.
/// </summary>
public sealed class HttpFlowLanguageTests
{
    [Fact]
    public void TheFolderProjectsTheDemoAsAChainOfRequests()
    {
        var language = HttpFlowSample.Open();
        var rendered = HttpFlowSample.Project(language, HttpFlowSample.Demo(language));

        Assert.Contains("Customer API", rendered, StringComparison.Ordinal);
        Assert.Contains("Request: Login", rendered, StringComparison.Ordinal);
        Assert.Contains("https://httpbin.org/anything/login", rendered, StringComparison.Ordinal);
        Assert.Contains("Content-Type: application/json", rendered, StringComparison.Ordinal);
        Assert.Contains("Body JSON:", rendered, StringComparison.Ordinal);
        Assert.Contains("Store: token = $.json.username", rendered, StringComparison.Ordinal);
        Assert.Contains("Status == OK", rendered, StringComparison.Ordinal);

        Assert.Contains("Request: GetCustomers", rendered, StringComparison.Ordinal);
        Assert.Contains("Authorization: Bearer {token}", rendered, StringComparison.Ordinal);

        // The chain is read top to bottom: each request opens its own row, and an empty line stands between two of them
        // because the notation stacks the list and declares a gap between its groups. Read line by line, since a list
        // drawn flat still contains every text above - it just puts the next request beside the last export.
        var lines = rendered.Replace("\r\n", "\n").Split('\n');
        var export = Array.FindIndex(lines, line => line.Contains("Store: token = $.json.username", StringComparison.Ordinal));
        var next = Array.FindIndex(lines, line => line.Contains("Request: GetCustomers", StringComparison.Ordinal));

        Assert.Equal("Store: token = $.json.username", lines[export].Trim());
        Assert.Equal("Request: GetCustomers", lines[next].Trim());
        Assert.Equal(export + 2, next);
        Assert.Equal(string.Empty, lines[export + 1].Trim());
    }

    [Fact]
    public void BodyIsOnlyProjectedAndGeneratedForMethodsThatAcceptIt()
    {
        var language = HttpFlowSample.Open();
        var document = HttpFlowSample.Demo(language);
        var request = HttpFlowSample.Request(document, "Login");

        foreach (var method in new[] { "POST", "PUT", "PATCH" })
        {
            HttpFlowSample.Set(request, "method", method);

            Assert.Contains("Body JSON:", HttpFlowSample.Project(language, document), StringComparison.Ordinal);
            Assert.Contains(
                "\"username\": \"projectional-demo\"",
                HttpFlowSample.Generate(language, document, HttpFlowSample.Httpyac),
                StringComparison.Ordinal);
        }

        foreach (var method in new[] { "GET", "DELETE", "QUERY" })
        {
            HttpFlowSample.Set(request, "method", method);

            Assert.DoesNotContain("Body JSON:", HttpFlowSample.Project(language, document), StringComparison.Ordinal);
            Assert.DoesNotContain(
                "\"username\": \"projectional-demo\"",
                HttpFlowSample.Generate(language, document, HttpFlowSample.Httpyac),
                StringComparison.Ordinal);
        }

        // The property is declared over six symbols, so a seventh is refused by the model rather than by a handler.
        Assert.Throws<ModelInvariantException>(() => HttpFlowSample.Set(request, "method", "TRACE"));
    }

    [Fact]
    public void HttpStatusIsDisplayedAsTextAndGeneratesItsNumericCode()
    {
        var language = HttpFlowSample.Open();
        var document = HttpFlowSample.Demo(language);
        var request = HttpFlowSample.Request(document, "Login");
        var status = request.GetChildren("assertions").First(assertion => assertion.GetOrNull("type") == "Status");

        HttpFlowSample.Set(status, "status", "Created");

        Assert.Contains("Status == Created", HttpFlowSample.Project(language, document), StringComparison.Ordinal);
        Assert.Contains(
            "client.assert(response.status === 201)",
            HttpFlowSample.Generate(language, document, HttpFlowSample.Httpyac),
            StringComparison.Ordinal);
        Assert.Contains(
            "value: \"201\"",
            HttpFlowSample.Generate(language, document, HttpFlowSample.Bruno),
            StringComparison.Ordinal);

        // One spelling of the fact, so a code with no phrase is not a status a document may hold.
        Assert.Throws<ModelInvariantException>(() => HttpFlowSample.Set(status, "status", "299"));
    }

    [Fact]
    public void AHeaderNameIsAnEnumerationSoCompletionOffersIt()
    {
        var language = HttpFlowSample.Open();

        // The type is declared, not suggested by an editor: `name` of a header names the enumeration, and the
        // enumeration is what completion reads - which is why a header can never be a name nobody declares.
        var declared = Assert.IsType<PropertySlot>(language.Concepts.Get("HTTPFlow.TextHeader").FindProperty("name"));

        Assert.Equal(13, declared.Type.Symbols.Count);
        Assert.Contains("Content-Type", declared.Type.Symbols);
        Assert.Contains("Authorization", declared.Type.Symbols);

        // The property is a cell of the projection, so the list is asked of what the notation drew rather than of a cell
        // this test made up: declaration, notation and completion are one chain, and a broken link is a red test.
        var header = HttpFlowSample.Request(HttpFlowSample.Demo(language), "Login").GetChildren("headers")[0];

        using var session = new EditorSession(header, language.Notations);

        var cell = Assert.IsType<PropertyCell>(
            CaretPlaces.Of(session.Tree).First(each => each.Cell is PropertyCell { Slot: "name" }).Cell);

        var offered = CompletionSource.Values(cell);

        Assert.NotNull(offered);

        var labels = offered.Items.Select(item => item.Label).ToArray();

        Assert.Equal(13, labels.Length);
        Assert.Contains("Accept-Language", labels);
        Assert.Contains("Authorization", labels);
        Assert.Contains("Idempotency-Key", labels);

        // The value the header holds is what the list stands on, so accepting it again keeps the document as it is.
        Assert.Equal("Content-Type", offered.Selected?.Label);
    }

    [Fact]
    public void AVariableOfAHeaderResolvesToAnEarlierExportAndScopeOffersNoFutureValue()
    {
        var language = HttpFlowSample.Open();
        var document = HttpFlowSample.Demo(language);
        var requests = document.GetChildren("requests");
        var login = HttpFlowSample.Request(document, "Login");
        var customers = HttpFlowSample.Request(document, "GetCustomers");
        var token = login.GetChildren("exports")[0];
        var authorization = customers.GetChildren("headers")[0];

        HttpFlowSample.Add(
            customers,
            "exports",
            "HTTPFlow.VariableExport",
            ("name", "futureToken"),
            ("jsonPath", "$.later"));

        var scopes = WorkbenchLanguage.ScopesOf(language);
        var scope = scopes.ScopeOf(authorization, "variable");

        // The reference is a model reference, not a string: it points at the export node of the request before it.
        Assert.Same(token, authorization.GetReferenceTarget("variable"));

        // And the scope says why: only the runs that ended earlier are in it, which is what makes a chain a chain.
        Assert.Contains(scope.Entries, entry => entry.Name == "token" && entry.Node == token.Id);
        Assert.DoesNotContain(scope.Entries, entry => entry.Name == "futureToken");
        Assert.Equal(token.Id, scope.Resolve("token").Entry.Node);
        Assert.Equal(ScopeResolutionKind.Missing, scope.Resolve("futureToken").Kind);
        Assert.Equal(2, requests.Count);
    }
}



