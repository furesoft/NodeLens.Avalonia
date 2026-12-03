using Projectional.Core;
using Projectional.Projection;
using Projectional.Samples.HttpFlow;
using Projectional.Semantics;
using Projectional.Workbench;
using Xunit;

namespace Projectional.Core.Tests;

public sealed class HttpFlowLanguageTests
{
    [Fact]
    public void DemoProjectsAsStructuredRequestsAndGeneratesHttpyac()
    {
        var model = HttpFlowLanguage.NewDemoModel();
        var shell = new WorkbenchLanguage();

        Assert.True(shell.Concepts.TryGet(HttpFlowConceptKeys.ApiCollection, out _));
        Assert.NotNull(shell.Find(HttpFlowLanguage.Name));
        Assert.Contains(HttpFlowLanguage.Name, WorkbenchLanguage.Shipped.Select(language => language.Name));
        Assert.Same(HttpFlowLanguage.Generators, WorkbenchLanguage.GeneratorsFor(model));

        var projection = LayoutSnapshot.Render(model.Roots[0], shell.Notations, width: 240);

        Assert.Contains("Request: Login", projection, StringComparison.Ordinal);
        Assert.Contains("Body JSON:", projection, StringComparison.Ordinal);
        Assert.Contains("Authorization", projection, StringComparison.Ordinal);
        Assert.Contains("{token}", projection, StringComparison.Ordinal);
        Assert.Contains("Store: token", projection, StringComparison.Ordinal);
        Assert.Contains("Response contains projectional-demo", projection, StringComparison.Ordinal);

        var export = projection.IndexOf("Store: token = $.json.username", StringComparison.Ordinal);
        var nextRequest = projection.IndexOf("Request: GetCustomers", StringComparison.Ordinal);

        Assert.True(export >= 0);
        Assert.True(nextRequest > export);
        Assert.Contains("\n\n", projection[export..nextRequest], StringComparison.Ordinal);

        var generated = new Generator().Generate(model.Roots[0], HttpFlowTextGenerators.Httpyac).Text;

        Assert.Contains("POST https://httpbin.org/anything/login", generated, StringComparison.Ordinal);
        Assert.Contains("Content-Type: application/json", generated, StringComparison.Ordinal);
        Assert.Contains("\"username\": \"projectional-demo\"", generated, StringComparison.Ordinal);
        Assert.Contains("client.assert(response.status === 200)", generated, StringComparison.Ordinal);
        Assert.Contains("response.body.includes(\"projectional-demo\")", generated, StringComparison.Ordinal);
        Assert.Contains("response.body.includes(\"customers\")", generated, StringComparison.Ordinal);
        Assert.Contains("Authorization: Bearer {{token}}", generated, StringComparison.Ordinal);
        Assert.Contains("@token = {{response.body.$.json.username}}", generated, StringComparison.Ordinal);
        Assert.Contains("@token = {{response.body.$.json.username}}\n\n### GetCustomers", generated, StringComparison.Ordinal);
        Assert.Contains("GET https://httpbin.org/anything/customers", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void BodyIsOnlyProjectedAndGeneratedForMethodsThatAcceptIt()
    {
        var model = HttpFlowLanguage.NewDemoModel();
        var shell = new WorkbenchLanguage();
        var request = model.Roots[0].GetChildren(HttpFlowLanguage.RequestsSlot)[0];

        foreach (var method in new[] { "POST", "PUT", "PATCH" })
        {
            SetMethod(model, request, method);

            var projection = LayoutSnapshot.Render(model.Roots[0], shell.Notations, width: 240);
            var generated = new Generator().Generate(model.Roots[0], HttpFlowTextGenerators.Httpyac).Text;

            Assert.Contains("Body JSON:", projection, StringComparison.Ordinal);
            Assert.Contains("\"username\": \"projectional-demo\"", generated, StringComparison.Ordinal);
        }

        foreach (var method in new[] { "GET", "DELETE", "QUERY" })
        {
            SetMethod(model, request, method);

            var projection = LayoutSnapshot.Render(model.Roots[0], shell.Notations, width: 240);
            var generated = new Generator().Generate(model.Roots[0], HttpFlowTextGenerators.Httpyac).Text;

            Assert.DoesNotContain("Body JSON:", projection, StringComparison.Ordinal);
            Assert.DoesNotContain("\"username\": \"projectional-demo\"", generated, StringComparison.Ordinal);
        }

        Assert.Throws<ModelInvariantException>(() => request.Set(HttpFlowLanguage.MethodSlot, "TRACE"));
    }

    [Fact]
    public void VariableReferencesResolveToAnEarlierExportAndScopeOffersNoFutureValues()
    {
        var model = HttpFlowLanguage.NewDemoModel();
        var collection = model.Roots[0];
        var requests = collection.GetChildren(HttpFlowLanguage.RequestsSlot);
        var login = requests[0];
        var customers = requests[1];
        var token = login.GetChildren(HttpFlowLanguage.ExportsSlot)[0];
        var authorization = customers.GetChildren(HttpFlowLanguage.HeadersSlot)[0];
        var future = model.NewChild(customers, HttpFlowLanguage.ExportsSlot, HttpFlowConceptKeys.VariableExport);
        future.Set("name", "futureToken");

        var scope = HttpFlowLanguage.Scopes.ScopeOf(authorization, HttpFlowLanguage.VariableSlot);

        Assert.Same(token, authorization.GetReferenceTarget(HttpFlowLanguage.VariableSlot));
        Assert.Contains(scope.Entries, entry => entry.Name == "token" && entry.Node == token.Id);
        Assert.DoesNotContain(scope.Entries, entry => entry.Name == "futureToken");
        Assert.Equal(token.Id, scope.Resolve("token").Entry.Node);
        Assert.Equal(ScopeResolutionKind.Missing, scope.Resolve("futureToken").Kind);
    }

    private static void SetMethod(Model model, Node request, string method)
    {
        using var transaction = model.BeginTransaction();
        request.Set(HttpFlowLanguage.MethodSlot, method);
        transaction.Complete();
    }
}
