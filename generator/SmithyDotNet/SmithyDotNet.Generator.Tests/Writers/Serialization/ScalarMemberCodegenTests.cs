using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Model;
using SmithyDotNet.Generator.Writers;
using SmithyDotNet.Generator.Writers.Serialization;
using SmithyDotNet.Generator.Writers.Shapes;
using Xunit;

namespace SmithyDotNet.Generator.Tests.Writers.Serialization;

/// <summary>
/// Drives the JSON marshaller/unmarshaller writers against the shared codegen model, whose
/// DoScalars operation covers the supported scalars (bool/int/long/float/double/timestamp) in body, query,
/// header, and label positions, plus the byte, short, bigInteger and bigDecimal types from the Full Numeric Type
/// Support specification (in body, collection, query, header and label positions). Complements <see cref="TypeMapperTests"/> (type mapping) by
/// asserting the generated marshalling code for each scalar.
/// </summary>
public class ScalarMemberCodegenTests
{
    private const string ModelFileName = "scalars.json";
    private const string Namespace = "com.example";

    private readonly GenerationContext _context;
    private readonly string _requestMarshaller;
    private readonly string _responseUnmarshaller;
    private readonly string _structureUnmarshaller;
    private readonly string _structureMarshaller;
    private readonly string _requestStructure;

    public ScalarMemberCodegenTests()
    {
        // DoScalars' input has a body member per scalar type, plus httpQuery(count), httpHeader(ratio),
        // and httpLabel(id) scalars; output scalars are carried on the response and on a nested
        // structure (Nested) so both the response unmarshaller and the structure unmarshaller see them.
        _context = TestModels.Context("Codegen/codegen-model.json");

        var operation = _context.Operations.Single(o => o.Name == "DoScalars");
        _requestMarshaller = new JsonRequestMarshallerWriter(_context, ModelFileName)
            .Write(operation, TestContext.Current.CancellationToken);
        _responseUnmarshaller = new JsonResponseUnmarshallerWriter(_context, ModelFileName)
            .Write(operation, TestContext.Current.CancellationToken);

        var nestedId = ShapeId.Parse($"{Namespace}#Nested");
        _structureUnmarshaller = new JsonStructureUnmarshallerWriter(_context, ModelFileName)
            .Write(_context.Structures[nestedId], TestContext.Current.CancellationToken);

        var detailId = ShapeId.Parse($"{Namespace}#Detail");
        _structureMarshaller = new JsonStructureMarshallerWriter(_context, ModelFileName)
            .Write(_context.Structures[detailId], TestContext.Current.CancellationToken);

        var requestId = ShapeId.Parse($"{Namespace}#DoScalarsRequest");
        _requestStructure = new StructureWriter(_context, ModelFileName)
            .Write(_context.Structures[requestId], TestContext.Current.CancellationToken);
    }

    [Fact]
    public void Structure_MapsSignedByteAndArbitraryPrecisionTypes()
    {
        Assert.Contains("public sbyte? ByteValue", _requestStructure);
        Assert.Contains("public short? ShortValue", _requestStructure);
        Assert.Contains("public System.Numerics.BigInteger? BigIntegerValue", _requestStructure);
        Assert.Contains("public Amazon.Extensions.Numerics.BigDecimal? BigDecimalValue", _requestStructure);
        Assert.Contains("List<Amazon.Extensions.Numerics.BigDecimal>", _requestStructure);
    }

    [Fact]
    public void RequestMarshaller_NumericTypes_WriteNumbersWithoutLosingDigits()
    {
        // byte and short are plain JSON numbers; bigInteger and bigDecimal have no Utf8JsonWriter overload and
        // go through the runtime helper, which writes every digit.
        Assert.Contains("context.Writer.WriteNumberValue(publicRequest.ByteValue.Value);", _requestMarshaller);
        Assert.Contains("context.Writer.WriteNumberValue(publicRequest.ShortValue.Value);", _requestMarshaller);
        Assert.Contains("StringUtils.WriteBigIntegerValue(context.Writer, publicRequest.BigIntegerValue.Value, context.Request);", _requestMarshaller);
        Assert.Contains("StringUtils.WriteBigDecimalValue(context.Writer, publicRequest.BigDecimalValue.Value, context.Request);", _requestMarshaller);
        Assert.Contains("StringUtils.WriteBigDecimalValue(context.Writer, publicRequestBigDecimalListListValue, context.Request);", _requestMarshaller);
        Assert.Contains("StringUtils.WriteBigIntegerValue(context.Writer, publicRequestBigIntegerMapValue, context.Request);", _requestMarshaller);
        Assert.Contains("context.Writer.WriteNumberValue(publicRequestShortMapValue);", _requestMarshaller);
        Assert.Contains("StringUtils.WriteBigIntegerValue(context.Writer, publicRequestSparseBigIntegerListListValue.Value, context.Request);", _requestMarshaller);
    }

    [Fact]
    public void RequestMarshaller_NumericTypeHttpBindings_UseInvariantStringConversions()
    {
        Assert.Contains("""request.Parameters.Add("byte", StringUtils.FromSByte(publicRequest.QueryByte.Value));""", _requestMarshaller);
        Assert.Contains("""request.Headers["x-big-integer"] = StringUtils.FromBigInteger(publicRequest.HeaderBigInteger.Value, request);""", _requestMarshaller);
        Assert.Contains("""request.AddPathResource("{labelShort}", StringUtils.FromShort(publicRequest.LabelShort.Value));""", _requestMarshaller);
    }

    [Fact]
    public void ResponseUnmarshaller_NumericTypes_UseNumericUnmarshallers()
    {
        Assert.Contains("var unmarshaller = NullableSByteUnmarshaller.Instance;", _responseUnmarshaller);
        Assert.Contains("var unmarshaller = NullableShortUnmarshaller.Instance;", _responseUnmarshaller);
        Assert.Contains("var unmarshaller = NullableBigIntegerUnmarshaller.Instance;", _responseUnmarshaller);
        Assert.Contains("var unmarshaller = NullableBigDecimalUnmarshaller.Instance;", _responseUnmarshaller);
        Assert.Contains("new JsonListUnmarshaller<Amazon.Extensions.Numerics.BigDecimal, BigDecimalUnmarshaller>(BigDecimalUnmarshaller.Instance)", _responseUnmarshaller);
        Assert.Contains("new JsonDictionaryUnmarshaller<string, sbyte, StringUnmarshaller, SByteUnmarshaller>(StringUnmarshaller.Instance, SByteUnmarshaller.Instance)", _responseUnmarshaller);
        Assert.Contains("new JsonListUnmarshaller<System.Numerics.BigInteger?, NullableBigIntegerUnmarshaller>(NullableBigIntegerUnmarshaller.Instance)", _responseUnmarshaller);
    }

    [Fact]
    public void ResponseUnmarshaller_NumericTypeHeaders_ParseWithInvariantCulture()
    {
        // A fixed-width type parses directly; the arbitrary-precision types go through StringUtils so the
        // client's conversion digit limit applies.
        Assert.Contains("""unmarshalledObject.HeaderByte = sbyte.Parse(context.ResponseData.GetHeaderValue("x-byte"), CultureInfo.InvariantCulture);""", _responseUnmarshaller);
        Assert.Contains("""unmarshalledObject.HeaderBigDecimal = StringUtils.ParseBigDecimal(context.ResponseData.GetHeaderValue("x-big-decimal"), context.MaxNumericConversionDigits);""", _responseUnmarshaller);
    }

    [Fact]
    public void RequestMarshaller_BodyScalars_WriteGuardedScalarValues()
    {
        // Each body scalar is guarded by IsSet, then written with the matching Utf8JsonWriter call:
        // bool -> WriteBooleanValue, int/long -> WriteNumberValue, timestamp -> epoch seconds.
        Assert.Contains("if (publicRequest.IsSetFlag())", _requestMarshaller);
        Assert.Contains("""context.Writer.WritePropertyName("created");""", _requestMarshaller);
        Assert.Contains("context.Writer.WriteBooleanValue(publicRequest.Flag.Value);", _requestMarshaller);
        Assert.Contains("context.Writer.WriteNumberValue(publicRequest.Size.Value);", _requestMarshaller);
        Assert.Contains("context.Writer.WriteNumberValue(Amazon.Util.AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(publicRequest.Created.Value));", _requestMarshaller);

        // float/double branch through IsSpecial*Value: WriteNumberValue rejects NaN/±Infinity, which
        // JSON protocols send as strings.
        Assert.Contains("if (StringUtils.IsSpecialFloatValue(publicRequest.Fraction.Value))", _requestMarshaller);
        Assert.Contains("context.Writer.WriteStringValue(StringUtils.FromSpecialFloatValue(publicRequest.Fraction.Value));", _requestMarshaller);
        Assert.Contains("context.Writer.WriteNumberValue(publicRequest.Amount.Value);", _requestMarshaller);
    }

    [Fact]
    public void RequestMarshaller_TimestampFormat_ResolvesPerBindingAndOverride()
    {
        // Body defaults to epoch seconds; member and target @timestampFormat override it.
        Assert.Contains("context.Writer.WriteNumberValue(Amazon.Util.AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(publicRequest.Created.Value));", _requestMarshaller);
        Assert.Contains("context.Writer.WriteStringValue(StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.Expiry));", _requestMarshaller);   // member @date-time
        Assert.Contains("context.Writer.WriteStringValue(StringUtils.FromDateTimeToRFC822(publicRequest.SealedAt));", _requestMarshaller);              // target @http-date

        // Header defaults to http-date, query/label to date-time; explicit formats override each.
        Assert.Contains("""request.Headers["x-stamp"] = StringUtils.FromDateTimeToRFC822(publicRequest.Stamp);""", _requestMarshaller);
        Assert.Contains("""request.Headers["x-until"] = StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.Until);""", _requestMarshaller);    // header @date-time
        Assert.Contains("""request.AddPathResource("{when}", StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.When));""", _requestMarshaller);
        Assert.Contains("""request.Parameters.Add("since", StringUtils.FromDateTimeToUnixTimestamp(publicRequest.Since));""", _requestMarshaller);        // query @epoch-seconds
    }

    [Fact]
    public void RequestMarshaller_HttpBindingScalars_ConvertThroughStringUtils()
    {
        Assert.Contains("""request.Parameters.Add("count", StringUtils.FromInt(publicRequest.Count.Value));""", _requestMarshaller);
        Assert.Contains("""request.Headers["x-ratio"] = StringUtils.FromDouble(publicRequest.Ratio.Value);""", _requestMarshaller);
        Assert.Contains("""request.AddPathResource("{id}", StringUtils.FromString(publicRequest.Id));""", _requestMarshaller);
        Assert.Contains("""request.AddPathResource("{seq}", StringUtils.FromInt(publicRequest.Seq.Value));""", _requestMarshaller);

        // A required non-string query member is null-checked; IsSet alone would silently omit it.
        Assert.Contains("if (publicRequest.Token == null)", _requestMarshaller);
        Assert.Contains("""throw new AmazonExampleException("Request object does not have required field Token set");""", _requestMarshaller);

        // A required enum query member gets the string guard, matching C2J (which models enums as strings).
        Assert.Contains("if (string.IsNullOrEmpty(publicRequest.Mode))", _requestMarshaller);
        Assert.Contains("""throw new AmazonExampleException("Request object does not have required field Mode set");""", _requestMarshaller);
    }

    [Fact]
    public void ResponseUnmarshaller_Scalars_UseRuntimeUnmarshallers()
    {
        Assert.Contains("var unmarshaller = NullableBoolUnmarshaller.Instance;", _responseUnmarshaller);
        Assert.Contains("unmarshalledObject.Enabled = unmarshaller.Unmarshall(context, ref reader);", _responseUnmarshaller);
        Assert.Contains("var unmarshaller = NullableLongUnmarshaller.Instance;", _responseUnmarshaller);
        Assert.Contains("var unmarshaller = NullableDateTimeUnmarshaller.Instance;", _responseUnmarshaller);
        Assert.Contains("""if (context.TestExpression("updated", targetDepth, ref reader))""", _responseUnmarshaller);
    }

    [Fact]
    public void ResponseUnmarshaller_HeaderScalars_ReadFromResponseHeaders()
    {
        // @httpHeader output members are read from context.ResponseData, guarded by IsHeaderPresent —
        // not from the JSON body. string/enum take the value directly; bool parses without a culture
        // (its literals are culture-invariant); numeric scalars parse with the invariant culture.
        Assert.Contains("""if (context.ResponseData.IsHeaderPresent("x-string"))""", _responseUnmarshaller);
        Assert.Contains("""unmarshalledObject.HeaderString = context.ResponseData.GetHeaderValue("x-string");""", _responseUnmarshaller);
        Assert.Contains("""unmarshalledObject.HeaderEnum = context.ResponseData.GetHeaderValue("x-enum");""", _responseUnmarshaller);
        Assert.Contains("""unmarshalledObject.HeaderBool = bool.Parse(context.ResponseData.GetHeaderValue("x-bool"));""", _responseUnmarshaller);
        Assert.Contains("""unmarshalledObject.HeaderInt = int.Parse(context.ResponseData.GetHeaderValue("x-int"), CultureInfo.InvariantCulture);""", _responseUnmarshaller);
        Assert.Contains("""unmarshalledObject.HeaderLong = long.Parse(context.ResponseData.GetHeaderValue("x-long"), CultureInfo.InvariantCulture);""", _responseUnmarshaller);
        Assert.Contains("""unmarshalledObject.HeaderFloat = float.Parse(context.ResponseData.GetHeaderValue("x-float"), CultureInfo.InvariantCulture);""", _responseUnmarshaller);
        Assert.Contains("""unmarshalledObject.HeaderDouble = double.Parse(context.ResponseData.GetHeaderValue("x-double"), CultureInfo.InvariantCulture);""", _responseUnmarshaller);

        // Body members still ride the JSON reader loop, so a mixed response emits both paths.
        Assert.Contains("while (context.ReadAtDepth(targetDepth, ref reader))", _responseUnmarshaller);
    }

    [Fact]
    public void RequestMarshaller_MediaTypeHeaderString_Base64Encodes()
    {
        // A @mediaType string bound to a header is base64 on the wire (C2J's "jsonvalue"); the same
        // shape as a body member marshals as a plain JSON string.
        Assert.Contains("""request.Headers["x-attributes"] = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(publicRequest.Attributes));""", _requestMarshaller);
        Assert.Contains("""context.Writer.WritePropertyName("policy");""", _requestMarshaller);
        Assert.Contains("context.Writer.WriteStringValue(publicRequest.Policy);", _requestMarshaller);
    }

    [Fact]
    public void ResponseUnmarshaller_MediaTypeHeaderString_Base64Decodes()
    {
        Assert.Contains("""if (context.ResponseData.IsHeaderPresent("x-json"))""", _responseUnmarshaller);
        Assert.Contains("""var headerBytes = Convert.FromBase64String(context.ResponseData.GetHeaderValue("x-json"));""", _responseUnmarshaller);
        Assert.Contains("unmarshalledObject.HeaderJson = System.Text.Encoding.UTF8.GetString(headerBytes, 0, headerBytes.Length);", _responseUnmarshaller);
    }

    [Fact]
    public void ResponseUnmarshaller_HeaderTimestamps_ResolvePerFormatWithHttpDateDefault()
    {
        // Header timestamps default to http-date when unset; date-time and http-date both parse via
        // DateTime.Parse (only epoch-seconds differs).
        Assert.Contains("using System.Globalization;", _responseUnmarshaller);
        Assert.Contains("""unmarshalledObject.HeaderHttpDate = DateTime.Parse(context.ResponseData.GetHeaderValue("x-httpdate"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);""", _responseUnmarshaller);
        Assert.Contains("""unmarshalledObject.HeaderDateTime = DateTime.Parse(context.ResponseData.GetHeaderValue("x-datetime"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);""", _responseUnmarshaller);
        Assert.Contains("""unmarshalledObject.HeaderEpoch = Amazon.Util.AWSSDKUtils.ConvertFromUnixEpochSeconds(int.Parse(context.ResponseData.GetHeaderValue("x-epoch"), CultureInfo.InvariantCulture));""", _responseUnmarshaller);
    }

    [Fact]
    public void RequestMarshaller_StaticQueryLiteral_SplitsIntoSubResource()
    {
        var operation = _context.Operations.Single(o => o.Name == "DoHeaderOnly");
        var marshaller = new JsonRequestMarshallerWriter(_context, ModelFileName).Write(operation, TestContext.Current.CancellationToken);

        // "/header-only?aws_iam=t": the query literal becomes a sub-resource, ResourcePath keeps the path.
        Assert.Contains("""request.AddSubResource("aws_iam", "t");""", marshaller);
        Assert.Contains("""request.ResourcePath = "/header-only";""", marshaller);
        // Body-less operation (Unit input) omits Content-Type, matching C2J.
        Assert.DoesNotContain("""request.Headers["Content-Type"]""", marshaller);
    }

    [Fact]
    public void RequestMarshaller_GreedyLabel_KeepsPlusAndTrimsLeadingSlash()
    {
        var operation = _context.Operations.Single(o => o.Name == "DoGreedy");
        var marshaller = new JsonRequestMarshallerWriter(_context, ModelFileName).Write(operation, TestContext.Current.CancellationToken);

        // A greedy label ({path+}) keeps the '+' in the AddPathResource key so it matches the '{path+}'
        // left in ResourcePath, and strips a leading '/' from the value - matching C2J. A normal label
        // ({thingId}) is emitted unchanged.
        Assert.Contains("""request.AddPathResource("{thingId}", StringUtils.FromString(publicRequest.ThingId));""", marshaller);
        Assert.Contains("""request.AddPathResource("{path+}", StringUtils.FromString(publicRequest.Path.TrimStart('/')));""", marshaller);
        Assert.Contains("""request.ResourcePath = "/things/{thingId}/{path+}";""", marshaller);
    }

    [Fact]
    public void ResponseUnmarshaller_HeaderOnly_EmitsNoBodyReader()
    {
        var operation = _context.Operations.Single(o => o.Name == "DoHeaderOnly");
        var unmarshaller = new JsonResponseUnmarshallerWriter(_context, ModelFileName)
            .Write(operation, TestContext.Current.CancellationToken);

        Assert.Contains("""if (context.ResponseData.IsHeaderPresent("x-token"))""", unmarshaller);
        Assert.Contains("""unmarshalledObject.Token = context.ResponseData.GetHeaderValue("x-token");""", unmarshaller);

        Assert.DoesNotContain("while (context.ReadAtDepth", unmarshaller);
        Assert.DoesNotContain("context.TestExpression(", unmarshaller);
    }

    [Fact]
    public void StructureUnmarshaller_Scalars_UseRuntimeUnmarshallers()
    {
        Assert.Contains("public partial class NestedUnmarshaller", _structureUnmarshaller);
        Assert.Contains("var unmarshaller = NullableIntUnmarshaller.Instance;", _structureUnmarshaller);
        Assert.Contains("unmarshalledObject.Seq = unmarshaller.Unmarshall(context, ref reader);", _structureUnmarshaller);
        Assert.Contains("var unmarshaller = NullableDateTimeUnmarshaller.Instance;", _structureUnmarshaller);
        Assert.Contains("""if (context.TestExpression("when", targetDepth, ref reader))""", _structureUnmarshaller);
    }

    [Fact]
    public void Structure_ScalarIsSet_UsesHasValue_StringIsSet_UsesNullCheck()
    {
        // Nullable value types check .HasValue; the string label member keeps the != null form.
        Assert.Contains("internal bool IsSetFlag() => this.Flag.HasValue;", _requestStructure);
        Assert.Contains("internal bool IsSetCreated() => this.Created.HasValue;", _requestStructure);
        Assert.Contains("internal bool IsSetId() => this.Id != null;", _requestStructure);
    }

    [Fact]
    public void StructureMarshaller_Scalars_UseCorrectWriterCalls()
    {
        Assert.Contains("public partial class DetailMarshaller", _structureMarshaller);
        Assert.Contains("if (requestObject.IsSetLevel())", _structureMarshaller);
        Assert.Contains("""context.Writer.WritePropertyName("level");""", _structureMarshaller);
        Assert.Contains("context.Writer.WriteNumberValue(requestObject.Level.Value);", _structureMarshaller);
        Assert.Contains("context.Writer.WriteNumberValue(Amazon.Util.AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(requestObject.At.Value));", _structureMarshaller);
    }

    [Fact]
    public void ScalarList_Resolves()
    {
        // Value-type scalar elements are supported (they route through JsonScalarMarshaller); enum elements
        // collapse to string and intEnum to a plain int, so only blob elements still throw (see
        // TypeMapperTests.UnsupportedCollectionElement_Throws).
        var json = """{ "type": "list", "member": { "target": "smithy.api#Integer" } }""";
        var list = TestModels.DeserializeShape(json);
        var id = ShapeId.Parse($"{Namespace}#TestList");

        // Non-sparse elements are non-nullable (List<int>), unlike a standalone int? member.
        Assert.Equal("List<int>", TypeMapper.MapType(list, _context));
    }
}
