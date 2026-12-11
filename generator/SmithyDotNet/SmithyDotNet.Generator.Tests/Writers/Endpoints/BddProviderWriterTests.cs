using System.Text.RegularExpressions;
using SmithyDotNet.Generator.Writers.Endpoints;
using Xunit;

namespace SmithyDotNet.Generator.Tests.Writers.Endpoints;

/// <summary>
/// Pins the C# BddProviderWriter emits for every supported BDD function and result shape, using
/// endpoint-bdd-model.json.
/// </summary>
public class BddProviderWriterTests
{
    private const string ModelFileName = "smithy.json";

    private readonly string _output = new BddProviderWriter(TestModels.Context("Codegen/endpoint-bdd-model.json"), ModelFileName).Write(TestContext.Current.CancellationToken);

    [Fact]
    public void ClassSummaryUsesTheServiceTitle()
    {
        Assert.Contains("/// Example endpoint provider.", _output);
    }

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
        // The indexer would box the value. The cast comes first, so a plain EndpointParameters fails
        // there rather than reaching this check.
        Assert.Contains("var typed = (ExampleEndpointParameters)parameters;", _output);
        Assert.Contains("if (typed.UseFIPS == null)", _output);
        Assert.Contains("""throw new AmazonClientException("UseFIPS parameter must be set for endpoint resolution");""", _output);
        Assert.DoesNotContain("""parameters["UseFIPS"]""", _output);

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
    [InlineData("bool? FipsFlag")]
    [InlineData("object Untyped")]
    public void ContextHasTypedFieldPerAssign(string field)
    {
        Assert.Contains($"public {field} {{ get; set; }}", _output);
    }

    [Theory]
    [InlineData("return IsSet(context.Parameters.Region);")]
    [InlineData("return BooleanEquals(context.Parameters.UseFIPS, true);")]
    [InlineData("""return StringEquals(context.PartitionResult?.name, "aws");""")]
    [InlineData("return !IsSet(context.Parameters.Endpoint);")]
    [InlineData("return IsValidHostLabel(context.Parameters.Bucket, false);")]
    [InlineData("return IsVirtualHostableS3Bucket(context.Parameters.Bucket, false);")]
    public void BooleanConditionsReturnTheCall(string line)
    {
        Assert.Contains(line, _output);
    }

    [Theory]
    [InlineData("return (context.PartitionResult = Partition(context.Parameters.Region)) != null;")]
    [InlineData("return (context.BucketArn = ParseArn(context.Parameters.Bucket)) != null;")]
    [InlineData("return (context.ArnResource = ListItemOrNull(context.BucketArn?.resourceId, 0)) != null;")]
    [InlineData("return (context.BucketPrefix = Substring(context.Parameters.Bucket, 0, 4, false)) != null;")]
    [InlineData("return (context.EncodedBucket = UriEncode(context.Parameters.Bucket)) != null;")]
    [InlineData("""return (context.BucketParts = Split(context.Parameters.Bucket, "-", 0)) != null;""")]
    [InlineData("return (context.Url = ParseURL(context.Parameters.Endpoint)) != null;")]
    [InlineData("return (context.FipsFlag = context.PartitionResult?.supportsFIPS) != null;")]
    public void AssignConditionsStoreTheResultAndCheckForNull(string line)
    {
        Assert.Contains(line, _output);
    }

    [Fact]
    public void ConditionCanReadAnAssignALaterConditionSets()
    {
        Assert.Contains("return (context.EncodedPath = UriEncode(context.Url?.path)) != null;", _output);
    }

    [Fact]
    public void CoalesceIsParenthesized()
    {
        Assert.Contains("return BooleanEquals((context.Parameters.UseDualStack ?? false), true);", _output);
    }

    [Theory]
    [InlineData("""return (context.DualStackSuffix = (context.Parameters.UseDualStack == true ? ".dualstack" : "")) != null;""")]
    [InlineData("""return (context.AuthName = ((context.Parameters.UseDualStack ?? false) == true ? "sigv4" : "sigv4a")) != null;""")]
    public void IteAssignsAParenthesizedTernary(string line)
    {
        Assert.Contains(line, _output);
    }

    // Only Fn.GetAttr returns object, so only its result (or the field it was assigned to) needs a cast.
    [Theory]
    [InlineData("""return (context.Untyped = GetAttr(context.Parameters.Bucket, "[0]")) != null;""")]
    [InlineData("""return BooleanEquals((bool?)GetAttr(context.Parameters.Bucket, "[0]"), true);""")]
    [InlineData("""return StringEquals((string)context.Untyped, "aws");""")]
    [InlineData("""return StringEquals(context.ArnResource, "aws");""")]
    public void OnlyObjectArgumentsAreCast(string line)
    {
        Assert.Contains(line, _output);
    }

    // Unknown members, nested paths and an index on a member that isn't a list stay on GetAttr.
    [Theory]
    [InlineData("return BooleanEquals(context.PartitionResult?.supportsDualStack, true);")]
    [InlineData("""return StringEquals(ListItemOrNull(context.BucketParts, -2), "x");""")]
    [InlineData("return ListItemOrNull(context.BucketArn?.resourceId, 4) != null;")]
    [InlineData("""return GetAttr(context.PartitionResult, "unknownMember") != null;""")]
    [InlineData("""return GetAttr(context.BucketArn, "region.nested") != null;""")]
    [InlineData("""return GetAttr(context.BucketArn, "region[0]") != null;""")]
    public void GetAttrOnKnownTypesReadsMembersDirectly(string line)
    {
        Assert.Contains(line, _output);
    }

    [Fact]
    public void CoalescedSubstringComparisonCallsSubstringEquals()
    {
        Assert.Contains("""return SubstringEquals(context.Parameters.Bucket, 0, 1, false, "a");""", _output);
    }

    [Fact]
    public void IndexedSplitCallsSplitItemOrNull()
    {
        Assert.Contains("""return StringEquals(SplitItemOrNull(context.Parameters.Bucket, "--", 0, -2), "x");""", _output);
    }

    [Fact]
    public void ResultsSwitchLeavesNoMatchToTheDefault()
    {
        var start = _output.IndexOf("switch (result)", StringComparison.Ordinal);
        var results = _output[start.._output.IndexOf("switch (conditionIndex)", StringComparison.Ordinal)];

        Assert.DoesNotContain("case 0:", results);
        Assert.Contains("""throw new AmazonClientException("Cannot resolve endpoint");""", results);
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
        Assert.Contains("""private static readonly EndpointAuthScheme[] AuthSchemes1 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4", "example", "us-east-1", null, null) };""", _output);
        Assert.Contains("""private static readonly EndpointAuthScheme[] AuthSchemes2 = new EndpointAuthScheme[] { new EndpointAuthScheme("sigv4a", "example", null, new List<string> { "*" }, true) };""", _output);
        Assert.DoesNotContain("AuthSchemes3", _output);
        Assert.Equal(2, Regex.Count(_output, "AuthSchemes = AuthSchemes1,"));
        Assert.Equal(1, Regex.Count(_output, "AuthSchemes = AuthSchemes2,"));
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
    public void ReferenceUrlReadsTheParameter()
    {
        Assert.Contains("return new Endpoint(context.Parameters.Endpoint);", _output);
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
    public void TemplateKeepsEscapedBracesAndEscapesQuotesAndBackslashes()
    {
        Assert.Contains("""throw new AmazonClientException($"Bad \"region\" C:\\x {{literal}} {context.Parameters.Region}");""", _output);
    }

    [Fact]
    public void TemplateGetAttrReadsMembersDirectlyAndFallsBackForUnknownMembers()
    {
        Assert.Contains("""throw new AmazonClientException($"{context.PartitionResult?.dualStackDnsSuffix} {context.BucketArn?.accountId} {GetAttr(context.PartitionResult, "unknownMember")}");""", _output);
    }
}
