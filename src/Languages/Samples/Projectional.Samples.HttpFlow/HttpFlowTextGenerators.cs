using Projectional.Language;

namespace Projectional.Samples.HttpFlow;

public static class HttpFlowTextGenerators
{
    public const string HttpyacName = "httpyac";
    public const string BrunoName = "Bruno OpenCollection";

    private static readonly TextTemplate BodyTemplate = TextTemplate.Of(
        new WhenFilledPart(
            HttpFlowLanguage.BodySlot,
            TextTemplate.Of(
                LineBreakPart.Instance,
                LineBreakPart.Instance,
                new ChildPart(HttpFlowLanguage.BodySlot))));

    private static readonly TextTemplate HttpyacStatusAssertion = TextTemplate.Of(
        new TextPart("{% client.test(\"Status "),
        new PropertyPart(HttpFlowLanguage.StatusSlot),
        new TextPart("\", function() { client.assert(response.status === "),
        StatusCodePart(HttpFlowLanguage.StatusSlot),
        new TextPart("); }); %}"));

    private static readonly TextTemplate HttpyacContainsAssertion = HttpyacBodyAssertion(
        "Response contains",
        "response.body.includes(\"",
        "\")");

    private static readonly TextTemplate HttpyacNotContainsAssertion = HttpyacBodyAssertion(
        "Response does not contain",
        "!response.body.includes(\"",
        "\")");

    private static readonly TextTemplate HttpyacStartsWithAssertion = HttpyacBodyAssertion(
        "Response starts with",
        "response.body.startsWith(\"",
        "\")");

    private static readonly TextTemplate HttpyacEndsWithAssertion = HttpyacBodyAssertion(
        "Response ends with",
        "response.body.endsWith(\"",
        "\")");

    private static readonly TextTemplate HttpyacEqualsAssertion = HttpyacBodyAssertion(
        "Response equals",
        "response.body === \"",
        "\"");

    private static readonly TextTemplate BrunoRuntimeWithAssertions = TextTemplate.Of(
        new TextPart("runtime:"),
        new IndentPart(TextTemplate.Of(
            LineBreakPart.Instance,
            new TextPart("assertions:"),
            new IndentPart(TextTemplate.Of(
                LineBreakPart.Instance,
                new ChildrenPart(HttpFlowLanguage.AssertionsSlot, TextTemplate.Of(LineBreakPart.Instance)))),
            new WhenFilledPart(
                HttpFlowLanguage.ExportsSlot,
                TextTemplate.Of(
                    LineBreakPart.Instance,
                    new TextPart("actions:"),
                    new IndentPart(TextTemplate.Of(
                        LineBreakPart.Instance,
                        new ChildrenPart(HttpFlowLanguage.ExportsSlot, TextTemplate.Of(LineBreakPart.Instance)))))))));

    private static readonly TextTemplate BrunoRuntimeWithExports = TextTemplate.Of(
        new TextPart("runtime:"),
        new IndentPart(TextTemplate.Of(
            LineBreakPart.Instance,
            new TextPart("actions:"),
            new IndentPart(TextTemplate.Of(
                LineBreakPart.Instance,
                new ChildrenPart(HttpFlowLanguage.ExportsSlot, TextTemplate.Of(LineBreakPart.Instance)))))));

    private static readonly TextTemplate BrunoBody = TextTemplate.Of(
        new WhenFilledPart(
            HttpFlowLanguage.BodySlot,
            TextTemplate.Of(
                LineBreakPart.Instance,
                new TextPart("body:"),
                new IndentPart(TextTemplate.Of(
                    LineBreakPart.Instance,
                    new TextPart("type: json"),
                    LineBreakPart.Instance,
                    new TextPart("data: |-"),
                    new IndentPart(TextTemplate.Of(
                        LineBreakPart.Instance,
                        new ChildPart(HttpFlowLanguage.BodySlot))))))));

    private static readonly TextTemplate BrunoSelector = TextTemplate.Of(
        new TextPart("selector:"),
        new IndentPart(Concat(
            TextTemplate.Of(LineBreakPart.Instance, new TextPart("method: jsonq"), LineBreakPart.Instance),
            YamlScalar("value", "jsonPath"))));

    private static readonly TextTemplate BrunoVariableExportFields = Concat(
        TextTemplate.Of(new TextPart("phase: after-response"), LineBreakPart.Instance),
        YamlScalar("name", "name"),
        TextTemplate.Of(LineBreakPart.Instance),
        BrunoSelector);

    private static readonly TextTemplate BrunoVariableExport = TextTemplate.Of(
        new TextPart("- type: set-variable"),
        new IndentPart(Concat(TextTemplate.Of(LineBreakPart.Instance), BrunoVariableExportFields)));

    private static readonly TextTemplate BrunoHeaders = TextTemplate.Of(
        LineBreakPart.Instance,
        new TextPart("headers:"),
        new IndentPart(TextTemplate.Of(
            LineBreakPart.Instance,
            new ChildrenPart(
                HttpFlowLanguage.HeadersSlot,
                TextTemplate.Of(LineBreakPart.Instance)))));

    private static readonly TextTemplate BrunoHttp = Concat(
        TextTemplate.Of(
            LineBreakPart.Instance,
            new TextPart("method: "),
            new PropertyPart(HttpFlowLanguage.MethodSlot),
            LineBreakPart.Instance),
        YamlScalar("url", "url"),
        TextTemplate.Of(
            new ConditionalPart(HttpFlowLanguage.MethodSlot, HttpFlowLanguage.MethodPost, BrunoBody),
            new ConditionalPart(HttpFlowLanguage.MethodSlot, HttpFlowLanguage.MethodPut, BrunoBody),
            new ConditionalPart(HttpFlowLanguage.MethodSlot, HttpFlowLanguage.MethodPatch, BrunoBody),
            new WhenFilledPart(HttpFlowLanguage.HeadersSlot, BrunoHeaders)));

    private static readonly TemplatePart BrunoRuntime = new WhenFilledPart(
        HttpFlowLanguage.AssertionsSlot,
        Concat(TextTemplate.Of(LineBreakPart.Instance), BrunoRuntimeWithAssertions),
        TextTemplate.Of(new WhenFilledPart(
            HttpFlowLanguage.ExportsSlot,
            Concat(TextTemplate.Of(LineBreakPart.Instance), BrunoRuntimeWithExports))));

    private static readonly TextTemplate BrunoTextHeader = TextTemplate.Of(
        new TextPart("- name: |-"),
        new IndentPart(TextTemplate.Of(
            new IndentPart(TextTemplate.Of(LineBreakPart.Instance, new IndentedPropertyPart("name"))),
            LineBreakPart.Instance,
            new TextPart("value: |-"),
            new IndentPart(TextTemplate.Of(LineBreakPart.Instance, new IndentedPropertyPart("value"))))));

    private static readonly TextTemplate BrunoVariableHeader = TextTemplate.Of(
        new TextPart("- name: |-"),
        new IndentPart(TextTemplate.Of(
            new IndentPart(TextTemplate.Of(LineBreakPart.Instance, new IndentedPropertyPart("name"))),
            LineBreakPart.Instance,
            new TextPart("value: |-"),
            new IndentPart(TextTemplate.Of(
                LineBreakPart.Instance,
                new PropertyPart("prefix"),
                new TextPart("{{"),
                new ReferencePart(HttpFlowLanguage.VariableSlot),
                new TextPart("}}"))))));

    private static readonly TextTemplate BrunoRequest = TextTemplate.Of(
        new TextPart("- info:"),
        new IndentPart(TextTemplate.Of(new IndentPart(Concat(
            TextTemplate.Of(LineBreakPart.Instance),
            YamlScalar("name", "name"),
            TextTemplate.Of(
                LineBreakPart.Instance,
                new TextPart("type: http"),
                LineBreakPart.Instance,
                new TextPart("seq: 1")))))),
        new IndentPart(Concat(
            TextTemplate.Of(
                LineBreakPart.Instance,
                new TextPart("http:"),
                new IndentPart(BrunoHttp)),
            TextTemplate.Of(BrunoRuntime))));

    public static TextGenerator Httpyac { get; } = new(
        HttpyacName,
        TemplateRegistry.Empty
            .Add(
                HttpFlowConceptKeys.ApiCollection,
                TextTemplate.Of(new ChildrenPart(
                    HttpFlowLanguage.RequestsSlot,
                    TextTemplate.Of(LineBreakPart.Instance),
                    gaps: ListGap.BetweenGroups)))
            .Add(
                HttpFlowConceptKeys.Request,
                TextTemplate.Of(
                    new TextPart("### "),
                    new PropertyPart("name"),
                    LineBreakPart.Instance,
                    new PropertyPart(HttpFlowLanguage.MethodSlot),
                    new TextPart(" "),
                    new PropertyPart("url"),
                    new WhenFilledPart(
                        HttpFlowLanguage.HeadersSlot,
                        TextTemplate.Of(
                            LineBreakPart.Instance,
                            new ChildrenPart(HttpFlowLanguage.HeadersSlot, TextTemplate.Of(LineBreakPart.Instance)))),
                    new ConditionalPart(HttpFlowLanguage.MethodSlot, HttpFlowLanguage.MethodPost, BodyTemplate),
                    new ConditionalPart(HttpFlowLanguage.MethodSlot, HttpFlowLanguage.MethodPut, BodyTemplate),
                    new ConditionalPart(HttpFlowLanguage.MethodSlot, HttpFlowLanguage.MethodPatch, BodyTemplate),
                    new WhenFilledPart(
                        HttpFlowLanguage.AssertionsSlot,
                        TextTemplate.Of(
                            LineBreakPart.Instance,
                            LineBreakPart.Instance,
                            new ChildrenPart(HttpFlowLanguage.AssertionsSlot, TextTemplate.Of(LineBreakPart.Instance)))),
                    new WhenFilledPart(
                        HttpFlowLanguage.ExportsSlot,
                        TextTemplate.Of(
                            LineBreakPart.Instance,
                            LineBreakPart.Instance,
                            new ChildrenPart(HttpFlowLanguage.ExportsSlot, TextTemplate.Of(LineBreakPart.Instance))))))
            .Add(
                HttpFlowConceptKeys.TextHeader,
                TextTemplate.Of(
                    new PropertyPart("name"),
                    new TextPart(": "),
                    new PropertyPart("value")))
            .Add(
                HttpFlowConceptKeys.VariableHeader,
                TextTemplate.Of(
                    new PropertyPart("name"),
                    new TextPart(": "),
                    new PropertyPart("prefix"),
                    new TextPart("{{"),
                    new ReferencePart(HttpFlowLanguage.VariableSlot),
                    new TextPart("}}")))
            .Add(
                HttpFlowConceptKeys.JsonBody,
                TextTemplate.Of(new PropertyPart("value")))
            .Add(
                HttpFlowConceptKeys.Assertion,
                AssertionTemplates(
                    HttpyacStatusAssertion,
                    HttpyacContainsAssertion,
                    HttpyacNotContainsAssertion,
                    HttpyacStartsWithAssertion,
                    HttpyacEndsWithAssertion,
                    HttpyacEqualsAssertion))
            .Add(
                HttpFlowConceptKeys.VariableExport,
                TextTemplate.Of(
                    new TextPart("@"),
                    new PropertyPart("name"),
                    new TextPart(" = {{response.body."),
                    new PropertyPart("jsonPath"),
                    new TextPart("}}"))));

    public static TextGenerator Bruno { get; } = new(
        BrunoName,
        TemplateRegistry.Empty
            .Add(
                HttpFlowConceptKeys.ApiCollection,
                TextTemplate.Of(
                    new TextPart("opencollection: 1.0.0"),
                    LineBreakPart.Instance,
                    new TextPart("info:"),
                    new IndentPart(Concat(
                        TextTemplate.Of(LineBreakPart.Instance),
                        YamlScalar("name", "name"),
                        TextTemplate.Of(
                            LineBreakPart.Instance,
                            new TextPart("type: collection"),
                            LineBreakPart.Instance,
                            new TextPart("seq: 1")))),
                    LineBreakPart.Instance,
                    new TextPart("bundled: true"),
                    LineBreakPart.Instance,
                    new TextPart("items:"),
                    new IndentPart(TextTemplate.Of(
                        LineBreakPart.Instance,
                        new ChildrenPart(HttpFlowLanguage.RequestsSlot, TextTemplate.Of(LineBreakPart.Instance))))))
            .Add(
                HttpFlowConceptKeys.Request,
                BrunoRequest)
            .Add(
                HttpFlowConceptKeys.TextHeader,
                BrunoTextHeader)
            .Add(
                HttpFlowConceptKeys.VariableHeader,
                BrunoVariableHeader)
            .Add(
                HttpFlowConceptKeys.Assertion,
                BrunoAssertionTemplates())
            .Add(
                HttpFlowConceptKeys.JsonBody,
                TextTemplate.Of(new IndentedPropertyPart("value")))
            .Add(
                HttpFlowConceptKeys.VariableExport,
                BrunoVariableExport));

    public static IReadOnlyList<TextGenerator> All { get; } = [Httpyac, Bruno];

    private static TextTemplate AssertionTemplates(params ReadOnlySpan<TextTemplate> templates)
    {
        var assertionTypes = new[]
        {
            HttpFlowLanguage.AssertionStatus,
            HttpFlowLanguage.AssertionContains,
            HttpFlowLanguage.AssertionNotContains,
            HttpFlowLanguage.AssertionStartsWith,
            HttpFlowLanguage.AssertionEndsWith,
            HttpFlowLanguage.AssertionEquals,
        };

        if (templates.Length != assertionTypes.Length)
        {
            throw new ArgumentException(
                $"There are {templates.Length} assertion templates for {assertionTypes.Length} assertion types.",
                nameof(templates));
        }

        TemplatePart[] parts = new TemplatePart[assertionTypes.Length];
        for (var index = 0; index < assertionTypes.Length; index++)
        {
            parts[index] = new ConditionalPart("type", assertionTypes[index], templates[index]);
        }

        return new TextTemplate(parts);
    }

    private static TextTemplate BrunoAssertionTemplates() =>
        AssertionTemplates(
            TextTemplate.Of(
                new TextPart("- expression: res.status"),
                new IndentPart(TextTemplate.Of(
                    LineBreakPart.Instance,
                    new TextPart("operator: eq"),
                    LineBreakPart.Instance,
                    new TextPart("value: \""),
                    StatusCodePart(HttpFlowLanguage.StatusSlot),
                    new TextPart("\"")))),
            BrunoTextAssertion("contains"),
            BrunoTextAssertion("notContains"),
            BrunoTextAssertion("startsWith"),
            BrunoTextAssertion("endsWith"),
            BrunoTextAssertion("equals"));

    private static TextTemplate BrunoTextAssertion(string operatorName) =>
        TextTemplate.Of(
            new TextPart("- expression: res.body"),
            new IndentPart(TextTemplate.Of(
                LineBreakPart.Instance,
                new TextPart($"operator: {operatorName}"),
                LineBreakPart.Instance,
                new TextPart("value: |-"),
                new IndentPart(TextTemplate.Of(
                    LineBreakPart.Instance,
                    new IndentedPropertyPart("value"))))));

    private static TextTemplate HttpyacBodyAssertion(string label, string expressionPrefix, string expressionSuffix) =>
        TextTemplate.Of(
            new TextPart($"{{% client.test(\"{label}\", function() {{ client.assert({expressionPrefix}"),
            new PropertyPart("value"),
            new TextPart($"{expressionSuffix}); }}); %}}"));

    private static TemplatePart StatusCodePart(string slot)
    {
        var fallback = TextTemplate.Empty;
        for (var index = HttpFlowLanguage.HttpStatusCodes.Count - 1; index >= 0; index--)
        {
            var status = HttpFlowLanguage.HttpStatusCodes[index];
            fallback = TextTemplate.Of(new ConditionalPart(
                slot,
                status.Text,
                TextTemplate.Of(new TextPart(status.Code)),
                fallback));
        }

        return fallback.Parts[0];
    }

    private static TextTemplate Concat(params ReadOnlySpan<TextTemplate> templates)
    {
        var parts = new List<TemplatePart>();
        foreach (var template in templates)
        {
            parts.AddRange(template.Parts);
        }

        return new TextTemplate(parts);
    }

    private static TextTemplate YamlScalar(string key, string property) =>
        TextTemplate.Of(
            new TextPart($"{key}: |-"),
            new IndentPart(TextTemplate.Of(
                LineBreakPart.Instance,
                new IndentedPropertyPart(property))));
}
