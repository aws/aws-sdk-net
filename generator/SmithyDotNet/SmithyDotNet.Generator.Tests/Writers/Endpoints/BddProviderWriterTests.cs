using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Model;
using SmithyDotNet.Generator.Writers.Endpoints;
using Xunit;

namespace SmithyDotNet.Generator.Tests.Writers.Endpoints;

/// <summary>
/// Pins the C# BddProviderWriter emits for every supported BDD function and result shape, using
/// endpoint-bdd-model.json (one condition per function, plus the fleet's coalesce/ite forms).
/// </summary>
public class BddProviderWriterTests
{
    private const string ModelPath = "Codegen/endpoint-bdd-model.json";
    private const string ModelFileName = "smithy.json";

    private readonly string _output = new BddProviderWriter(TestModels.Context(ModelPath), ModelFileName).Write(TestContext.Current.CancellationToken);

    [Fact]
    public void ImplementsConditionEvaluatorExplicitlyOverPrivateContext()
    {
        Assert.Contains("public class AmazonExampleEndpointProvider : IEndpointProvider, IBddConditionEvaluator<AmazonExampleEndpointProvider.Context>", _output);
        Assert.Contains("private sealed class Context", _output);
        Assert.Contains("bool IBddConditionEvaluator<Context>.EvaluateCondition(int conditionIndex, Context context)", _output);
    }

    [Fact]
    public void RequiredParameterCheckReadsTheTypedPropertyNotTheIndexer()
    {
        // N1: typed.UseFIPS == null (no boxing), not parameters["UseFIPS"] == null (boxes through
        // the object indexer). The cast happens before the check, so a plain EndpointParameters now
        // fails the cast rather than reaching this check.
        Assert.Contains("var typed = (ExampleEndpointParameters)parameters;", _output);
        Assert.Contains("if (typed.UseFIPS == null)", _output);
        Assert.Contains("""throw new AmazonClientException("UseFIPS parameter must be set for endpoint resolution");""", _output);
        Assert.DoesNotContain("parameters[\"UseFIPS\"]", _output);

        // UseDualStack is optional (no `required: true` in the fixture model), so it gets no guard.
        Assert.DoesNotContain("UseDualStack parameter must be set", _output);
    }

    [Theory]
    [InlineData("global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition PartitionResult")]
    [InlineData("global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Arn BucketArn")]
    [InlineData("global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.URL Url")]
    [InlineData("string ArnResource")]
    [InlineData("string BucketPrefix")]
    [InlineData("string EncodedBucket")]
    [InlineData("IList<string> BucketParts")]
    [InlineData("string DualStackSuffix")]
    [InlineData("string AuthName")]
    public void ContextHasTypedFieldPerAssign(string field)
    {
        Assert.Contains($"public {field} {{ get; set; }}", _output);
    }

    [Theory]
    [InlineData("return IsSet(context.Parameters.Region);")]
    [InlineData("return BooleanEquals(context.Parameters.UseFIPS, true);")]
    [InlineData("""return StringEquals(context.PartitionResult?.name, "aws");""")]
    [InlineData("return !IsSet(context.Parameters.Endpoint);")]
    [InlineData("return IsValidHostLabel((string)context.Parameters.Bucket, false);")]
    [InlineData("return IsVirtualHostableS3Bucket((string)context.Parameters.Bucket, false);")]
    public void BooleanConditionsReturnTheCall(string line)
    {
        Assert.Contains(line, _output);
    }

    [Theory]
    [InlineData("return (context.PartitionResult = Partition((string)context.Parameters.Region)) != null;")]
    [InlineData("return (context.BucketArn = ParseArn((string)context.Parameters.Bucket)) != null;")]
    [InlineData("return (context.ArnResource = ListItemOrNull(context.BucketArn?.resourceId, 0)) != null;")]
    [InlineData("return (context.BucketPrefix = Substring((string)context.Parameters.Bucket, 0, 4, false)) != null;")]
    [InlineData("return (context.EncodedBucket = UriEncode((string)context.Parameters.Bucket)) != null;")]
    [InlineData("""return (context.BucketParts = Split((string)context.Parameters.Bucket, "-", 0)) != null;""")]
    [InlineData("return (context.Url = ParseURL((string)context.Parameters.Endpoint)) != null;")]
    public void AssignConditionsStoreTheResultAndCheckForNull(string line)
    {
        Assert.Contains(line, _output);
    }

    [Theory]
    [InlineData("return BooleanEquals((context.Parameters.UseDualStack ?? false), true);")]
    [InlineData("""return StringEquals((Substring((string)context.Parameters.Bucket, 0, 1, false) ?? ""), "a");""")]
    public void CoalesceIsParenthesized(string line)
    {
        Assert.Contains(line, _output);
    }

    [Theory]
    [InlineData("""return (context.DualStackSuffix = (context.Parameters.UseDualStack == true ? ".dualstack" : "")) != null;""")]
    [InlineData("""return (context.AuthName = ((context.Parameters.UseDualStack ?? false) == true ? "sigv4" : "sigv4a")) != null;""")]
    public void IteAssignsAParenthesizedTernary(string line)
    {
        Assert.Contains(line, _output);
    }

    [Fact]
    public void EndpointResultUnrollsUrlTemplate()
    {
        Assert.Contains("""return new Endpoint($"https://example{context.DualStackSuffix}.{context.Parameters.Region}.{context.PartitionResult?.dnsSuffix}")""", _output);
    }

    [Fact]
    public void EndpointResultEmitsTypedAuthSchemes()
    {
        Assert.Contains(
            """AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme($"{context.AuthName}", "example", $"{context.Parameters.Region}", null, true), new EndpointAuthScheme("sigv4a", "example", null, new List<string> { "*" }, null) },""",
            _output);
    }

    [Fact]
    public void ConstantAuthSchemesAreSharedStaticFields()
    {
        const string SigV4 = """{ "type": "endpoint", "conditions": [], "endpoint": { "url": "https://a.example.com", "properties": { "authSchemes": [{ "name": "sigv4", "signingName": "example", "signingRegion": "us-east-1" }] } } }""";
        const string SigV4a = """{ "type": "endpoint", "conditions": [], "endpoint": { "url": "https://b.example.com", "properties": { "authSchemes": [{ "name": "sigv4a", "signingName": "example", "signingRegionSet": ["*"], "disableDoubleEncoding": true }] } } }""";
        var context = ContextWith(bdd =>
        {
            var results = bdd["results"]!.AsArray();
            results.Add(JsonNode.Parse(SigV4));
            results.Add(JsonNode.Parse(SigV4a));
            results.Add(JsonNode.Parse(SigV4));
        });

        var output = new BddProviderWriter(context, ModelFileName).Write(TestContext.Current.CancellationToken);

        Assert.Contains("""private static readonly EndpointAuthScheme[] AuthSchemes1 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "example", "us-east-1", null, null) };""", output);
        Assert.Contains("""private static readonly EndpointAuthScheme[] AuthSchemes2 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4a", "example", null, new List<string> { "*" }, true) };""", output);
        Assert.DoesNotContain("AuthSchemes3", output);
        Assert.Equal(2, Regex.Count(output, "AuthSchemes = AuthSchemes1,"));
        Assert.Equal(1, Regex.Count(output, "AuthSchemes = AuthSchemes2,"));
        Assert.Contains("""AuthSchemes = new EndpointAuthScheme[] { new EndpointAuthScheme($"{context.AuthName}",""", output);
    }

    [Fact]
    public void EndpointResultEmitsOtherPropertiesAsPropertyBag()
    {
        Assert.Contains("""Attributes = new PropertyBag { ["backend"] = "S3Express", ["metricValues"] = new List<object> { "O" } },""", _output);
    }

    [Fact]
    public void EndpointResultEmitsHeaders()
    {
        Assert.Contains("""Headers = new Dictionary<string, IList<string>> { ["x-amz-region"] = new List<string> { $"{context.Parameters.Region}" } },""", _output);
    }

    [Fact]
    public void ReferenceUrlIsCastToString()
    {
        Assert.Contains("return new Endpoint((string)context.Parameters.Endpoint);", _output);
    }

    [Fact]
    public void PlainEndpointHasNoInitializer()
    {
        Assert.Contains("""return new Endpoint("https://example.amazonaws.com");""", _output);
    }

    [Fact]
    public void ErrorResultThrowsInterpolatedMessage()
    {
        Assert.Contains("""throw new AmazonClientException($"Invalid region: {context.Parameters.Region}");""", _output);
    }

    [Fact]
    public void TemplateEscapesQuotesAndBackslashes()
    {
        var context = ContextWith(bdd => bdd["results"]![2]!["error"] = "Bad \"region\" C:\\x {Region}");

        var output = new BddProviderWriter(context, ModelFileName).Write(TestContext.Current.CancellationToken);

        Assert.Contains("""throw new AmazonClientException($"Bad \"region\" C:\\x {context.Parameters.Region}");""", output);
    }

    // A getAttr on a parameter has no known type, so it stays on Fn.GetAttr (object) and its assign
    // field is object: the cases below exercise that fallback.
    private const string UntypedAssign = """{ "fn": "getAttr", "argv": [{ "ref": "Bucket" }, "[0]"], "assign": "untyped" }""";

    [Theory]
    [InlineData("""{ "fn": "booleanEquals", "argv": [{ "fn": "getAttr", "argv": [{ "ref": "Bucket" }, "[0]"] }, true] }""",
        """return BooleanEquals((bool?)GetAttr(context.Parameters.Bucket, "[0]"), true);""")]
    [InlineData("""{ "fn": "booleanEquals", "argv": [{ "ref": "untyped" }, false] }""",
        "return BooleanEquals((bool?)context.Untyped, false);")]
    [InlineData("""{ "fn": "booleanEquals", "argv": [{ "fn": "getAttr", "argv": [{ "ref": "PartitionResult" }, "supportsFIPS"] }, true] }""",
        "return BooleanEquals(context.PartitionResult?.supportsFIPS, true);")]
    public void BooleanEqualsCastsOnlyObjectTypedArguments(string condition, string line)
    {
        var output = WriteWithConditions(UntypedAssign, condition);

        Assert.Contains(line, output);
    }

    [Theory]
    [InlineData("""{ "fn": "stringEquals", "argv": [{ "fn": "getAttr", "argv": [{ "ref": "Bucket" }, "[0]"] }, "aws"] }""",
        """return StringEquals((string)GetAttr(context.Parameters.Bucket, "[0]"), "aws");""")]
    [InlineData("""{ "fn": "stringEquals", "argv": [{ "ref": "untyped" }, "aws"] }""",
        """return StringEquals((string)context.Untyped, "aws");""")]
    [InlineData("""{ "fn": "stringEquals", "argv": [{ "ref": "arnResource" }, "aws"] }""",
        """return StringEquals(context.ArnResource, "aws");""")]
    public void StringEqualsCastsOnlyObjectTypedArguments(string condition, string line)
    {
        var output = WriteWithConditions(UntypedAssign, condition);

        Assert.Contains(line, output);
    }

    // O2: getAttr on a Partition/Arn/URL/list target reads the member directly (null-conditional, no
    // path parsing, no boxed bools); indexed paths go through ListItemOrNull, which matches GetAttr's
    // negative-index and out-of-range rules. Unknown members, nested paths and untyped targets fall back.
    [Theory]
    [InlineData("""{ "fn": "booleanEquals", "argv": [{ "fn": "getAttr", "argv": [{ "ref": "PartitionResult" }, "supportsDualStack"] }, true] }""",
        "return BooleanEquals(context.PartitionResult?.supportsDualStack, true);")]
    [InlineData("""{ "fn": "booleanEquals", "argv": [{ "fn": "getAttr", "argv": [{ "ref": "url" }, "isIp"] }, true] }""",
        "return BooleanEquals(context.Url?.isIp, true);")]
    [InlineData("""{ "fn": "isValidHostLabel", "argv": [{ "fn": "getAttr", "argv": [{ "ref": "bucketArn" }, "region"] }, false] }""",
        "return IsValidHostLabel((string)context.BucketArn?.region, false);")]
    [InlineData("""{ "fn": "stringEquals", "argv": [{ "fn": "getAttr", "argv": [{ "ref": "bucketArn" }, "resourceId[2]"] }, "x"] }""",
        """return StringEquals(ListItemOrNull(context.BucketArn?.resourceId, 2), "x");""")]
    [InlineData("""{ "fn": "stringEquals", "argv": [{ "fn": "getAttr", "argv": [{ "ref": "bucketParts" }, "[-2]"] }, "x"] }""",
        """return StringEquals(ListItemOrNull(context.BucketParts, -2), "x");""")]
    [InlineData("""{ "fn": "stringEquals", "argv": [{ "fn": "getAttr", "argv": [{ "fn": "split", "argv": [{ "ref": "Bucket" }, "--", 0] }, "[-2]"] }, "x"] }""",
        """return StringEquals(ListItemOrNull(Split((string)context.Parameters.Bucket, "--", 0), -2), "x");""")]
    [InlineData("""{ "fn": "getAttr", "argv": [{ "ref": "bucketArn" }, "resourceId[4]"] }""",
        "return ListItemOrNull(context.BucketArn?.resourceId, 4) != null;")]
    [InlineData("""{ "fn": "getAttr", "argv": [{ "ref": "PartitionResult" }, "unknownMember"] }""",
        """return GetAttr(context.PartitionResult, "unknownMember") != null;""")]
    [InlineData("""{ "fn": "getAttr", "argv": [{ "ref": "bucketArn" }, "region.nested"] }""",
        """return GetAttr(context.BucketArn, "region.nested") != null;""")]
    [InlineData("""{ "fn": "getAttr", "argv": [{ "ref": "bucketArn" }, "region[0]"] }""",
        """return GetAttr(context.BucketArn, "region[0]") != null;""")]
    public void GetAttrOnKnownTypesReadsMembersDirectly(string condition, string line)
    {
        var output = WriteWithConditions(condition);

        Assert.Contains(line, output);
    }

    [Fact]
    public void GetAttrAssignTakesTheMemberType()
    {
        var output = WriteWithConditions(
            """{ "fn": "getAttr", "argv": [{ "ref": "PartitionResult" }, "supportsFIPS"], "assign": "fipsFlag" }""",
            UntypedAssign);

        Assert.Contains("public bool? FipsFlag { get; set; }", output);
        Assert.Contains("return (context.FipsFlag = context.PartitionResult?.supportsFIPS) != null;", output);
        Assert.Contains("public object Untyped { get; set; }", output);
    }

    [Fact]
    public void TemplateGetAttrReadsMembersDirectlyAndFallsBackForUnknownMembers()
    {
        var context = ContextWith(bdd => bdd["results"]![2]!["error"] = "{PartitionResult#dualStackDnsSuffix} {bucketArn#accountId} {PartitionResult#unknownMember}");

        var output = new BddProviderWriter(context, ModelFileName).Write(TestContext.Current.CancellationToken);

        Assert.Contains("""throw new AmazonClientException($"{context.PartitionResult?.dualStackDnsSuffix} {context.BucketArn?.accountId} {Fn.GetAttr(context.PartitionResult, "unknownMember")}");""", output);
    }

    // Appends conditions to the fixture (in order, so an assign precedes its uses) and writes it.
    private static string WriteWithConditions(params string[] conditions)
    {
        var context = ContextWith(bdd =>
        {
            foreach (var condition in conditions)
            {
                bdd["conditions"]!.AsArray().Add(JsonNode.Parse(condition));
            }
        });
        return new BddProviderWriter(context, ModelFileName).Write(TestContext.Current.CancellationToken);
    }

    [Fact]
    public void BooleanEqualsWithoutLiteralSecondArgumentIsRejected()
    {
        var context = ContextWith(bdd => bdd["conditions"]!.AsArray().Add(JsonNode.Parse("""{ "fn": "booleanEquals", "argv": [true, { "ref": "UseFIPS" }] }""")));

        var ex = Assert.Throws<GeneratorException>(() => new BddProviderWriter(context, ModelFileName).Write(TestContext.Current.CancellationToken));
        Assert.Contains("booleanEquals", ex.Message);
    }

    [Fact]
    public void UnassignedTopLevelIteIsRejected()
    {
        var context = ContextWith(bdd => bdd["conditions"]!.AsArray().Add(JsonNode.Parse("""{ "fn": "ite", "argv": [{ "ref": "UseFIPS" }, "a", "b"] }""")));

        var ex = Assert.Throws<GeneratorException>(() => new BddProviderWriter(context, ModelFileName).Write(TestContext.Current.CancellationToken));
        Assert.Contains("top-level condition", ex.Message);
    }

    [Fact]
    public void UnknownAuthSchemeFieldIsRejected()
    {
        var context = ContextWith(bdd => bdd["results"]![0]!["endpoint"]!["properties"]!["authSchemes"]![0]!["signingFoo"] = "x");

        var ex = Assert.Throws<GeneratorException>(() => new BddProviderWriter(context, ModelFileName).Write(TestContext.Current.CancellationToken));
        Assert.Contains("signingFoo", ex.Message);
    }

    // Loads the fixture, applies mutate to its endpointBdd trait, and builds a context from the result.
    private static GenerationContext ContextWith(Action<JsonNode> mutate)
    {
        var root = JsonNode.Parse(File.ReadAllText(Path.Combine("TestData", ModelPath)))!;
        mutate(root["shapes"]!["com.example#Example"]!["traits"]!["smithy.rules#endpointBdd"]!);
        var model = JsonSerializer.Deserialize<SmithyModel>(root.ToJsonString(), TestModels.Options)
            ?? throw new InvalidOperationException("Mutated model deserialized to null.");
        return TestModels.Context(model);
    }
}
