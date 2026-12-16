using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Generation.Customizations;
using SmithyDotNet.Generator.Model;
using SmithyDotNet.Generator.Model.Shapes;
using SmithyDotNet.Generator.Model.Traits;
using SmithyDotNet.Generator.Writers.Serialization;

namespace SmithyDotNet.Generator.Writers;

/// <summary>
/// A member's resolved type, or (recursively via <see cref="ListElement"/> / <see cref="MapValue"/>)
/// the type nested inside a collection. One definition shared by all of them instead of independent
/// copies of the same flags.
/// </summary>
/// <param name="DotNetType">The .NET type name; a <c>dataTypeSwap</c> member's swapped type.</param>
/// <param name="Target">The resolved (modeled) shape this describes, even for a swapped member. The (un)marshaller writers pattern match on it
/// (<c>IntegerShape</c>, <c>TimestampShape</c>, ...) rather than on the .NET type name. For a collection
/// element/value an enum has already collapsed to a <c>StringShape</c> (see <see cref="TypeMapper.CollectionElementTarget"/>).</param>
/// <param name="IsNullableValueType">True when a value-type scalar is nullable in this position: a standalone
/// member (the V4 convention, <c>int?</c>) or a <c>@sparse</c> collection element. False for a non-sparse
/// element (<c>List&lt;int&gt;</c>) and for anything that is not a value-type scalar. Selects <c>.Value</c>
/// unwrapping in the writers and <c>.HasValue</c> in <see cref="Member.IsSetExpression"/>. For a swapped
/// member it describes the swapped type (<c>DateTime?</c> is, <c>string</c> is not).</param>
/// <param name="IsStructure">True if this targets a structure shape.</param>
/// <param name="IsString">True if this targets a string shape.</param>
/// <param name="IsCollection">True if this is itself a list or map, or a scalar swapped to a <c>List&lt;&gt;</c> or
/// <c>Dictionary&lt;&gt;</c> (S3's <c>TagSet</c> header), which gets the same default and <c>IsSet</c> check as in C2J.</param>
/// <param name="IsEnum">True if this targets an enum shape; marshals as a string (see <see cref="MarshalsAsString"/>).</param>
/// <param name="IsBlob">True if this targets a blob shape. A non-streaming blob maps to <c>MemoryStream</c>
/// (supported as an <c>@httpPayload</c> body or a JSON body member — base64 string on the wire); a
/// <c>@streaming</c> blob (<see cref="IsStreaming"/>) maps to <c>Stream</c> and is only an <c>@httpPayload</c>
/// body. A non-streaming blob is also a valid list element / map value (base64, like a body member); a
/// streaming blob is not. Not supported as a header or query.</param>
/// <param name="IsStreaming">True if this targets a <c>@streaming</c> blob (maps to <c>Stream</c>, not
/// <c>MemoryStream</c>). The request marshals identically to a non-streaming blob payload, but the response
/// assigns the raw response stream instead of buffering it into a <c>MemoryStream</c>.</param>
/// <param name="RequiresLength">True if this targets a blob carrying <c>@requiresLength</c>. A streaming
/// blob payload then requires a seekable stream so the marshaller can set Content-Length (no chunked body).</param>
/// <param name="IsDocument">True if this targets a document shape (maps to <c>Amazon.Runtime.Documents.Document</c>);
/// (un)marshals wholesale through the runtime document transforms.</param>
/// <param name="IsTimestamp">True if this targets a timestamp shape (maps to <c>DateTime</c>/<c>DateTime?</c>).
/// A timestamp's wire form is format-dependent (see <see cref="TimestampFormat"/>), so writers branch on it
/// rather than on the .NET type name.</param>
/// <param name="IsEventStream">True if this targets a <c>@streaming</c> union (or structure) — an event
/// stream. The member maps to the generated <c>EnumerableEventOutputStream</c> subclass; the response
/// unmarshaller assigns it a new instance wrapping the raw response stream rather than reading the body.</param>
/// <param name="ListElement">The list element's type; set only for a list, null otherwise. An enum element
/// is described as a plain <c>string</c>, so <see cref="IsEnum"/> is never set on an element descriptor.</param>
/// <param name="MapValue">The map value's type; set only for a map, null otherwise. A map's key always
/// targets a string shape (Smithy requires it), so no key descriptor is carried. An enum value collapses to
/// <c>string</c> like a list element does.</param>
/// <param name="TimestampFormat">The explicit <c>@timestampFormat</c> (<c>date-time</c>/<c>http-date</c>/
/// <c>epoch-seconds</c>) from the member reference or its target, or null when unset (the binding's
/// protocol default applies). Carried here (not only on <see cref="Member"/>) so a timestamp nested in
/// a collection keeps its format.</param>
/// <param name="IsSparse">True on an element/value descriptor whose containing collection is
/// <c>@sparse</c>: nullable .NET type, JSON nulls written rather than skipped. Never set on a
/// standalone member's descriptor.</param>
/// <param name="MediaType">The target shape's <c>@mediaType</c> value, or null. A header-bound
/// string is base64 on the wire (C2J's "jsonvalue"); a payload sends it as Content-Type.</param>
/// <param name="MarshallerOverride">The <c>dataTypeSwap</c> marshaller method the writers call instead of the
/// modeled conversion, or null.</param>
/// <param name="UnmarshallerOverride">The <c>dataTypeSwap</c> unmarshaller the writers use instead of the
/// modeled one, or null.</param>
/// <param name="IsSwapped">True when a <c>dataTypeSwap</c> set <see cref="DotNetType"/>; the other fields describe the
/// modeled <see cref="Target"/>.</param>
/// <param name="MarshallerName">The generated marshaller class for a structure target (see
/// <see cref="GenerationContext.StructureMarshallerName"/>); null for any other target. Non-null whenever
/// <see cref="IsStructure"/> is.</param>
/// <param name="UnmarshallerName">The generated unmarshaller class for a structure target (see
/// <see cref="GenerationContext.StructureUnmarshallerName"/>); null for any other target. Non-null whenever
/// <see cref="IsStructure"/> is.</param>
/// <param name="Unwrapped">The wrapper an <c>emitFromMember</c> substitution unwrapped the member from, or null.</param>
public sealed record TypeDescriptor(
    string DotNetType,
    Shape Target,
    bool IsNullableValueType,
    bool IsStructure,
    bool IsString,
    bool IsCollection,
    bool IsEnum = false,
    bool IsBlob = false,
    bool IsStreaming = false,
    bool RequiresLength = false,
    bool IsDocument = false,
    bool IsTimestamp = false,
    bool IsEventStream = false,
    TypeDescriptor? ListElement = null,
    TypeDescriptor? MapValue = null,
    string? TimestampFormat = null,
    bool IsSparse = false,
    string? MediaType = null,
    string? MarshallerOverride = null,
    string? UnmarshallerOverride = null,
    bool IsSwapped = false,
    string? MarshallerName = null,
    string? UnmarshallerName = null,
    UnwrappedValue? Unwrapped = null)
{
    /// <summary>
    /// True for a scalar — <c>string</c>, an enum (its ConstantClass marshals as a string), or a
    /// nullable value type. Aggregates (list, map, structure) and blobs are excluded; unsupported
    /// shapes never reach here (they throw in <see cref="TypeMapper.MapType"/>).
    /// </summary>
    public bool IsScalar => ListElement is null && MapValue is null && !IsStructure && !IsBlob && !IsDocument;

    /// <summary>
    /// True when the value is a string on the wire (a real string, or an enum: its ConstantClass
    /// converts implicitly to/from <c>string</c>).
    /// </summary>
    public bool MarshalsAsString => IsString || IsEnum;

    /// <summary>
    /// True for the byte, short, bigInteger and bigDecimal types from the Full Numeric Type Support specification. Header
    /// lists of these pass an explicit invariant-culture converter: the untyped <c>StringUtils.FromValueTypeList</c> formats
    /// with the current culture, and the untyped <c>MultiValueHeaderParser.ToValueTypeList</c> uses
    /// <c>Convert.ChangeType</c>, which also uses the current culture and fails for BigInteger and BigDecimal (not IConvertible).
    /// </summary>
    public bool NeedsTypedHeaderConverter => Target is ByteShape or ShortShape or BigIntegerShape or BigDecimalShape;
}

/// <summary>The modifier a member needs because a base class declares a member of the same name.</summary>
public enum BaseMemberModifier
{
    None,
    New,
    Override,
}

/// <summary>
/// The wrapper an <c>emitAsShape</c> + <c>emitFromMember</c> substitution unwraps a member from (ec2's
/// <c>AttributeValue</c>). The member exposes the wrapper's value, and the query writers append the value member's names to
/// keep the wrapper on the wire (<c>InstanceType.Value</c>, <c>instanceType/value</c>).
/// </summary>
public sealed record UnwrappedValue(string Wrapper, string QueryName, string ElementName);

/// <summary>
/// A resolved structure member ready for codegen: .NET type, attribute, doc, and modeledName (the name as it appears in the model)
/// </summary>
/// <param name="PropertyName">The name of the member as it appears in generated code.</param>
/// <param name="Type">The member's type - .NET type, structure/collection/enum-ness, and (for a list) its element's type.</param>
/// <param name="IsRequired">True if the member is required.</param>
/// <param name="IsIdempotencyToken">True if the member carries <c>@idempotencyToken</c>; the marshaller auto-fills with a GUID when unset.</param>
/// <param name="AwsProperty">The attributes that are part of [AwsProperty(...)]</param>
/// <param name="Obsolete">The <c>[Obsolete(...)]</c> attribute for a @deprecated member, or null.</param>
/// <param name="Documentation">The documentation for the member.</param>
/// <param name="ModeledName">The name of the member as it appears in the model</param>
/// <param name="ShapeName">The name of the structure that has the member.</param>
/// <param name="Customizations">The service's customizations, which the properties below are read from once.</param>
/// <param name="JsonName">For JSON protocols, represents the value that should be used over the wire for the member (specified via JsonName trait). </param>
/// <param name="BaseMemberModifier">How the member relates to a same-named base-class member: <c>new</c> for any structure's <c>Equals</c> (hides <c>object.Equals</c>) and, on exceptions, <c>Retryable</c> (hides <c>AmazonServiceException.Retryable</c>); <c>override</c> when the customizations set <c>overridesBaseMember</c>.</param>
/// <param name="IsEventPayload">True when the member carries <c>@eventPayload</c>: it is the event message payload, unmarshalled from the raw stream rather than a header.</param>
/// <param name="IsEventHeader">True when the member carries <c>@eventHeader</c>: it is unmarshalled from an event-message header.</param>
/// <param name="EventStreamPublisher">Set when this is a request event-stream member: the member is emitted as a <c>Func&lt;Task&lt;I{Stream}Event&gt;&gt;</c> publisher property (keeping any modeled <c>[Obsolete]</c>/<c>[AWSProperty]</c>, but with no <c>IsSet</c>) instead of a normal property.</param>
public sealed record Member(
    string PropertyName,
    TypeDescriptor Type,
    bool IsRequired,
    bool IsIdempotencyToken,
    string? AwsProperty,
    string? Obsolete,
    string Documentation,
    string ModeledName,
    string ShapeName,
    CustomizationsModel Customizations,
    string? JsonName = null,
    BaseMemberModifier BaseMemberModifier = BaseMemberModifier.None,
    bool IsEventPayload = false,
    bool IsEventHeader = false,
    EventStreamPublisherInfo? EventStreamPublisher = null
)
{
    /// <summary>True when the <c>emitIsSetProperties</c> customization lists this member: it gets a public <c>Is{Property}Set</c> flag backing its set-ness.</summary>
    public bool EmitIsSetProperties { get; } = Customizations.EmitIsSet(ShapeName, ModeledName);

    /// <summary>True when <c>excludeMembers</c> lists the member: hand-written code declares the property, so the class omits it but the (un)marshallers still use it.</summary>
    public bool IsPropertyExcluded { get; } = Customizations.IsExcludedMember(ShapeName, ModeledName);

    /// <summary>True when the customizations' <c>accessModifier</c> makes the property <c>internal</c>.</summary>
    public bool IsInternal { get; } = Customizations.IsInternal(ShapeName, ModeledName);

    /// <summary>True when <c>excludeFromMarshalling</c> lists the member: hand-written code sends it.</summary>
    public bool IsExcludedFromMarshalling { get; } = Customizations.IsExcludedFromMarshalling(ShapeName, ModeledName);

    /// <summary>True when <c>excludeFromUnmarshalling</c> lists the member: hand-written code reads it.</summary>
    public bool IsExcludedFromUnmarshalling { get; } = Customizations.IsExcludedFromUnmarshalling(ShapeName, ModeledName);

    /// <summary>True when the customizations' <c>skipXmlIsSet</c> is set: the member gets no <c>IsSet</c> method, so the restXml request marshaller sends it unguarded.</summary>
    public bool SkipIsSet { get; } = Customizations.SkipsXmlIsSet(ShapeName, ModeledName);

    /// <summary>The <c>injectMarshallCode</c> lines written in place of the member, or null.</summary>
    public IReadOnlyList<string>? InjectedMarshallCode { get; } = Customizations.InjectedMarshallCode(ShapeName, ModeledName);

    /// <summary>The <c>injectUnmarshallCode</c> lines written in place of the member's read, or null.</summary>
    public IReadOnlyList<string>? InjectedUnmarshallCode { get; } = Customizations.InjectedUnmarshallCode(ShapeName, ModeledName);

    /// <summary>True when <c>skipXmlTestExpression</c> lists the member: its read is not guarded by a name match.</summary>
    public bool SkipsTestExpression { get; } = Customizations.SkipsXmlTestExpression(ShapeName, ModeledName);

    /// <summary>The <c>injectPrivateMemberAssignment</c> lines that replace the backing field's declaration, or null.</summary>
    public IReadOnlyList<string>? CustomFieldDeclaration { get; } = Customizations.CustomFieldDeclaration(ShapeName, ModeledName);

    /// <summary>
    /// A <c>dataTypeSwap</c>'s path-shaped <c>alternateLocationName</c> (S3's <c>ErrorDocument/Key</c>), which the
    /// restXml unmarshaller matches instead of the element name, or null.
    /// </summary>
    public string? ResponseElementPath { get; } =
        Customizations.DataTypeSwapFor(ShapeName, Customizations.EmittedName(ShapeName, ModeledName))?.AlternateLocationName is { } name && name.Contains('/') ? name : null;

    /// <summary>The <c>injectPropertyGetter</c> lines that replace the getter, or null.</summary>
    public IReadOnlyList<string>? CustomGetter { get; } = Customizations.CustomGetter(ShapeName, ModeledName);

    /// <summary>The <c>injectPropertySetter</c> lines that replace the setter, or null.</summary>
    public IReadOnlyList<string>? CustomSetter { get; } = Customizations.CustomSetter(ShapeName, ModeledName);

    /// <summary>The <c>additionalDocumentation</c> entries written after the property's summary, or null.</summary>
    public IReadOnlyList<string>? AdditionalDocumentation { get; } = Customizations.AdditionalDocumentation(ShapeName, ModeledName);

    /// <summary>The <c>injectIsSet</c> lines that replace the <c>IsSet</c> method's body, or null.</summary>
    public IReadOnlyList<string>? CustomIsSet { get; } = Customizations.CustomIsSet(ShapeName, ModeledName);

    /// <summary>True when <c>skipSetter</c> is set: the property has only a getter.</summary>
    public bool SkipSetter { get; } = Customizations.SkipsSetter(ShapeName, ModeledName);

    /// <summary>True when <c>skipPrivateMember</c> is set: the injected accessors need no backing field.</summary>
    public bool SkipPrivateMember { get; } = Customizations.SkipsPrivateMember(ShapeName, ModeledName);

    /// <summary>
    /// The member's explicit <c>@timestampFormat</c>, or null when unset. Lives on <see cref="Type"/>
    /// so it is resolved once and shared with nested collection elements; surfaced here for the common
    /// top-level-member call sites.
    /// </summary>
    public string? TimestampFormat => Type.TimestampFormat;

    /// <summary>
    /// True if the member maps to a nullable .NET value type (<c>int?</c>, <c>DateTime?</c>, ...);
    /// drives <c>.HasValue</c> vs <c>!= null</c> in <see cref="IsSetExpression"/>.
    /// </summary>
    public bool IsNullableValueType => Type.IsNullableValueType;

    /// <summary>
    /// Body expression for the internal <c>IsSet{Property}()</c> method. Collections honor
    /// <c>AWSConfigs.InitializeCollections</c>: an empty list is "set" only when the V4-default null
    /// mode is active. Nullable value types (<c>int?</c>, <c>bool?</c>, <c>DateTime?</c>, …) use
    /// <c>.HasValue</c>; a document (the runtime <c>Document</c> struct — never null, so neither
    /// reference-null nor <c>.HasValue</c> compiles) uses <c>!….IsNull()</c>; reference types
    /// (<c>string</c>, generated classes) use <c>!= null</c>.
    /// </summary>
    public string IsSetExpression => IsSetOf(PropertyName);

    /// <summary><see cref="IsSetExpression"/> over <paramref name="name"/>, the property or its backing field.</summary>
    public string IsSetOf(string name)
    {
        if (Type.IsCollection)
        {
            return $"this.{name} != null && (this.{name}.Count > 0 || !AWSConfigs.InitializeCollections)";
        }
        if (Type.IsDocument)
        {
            return $"!this.{name}.IsNull()";
        }
        return IsNullableValueType ? $"this.{name}.HasValue" : $"this.{name} != null";
    }
}

/// <summary>
/// A resolved enum member: the emitted constant name and the raw wire value C2J stores verbatim
/// as the <c>ConstantClass</c> constructor argument.
/// </summary>
public readonly record struct EnumMember(string PropertyName, string WireValue);

/// <summary>
/// The per-stream interface a request event-stream publisher property returns, and the event classes
/// listed in its doc comment. Carried on the request member so <see cref="MemberWriter"/> emits the
/// publisher property surface.
/// </summary>
public sealed record EventStreamPublisherInfo(string InterfaceName, IReadOnlyList<string> EventClasses);

/// <summary>
/// Maps Smithy shapes to .NET type names and resolves <c>[AWSProperty]</c> attributes.
/// Shared by all writers that emit members.
/// </summary>
public static class TypeMapper
{
    /// <summary>
    /// Resolves every member of <paramref name="structure"/> into a <see cref="Member"/>,
    /// sorted by property name for stable output — unless the <c>retainOriginalMemberOrdering</c>
    /// customization is set (route53), where the model's declaration order is kept because the
    /// restXml wire order follows it.
    /// </summary>
    public static List<Member> ResolveMembers(StructureShape structure, GenerationContext context)
    {
        var resolved = new List<Member>(structure.Members.Count);
        foreach (var (memberName, member) in structure.Members)
        {
            var target = context.Resolve(member.Target);

            // Keyed by the structure's modeled name (even if renameShape renamed it), then the member's emitted name;
            // CustomizationValidator has already validated the entries.
            var shapeName = structure.Id.Name;
            var propertyName = context.Customizations.PropertyName(shapeName, memberName);
            var emittedName = context.Customizations.EmittedName(shapeName, memberName);
            var swap = context.Customizations.DataTypeSwapFor(shapeName, emittedName);

            resolved.Add(new Member(
                PropertyName: propertyName,
                Type: ResolveType(member, context, swap),
                IsRequired: member.IsRequired(),
                IsIdempotencyToken: member.IsIdempotencyToken(),
                AwsProperty: BuildAwsProperty(member, target),
                Obsolete: BuildObsolete(member),
                Documentation: member.GetDocumentation() ?? string.Empty,
                ModeledName: memberName,
                ShapeName: shapeName,
                Customizations: context.Customizations,
                // awsJson1.x ignores @jsonName (not in its supported traits); the wire name is the member name.
                JsonName: context.UsesHttpBindings ? member.GetJsonName() : null,
                BaseMemberModifier: BaseMemberModifierFor(context.Customizations, shapeName, memberName, propertyName),
                IsEventPayload: member.IsEventPayload(),
                IsEventHeader: member.IsEventHeader())
            );
        }

        return context.Customizations.RetainOriginalMemberOrdering
            ? resolved
            : [.. resolved.OrderBy(m => m.PropertyName, StringComparer.Ordinal)];
    }

    private static BaseMemberModifier BaseMemberModifierFor(CustomizationsModel customizations, string shapeName, string memberName, string propertyName)
    {
        // Any structure can model a member named "Equals", which hides object.Equals(object).
        if (propertyName == "Equals")
        {
            return BaseMemberModifier.New;
        }

        return customizations.OverridesBaseMember(shapeName, memberName) ? BaseMemberModifier.Override : BaseMemberModifier.None;
    }

    /// <summary>
    /// Resolves <paramref name="member"/> into a <see cref="TypeDescriptor"/>, recursing for a list
    /// element or map value. Takes the <see cref="MemberShape"/> (not just its target id) so a member's
    /// own <c>@timestampFormat</c> is captured, including for a timestamp nested inside a collection —
    /// <c>list.Member</c> and <c>map.Value</c> are themselves member references that can carry it. A
    /// collection element (<paramref name="isCollectionValue"/>) collapses an enum to a plain string
    /// (see <see cref="CollectionElementTarget"/>) and maps value-type scalars non-nullable. A structure
    /// member's <c>dataTypeSwap</c> (<paramref name="swap"/>) replaces the emitted type and conversion;
    /// element members never have one.
    /// </summary>
    private static TypeDescriptor ResolveType(MemberShape member, GenerationContext context, DataTypeSwap? swap = null, bool isCollectionValue = false, bool isSparse = false)
    {
        var target = context.Resolve(member.Target);
        // emitAsShape + emitFromMember (ec2's AttributeValue): the member is typed as the wrapper's value, and the query
        // writers append the value's names to keep the wrapper on the wire.
        if (target is StructureShape wrapper && context.Customizations.EmittedValueMember(wrapper.Id.Name) is { } valueMember)
        {
            var value = wrapper.Members[valueMember];
            var unwrapped = new UnwrappedValue(wrapper.Id.Name, XmlNames.Ec2QueryName(value, valueMember), XmlNames.Ec2ResponseName(value, valueMember));
            return ResolveType(value, context, swap, isCollectionValue, isSparse) with { Unwrapped = unwrapped };
        }
        if (isCollectionValue)
        {
            // An enum element/value is surfaced as a string, so IsEnum/IsString below reflect the
            // substituted shape and the descriptor never carries an enum in element position.
            target = CollectionElementTarget(target);
        }

        // A value-type scalar is nullable as a standalone member (int?) and in a @sparse collection;
        // a non-sparse collection element/value is not (List<int>, not List<int?>).
        var isNullableValueType = MapNonNullableScalar(target) is not null;
        if (isCollectionValue && !isSparse)
        {
            isNullableValueType = false;
        }

        string dotNetType;
        if (swap is not null)
        {
            dotNetType = swap.Type;
        }
        else if (isCollectionValue)
        {
            dotNetType = MapCollectionValueType(target, context, isSparse);
        }
        else if (target is ListShape enumList && !context.Customizations.TreatsEnumsAsString(member.Target.Name))
        {
            // overrideTreatEnumsAsString (S3's ObjectAttributesList): only the list's type names the enum. Its
            // element descriptor stays a string, which the restXml writers convert to and from the ConstantClass implicitly.
            dotNetType = $"List<{EnumTypeName(enumList.Member.Target, context)}>";
        }
        else
        {
            dotNetType = MapType(target, context);
        }

        var isCollection = IsCollection(target);
        if (swap is not null && swap.Type.StartsWith("List<", StringComparison.Ordinal))
        {
            isCollection = true;
        }

        if (swap is not null && swap.Type.StartsWith("Dictionary<", StringComparison.Ordinal))
        {
            isCollection = true;
        }

        return new TypeDescriptor(
            DotNetType: dotNetType,
            Target: target,
            IsNullableValueType: swap is null ? isNullableValueType : swap.Type.EndsWith('?'),
            IsStructure: target is StructureShape,
            IsString: target is StringShape,
            IsCollection: isCollection,
            IsEnum: target is EnumShape,
            IsBlob: target is BlobShape,
            IsStreaming: target is BlobShape && target.IsStreaming(),
            RequiresLength: target is BlobShape && target.RequiresLength(),
            IsDocument: target is DocumentShape,
            IsTimestamp: target is TimestampShape,
            // A @streaming union/structure is an event stream (UnionShape derives from StructureShape).
            IsEventStream: target is StructureShape && target.IsStreaming(),
            ListElement: target is ListShape list ? ResolveType(list.Member, context, isCollectionValue: true, isSparse: target.IsSparse()) : null,
            MapValue: target is MapShape map ? ResolveType(map.Value, context, isCollectionValue: true, isSparse: target.IsSparse()) : null,
            TimestampFormat: member.GetTimestampFormat() ?? target.GetTimestampFormat(),
            IsSparse: isSparse,
            MediaType: target.GetMediaType(),
            MarshallerOverride: swap?.Marshaller,
            UnmarshallerOverride: swap?.Unmarshaller,
            IsSwapped: swap is not null,
            MarshallerName: target is StructureShape ? context.StructureMarshallerName(target.Id) : null,
            UnmarshallerName: target is StructureShape ? context.StructureUnmarshallerName(target.Id) : null);
    }

    /// <summary>
    /// Returns the .NET type name for a member whose target resolves to <paramref name="target"/>.
    /// </summary>
    public static string MapType(Shape target, GenerationContext context)
    {
        if (target is ListShape list)
        {
            return $"List<{MapElementType(list.Member.Target, list, context)}>";
        }

        if (target is MapShape map)
        {
            // Smithy guarantees the key targets a string shape; C2J emits `string` even for an enum key,
            // so the .NET key type is always string (never the enum's ConstantClass).
            return $"Dictionary<string, {MapElementType(map.Value.Target, map, context)}>";
        }

        // A union derives from StructureShape and is generated as a plain structure class.
        if (target is StructureShape)
        {
            return context.ToDotNetName(target.Id);
        }

        if (target is EnumShape)
        {
            // An enum-typed member's .NET type is the ConstantClass the ServiceEnumerationsWriter emits.
            // The name derivation (ToUpperFirstCharacter over the shape name) is shared with
            // that writer so the member type and the class declaration always agree.
            return EnumTypeName(target.Id, context);
        }

        if (target is IntEnumShape)
        {
            // C2J has no intEnum: an integer-valued enum maps to a plain integer with no ConstantClass.
            // The V4 Smithy convention makes value types nullable, exactly as IntegerShape is mapped above.
            return "int?";
        }

        if (target is BlobShape)
        {
            // A blob maps to MemoryStream. Supported as an @httpPayload body (the marshaller/unmarshaller
            // payload paths), a JSON body member, or a list element / map value (all base64 string on the
            // wire). A blob in a header/query position maps here but fails loud in the writer. A
            // @streaming blob instead maps to Stream (the caller reads/writes it without buffering);
            // Smithy requires it to be the @httpPayload, so it never reaches a body/header/collection
            // path (RejectUnsupportedCollectionElement fails loud if a model puts one there).
            return target.IsStreaming() ? "Stream" : "MemoryStream";
        }

        if (target is DocumentShape)
        {
            // A document maps to the runtime's protocol-agnostic document type. (Un)marshalling
            // delegates wholesale to the runtime document transforms, so no per-position
            // handling is needed in the writers.
            return "Amazon.Runtime.Documents.Document";
        }

        // Scalars are checked last so the aggregate branches above return without a MapScalar call.
        // Value-type scalars follow the V4 nullable convention.
        return MapPrimitive(target) ?? throw new GeneratorException($"Unsupported member type '{target.Type}'.");
    }

    /// <summary>
    /// The emitted <c>ConstantClass</c> name for an <c>enum</c> shape. Shared by <see cref="MapType"/>
    /// (the member's .NET type) and <see cref="Shapes.ServiceEnumerationsWriter"/> (the class declaration), so a
    /// member typed as an enum always names the class that gets emitted. C2J upper-cases the first
    /// character of the shape name; a no-op for the PascalCase shape names AWS models use.
    /// </summary>
    public static string EnumTypeName(ShapeId shapeId, GenerationContext context) =>
        SdkNaming.ToUpperFirstCharacter(context.ToDotNetName(shapeId));

    /// <summary>
    /// Resolves every member of an <c>enum</c> shape into its emitted constant name and wire value.
    /// The name is the customization's <c>emitPropertyName</c> for the wire value when one exists
    /// (C2J keys enum entries by value, not member name), otherwise derived from the value. A
    /// customization entry matching no wire value, or a member without a value, throws — C2J has
    /// nothing to fall back to, and silently skipping either would diverge from its output.
    /// </summary>
    public static List<EnumMember> ResolveEnumMembers(EnumShape shape, GenerationContext context)
    {
        var renames = new Dictionary<string, string>();
        if (context.Customizations.ShapeModifiers.TryGetValue(shape.Id.Name, out var modifier))
        {
            foreach (var (value, property) in modifier.Modify.SelectMany(entry => entry))
            {
                if (property.EmitPropertyName is { } name)
                {
                    renames[value] = name;
                }
            }
        }

        var members = new List<EnumMember>(shape.Members.Count);
        foreach (var (memberName, member) in shape.Members)
        {
            var wireValue = member.GetEnumValue() ?? throw new GeneratorException($"Enum member '{memberName}' has no smithy.api#enumValue trait; C2J has no value to fall back to.");
            members.Add(new EnumMember(renames.Remove(wireValue, out var custom) ? custom : SdkNaming.ToEnumMemberName(wireValue), wireValue));
        }

        if (renames.Count > 0)
        {
            throw new GeneratorException($"shapeModifiers['{shape.Id.Name}'] modifies enum value(s) {string.Join(", ", renames.Keys)}, which the shape does not have.");
        }

        return members;
    }

    /// <summary>
    /// The .NET type for a string or value-type scalar, or null when the shape is not a primitive.
    /// Unlike <see cref="MapScalar"/>, includes <c>string</c>.
    /// </summary>
    public static string? MapPrimitive(Shape target) => target switch
    {
        StringShape => "string",
        _ => MapScalar(target),
    };

    /// <summary>
    /// The .NET type for a collection element or map value. Value-type scalars are <b>non-nullable</b>
    /// here (<c>List&lt;int&gt;</c>, not <c>List&lt;int?&gt;</c>) — the V4 all-value-types-nullable
    /// rule is members-only — unless the collection is <c>@sparse</c>, which flips them back to
    /// nullable (<c>List&lt;bool?&gt;</c>). Everything else maps as in member position
    /// via <see cref="MapType"/>.
    /// </summary>
    internal static string MapCollectionValueType(Shape target, GenerationContext context, bool isSparse) =>
        MapScalarElement(target, isSparse) ?? MapType(target, context);

    /// <summary>
    /// The .NET type for a string or scalar in collection-element position, or null for anything else
    /// (structures, nested collections, documents). Value types are non-nullable unless the collection
    /// is <c>@sparse</c>. Context-free so <see cref="Generation.Paginators.PaginationResolver"/> (which has no
    /// <see cref="GenerationContext"/>) shares the property types' rule.
    /// </summary>
    public static string? MapScalarElement(Shape target, bool isSparse)
    {
        if (target is StringShape)
        {
            return "string";
        }

        return isSparse ? MapScalar(target) : MapNonNullableScalar(target);
    }

    /// <summary>
    /// The non-nullable .NET type for a primitive value-type or timestamp scalar, or null when the shape
    /// is not one of those. The collection-element counterpart to <see cref="MapScalar"/>.
    /// </summary>
    public static string? MapNonNullableScalar(Shape target) => target switch
    {
        BooleanShape => "bool",
        IntegerShape => "int",
        // An intEnum is a plain integer (C2J has no intEnum concept), so in a non-sparse element it is a
        // non-nullable int - the same as IntegerShape. Standalone it maps to int? via MapType.
        IntEnumShape => "int",
        LongShape => "long",
        FloatShape => "float",
        DoubleShape => "double",
        TimestampShape => "DateTime",
        // Full Numeric Type Support specification: Smithy's byte is signed, so it is sbyte, not System.Byte. BigDecimal
        // comes from AWSSDK.Extensions.Numerics, which AWSSDK.Core depends on.
        ByteShape => "sbyte",
        ShortShape => "short",
        BigIntegerShape => "System.Numerics.BigInteger",
        BigDecimalShape => "Amazon.Extensions.Numerics.BigDecimal",
        _ => null,
    };

    /// <summary>
    /// The nullable .NET type for a primitive scalar or timestamp shape, or null when the shape is
    /// not one of the supported scalars.
    /// </summary>
    public static string? MapScalar(Shape target) => MapNonNullableScalar(target) is string name ? name + "?" : null;

    /// <summary>
    /// The <c>Amazon.Runtime.Serde.Internal.Prelude</c> schema a simple shape collapses to, or null for a list, map or
    /// structure. An enum is a string on the wire and an intEnum an integer.
    /// </summary>
    public static string? MapPreludeSchema(Shape target) => target switch
    {
        BlobShape => "Blob",
        BooleanShape => "Boolean",
        StringShape or EnumShape => "String",
        TimestampShape => "Timestamp",
        ByteShape => "Byte",
        ShortShape => "Short",
        IntegerShape or IntEnumShape => "Integer",
        LongShape => "Long",
        FloatShape => "Float",
        DoubleShape => "Double",
        BigIntegerShape => "BigInteger",
        BigDecimalShape => "BigDecimal",
        DocumentShape => "Document",
        _ => null,
    };

    /// <summary>
    /// The shape a list element or map value is described as. An enum collapses to a plain string: C2J's
    /// <c>DetermineType</c> passes <c>treatEnumsAsString:true</c> for a list member and a map key/value, so
    /// only a member's own type surfaces the ConstantClass — a <c>list&lt;enum&gt;</c> is
    /// <c>List&lt;string&gt;</c> on the public API.
    /// </summary>
    public static Shape CollectionElementTarget(Shape target) => target is EnumShape ? new StringShape() : target;

    private static Shape ElementTarget(ShapeId id, GenerationContext context) =>
        CollectionElementTarget(Unwrap(context.Resolve(id), context));

    /// <summary>The shape a value typed as <paramref name="target"/> exposes: an <c>emitFromMember</c> wrapper's value type, otherwise the target itself.</summary>
    internal static Shape Unwrap(Shape target, GenerationContext context) =>
        target is StructureShape wrapper && context.Customizations.EmittedValueMember(wrapper.Id.Name) is { } valueMember
            ? context.Resolve(wrapper.Members[valueMember].Target)
            : target;

    private static string MapElementType(ShapeId id, Shape collection, GenerationContext context)
    {
        var elementTarget = ElementTarget(id, context);
        RejectUnsupportedCollectionElement(elementTarget, collection is MapShape ? "map" : "list");

        // Value-type scalars are non-nullable in element position (List<int>, not List<int?>), nullable when the collection is @sparse.
        return MapCollectionValueType(elementTarget, context, collection.IsSparse());
    }

    // The writers handle string, value-type scalar (bool/int/long/float/double/timestamp), intEnum (as a
    // plain int), structure, document, non-streaming blob (base64 string, like a blob body member), and
    // nested-collection (list/map) collection elements. A @streaming blob maps to Stream and is valid only
    // as an @httpPayload body (Smithy forbids it elsewhere), and StringUtils.WriteBase64StringValue takes a
    // MemoryStream, so it can't ride the element path - fail loud rather than emit code that won't compile.
    // (An enum element is already a string by the time it gets here - see ElementTarget.)
    private static void RejectUnsupportedCollectionElement(Shape elementTarget, string collectionKind)
    {
        if (elementTarget is BlobShape && elementTarget.IsStreaming())
        {
            throw new GeneratorException($"A @streaming blob element in a {collectionKind} is not supported; a streaming blob is only valid as an @httpPayload body.");
        }
    }

    /// <summary>
    /// Whether the resolved target is a collection type.
    /// </summary>
    public static bool IsCollection(Shape target) => target is ListShape or MapShape;

    /// <summary>
    /// Whether the resolved target is a simple (scalar) type — the Smithy equivalent of the legacy
    /// generator's <c>IsPrimitiveType</c>. Excludes aggregates (structure, list, map, union, enum),
    /// documents, and service-level shapes.
    /// </summary>
    public static bool IsScalar(Shape target) => target is
        BlobShape or BooleanShape or StringShape or ByteShape or ShortShape or IntegerShape or
        LongShape or FloatShape or DoubleShape or BigIntegerShape or BigDecimalShape or TimestampShape;

    /// <summary>
    /// Builds the <c>[AWSProperty(...)]</c> attribute string, or null if no attribute is needed.
    /// </summary>
    public static string? BuildAwsProperty(MemberShape member, Shape target)
    {
        var parts = new List<string>();

        // An idempotency-token member is auto-populated by the SDK, so it is never surfaced as
        // Required even when the model marks it @required.
        if (member.IsRequired() && !member.IsIdempotencyToken())
        {
            parts.Add("Required = true");
        }

        if (target.IsSensitive())
        {
            parts.Add("Sensitive = true");
        }

        var (min, max) = ResolveBounds(member, target);
        if (min is not null)
        {
            parts.Add($"Min = {min}");
        }

        if (max is not null)
        {
            parts.Add($"Max = {max}");
        }

        if (parts.Count == 0)
        {
            return null;
        }

        return $"[AWSProperty({string.Join(", ", parts)})]";
    }

    /// <summary>
    /// Builds the <c>[Obsolete(...)]</c> attribute string for a @deprecated shape (member, structure,
    /// or operation), or null when the shape is not deprecated. Deprecation marks the shape's own
    /// declaration only; it does not propagate onto properties targeting the shape.
    /// </summary>
    public static string? BuildObsolete(Shape shape)
    {
        var deprecated = shape.GetDeprecated();
        if (deprecated is null)
        {
            return null;
        }

        var message = deprecated.Message ?? throw new GeneratorException("The @deprecated trait is missing its 'message' property.");

        return $"[Obsolete({CodeWriter.Literal(message)})]";
    }

    // Min/Max flatten two distinct Smithy traits: @length (string/collection size) and @range
    // (numeric bounds). A shape carries at most one of them; the member reference can also carry
    // its own, which takes precedence over the target shape's.
    private static (long? Min, long? Max) ResolveBounds(MemberShape member, Shape target)
    {
        if ((member.GetLength() ?? target.GetLength()) is { } length)
        {
            return (length.Min, length.Max);
        }

        if ((member.GetRange() ?? target.GetRange()) is { } range)
        {
            return (range.Min, range.Max);
        }

        return (null, null);
    }
}
