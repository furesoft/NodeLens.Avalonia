using Projectional.Core;
using Projectional.Editors;
using Projectional.Language;
using Projectional.Languages;
using Projectional.Persistence;
using Projectional.Semantics;
using Projectional.Structures;
using Projectional.TextGen;
using Projectional.Workbench;
using Xunit;
using Keys = Projectional.TextGen.TextGenConceptKeys;

namespace Projectional.Core.Tests;

/// <summary>Builds the httpyac generator of the HTTPFlow sample through the model API and proves it generates.</summary>
/// <remarks>
/// The generator is a model in <c>samples/declared-httpflow/generator/</c> rather than C# code (ADR 0014), so this file
/// is the code that reproduces it: delete the file and this test writes it again, and while it exists the two are
/// required to render the same text.
/// </remarks>
public sealed class HttpFlowGeneratorTests
{
    private static readonly (string Status, string Code)[] Statuses =
    [
        ("OK", "200"), ("Created", "201"), ("Accepted", "202"), ("No Content", "204"),
        ("Bad Request", "400"), ("Unauthorized", "401"), ("Forbidden", "403"), ("Not Found", "404"),
        ("Method Not Allowed", "405"), ("Conflict", "409"), ("Gone", "410"), ("Unprocessable Content", "422"),
        ("Too Many Requests", "429"), ("Internal Server Error", "500"), ("Not Implemented", "501"),
        ("Bad Gateway", "502"), ("Service Unavailable", "503"), ("Gateway Timeout", "504"),
    ];

    private static readonly (string Kind, string Label, string Test)[] Checks =
    [
        ("Contains", "Response contains", "response.body.includes(\""),
        ("Does not contain", "Response does not contain", "!response.body.includes(\""),
        ("Starts with", "Response starts with", "response.body.startsWith(\""),
        ("Ends with", "Response ends with", "response.body.endsWith(\""),
        ("Equals", "Response equals", "response.body === \""),
    ];

    private static readonly string[] BodyMethods = ["POST", "PUT", "PATCH"];

    [Fact]
    public void TheCheckedInHttpyacGeneratorRendersTheSampleModel()
    {
        var language = HttpFlowSample.Open();
        var generated = HttpFlowSample.Generate(language, HttpFlowSample.Demo(language), HttpFlowSample.Httpyac);

        Assert.StartsWith("# Customer API", generated, StringComparison.Ordinal);
        Assert.Contains("POST https://httpbin.org/anything/login", generated, StringComparison.Ordinal);
        Assert.Contains("Content-Type: application/json", generated, StringComparison.Ordinal);
        Assert.Contains("\"username\": \"projectional-demo\"", generated, StringComparison.Ordinal);
        Assert.Contains("client.assert(response.status === 200)", generated, StringComparison.Ordinal);
        Assert.Contains(
            "client.assert(response.body.includes(\"projectional-demo\"))",
            generated,
            StringComparison.Ordinal);
        Assert.Contains("Authorization: Bearer {{token}}", generated, StringComparison.Ordinal);
        Assert.Contains("@token = {{response.body.$.json.username}}", generated, StringComparison.Ordinal);
        Assert.Contains(
            "@token = {{response.body.$.json.username}}\n\n### GetCustomers",
            generated,
            StringComparison.Ordinal);
        Assert.Contains("GET https://httpbin.org/anything/customers", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void TheCheckedInBrunoGeneratorRendersTheSampleModel()
    {
        var language = HttpFlowSample.Open();
        var generated = HttpFlowSample.Generate(language, HttpFlowSample.Demo(language), HttpFlowSample.Bruno);

        Assert.StartsWith("opencollection: 1.0.0", generated, StringComparison.Ordinal);
        Assert.Contains("bundled: true", generated, StringComparison.Ordinal);
        Assert.Contains("items:", generated, StringComparison.Ordinal);
        Assert.Contains("- info:", generated, StringComparison.Ordinal);
        Assert.Contains("method: POST", generated, StringComparison.Ordinal);
        Assert.Contains("type: json", generated, StringComparison.Ordinal);
        Assert.Contains("headers:", generated, StringComparison.Ordinal);
        Assert.Contains("assertions:", generated, StringComparison.Ordinal);
        Assert.Contains("operator: eq", generated, StringComparison.Ordinal);
        Assert.Contains("value: \"200\"", generated, StringComparison.Ordinal);
        Assert.Contains("actions:", generated, StringComparison.Ordinal);
        Assert.Contains("phase: after-response", generated, StringComparison.Ordinal);
        Assert.Contains("method: jsonq", generated, StringComparison.Ordinal);
        Assert.Contains("{{token}}", generated, StringComparison.Ordinal);
    }

    [Fact]
    public void TheBuilderInThisFileRendersWhatTheCheckedInGeneratorsRender()
    {
        // Node ids are fresh on every build, so the two models can never be byte-equal; what has to agree is the text.
        // That is what makes the builder below the file's source of truth and a hand edit to it a red test.
        var language = HttpFlowSample.Open();
        var document = HttpFlowSample.Demo(language);

        foreach (var build in new Func<Model>[] { HttpyacFile, BrunoFile })
        {
            var built = Single(build(), language.Concepts);
            var expected = HttpFlowSample.Generate(language, document, built.Name);
            var actual = new Projectional.Semantics.Generator().Generate(document, built).Text;

            Assert.Equal(expected, actual);
        }
    }

    /// <summary>
    /// A generator is lowered against the language it generates for: its mappings name that language's concepts, so the
    /// vocabulary the structure model declares is what the lowering has to be handed, not the structure language itself.
    /// </summary>
    private static TextGenerator Single(Model model, ConceptRegistry concepts) =>
        TextGenLowering.CreateGenerators(model.Roots, concepts).Single();
    private static void Httpyac(Model model, Node generator)
    {
        var collection = Mapping(model, generator, "HTTPFlow.ApiCollection");

        Text(collection, "# ");
        Property(collection, "name");
        Line(collection);
        Line(collection);
        Children(collection, "requests", gapLines: 2);

        var request = Mapping(model, generator, "HTTPFlow.Request");

        Text(request, "### ");
        Property(request, "name");
        Line(request);
        Property(request, "method");
        Text(request, " ");
        Property(request, "url");

        Filled(request, "headers", body =>
        {
            Line(body);
            Children(body, "headers", gapLines: 1);
        });

        foreach (var method in BodyMethods)
        {
            Conditional(request, "method", method, body =>
            {
                Line(body);
                Line(body);
                Filled(body, "body", inner => Child(inner, "body"));
            });
        }

        Filled(request, "assertions", body =>
        {
            Line(body);
            Line(body);
            Children(body, "assertions", gapLines: 1);
        });

        Filled(request, "exports", body =>
        {
            Line(body);
            Line(body);
            Children(body, "exports", gapLines: 1);
        });

        var textHeader = Mapping(model, generator, "HTTPFlow.TextHeader");

        Property(textHeader, "name");
        Text(textHeader, ": ");
        Property(textHeader, "value");

        var variableHeader = Mapping(model, generator, "HTTPFlow.VariableHeader");

        Property(variableHeader, "name");
        Text(variableHeader, ": ");
        Property(variableHeader, "prefix");
        Text(variableHeader, "{{");
        Reference(variableHeader, "variable");
        Text(variableHeader, "}}");

        Property(Mapping(model, generator, "HTTPFlow.JsonBody"), "value");

        var assertion = Mapping(model, generator, "HTTPFlow.Assertion");

        Conditional(assertion, "type", "Status", body =>
        {
            Text(body, "{% client.test(\"Status ");
            Property(body, "status");
            Text(body, "\", function() { client.assert(response.status === ");
            Chain(body, 0);
            Text(body, "); }); %}");
        });

        foreach (var (kind, label, test) in Checks)
        {
            Conditional(assertion, "type", kind, body =>
            {
                Text(body, "{% client.test(\"" + label + "\", function() { client.assert(" + test);
                Property(body, "value");
                Text(body, "\")); }); %}");
            });
        }

        var export = Mapping(model, generator, "HTTPFlow.VariableExport");

        Text(export, "@");
        Property(export, "name");
        Text(export, " = {{response.body.");
        Property(export, "jsonPath");
        Text(export, "}}");
    }

    /// <summary>The httpyac generator, whose file holds one template per concept.</summary>
    private static Model HttpyacFile()
    {
        var model = TextGenLanguage.NewProject().NewModel("httpflow-text");
        var generator = model.NewNode(Keys.Generator);

        generator.Set(TextGenLanguage.NameSlot, "Httpyac");
        Httpyac(model, generator);

        return model;
    }

    /// <summary>The Bruno OpenCollection generator, whose file holds a collection with one item per request.</summary>
    private static Model BrunoFile()
    {
        var model = TextGenLanguage.NewProject().NewModel("httpflow-bruno");
        var generator = model.NewNode(Keys.Generator);

        generator.Set(TextGenLanguage.NameSlot, "Bruno OpenCollection");
        Bruno(model, generator);

        return model;
    }

    private static void Bruno(Model model, Node generator)
    {
        var collection = Mapping(model, generator, "HTTPFlow.ApiCollection");

        Text(collection, "opencollection: 1.0.0");
        Line(collection);
        Text(collection, "info:");
        Indent(collection, info =>
        {
            Line(info);
            YamlScalar(info, "name", "name");
            Line(info);
            Text(info, "type: collection");
            Line(info);
            Text(info, "seq: 1");
        });
        Line(collection);
        Text(collection, "bundled: true");
        Line(collection);
        Text(collection, "items:");
        Indent(collection, items =>
        {
            Line(items);
            Children(items, "requests", gapLines: 1);
        });

        var request = Mapping(model, generator, "HTTPFlow.Request");

        Text(request, "- info:");
        Indent(request, info =>
        {
            Indent(info, fields =>
            {
                Line(fields);
                YamlScalar(fields, "name", "name");
                Line(fields);
                Text(fields, "type: http");
                Line(fields);
                Text(fields, "seq: 1");
            });
        });
        Indent(request, http =>
        {
            Line(http);
            Text(http, "http:");
            Indent(http, fields =>
            {
                Line(fields);
                Text(fields, "method: ");
                Property(fields, "method");
                Line(fields);
                YamlScalar(fields, "url", "url");
                Filled(fields, "headers", headers =>
                {
                    Line(headers);
                    Text(headers, "headers:");
                    Indent(headers, entries =>
                    {
                        Line(entries);
                        Children(entries, "headers", gapLines: 1);
                    });
                });
                foreach (var method in BodyMethods)
                {
                    Conditional(fields, "method", method, body =>
                    {
                        Line(body);
                        Text(body, "body:");
                        Indent(body, json =>
                        {
                            Line(json);
                            Text(json, "type: json");
                            Line(json);
                            Text(json, "data: |-");
                            Indent(json, data =>
                            {
                                Line(data);
                                Filled(data, "body", inner => Child(inner, "body"));
                            });
                        });
                    });
                }
            });
            Runtime(http);
        });

        var textHeader = Mapping(model, generator, "HTTPFlow.TextHeader");

        Text(textHeader, "- name: |-");
        Indent(textHeader, name =>
        {
            Indent(name, key =>
            {
                Line(key);
                IndentedProperty(key, "name");
            });
            Line(name);
            Text(name, "value: |-");
            Indent(name, value =>
            {
                Line(value);
                IndentedProperty(value, "value");
            });
        });

        var variableHeader = Mapping(model, generator, "HTTPFlow.VariableHeader");

        Text(variableHeader, "- name: |-");
        Indent(variableHeader, name =>
        {
            Indent(name, key =>
            {
                Line(key);
                IndentedProperty(key, "name");
            });
            Line(name);
            Text(name, "value: |-");
            Indent(name, value =>
            {
                Line(value);
                Property(value, "prefix");
                Text(value, "{{");
                Reference(value, "variable");
                Text(value, "}}");
            });
        });

        IndentedProperty(Mapping(model, generator, "HTTPFlow.JsonBody"), "value");

        var assertion = Mapping(model, generator, "HTTPFlow.Assertion");

        Conditional(assertion, "type", "Status", body => StatusAssertion(body));

        foreach (var (kind, label, _) in Checks)
        {
            Conditional(assertion, "type", kind, body => TextAssertion(body, kind switch
            {
                "Contains" => "contains",
                "Does not contain" => "notContains",
                "Starts with" => "startsWith",
                "Ends with" => "endsWith",
                _ => "equals",
            }));
        }

        var export = Mapping(model, generator, "HTTPFlow.VariableExport");

        Text(export, "- type: set-variable");
        Indent(export, fields =>
        {
            Line(fields);
            Text(fields, "phase: after-response");
            Line(fields);
            YamlScalar(fields, "name", "name");
            Line(fields);
            Text(fields, "selector:");
            Indent(fields, selector =>
            {
                Line(selector);
                Text(selector, "method: jsonq");
                Line(selector);
                YamlScalar(selector, "value", "jsonPath");
            });
        });
    }

    /// <summary>Where a Bruno request keeps its assertions and the variables it exports, and neither when it has none.</summary>
    private static void Runtime(Node http)
    {
        Filled(
            http,
            "assertions",
            runtime =>
            {
                Line(runtime);
                Text(runtime, "runtime:");
                Indent(runtime, block =>
                {
                    Line(block);
                    Text(block, "assertions:");
                    Indent(block, entries =>
                    {
                        Line(entries);
                        Children(entries, "assertions", gapLines: 1);
                    });
                    Filled(block, "exports", actions => Actions(actions));
                });
            },
            otherwise => Filled(otherwise, "exports", actions =>
            {
                Line(actions);
                Text(actions, "runtime:");
                Indent(actions, block => Actions(block));
            }));
    }

    /// <summary>The <c>actions</c> key of a Bruno runtime, which sits beside <c>assertions</c> rather than under it.</summary>
    private static void Actions(Node block)
    {
        Line(block);
        Text(block, "actions:");
        Indent(block, entries =>
        {
            Line(entries);
            Children(entries, "exports", gapLines: 1);
        });
    }
    private static void StatusAssertion(Node body)
    {
        Text(body, "- expression: res.status");
        Indent(body, fields =>
        {
            Line(fields);
            Text(fields, "operator: eq");
            Line(fields);
            Text(fields, "value: \"");
            StatusCode(fields, "status", 0);
            Text(fields, "\"");
        });
    }

    private static void TextAssertion(Node body, string operatorName)
    {
        Text(body, "- expression: res.body");
        Indent(body, fields =>
        {
            Line(fields);
            Text(fields, "operator: " + operatorName);
            Line(fields);
            Text(fields, "value: |-");
            Indent(fields, value =>
            {
                Line(value);
                IndentedProperty(value, "value");
            });
        });
    }

    /// <summary>One conditional per status, each nesting the next into its otherwise template.</summary>
    private static void StatusCode(Node cells, string slot, int index)
    {
        var (status, code) = Statuses[index];
        var conditional = Conditional(cells, slot, status, body => Text(body, code));

        if (index + 1 < Statuses.Length)
        {
            StatusCode(Otherwise(conditional), slot, index + 1);
        }
    }
    /// <summary>One conditional per status, each nesting the next into its otherwise template.</summary>
    private static void Chain(Node cells, int index)
    {
        var (status, code) = Statuses[index];
        var conditional = Conditional(cells, "status", status, body => Text(body, code));

        if (index + 1 < Statuses.Length)
        {
            Chain(Otherwise(conditional), index + 1);
        }
    }

    private static Node Mapping(Model model, Node generator, string conceptKey)
    {
        var mapping = model.NewChild(generator, TextGenLanguage.MappingsSlot, Keys.Mapping);

        mapping.Set(TextGenLanguage.ConceptKeySlot, conceptKey);

        return mapping.Model.NewChild(mapping, TextGenLanguage.TemplateSlot, Keys.Template);
    }

    private static void Text(Node cells, string text) =>
        cells.Model.NewChild(cells, TextGenLanguage.PartsSlot, Keys.Text).Set(TextGenLanguage.TextSlot, text);

    private static void Property(Node cells, string slot) =>
        cells.Model.NewChild(cells, TextGenLanguage.PartsSlot, Keys.Property).Set(TextGenLanguage.ConceptKeySlot, slot);

    private static void Child(Node cells, string slot) =>
        cells.Model.NewChild(cells, TextGenLanguage.PartsSlot, Keys.Child).Set(TextGenLanguage.ConceptKeySlot, slot);

    private static void Reference(Node cells, string slot)
    {
        var part = cells.Model.NewChild(cells, TextGenLanguage.PartsSlot, Keys.Reference);

        part.Set(TextGenLanguage.ConceptKeySlot, slot);
        part.Set(TextGenLanguage.UnsetTextSlot, "<none>");
        part.Set(TextGenLanguage.UnresolvedTextSlot, "<unresolved>");
    }

    private static void IndentedProperty(Node cells, string slot) =>
        cells.Model.NewChild(cells, TextGenLanguage.PartsSlot, Keys.IndentedProperty).Set(TextGenLanguage.ConceptKeySlot, slot);

    private static void Indent(Node cells, Action<Node> body)
    {
        var part = cells.Model.NewChild(cells, TextGenLanguage.PartsSlot, Keys.Indent);

        body(part.Model.NewChild(part, TextGenLanguage.BodySlot, Keys.Template));
    }

    /// <summary>A block scalar whose one indented line is the named property, which is what a YAML value looks like.</summary>
    private static void YamlScalar(Node cells, string label, string slot)
    {
        Text(cells, label + ": |-");
        Indent(cells, value =>
        {
            Line(value);
            IndentedProperty(value, slot);
        });
    }

    private static void Line(Node cells) =>
        _ = cells.Model.NewChild(cells, TextGenLanguage.PartsSlot, Keys.Line);

    private static void Children(Node cells, string slot, int gapLines)
    {
        var part = cells.Model.NewChild(cells, TextGenLanguage.PartsSlot, Keys.Children);

        part.Set(TextGenLanguage.ConceptKeySlot, slot);

        if (gapLines == 0)
        {
            return;
        }

        var separator = part.Model.NewChild(part, TextGenLanguage.SeparatorSlot, Keys.Template);

        for (var index = 0; index < gapLines; index++)
        {
            Line(separator);
        }
    }

    private static void Filled(Node cells, string slot, Action<Node> body)
    {
        var part = cells.Model.NewChild(cells, TextGenLanguage.PartsSlot, Keys.WhenFilled);

        part.Set(TextGenLanguage.ConceptKeySlot, slot);
        body(part.Model.NewChild(part, TextGenLanguage.BodySlot, Keys.Template));
        _ = part.Model.NewChild(part, TextGenLanguage.OtherwiseSlot, Keys.Template);
    }

    private static void Filled(Node cells, string slot, Action<Node> body, Action<Node> otherwise)
    {
        var part = cells.Model.NewChild(cells, TextGenLanguage.PartsSlot, Keys.WhenFilled);

        part.Set(TextGenLanguage.ConceptKeySlot, slot);
        body(part.Model.NewChild(part, TextGenLanguage.BodySlot, Keys.Template));
        otherwise(part.Model.NewChild(part, TextGenLanguage.OtherwiseSlot, Keys.Template));
    }

    private static Node Conditional(Node cells, string slot, string value, Action<Node> body)
    {
        var part = cells.Model.NewChild(cells, TextGenLanguage.PartsSlot, Keys.Conditional);

        part.Set(TextGenLanguage.ConceptKeySlot, slot);
        part.Set(TextGenLanguage.ValueSlot, value);
        body(part.Model.NewChild(part, TextGenLanguage.BodySlot, Keys.Template));
        _ = part.Model.NewChild(part, TextGenLanguage.OtherwiseSlot, Keys.Template);

        return part;
    }

    private static Node Otherwise(Node conditional) => conditional.GetChildren(TextGenLanguage.OtherwiseSlot)[0];
}











