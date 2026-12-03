using Projectional.Core;
using Projectional.Editing;
using Projectional.Language;
using Projectional.Semantics;
using Projectional.Samples.HttpFlow.Intentions;

namespace Projectional.Samples.HttpFlow;

public static class HttpFlowLanguage
{
    public const string Name = "HTTPFlow";

    public const string RequestsSlot = "requests";
    public const string HeadersSlot = "headers";
    public const string BodySlot = "body";
    public const string AssertionsSlot = "assertions";
    public const string ExportsSlot = "exports";
    public const string VariableSlot = "variable";

    public const string MethodSlot = "method";
    public const string StatusSlot = "status";
    public const string MethodGet = "GET";
    public const string MethodPost = "POST";
    public const string MethodPut = "PUT";
    public const string MethodPatch = "PATCH";
    public const string MethodDelete = "DELETE";
    public const string MethodQuery = "QUERY";

    public static PropertyType MethodType { get; } = PropertyType.Enum(
        MethodGet,
        MethodPost,
        MethodPut,
        MethodPatch,
        MethodDelete,
        MethodQuery);

    internal static IReadOnlyList<(string Text, string Code)> HttpStatusCodes { get; } =
    [
        ("Continue", "100"),
        ("Switching Protocols", "101"),
        ("Processing", "102"),
        ("Early Hints", "103"),
        ("OK", "200"),
        ("Created", "201"),
        ("Accepted", "202"),
        ("Non-Authoritative Information", "203"),
        ("No Content", "204"),
        ("Reset Content", "205"),
        ("Partial Content", "206"),
        ("Multi-Status", "207"),
        ("Already Reported", "208"),
        ("IM Used", "226"),
        ("Multiple Choices", "300"),
        ("Moved Permanently", "301"),
        ("Found", "302"),
        ("See Other", "303"),
        ("Not Modified", "304"),
        ("Temporary Redirect", "307"),
        ("Permanent Redirect", "308"),
        ("Bad Request", "400"),
        ("Unauthorized", "401"),
        ("Payment Required", "402"),
        ("Forbidden", "403"),
        ("Not Found", "404"),
        ("Method Not Allowed", "405"),
        ("Not Acceptable", "406"),
        ("Proxy Authentication Required", "407"),
        ("Request Timeout", "408"),
        ("Conflict", "409"),
        ("Gone", "410"),
        ("Length Required", "411"),
        ("Precondition Failed", "412"),
        ("Content Too Large", "413"),
        ("URI Too Long", "414"),
        ("Unsupported Media Type", "415"),
        ("Range Not Satisfiable", "416"),
        ("Expectation Failed", "417"),
        ("I'm a teapot", "418"),
        ("Misdirected Request", "421"),
        ("Unprocessable Content", "422"),
        ("Locked", "423"),
        ("Failed Dependency", "424"),
        ("Too Early", "425"),
        ("Upgrade Required", "426"),
        ("Precondition Required", "428"),
        ("Too Many Requests", "429"),
        ("Request Header Fields Too Large", "431"),
        ("Unavailable For Legal Reasons", "451"),
        ("Internal Server Error", "500"),
        ("Not Implemented", "501"),
        ("Bad Gateway", "502"),
        ("Service Unavailable", "503"),
        ("Gateway Timeout", "504"),
        ("HTTP Version Not Supported", "505"),
        ("Variant Also Negotiates", "506"),
        ("Insufficient Storage", "507"),
        ("Loop Detected", "508"),
        ("Not Extended", "510"),
        ("Network Authentication Required", "511"),
    ];

    public static PropertyType HttpStatusType { get; } =
        PropertyType.Enum([.. HttpStatusCodes.Select(status => status.Text)]);

    public const string AssertionStatus = "Status";
    public const string AssertionContains = "Contains";
    public const string AssertionNotContains = "Does not contain";
    public const string AssertionStartsWith = "Starts with";
    public const string AssertionEndsWith = "Ends with";
    public const string AssertionEquals = "Equals";

    public static PropertyType AssertionType { get; } = PropertyType.Enum(
        AssertionStatus,
        AssertionContains,
        AssertionNotContains,
        AssertionStartsWith,
        AssertionEndsWith,
        AssertionEquals);

    public static IReadOnlyList<ConceptDeclaration> ConceptDeclarations { get; } = CreateDeclarations();

    public static ConceptRegistry Concepts { get; } = ConceptRegistry.Create(ConceptDeclarations);

    public static ConstraintSet Constraints { get; } = ConstraintSet.Empty;

    public static ScopeProviderRegistry Scopes { get; } = ScopeProviderRegistry.Empty
        .Add(HttpFlowConceptKeys.VariableHeader, new HttpFlowVariableScopeProvider());

    public static IIntentionProvider Intentions { get; } = HttpFlowIntentions.Provider;

    public static IReadOnlyList<TextGenerator> Generators { get; } = HttpFlowTextGenerators.All;

    public static NotationRegistry CreateNotations(ConceptRegistry concepts)
    {
        ArgumentNullException.ThrowIfNull(concepts);

        var notations = new NotationRegistry(concepts);
        HttpFlowNotations.AddTo(notations);

        return notations;
    }

    public static Project NewProject() => new(Concepts);

    public static Model NewDemoModel()
    {
        var model = NewProject().NewModel("HTTPFlow demo");
        using var transaction = model.BeginTransaction();

        var collection = model.NewNode(HttpFlowConceptKeys.ApiCollection);
        collection.Set("name", "Customer API");

        var login = model.NewChild(collection, RequestsSlot, HttpFlowConceptKeys.Request);
        login.Set("name", "Login");
        login.Set(MethodSlot, MethodPost);
        login.Set("url", "https://httpbin.org/anything/login");

        var contentType = model.NewChild(login, HeadersSlot, HttpFlowConceptKeys.TextHeader);
        contentType.Set("name", "Content-Type");
        contentType.Set("value", "application/json");

        var credentials = model.NewChild(login, BodySlot, HttpFlowConceptKeys.JsonBody);
        credentials.Set("value", "{\n  \"username\": \"projectional-demo\"\n}");

        var loginStatus = model.NewChild(login, AssertionsSlot, HttpFlowConceptKeys.Assertion);
        loginStatus.Set("type", AssertionStatus);
        loginStatus.Set(StatusSlot, "OK");

        var loginContainsUsername = model.NewChild(login, AssertionsSlot, HttpFlowConceptKeys.Assertion);
        loginContainsUsername.Set("type", AssertionContains);
        loginContainsUsername.Set("value", "projectional-demo");

        var token = model.NewChild(login, ExportsSlot, HttpFlowConceptKeys.VariableExport);
        token.Set("name", "token");
        token.Set("jsonPath", "$.json.username");

        var customers = model.NewChild(collection, RequestsSlot, HttpFlowConceptKeys.Request);
        customers.Set("name", "GetCustomers");
        customers.Set(MethodSlot, MethodGet);
        customers.Set("url", "https://httpbin.org/anything/customers");

        var authorization = model.NewChild(customers, HeadersSlot, HttpFlowConceptKeys.VariableHeader);
        authorization.Set("name", "Authorization");
        authorization.Set("prefix", "Bearer ");
        authorization.SetReference(VariableSlot, token);

        var customerStatus = model.NewChild(customers, AssertionsSlot, HttpFlowConceptKeys.Assertion);
        customerStatus.Set("type", AssertionStatus);
        customerStatus.Set(StatusSlot, "OK");

        var containsCustomerPath = model.NewChild(customers, AssertionsSlot, HttpFlowConceptKeys.Assertion);
        containsCustomerPath.Set("type", AssertionContains);
        containsCustomerPath.Set("value", "customers");

        transaction.Complete();

        return model;
    }

    private static IReadOnlyList<ConceptDeclaration> CreateDeclarations() =>
    [
        new ConceptDeclaration(
            HttpFlowConceptKeys.ApiCollection,
            [
                new PropertySlot("name", PropertyType.String, "API"),
                new ChildSlot(RequestsSlot, HttpFlowConceptKeys.Request, Cardinality.Many),
            ],
            description: "An ordered API request chain.",
            interfaces: [FrameworkInterfaces.Named]),

        new ConceptDeclaration(
            HttpFlowConceptKeys.Request,
            [
                new PropertySlot("name", PropertyType.String, "Request"),
                new PropertySlot(MethodSlot, MethodType, MethodGet, "The HTTP method."),
                new PropertySlot("url", PropertyType.String, "/path"),
                new ChildSlot(HeadersSlot, HttpFlowConceptKeys.Header, Cardinality.Many),
                new ChildSlot(BodySlot, HttpFlowConceptKeys.JsonBody, Cardinality.One),
                new ChildSlot(AssertionsSlot, HttpFlowConceptKeys.Assertion, Cardinality.Many),
                new ChildSlot(ExportsSlot, HttpFlowConceptKeys.VariableExport, Cardinality.Many),
            ],
            description: "One HTTP request, its headers, body, expected response and exported variables.",
            interfaces: [FrameworkInterfaces.Named]),

        new ConceptDeclaration(
            HttpFlowConceptKeys.Header,
            isAbstract: true,
            description: "A request header."),

        new ConceptDeclaration(
            HttpFlowConceptKeys.TextHeader,
            [
                new PropertySlot("name", PropertyType.String, "Header"),
                new PropertySlot("value", PropertyType.String),
            ],
            superConcepts: [HttpFlowConceptKeys.Header],
            description: "A header with a literal value."),

        new ConceptDeclaration(
            HttpFlowConceptKeys.VariableHeader,
            [
                new PropertySlot("name", PropertyType.String, "Authorization"),
                new PropertySlot("prefix", PropertyType.String),
                new ReferenceSlot(VariableSlot, HttpFlowConceptKeys.VariableExport),
            ],
            superConcepts: [HttpFlowConceptKeys.Header],
            description: "A header whose value refers to a variable exported by an earlier request."),

        new ConceptDeclaration(
            HttpFlowConceptKeys.JsonBody,
            [new PropertySlot("value", PropertyType.String, "{}")],
            description: "A JSON request body."),

        new ConceptDeclaration(
            HttpFlowConceptKeys.Assertion,
            [
                new PropertySlot("type", AssertionType, "Status"),
                new PropertySlot(StatusSlot, HttpStatusType, "OK", "The response status text."),
                new PropertySlot("value", PropertyType.String, "text"),
            ],
            description: "An expected response status or text."),

        new ConceptDeclaration(
            HttpFlowConceptKeys.VariableExport,
            [
                new PropertySlot("name", PropertyType.String, "token"),
                new PropertySlot("jsonPath", PropertyType.String, "$.access_token"),
            ],
            nameSlot: "name",
            description: "A named variable extracted from a response."),
    ];
}
