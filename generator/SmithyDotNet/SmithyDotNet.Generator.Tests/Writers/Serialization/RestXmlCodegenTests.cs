using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Generation.Customizations;
using SmithyDotNet.Generator.Generation.Protocols;
using SmithyDotNet.Generator.Model;
using SmithyDotNet.Generator.Writers.Serialization;
using Xunit;

namespace SmithyDotNet.Generator.Tests.Writers.Serialization;

// restXml: HTTP bindings shared with restJson1, an XML body written through XmlMarshallerContext with a
// generated marshaller per structure, XML response/structure/exception unmarshallers over XmlUnmarshallerContext.
public class RestXmlCodegenTests
{
    private const string ModelFileName = "example-2023-01-01.normal.json";

    private static readonly GenerationContext Context = TestModels.Context("Codegen/restxml-model.json");
    private static readonly ShapeId Thing = ShapeId.Parse("com.example#Thing");
    private static readonly ShapeId NestedThing = ShapeId.Parse("com.example#NestedThing");
    private static readonly ShapeId Tag = ShapeId.Parse("com.example#Tag");
    private static readonly ShapeId ReorderMe = ShapeId.Parse("com.example#ReorderMe");
    private static readonly ShapeId ThingConflict = ShapeId.Parse("com.example#ThingConflict");

    private static string RequestMarshaller(GenerationContext context, string operationName) =>
        new XmlRequestMarshallerWriter(context, ModelFileName)
            .Write(context.Operations.Single(o => o.Name == operationName), TestContext.Current.CancellationToken);

    private static string StructureMarshaller(GenerationContext context, ShapeId shape) =>
        new XmlStructureMarshallerWriter(context, ModelFileName)
            .Write(context.Structures[shape], TestContext.Current.CancellationToken);

    private static string ResponseUnmarshaller(GenerationContext context, string operationName) =>
        new XmlResponseUnmarshallerWriter(context, ModelFileName)
            .Write(context.Operations.Single(o => o.Name == operationName), TestContext.Current.CancellationToken);

    private static string WriteExceptionUnmarshaller(GenerationContext context, ShapeId shape) =>
        new XmlExceptionUnmarshallerWriter(context, ModelFileName)
            .Write(context.Errors[shape], TestContext.Current.CancellationToken);

    private static GenerationContext ServiceContext(ServiceCustomizations service) =>
        TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), new CustomizationsModel { Service = service });

    [Fact]
    public void Protocol_ResolvesRestXml()
    {
        Assert.Equal(AWSProtocol.RestXml, Context.Protocol);
        Assert.True(Context.UsesHttpBindings);
    }

    [Fact]
    public void Request_Bindings()
    {
        var source = RequestMarshaller(Context, "PutThing");

        Assert.Contains("""request.HttpMethod = "POST";""", source);
        Assert.Contains("""request.Headers["x-trace"] = publicRequest.Trace;""", source);
        Assert.Contains("""request.AddPathResource("{id}", StringUtils.FromString(publicRequest.Id));""", source);
        Assert.Contains("""request.ResourcePath = "/things/{id}";""", source);
        Assert.Contains("""request.Parameters.Add("filter", StringUtils.FromString(publicRequest.Filter));""", source);
        Assert.Contains("request.UseQueryString = true;", source);
    }

    [Fact]
    public void Request_HttpChecksum_EmitsCallAfterPostMarshallCustomization()
    {
        var source = RequestMarshaller(Context, "PutChecksummedThing");

        Assert.Contains("publicRequest.ChecksumAlgorithm,", source);
        // With a checksum the stream exists even when the structure payload is unset (C2J PutBucketAcl).
        Assert.True(source.IndexOf("request.ContentStream = new PooledContentStream();", StringComparison.Ordinal) < source.IndexOf("if (publicRequest.IsSetDetails())", StringComparison.Ordinal));
        Assert.True(source.IndexOf("PostMarshallCustomization(request, publicRequest);", StringComparison.Ordinal) < source.IndexOf("ChecksumUtils.SetChecksumData(", StringComparison.Ordinal));
        Assert.True(source.IndexOf("ChecksumUtils.SetChecksumData(", StringComparison.Ordinal) < source.IndexOf("return request;", StringComparison.Ordinal));
    }

    [Fact]
    public void Request_HttpChecksum_NoBody_EmitsNoCall()
    {
        Assert.DoesNotContain("ChecksumUtils", RequestMarshaller(Context, "GetChecksummedThing"));
    }

    [Fact]
    public void Request_XmlBodyScaffoldAndRoot()
    {
        var source = RequestMarshaller(Context, "PutThing");

        Assert.Contains("request.ContentStream = new PooledContentStream();", source);
        Assert.Contains("var bufferTextWriter = new XMLEncodedBufferTextWriter(((PooledContentStream)request.ContentStream).BufferWriter);", source);
        Assert.Contains("var stringWriter = new XMLEncodedStringWriter(CultureInfo.InvariantCulture);", source);
        Assert.Contains("var context = new XmlMarshallerContext(request, xmlWriter);", source);
        Assert.Contains("""context.Writer.WriteStartElement("PutThingRequest", "http://example.com/doc/2023-01-01/");""", source);
        Assert.Contains("""request.Headers["Content-Type"] = "application/xml";""", source);
        Assert.Contains("""request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2023-01-01";""", source);
        Assert.Contains("catch (EncoderFallbackException e)", source);
        Assert.Contains("""throw new AmazonServiceException("Unable to marshall request to XML", e);""", source);
    }

    [Fact]
    public void Request_Scalars_UseStringUtilsWithValueUnwrap()
    {
        var source = RequestMarshaller(Context, "PutThing");

        Assert.Contains("""context.Writer.WriteElementString("ThingName", StringUtils.FromString(publicRequest.Name));""", source);
        Assert.Contains("""context.Writer.WriteElementString("count", StringUtils.FromInt(publicRequest.Count.Value));""", source);
        Assert.Contains("""context.Writer.WriteElementString("big", StringUtils.FromLong(publicRequest.Big.Value));""", source);
        // Full Numeric Type Support specification: decimal text, never through double.
        Assert.Contains("""context.Writer.WriteElementString("tiny", StringUtils.FromSByte(publicRequest.Tiny.Value));""", source);
        Assert.Contains("""context.Writer.WriteElementString("huge", StringUtils.FromBigInteger(publicRequest.Huge.Value, context.Request));""", source);
        Assert.Contains("""context.Writer.WriteElementString("precise", StringUtils.FromBigDecimal(publicRequest.Precise.Value, context.Request));""", source);
        Assert.Contains("""context.Writer.WriteElementString("flag", StringUtils.FromBool(publicRequest.Flag.Value));""", source);
        Assert.Contains("""context.Writer.WriteElementString("ratio", StringUtils.FromDouble(publicRequest.Ratio.Value));""", source);
        Assert.Contains("""context.Writer.WriteElementString("when", StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.When.Value));""", source);
    }

    [Fact]
    public void Request_Attribute_And_NestedStructureDelegates()
    {
        var source = RequestMarshaller(Context, "PutThing");

        Assert.Contains("""context.Writer.WriteAttributeString("region", StringUtils.FromString(publicRequest.Region));""", source);
        // The nested structure's element carries its @xmlNamespace and delegates to the structure marshaller.
        Assert.Contains("""context.Writer.WriteStartElement("nested", "http://example.com/nested");""", source);
        Assert.Contains("NestedThingMarshaller.Instance.Marshall(publicRequest.Nested, context);", source);
        Assert.DoesNotContain("publicRequest.Nested.Note", source);
    }

    [Fact]
    public void Request_Lists_WrappedAndFlattened()
    {
        var source = RequestMarshaller(Context, "PutThing");

        // Wrapped list of structures: a <tags> wrapper, items named by the list value's @xmlName (Tag),
        // each struct item null-guarded and delegated to its marshaller.
        Assert.Contains("""context.Writer.WriteStartElement("tags");""", source);
        Assert.Contains("foreach (var publicRequestTagsValue in publicRequestTags)", source);
        Assert.Contains("if (publicRequestTagsValue != null)", source);
        Assert.Contains("""context.Writer.WriteStartElement("Tag");""", source);
        Assert.Contains("TagMarshaller.Instance.Marshall(publicRequestTagsValue, context);", source);

        // Flattened scalar list: no wrapper element, each item named by the member @xmlName (Alias), via WriteValue.
        Assert.Contains("foreach (var publicRequestAliasesValue in publicRequestAliases)", source);
        Assert.Contains("""context.Writer.WriteStartElement("Alias");""", source);
        Assert.Contains("context.Writer.WriteValue(publicRequestAliasesValue);", source);
        Assert.DoesNotContain("""context.Writer.WriteStartElement("aliases");""", source);

        // A value-type scalar list element routes through StringUtils (not bare WriteValue), so special
        // floats serialize as Infinity/-Infinity/NaN per the restXml spec.
        Assert.Contains("context.Writer.WriteValue(StringUtils.FromDouble(publicRequestRatiosValue));", source);
    }

    [Fact]
    public void Request_Map_And_IdempotencyToken()
    {
        var source = RequestMarshaller(Context, "PutThing");

        Assert.Contains("""context.Writer.WriteStartElement("labels");""", source);
        Assert.Contains("foreach (var kvp in publicRequest.Labels)", source);
        Assert.Contains("""context.Writer.WriteStartElement("entry");""", source);
        Assert.Contains("""context.Writer.WriteElementString("key", kvp.Key);""", source);
        Assert.Contains("""context.Writer.WriteElementString("value", kvp.Value);""", source);

        // A value-type scalar map value routes through StringUtils (not kvp.Value.ToString(), which gives
        // True/False for bool and culture-dependent text for double/timestamp).
        Assert.Contains("""context.Writer.WriteElementString("value", StringUtils.FromDouble(kvp.Value));""", source);

        Assert.Contains("""context.Writer.WriteElementString("token", Guid.NewGuid().ToString());""", source);
    }

    [Fact]
    public void Request_NestedMap_RecursesWithDepthDisambiguatedLoops()
    {
        var source = RequestMarshaller(Context, "PutThing");

        // map<string, map<string,string>>: an outer <entry> whose <value> wraps the inner map's <entry>s,
        // the inner loop variable disambiguated by depth so it doesn't collide with the outer kvp.
        Assert.Contains("""context.Writer.WriteStartElement("nestedLabels");""", source);
        Assert.Contains("foreach (var kvp in publicRequest.NestedLabels)", source);
        Assert.Contains("foreach (var kvp1 in kvp.Value)", source);
        Assert.Contains("""context.Writer.WriteElementString("value", kvp1.Value);""", source);
    }

    [Fact]
    public void BlobBodyMember_Base64OnMarshall_MemoryStreamOnUnmarshall()
    {
        var request = RequestMarshaller(Context, "PutThing");
        Assert.Contains("""context.Writer.WriteElementString("data", StringUtils.FromMemoryStream(publicRequest.Data));""", request);

        var response = ResponseUnmarshaller(Context, "PutThing");
        Assert.Contains("""if (context.TestExpression("data", targetDepth))""", response);
        Assert.Contains("var unmarshaller = MemoryStreamUnmarshaller.Instance;", response);
    }

    [Fact]
    public void Request_StructurePayload_RootIsPayloadShapeAndDelegates()
    {
        var source = RequestMarshaller(Context, "PutPayload");

        // An unset structure/union payload sends an empty body, so the whole XML body is IsSet-guarded.
        Assert.Contains("if (publicRequest.IsSetDetails())", source);
        Assert.Contains("""context.Writer.WriteStartElement("NestedThing", "http://example.com/doc/2023-01-01/");""", source);
        Assert.Contains("NestedThingMarshaller.Instance.Marshall(publicRequest.Details, context);", source);
    }

    // S3's DeleteObjectsRequest: the payload's members are the request's, written under the payload's root unguarded (C2J).
    [Fact]
    public void Request_FlattenedPayload_WritesMembersUnderPayloadRoot()
    {
        var customizations = new CustomizationsModel();
        customizations.FlattenShapes["PutPayloadRequest"] = ["details"];
        var source = RequestMarshaller(TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations), "PutPayload");

        Assert.DoesNotContain("IsSetDetails", source);
        Assert.Contains("""context.Writer.WriteStartElement("NestedThing", "http://example.com/doc/2023-01-01/");""", source);
        Assert.Contains("""context.Writer.WriteElementString("note", StringUtils.FromString(publicRequest.Note));""", source);
        Assert.DoesNotContain("NestedThingMarshaller", source);
    }

    // S3's CopyObjectOutput: the payload's members are read straight into the response, one level under the root.
    [Fact]
    public void Response_FlattenedPayload_ReadsMembersIntoTheResponse()
    {
        var customizations = new CustomizationsModel();
        customizations.FlattenShapes["GetPayloadResponse"] = ["details"];
        var context = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);
        var source = new XmlResponseUnmarshallerWriter(context, ModelFileName)
            .Write(context.Operations.Single(o => o.Name == "GetPayload"), TestContext.Current.CancellationToken);

        // The members sit under the root element, which a body read at the document start descends past.
        Assert.Contains("if (context.IsStartOfDocument)", source);
        Assert.Contains("targetDepth += 1;", source);
        Assert.Contains("""if (context.TestExpression("note", targetDepth))""", source);
        Assert.Contains("unmarshalledObject.Note = unmarshaller.Unmarshall(context);", source);
        Assert.DoesNotContain("PayloadThingUnmarshaller", source);
    }

    // Listed by emitted name, as in S3's customizations. As in C2J, what the modeled members decide stays: the label,
    // UseQueryString (S3's UploadPartRequest.PartNumber) and the host prefix.
    [Fact]
    public void Request_ExcludeFromMarshalling_SkipsTheMembers()
    {
        var customizations = new CustomizationsModel();
        var modifier = TestCustomizations.RenameMember("trace", "TraceId");
        modifier.ExcludeFromMarshalling.AddRange(["TraceId", "meta", "filter", "extra", "name", "id"]);
        customizations.ShapeModifiers["PutThingRequest"] = modifier;
        customizations.ShapeModifiers["RegionOpRequest"] = new ShapeModifier { ExcludeFromMarshalling = ["region"] };
        var context = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);

        var source = RequestMarshaller(context, "PutThing");
        Assert.DoesNotContain("x-trace", source);
        Assert.DoesNotContain("x-meta-", source);
        Assert.DoesNotContain("publicRequest.Filter", source);
        Assert.DoesNotContain("publicRequest.Extra", source);
        Assert.DoesNotContain("ThingName", source);
        Assert.Contains("request.UseQueryString = true;", source);
        Assert.Contains("""request.AddPathResource("{id}", StringUtils.FromString(publicRequest.Id));""", source);

        var hostLabel = RequestMarshaller(context, "RegionOp");
        Assert.Contains("var hostPrefixLabels = new", hostLabel);
        Assert.Contains("""request.HostPrefix = $"{hostPrefixLabels.region}.";""", hostLabel);
    }

    // As in C2J: an excluded payload keeps the checksum call (S3's UploadPartRequest.InputStream), but with every
    // body member excluded there is no generated body and no call.
    [Fact]
    public void Request_ExcludeFromMarshalling_ChecksumCallFollowsC2J()
    {
        var customizations = new CustomizationsModel();
        customizations.ShapeModifiers["PutChecksummedBlobRequest"] = new ShapeModifier { ExcludeFromMarshalling = ["body"] };
        customizations.FlattenShapes["PutChecksummedThingRequest"] = ["details"];
        customizations.ShapeModifiers["PutChecksummedThingRequest"] = new ShapeModifier { ExcludeFromMarshalling = ["note", "nsAttr"] };
        var context = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);

        var payload = RequestMarshaller(context, "PutChecksummedBlob");
        Assert.DoesNotContain("publicRequest.Body", payload);
        Assert.Contains("ChecksumUtils.SetChecksumData(", payload);

        Assert.DoesNotContain("ChecksumUtils", RequestMarshaller(context, "PutChecksummedThing"));
    }

    [Fact]
    public void ExcludeFromUnmarshalling_SkipsTheMemberInResponseAndStructure()
    {
        var customizations = new CustomizationsModel();
        var response = TestCustomizations.RenameMember("created", "CreatedAt");
        response.ExcludeFromUnmarshalling.AddRange(["thingId", "CreatedAt"]);
        customizations.ShapeModifiers["PutThingResponse"] = response;
        customizations.ShapeModifiers["Thing"] = new ShapeModifier { ExcludeFromUnmarshalling = ["arn"] };
        var context = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);

        var responseSource = ResponseUnmarshaller(context, "PutThing");
        Assert.DoesNotContain("x-thing-id", responseSource);
        Assert.DoesNotContain("""context.TestExpression("created", targetDepth)""", responseSource);
        Assert.Contains("""if (context.TestExpression("props", targetDepth))""", responseSource);

        var structureSource = new XmlStructureUnmarshallerWriter(context, ModelFileName)
            .Write(context.Structures[Thing], TestContext.Current.CancellationToken);
        Assert.DoesNotContain("""context.TestExpression("arn", targetDepth)""", structureSource);
        Assert.Contains("""if (context.TestExpression("detail", targetDepth))""", structureSource);
    }

    // S3's UploadPartOutput.PartNumber: as in C2J, no body member left means no UnmarshallResult.
    [Fact]
    public void Response_ExcludeFromUnmarshalling_EveryBodyMember_EmitsNoUnmarshallResult()
    {
        var customizations = new CustomizationsModel();
        customizations.ShapeModifiers["PutThingResponse"] = new ShapeModifier { ExcludeFromUnmarshalling = ["created", "data", "things", "props", "nestedProps"] };
        var context = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);

        Assert.DoesNotContain("UnmarshallResult", ResponseUnmarshaller(context, "PutThing"));
    }

    // S3's GetObjectOutput (a header and Metadata's prefix headers) and GetBucketWebsiteOutput (body members, read into
    // an object the result code creates).
    [Fact]
    public void InjectUnmarshallCode_ReplacesTheMemberRead()
    {
        var customizations = new CustomizationsModel();
        var modifier = TestCustomizations.Modify("arn", new PropertyModifier { InjectUnmarshallCode = ["ArnUnmarshall(context, unmarshalledObject);"] });
        TestCustomizations.Modify("meta", new PropertyModifier { InjectUnmarshallCode = ["MetaUnmarshall(context, unmarshalledObject);"] }, modifier);
        customizations.ShapeModifiers["GetThingResponse"] = modifier with { InjectUnmarshallResultCode = ["Prepare(unmarshalledObject);"] };
        customizations.ShapeModifiers["PutThingResponse"] = TestCustomizations.Modify("thingId", new PropertyModifier { InjectUnmarshallCode = ["ThingIdUnmarshall(context, unmarshalledObject);"] });
        var context = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);

        var source = ResponseUnmarshaller(context, "GetThing");
        var beforeLoop = source[..source.IndexOf("while (context.Read())", StringComparison.Ordinal)];
        Assert.Contains("Prepare(unmarshalledObject);", beforeLoop);
        Assert.Contains("ArnUnmarshall(context, unmarshalledObject);", source);
        Assert.DoesNotContain("unmarshalledObject.Arn =", source);
        Assert.Contains("MetaUnmarshall(context, unmarshalledObject);", source);
        Assert.DoesNotContain("headersForMeta", source);

        var putThing = ResponseUnmarshaller(context, "PutThing");
        Assert.Contains("ThingIdUnmarshall(context, unmarshalledObject);", putThing);
        Assert.DoesNotContain("x-thing-id", putThing);
    }

    // S3's GetBucketCorsOutput.Configuration.
    [Fact]
    public void Response_SkipXmlTestExpression_ReadsTheMemberWithoutMatchingItsName()
    {
        var customizations = new CustomizationsModel();
        customizations.ShapeModifiers["GetThingResponse"] = new ShapeModifier { SkipXmlTestExpression = ["arn"] };
        var source = ResponseUnmarshaller(TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations), "GetThing");
        Assert.DoesNotContain("TestExpression", source);
        Assert.Contains("unmarshalledObject.Arn = unmarshaller.Unmarshall(context);", source);
        Assert.Contains("continue;", source);
    }

    // S3's FilterRule.Name, and PutObjectRequest.ContentType: an excluded header, which hand-written code sends.
    [Fact]
    public void Request_SkipXmlIsSet_SendsTheElementUnguarded()
    {
        var customizations = new CustomizationsModel();
        var modifier = TestCustomizations.Modify("trace", new PropertyModifier { SkipXmlIsSet = true });
        modifier.ExcludeFromMarshalling.Add("trace");
        customizations.ShapeModifiers["PutThingRequest"] = TestCustomizations.Modify("name", new PropertyModifier { SkipXmlIsSet = true }, modifier);
        var source = RequestMarshaller(TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations), "PutThing");

        Assert.DoesNotContain("x-trace", source);
        Assert.DoesNotContain("publicRequest.IsSetName()", source);
        Assert.Contains("""context.Writer.WriteElementString("ThingName", StringUtils.FromString(publicRequest.Name));""", source);
    }

    [Theory]
    [InlineData("filter", "Filter", false)]
    [InlineData("trace", "Trace", false)]
    [InlineData("region", "Region", false)]
    [InlineData("count", "Count", false)]
    [InlineData("token", "Token", false)]
    // An excluded label is still written.
    [InlineData("id", "Id", true)]
    public void Request_SkipXmlIsSet_NotAStringElement_Throws(string member, string property, bool excluded)
    {
        var customizations = new CustomizationsModel();
        var modifier = TestCustomizations.Modify(member, new PropertyModifier { SkipXmlIsSet = true });
        if (excluded)
        {
            modifier.ExcludeFromMarshalling.Add(member);
        }

        customizations.ShapeModifiers["PutThingRequest"] = modifier;
        var context = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);

        var ex = Assert.Throws<GeneratorException>(() => RequestMarshaller(context, "PutThing"));
        Assert.Equal($"shapeModifiers['PutThingRequest'] sets skipXmlIsSet on member '{property}', which is only supported for a string body element.", ex.Message);
    }

    // S3's Delete.Objects: the flattened target loses its IsSet, the request that takes the member keeps its own.
    [Fact]
    public void Request_SkipXmlIsSet_OnAFlattenedTarget_KeepsTheRequestGuard()
    {
        var customizations = new CustomizationsModel();
        customizations.FlattenShapes["PutPayloadRequest"] = ["details"];
        customizations.ShapeModifiers["NestedThing"] = TestCustomizations.Modify("nsAttr", new PropertyModifier { SkipXmlIsSet = true });
        var source = RequestMarshaller(TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations), "PutPayload");

        Assert.Contains("if (publicRequest.IsSetNsAttr())", source);
    }

    // A header keeps its IsSet guard, a body member does not.
    [Fact]
    public void InjectMarshallCode_ReplacesTheMemberWrite()
    {
        var customizations = new CustomizationsModel();
        var modifier = TestCustomizations.Modify("trace", new PropertyModifier { InjectMarshallCode = ["TraceMarshall(request, publicRequest);"] });
        TestCustomizations.Modify("meta", new PropertyModifier { SkipXmlIsSet = true, InjectMarshallCode = ["MetaMarshall(request, publicRequest);"] }, modifier);
        TestCustomizations.Modify("nested", new PropertyModifier { InjectMarshallCode = ["NestedMarshall(publicRequest, xmlWriter);"] }, modifier);
        customizations.ShapeModifiers["PutThingRequest"] = modifier;
        var source = RequestMarshaller(TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations), "PutThing");

        Assert.DoesNotContain("x-trace", source);
        Assert.Contains("if (publicRequest.IsSetTrace())", source);
        Assert.True(source.IndexOf("if (publicRequest.IsSetTrace())", StringComparison.Ordinal) < source.IndexOf("TraceMarshall(request, publicRequest);", StringComparison.Ordinal));
        Assert.Contains("MetaMarshall(request, publicRequest);", source);
        Assert.DoesNotContain("IsSetMeta()", source);
        Assert.Contains("NestedMarshall(publicRequest, xmlWriter);", source);
        Assert.DoesNotContain("IsSetNested()", source);
    }

    [Fact]
    public void Request_InjectMarshallCodeInPayload_WithoutAnXmlBody_Throws()
    {
        var customizations = new CustomizationsModel();
        customizations.ShapeModifiers["GetThingRequest"] = new ShapeModifier { InjectMarshallCodeInPayload = ["Sort(publicRequest);"] };
        var context = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);

        var ex = Assert.Throws<GeneratorException>(() => RequestMarshaller(context, "GetThing"));
        Assert.Equal("shapeModifiers['GetThingRequest'] sets injectMarshallCodeInPayload, but the request has no XML body.", ex.Message);
    }

    // S3's PutBucketRequest.
    [Fact]
    public void Request_InjectMarshallCodeInPayload_WritesBeforeTheRootAndItsGuard()
    {
        var customizations = new CustomizationsModel();
        var modifier = TestCustomizations.Modify("details", new PropertyModifier { InjectMarshallCode = ["OpenRoot(xmlWriter, region);"] });
        customizations.ShapeModifiers["PutPayloadRequest"] = modifier with { InjectMarshallCodeInPayload = ["var region = RegionMarshall(xmlWriter, publicRequest);"] };
        customizations.ShapeModifiers["PutThingRequest"] = new ShapeModifier { InjectMarshallCodeInPayload = ["Sort(publicRequest);"] };
        var context = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);
        var source = RequestMarshaller(context, "PutPayload");

        var guard = source.IndexOf("if (publicRequest.IsSetDetails())", StringComparison.Ordinal);
        Assert.True(source.IndexOf("var region = RegionMarshall(xmlWriter, publicRequest);", StringComparison.Ordinal) < guard);
        Assert.True(guard < source.IndexOf("OpenRoot(xmlWriter, region);", StringComparison.Ordinal));
        Assert.DoesNotContain("WriteStartElement", source);

        // S3's CompleteMultipartUploadRequest, whose payload is flattened into body members.
        var body = RequestMarshaller(context, "PutThing");
        Assert.Contains("Sort(publicRequest);", body);
        Assert.True(body.IndexOf("Sort(publicRequest);", StringComparison.Ordinal) < body.IndexOf("""context.Writer.WriteStartElement("PutThingRequest",""", StringComparison.Ordinal));
    }

    [Fact]
    public void Response_S3UnwrappedXmlOutput_ReadsTheMemberAtTheRoot()
    {
        var source = ResponseUnmarshaller(Context, "GetLocation");

        Assert.Contains("int targetDepth = 1;", source);
        Assert.DoesNotContain("context.IsStartOfDocument", source);
        Assert.Contains("""if (context.TestExpression("location", targetDepth))""", source);
    }

    [Fact]
    public void Request_HostPrefix_SkippedWhenHostLabelIsContextParam()
    {
        // S3 Control shape: the @hostLabel is also a @contextParam, so the endpoint ruleset already puts
        // the value in the host. Emitting request.HostPrefix here would duplicate it, so it is skipped.
        var skipped = RequestMarshaller(Context, "AccountOp");
        Assert.DoesNotContain("request.HostPrefix", skipped);

        // A plain @hostLabel (no @contextParam) still emits the prefix.
        var emitted = RequestMarshaller(Context, "RegionOp");
        Assert.Contains("""request.HostPrefix = $"{hostPrefixLabels.region}.";""", emitted);
    }

    // S3 object keys can start with '/'.
    [Fact]
    public void Request_KeepGreedyLabelLeadingSlash_SendsValueAsIs()
    {
        var service = new ServiceCustomizations { KeepGreedyLabelLeadingSlash = true };
        var source = RequestMarshaller(ServiceContext(service), "GetItem");

        Assert.Contains("""request.AddPathResource("{Key+}", StringUtils.FromString(publicRequest.Key));""", source);
    }

    // S3's Bucket: the endpoint resolver adds it to the URL.
    [Fact]
    public void Request_EndpointResolvedLabel_LeavesThePath()
    {
        var service = new ServiceCustomizations { EndpointResolvedLabel = "Container" };
        var source = RequestMarshaller(ServiceContext(service), "GetItem");

        Assert.Contains("if (!publicRequest.IsSetContainer())", source);
        Assert.DoesNotContain("{Container}", source);
    }

    [Fact]
    public void Request_EndpointResolvedLabel_AloneInThePath_LeavesTheRoot()
    {
        var service = new ServiceCustomizations { EndpointResolvedLabel = "Container" };
        var source = RequestMarshaller(ServiceContext(service), "ListItems");
        Assert.Contains("""request.ResourcePath = "/";""", source);
    }

    [Fact]
    public void Request_EndpointResolvedLabel_Greedy_StaysInThePath()
    {
        var service = new ServiceCustomizations { EndpointResolvedLabel = "Container" };
        var source = RequestMarshaller(ServiceContext(service), "GetContainerPath");
        Assert.Contains("""request.AddPathResource("{Container+}", StringUtils.FromString(publicRequest.Container.TrimStart('/')));""", source);
    }

    [Fact]
    public void Request_EndpointResolvedLabel_WithSkipUriPropertyValidation_HasNoRequiredCheck()
    {
        var service = new ServiceCustomizations { EndpointResolvedLabel = "Container" };
        var customizations = new CustomizationsModel { Service = service, SkipUriPropertyValidation = ["Container"] };
        var context = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);
        var source = RequestMarshaller(context, "GetItem");
        Assert.DoesNotContain("Container", source);
    }

    // C2J's S3 marshallers throw ArgumentException for an unset bucket or key, except in a few operations.
    [Fact]
    public void Request_RequiredLabelServiceExceptionOperations_OthersThrowArgumentException()
    {
        var service = new ServiceCustomizations { EndpointResolvedLabel = "Container", RequiredLabelServiceExceptionOperations = ["ListItems"] };
        var context = ServiceContext(service);

        var source = RequestMarshaller(context, "GetItem");
        Assert.Contains("if (string.IsNullOrEmpty(publicRequest.Container))", source);
        Assert.Contains("""throw new System.ArgumentException("Key is a required property and must be set before making this call.", "GetItemRequest.Key");""", source);
        Assert.DoesNotContain("IsSetKey", source);

        var listed = RequestMarshaller(context, "ListItems");
        Assert.Contains("if (!publicRequest.IsSetContainer())", listed);
    }

    [Fact]
    public void Request_Get_NoBody()
    {
        var source = RequestMarshaller(Context, "GetThing");

        Assert.Contains("""request.HttpMethod = "GET";""", source);
        Assert.Contains("""request.ResourcePath = "/things/{id}";""", source);
        Assert.DoesNotContain("Content-Type", source);
        Assert.DoesNotContain("XmlWriter.Create", source);
        Assert.DoesNotContain("XAmzApiVersion", source);
    }

    [Fact]
    public void StructureMarshaller_WritesMembersAndDelegatesNested()
    {
        var tag = StructureMarshaller(Context, Tag);
        Assert.Contains("public partial class TagMarshaller : IRequestMarshaller<Tag, XmlMarshallerContext>", tag);
        Assert.Contains("public void Marshall(Tag requestObject, XmlMarshallerContext context)", tag);
        Assert.Contains("if (requestObject == null) return;", tag);
        Assert.Contains("""context.Writer.WriteElementString("key", StringUtils.FromString(requestObject.Key));""", tag);
        Assert.Contains("""context.Writer.WriteElementString("value", StringUtils.FromString(requestObject.Value));""", tag);
        Assert.Contains("public readonly static TagMarshaller Instance = new TagMarshaller();", tag);

        var nested = StructureMarshaller(Context, NestedThing);
        Assert.Contains("""context.Writer.WriteElementString("note", StringUtils.FromString(requestObject.Note));""", nested);
        // A prefixed @xmlName attribute ("xsi:nsAttr") splits into the prefixed WriteAttributeString overload
        // (XmlWriter rejects a ':' in a local name); the prefix is declared on an ancestor element.
        Assert.Contains("""context.Writer.WriteAttributeString("xsi", "nsAttr", null, StringUtils.FromString(requestObject.NsAttr));""", nested);

        var nestedUnmarshaller = new XmlStructureUnmarshallerWriter(Context, ModelFileName)
            .Write(Context.Structures[NestedThing], TestContext.Current.CancellationToken);
        Assert.Contains("""if (context.TestExpression("@nsAttr", targetDepth - 1))""", nestedUnmarshaller);
    }

    [Fact]
    public void StructureMarshaller_InjectMarshallCode_ReplacesTheMemberWrite()
    {
        var customizations = new CustomizationsModel();
        customizations.ShapeModifiers["NestedThing"] = TestCustomizations.Modify("note", new PropertyModifier { InjectMarshallCode = ["NoteMarshall(requestObject, context);"] });
        var source = StructureMarshaller(TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations), NestedThing);

        Assert.Contains("NoteMarshall(requestObject, context);", source);
        Assert.DoesNotContain("IsSetNote()", source);
    }

    [Fact]
    public void Response_BodyLoop_HeadersAndStatusCode()
    {
        var source = ResponseUnmarshaller(Context, "PutThing");

        Assert.Contains("public partial class PutThingResponseUnmarshaller : XmlResponseUnmarshaller", source);
        Assert.Contains("private static void UnmarshallResult(XmlUnmarshallerContext context, PutThingResponse unmarshalledObject)", source);
        Assert.Contains("int targetDepth = originalDepth + 1;", source);
        Assert.Contains("if (context.IsStartOfDocument)", source);

        Assert.Contains("""if (context.TestExpression("created", targetDepth))""", source);
        Assert.Contains("var unmarshaller = NullableDateTimeUnmarshaller.Instance;", source);
        Assert.Contains("""if (context.TestExpression("things/member", targetDepth))""", source);
        Assert.Contains("unmarshalledObject.Things = new List<Thing>();", source);
        Assert.Contains("unmarshalledObject.Things.Add(unmarshaller.Unmarshall(context));", source);
        Assert.Contains("""if (context.TestExpression("props", targetDepth))""", source);
        Assert.Contains("""new XmlDictionaryUnmarshaller<string, string, StringUnmarshaller, StringUnmarshaller>(StringUnmarshaller.Instance, StringUnmarshaller.Instance, "key", "value");""", source);

        Assert.Contains("""if (context.ResponseData.IsHeaderPresent("x-thing-id"))""", source);
        Assert.Contains("""unmarshalledObject.ThingId = context.ResponseData.GetHeaderValue("x-thing-id");""", source);
        Assert.Contains("unmarshalledObject.Status = (int)context.ResponseData.StatusCode;", source);
    }

    [Fact]
    public void Response_NestedMap_UsesNestedDictionaryUnmarshaller()
    {
        var source = ResponseUnmarshaller(Context, "PutThing");

        Assert.Contains("""if (context.TestExpression("nestedProps", targetDepth))""", source);
        Assert.Contains(
            """new XmlDictionaryUnmarshaller<string, Dictionary<string, string>, StringUnmarshaller, XmlDictionaryUnmarshaller<string, string, StringUnmarshaller, StringUnmarshaller>>(StringUnmarshaller.Instance, new XmlDictionaryUnmarshaller<string, string, StringUnmarshaller, StringUnmarshaller>(StringUnmarshaller.Instance, StringUnmarshaller.Instance, "key", "value"), "key", "value")""",
            source);
    }

    [Fact]
    public void Response_ErrorDispatch()
    {
        var source = ResponseUnmarshaller(Context, "PutThing");

        Assert.Contains("ErrorResponse errorResponse = XmlErrorResponseUnmarshaller.GetInstance().Unmarshall(context);", source);
        Assert.Contains("using (var contextCopy = new XmlUnmarshallerContext(streamCopy, false, context.ResponseData))", source);
        Assert.Contains("""if (errorResponse.Code != null && errorResponse.Code.Equals("ThingConflict"))""", source);
        Assert.Contains("return ThingConflictExceptionUnmarshaller.Instance.Unmarshall(contextCopy, errorResponse);", source);
        Assert.Contains("return new AmazonExampleException(errorResponse.Message, innerException, errorResponse.Type, errorResponse.Code, errorResponse.RequestId, statusCode);", source);
    }

    [Theory]
    [InlineData(null, "Body")]
    [InlineData("StreamResponse", "ResponseStream")]
    public void Response_StreamingBlobPayload_AssignsRawStreamAndOverridesHasStreamingProperty(string? streamingResponseBaseClass, string property)
    {
        var source = ResponseUnmarshaller(ServiceContext(new ServiceCustomizations { StreamingResponseBaseClass = streamingResponseBaseClass }), "GetThingStream");

        Assert.Contains($"unmarshalledObject.{property} = context.Stream;", source);
        Assert.Contains("public override bool HasStreamingProperty => true;", source);
    }

    [Fact]
    public void Response_WithCustomErrorHandling_OverridesUnmarshallExceptionOnlyForModeledErrors()
    {
        var context = ServiceContext(TestCustomizations.ErrorHandling());

        var withErrors = ResponseUnmarshaller(context, "PutThing");
        var withoutErrors = ResponseUnmarshaller(context, "GetThing");

        Assert.Contains("public partial class PutThingResponseUnmarshaller : S3ReponseUnmarshaller", withErrors);
        Assert.Contains("UnmarshallException", withErrors);
        Assert.Contains("public partial class GetThingResponseUnmarshaller : S3ReponseUnmarshaller", withoutErrors);
        Assert.DoesNotContain("UnmarshallException", withoutErrors);
        Assert.Contains("UnmarshallException", ResponseUnmarshaller(Context, "GetThing"));
    }

    [Fact]
    public void Response_WithCustomErrorHandling_ParsesWithErrorResponseUnmarshaller()
    {
        var source = ResponseUnmarshaller(ServiceContext(TestCustomizations.ErrorHandling()), "PutThing");

        Assert.Contains("S3ErrorResponse errorResponse = S3ErrorResponseUnmarshaller.Instance.Unmarshall(context);", source);
    }

    [Fact]
    public void Response_WithCustomErrorHandling_DispatchesModeledErrorsOnlyWithABody()
    {
        var custom = ResponseUnmarshaller(ServiceContext(TestCustomizations.ErrorHandling()), "PutThing");
        var standard = ResponseUnmarshaller(Context, "PutThing");

        Assert.Contains("if (responseBodyBytes.Length > 0)", custom);
        Assert.Contains("errorResponse.Code.Equals(", standard);
        Assert.DoesNotContain("if (responseBodyBytes.Length > 0)", standard);
    }

    [Fact]
    public void Response_WithCustomErrorHandling_FallsBackToExceptionFactory()
    {
        var source = ResponseUnmarshaller(ServiceContext(TestCustomizations.ErrorHandling()), "PutThing");

        Assert.Contains("return base.ConstructS3Exception(context, errorResponse, innerException, statusCode);", source);
    }

    [Fact]
    public void StructureUnmarshaller()
    {
        var source = new XmlStructureUnmarshallerWriter(Context, ModelFileName)
            .Write(Context.Structures[Thing], TestContext.Current.CancellationToken);

        Assert.Contains("public partial class ThingUnmarshaller : IXmlUnmarshaller<Thing, XmlUnmarshallerContext>", source);
        Assert.Contains("public Thing Unmarshall(XmlUnmarshallerContext context)", source);
        Assert.Contains("targetDepth += 2;", source);
        Assert.Contains("""if (context.TestExpression("arn", targetDepth))""", source);
        Assert.Contains("unmarshalledObject.Arn = unmarshaller.Unmarshall(context);", source);
    }

    [Fact]
    public void ExceptionUnmarshaller()
    {
        var source = WriteExceptionUnmarshaller(Context, ThingConflict);

        Assert.Contains("public partial class ThingConflictExceptionUnmarshaller : IXmlErrorResponseUnmarshaller<ThingConflictException, XmlUnmarshallerContext>", source);
        Assert.Contains("throw new NotImplementedException();", source);
        Assert.Contains("public ThingConflictException Unmarshall(XmlUnmarshallerContext context, Amazon.Runtime.Internal.ErrorResponse errorResponse)", source);
        Assert.Contains("ThingConflictException unmarshalledObject = new ThingConflictException(errorResponse.Message, errorResponse.InnerException, errorResponse.Type, errorResponse.Code, errorResponse.RequestId, errorResponse.StatusCode);", source);
        // restXml keeps its template's depth-less suffix match and unbounded read loop
        // (RestXmlExceptionUnmarshaller.tt); only awsQuery depth-qualifies them.
        Assert.Contains("while (context.Read())", source);
        Assert.Contains("""if (context.TestExpression("reason"))""", source);
        Assert.DoesNotContain("context.ReadAtDepth(originalDepth)", source);
        Assert.Contains("unmarshalledObject.Reason = unmarshaller.Unmarshall(context);", source);
    }

    [Fact]
    public void ExceptionUnmarshaller_WithCustomErrorHandling_PassesIds()
    {
        var source = WriteExceptionUnmarshaller(ServiceContext(TestCustomizations.ErrorHandling()), ThingConflict);

        Assert.Contains("errorResponse.StatusCode, (errorResponse as S3ErrorResponse)?.Id2, (errorResponse as S3ErrorResponse)?.AmzCfId);", source);
    }

    [Fact]
    public void AllowEmptyResult_SkipsBodyParseOnEmptySuccess()
    {
        var customizations = new CustomizationsModel
        {
            OperationModifiers = { ["PutThing"] = new OperationModifier { AllowEmptyResult = true } },
        };
        var context = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);
        var source = new XmlResponseUnmarshallerWriter(context, ModelFileName)
            .Write(context.Operations.Single(o => o.Name == "PutThing"), TestContext.Current.CancellationToken);

        Assert.Contains("if (context.ResponseData.IsSuccessStatusCode && context.ResponseData.ContentLength == 0)", source);
    }

    // Writers look hooks up by the C# name; the modifier stays keyed by the modeled one.
    [Fact]
    public void RenamedOperation_KeepsModeledKeyHooks()
    {
        var customizations = new CustomizationsModel();
        customizations.OperationModifiers["PutThing"] = new OperationModifier { Name = "StoreThing", AllowEmptyResult = true };
        var context = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);
        var source = new XmlResponseUnmarshallerWriter(context, ModelFileName)
            .Write(context.Operations.Single(o => o.Name == "StoreThing"), TestContext.Current.CancellationToken);

        Assert.Contains("public partial class StoreThingResponseUnmarshaller : XmlResponseUnmarshaller", source);
        Assert.Contains("if (context.ResponseData.IsSuccessStatusCode && context.ResponseData.ContentLength == 0)", source);
    }

    [Fact]
    public void RetainOriginalMemberOrdering_KeepsDeclarationOrder()
    {
        var retained = new CustomizationsModel { RetainOriginalMemberOrdering = true };
        var retainedContext = TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), retained);
        var retainedSource = StructureMarshaller(retainedContext, ReorderMe);
        // Declaration order: zebra before apple.
        Assert.True(retainedSource.IndexOf("WriteElementString(\"zebra\"", StringComparison.Ordinal)
            < retainedSource.IndexOf("WriteElementString(\"apple\"", StringComparison.Ordinal));

        // Default: sorted by property name, so apple before zebra.
        var sortedSource = StructureMarshaller(Context, ReorderMe);
        Assert.True(sortedSource.IndexOf("WriteElementString(\"apple\"", StringComparison.Ordinal)
            < sortedSource.IndexOf("WriteElementString(\"zebra\"", StringComparison.Ordinal));
    }

    private static GenerationContext SwapContext(string shape, string member, DataTypeSwap swap)
    {
        var swaps = new Dictionary<string, DataTypeSwap>();
        swaps[member] = swap;
        var customizations = new CustomizationsModel();
        customizations.DataTypeSwaps[shape] = swaps;
        return TestModels.Context(TestModels.Load("Codegen/restxml-model.json"), customizations);
    }

    // S3's TopicConfiguration.Events and ListObjectsOutput.CommonPrefixes: the modeled unmarshaller would build a Thing.
    [Fact]
    public void Response_SwappedList_ReadsEachItemWithTheSwapUnmarshaller()
    {
        var context = SwapContext("PutThingResponse", "things", new DataTypeSwap { Type = "List<string>", Unmarshaller = "ThingArnUnmarshaller" });

        var source = ResponseUnmarshaller(context, "PutThing");

        Assert.Contains("unmarshalledObject.Things = new List<string>();", source);
        Assert.Contains("var unmarshaller = ThingArnUnmarshaller.Instance;", source);
        Assert.Contains("unmarshalledObject.Things.Add(unmarshaller.Unmarshall(context));", source);
    }

    // S3's GetBucketWebsiteOutput.ErrorDocument: a string read from the Key inside <ErrorDocument>.
    [Fact]
    public void Response_SwapWithAPath_TestsTheNestedElement()
    {
        var context = SwapContext("GetWebsiteResponse", "ErrorDocument", new DataTypeSwap { Type = "string", AlternateLocationName = "ErrorDocument/Key" });
        context.Customizations.ShapeModifiers["GetWebsiteResponse"] = TestCustomizations.Modify("ErrorDocument", new PropertyModifier { InjectUnmarshallCode = ["ReadErrorDocument(context, unmarshalledObject);"] });

        var source = ResponseUnmarshaller(context, "GetWebsite");

        Assert.Contains("""if (context.TestExpression("ErrorDocument/Key", targetDepth))""", source);
        Assert.Contains("ReadErrorDocument(context, unmarshalledObject);", source);
    }

    [Theory]
    [InlineData("PutThingResponse", "things", "PutThing", "dataTypeSwap swaps list member 'Things' without an Unmarshaller; name one, or read the member with injectUnmarshallCode.")]
    [InlineData("GetWebsiteResponse", "ErrorDocument", "GetWebsite", "dataTypeSwap swaps structure member 'ErrorDocument'; read it with injectUnmarshallCode.")]
    public void Response_SwappedListOrStructure_Throws(string shape, string member, string operation, string expectedMessage)
    {
        var context = SwapContext(shape, member, new DataTypeSwap { Type = "string" });

        var ex = Assert.Throws<GeneratorException>(() => ResponseUnmarshaller(context, operation));
        Assert.Equal(expectedMessage, ex.Message);
    }

    // S3's CopyObjectRequest.Metadata, a MetadataCollection.
    [Fact]
    public void Request_SwappedPrefixHeaders_Throws()
    {
        var context = SwapContext("PutThingRequest", "meta", new DataTypeSwap { Type = "MetadataCollection" });
        var ex = Assert.Throws<GeneratorException>(() => RequestMarshaller(context, "PutThing"));
        Assert.Equal("dataTypeSwap on @httpPrefixHeaders member 'Meta' can't be written; send it with injectMarshallCode or excludeFromMarshalling.", ex.Message);
    }

    [Theory]
    [InlineData("nested", "Nested", "string", null)]
    [InlineData("count", "Count", "int?", "count/value")]
    public void Request_SwapTheMarshallerCannotWrite_Throws(string member, string property, string type, string? path)
    {
        var context = SwapContext("PutThingRequest", member, new DataTypeSwap { Type = type, AlternateLocationName = path });

        var ex = Assert.Throws<GeneratorException>(() => RequestMarshaller(context, "PutThing"));
        Assert.Equal($"dataTypeSwap on member '{property}' of 'PutThingRequest' swaps a structure or names a path, which the restXml marshaller can't write; write it with injectMarshallCode.", ex.Message);
    }
}
