using Projectional.Language;

namespace Projectional.Samples.HttpFlow;

public static class HttpFlowTextGenerators
{
    public const string HttpyacName = "httpyac";

    private static readonly TextTemplate BodyTemplate = TextTemplate.Of(
        new WhenFilledPart(
            HttpFlowLanguage.BodySlot,
            TextTemplate.Of(
                LineBreakPart.Instance,
                LineBreakPart.Instance,
                new ChildPart(HttpFlowLanguage.BodySlot))));

    private static readonly TextTemplate StatusAssertion = TextTemplate.Of(
        new TextPart("{% client.test(\"Status "),
        new PropertyPart("value"),
        new TextPart("\", function() { client.assert(response.status === "),
        new PropertyPart("value"),
        new TextPart("); }); %}"));

    private static readonly TextTemplate ContainsAssertion = TextTemplate.Of(
        new TextPart("{% client.test(\"Response contains\", function() { client.assert(response.body.includes(\""),
        new PropertyPart("value"),
        new TextPart("\")); }); %}"));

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
                TextTemplate.Of(
                    new ConditionalPart("type", "Status", StatusAssertion),
                    new ConditionalPart("type", "Contains", ContainsAssertion)))
            .Add(
                HttpFlowConceptKeys.VariableExport,
                TextTemplate.Of(
                    new TextPart("@"),
                    new PropertyPart("name"),
                    new TextPart(" = {{response.body."),
                    new PropertyPart("jsonPath"),
                    new TextPart("}}"))));

    public static IReadOnlyList<TextGenerator> All { get; } = [Httpyac];
}
