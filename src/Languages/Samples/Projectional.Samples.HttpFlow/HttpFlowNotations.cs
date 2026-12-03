using Projectional.Language;

namespace Projectional.Samples.HttpFlow;

internal static class HttpFlowNotations
{
    internal static void AddTo(NotationRegistry notations)
    {
        ArgumentNullException.ThrowIfNull(notations);

        notations.Add(HttpFlowConceptKeys.ApiCollection, ed => ed.Sequence(
            ed.Line(ed.Keyword("API"), ed.Space, ed.Property("name")),
            ed.Indent(ed.Children(
                HttpFlowLanguage.RequestsSlot,
                "+ Request",
                stacked: true,
                gaps: ListGap.BetweenGroups))));

        notations.Add(HttpFlowConceptKeys.Request, ed => ed.Sequence(
            ed.Line(ed.Keyword("Request:"), ed.Space, ed.Property("name")),
            ed.Line(ed.Property(HttpFlowLanguage.MethodSlot), ed.Space, ed.Property("url")),
            ed.Indent(ed.Children(HttpFlowLanguage.HeadersSlot, "+ Header", stacked: true)),
            ed.ConditionalBlock(
                HttpFlowLanguage.MethodSlot,
                HttpFlowLanguage.MethodPost,
                ed.Line(ed.Keyword("Body JSON:"), ed.Space, ed.ChildInline(HttpFlowLanguage.BodySlot))),
            ed.ConditionalBlock(
                HttpFlowLanguage.MethodSlot,
                HttpFlowLanguage.MethodPut,
                ed.Line(ed.Keyword("Body JSON:"), ed.Space, ed.ChildInline(HttpFlowLanguage.BodySlot))),
            ed.ConditionalBlock(
                HttpFlowLanguage.MethodSlot,
                HttpFlowLanguage.MethodPatch,
                ed.Line(ed.Keyword("Body JSON:"), ed.Space, ed.ChildInline(HttpFlowLanguage.BodySlot))),
            ed.Indent(ed.Children(HttpFlowLanguage.AssertionsSlot, "+ Assertion", stacked: true)),
            ed.Indent(ed.Children(HttpFlowLanguage.ExportsSlot, "+ Store", stacked: true))));

        notations.Add(HttpFlowConceptKeys.TextHeader, ed => ed.Line(
            ed.Property("name"),
            ed.Punct(":"),
            ed.Space,
            ed.Property("value")));

        notations.Add(HttpFlowConceptKeys.VariableHeader, ed => ed.Line(
            ed.Property("name"),
            ed.Punct(":"),
            ed.Space,
            ed.Property("prefix"),
            ed.Punct("{"),
            ed.Reference(HttpFlowLanguage.VariableSlot),
            ed.Punct("}")));

        notations.Add(HttpFlowConceptKeys.JsonBody, ed => ed.Line(
            ed.Keyword("JSON"),
            ed.Space,
            ed.Property("value", emptyText: "{ ... }")));

        notations.Add(HttpFlowConceptKeys.Assertion, ed => ed.Line(
            ed.Conditional(
                "type",
                "Status",
                ed.Keyword("Status"),
                ed.Space,
                ed.Punct("=="),
                ed.Space,
                ed.Property("value", emptyText: "<code>")),
            ed.Conditional(
                "type",
                "Contains",
                ed.Keyword("Response contains"),
                ed.Space,
                ed.Property("value", emptyText: "<text>"))));

        notations.Add(HttpFlowConceptKeys.VariableExport, ed => ed.Line(
            ed.Keyword("Store:"),
            ed.Space,
            ed.Property("name"),
            ed.Space,
            ed.Punct("="),
            ed.Space,
            ed.Property("jsonPath")));
    }
}
