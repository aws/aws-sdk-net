---
name: marshalling
description: What the SmithyDotNet generator must emit for request marshallers and response/error unmarshallers, per Smithy binding trait and protocol. Use when writing or reviewing any marshaller/unmarshaller writer.
---
# Skill: Marshalling

This skill states the emitted output. Where a rule exists only for parity with the legacy C2J
generator, it says so; everything else follows from the Smithy spec.

## File Layout

Under `Generated/Model/Internal/MarshallTransformations/`, all `partial`:

| File | Class | Notes |
|---|---|---|
| `{Operation}RequestMarshaller.cs` | `IMarshaller<IRequest, {Operation}Request>` | |
| `{Operation}ResponseUnmarshaller.cs` | `JsonResponseUnmarshaller` (or protocol equivalent) | Dispatches errors |
| `{Shape}Marshaller.cs` | `IRequestMarshaller<{Shape}, JsonMarshallerContext>` (or protocol equivalent) | Nested structures in the request path |
| `{Shape}Unmarshaller.cs` | `IJsonUnmarshaller<{Shape}, JsonUnmarshallerContext>` (or protocol equivalent) | Nested structures in the response path |
| `{Exception}Unmarshaller.cs` | `IJsonErrorResponseUnmarshaller<{Exception}, JsonUnmarshallerContext>` (or protocol equivalent) | |
| `{Operation}EndpointDiscoveryMarshaller.cs` | `IMarshaller<EndpointDiscoveryDataBase, {Operation}Request>` | Endpoint discovery only; see `sdk-conventions` |

An operation output already named `{Operation}Response` that a member also targets is typed with the
`{Operation}Response` class itself (no separate model class); its structure unmarshaller is
`{Shape}StructureUnmarshaller`, since `{Shape}Unmarshaller` is the operation's response unmarshaller.
No C2J service has this shape, so there is no parity target.

A structure named in the `generateUnmarshaller` customization also gets a `{Shape}Unmarshaller`,
though only requests use it. No current service sets it. Its nested structures need their own entries.

Structure (un)marshaller class names come only from `GenerationContext.StructureMarshallerName` /
`StructureUnmarshallerName`. `TypeDescriptor.MarshallerName` / `UnmarshallerName` carry them for a
structure target; writers read those (or the context, when declaring the class or naming the file)
and never compose `{Shape}Marshaller` / `{Shape}Unmarshaller` themselves, so a naming rule needs no
per-protocol code.

Structure marshallers expose `public readonly static {Shape}Marshaller Instance = new {Shape}Marshaller();`.
Operation marshallers/unmarshallers expose a `private static` instance behind a public `Instance` property.

## Request Marshaller Scaffolding

Every request marshaller emits, in this order:

1. `new DefaultRequest(publicRequest, "Amazon.{ServiceName}")`, then `@requestCompression` (below).
2. `Content-Type` (protocol-dependent, or the `overrideContentType` customization when set — below),
   omitted for GET/DELETE and for operations with no body.
3. `HeaderKeys.XAmzApiVersion` (the service shape's version) and `HttpMethod`.
4. `@httpQuery` members, then `@httpQueryParams`; `@httpPrefixHeaders`, then `@httpHeader` members.
5. `@httpLabel` members as `AddPathResource` calls, then `request.ResourcePath` set to the `@http` uri
   template (labels left as `{name}` for the runtime to substitute).
6. The body (below), the request checksum (below), `@unsignedPayload`, `UseQueryString`, `@endpoint` host
   prefix, `return request`.

An operation that requires HTTP/2 pins `request.HttpProtocolVersion = System.Net.HttpVersion.Version20`
(under `#if NET8_0_OR_GREATER`) right after the `DefaultRequest`. Which operations require it comes from
the protocol trait's version lists, where `eventStreamHttp` defaults to `http` when absent or empty:

| `http` | `eventStreamHttp` | Operations pinned to h2 |
|---|---|---|
| no `h2` | any | none |
| `h2` without `http/1.1` | any | all |
| `h2` and `http/1.1` | without `http/1.1` | those with an output event stream |
| `h2` and `http/1.1` | with `http/1.1` | those with both an input and an output event stream |

### `overrideContentType` customization

The service-level `overrideContentType` customization (a top-level string in `*.customizations.json`,
read into `GenerationContext.Customizations.OverrideContentType`) hard-codes the request `Content-Type`:
`request.Headers["Content-Type"] = "{value}";`. On restJson1 it replaces the per-operation value
(including the blob-payload default) but is still skipped for input event streams and GET/DELETE; it's
emitted even for body-less operations. On awsJson it replaces only the versioned Content-Type;
`X-Amz-Target` is unchanged. lex.v2 uses it to send `application/x-amz-json-1.1`
instead of the default `application/json`, matching C2J.

## Member Placement

| Smithy trait | Where | SDK pattern |
|---|---|---|
| `@httpQuery("name")` scalar | Query string | `request.Parameters.Add("name", StringUtils.FromString(...))` |
| `@httpQuery("name")` `list<string>` | Query string | `request.ParameterCollection.Add("name", publicRequest.Prop)` (repeated params, ordinal-sorted at runtime) |
| `@httpQuery("name")` `list<value-type>` | Query string | `request.ParameterCollection.Add("name", publicRequest.Prop.ConvertAll<string>(item => StringUtils.FromX(item)))` |
| `@httpQueryParams` map | Query string | Loop entries into query params (see below); `@httpQuery` wins on key collision |
| `@httpLabel` | URI segment | `if (!publicRequest.IsSetProp()) throw new Amazon{BaseName}Exception(...)`, then `request.AddPathResource("{name}", <conversion>)`. A greedy label keeps `{name+}` as the key and passes the value through `.TrimStart('/')`. S3 changes this with three `service` keys (see below) |
| `@httpHeader("name")` scalar | Header | `request.Headers["name"] = ...` |
| `@httpHeader("name")` `@mediaType` string | Header | Base64: `Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(...))`; the read side decodes (C2J "jsonvalue"). Body-bound `@mediaType` strings are plain |
| `@httpHeader("name")` `list<string>` | Header | `request.Headers["name"] = StringUtils.FromList(publicRequest.Prop)` (comma join, RFC-7230 quoting) |
| `@httpHeader("name")` `list<value-type>` | Header | `request.Headers["name"] = StringUtils.FromValueTypeList(publicRequest.Prop)` (the `List<T>` overload lowercases bool and forces `DateTime` to RFC822, so no per-element or per-format branch is emitted). byte/short/bigInteger/bigDecimal pass their formatter: `StringUtils.FromValueTypeList(publicRequest.Prop, StringUtils.FromShort)`, since the untyped overload uses the current culture |
| `@httpPrefixHeaders("prefix")` map | Multiple headers | Loop `map<string,string>`, emit `{prefix}{key}` headers (see below); request & response |
| `@httpPayload` | Entire body | Direct stream/string (skips body serialization) |
| `@hostLabel` | Endpoint host prefix | `request.HostPrefix` label **in addition to** the member's normal binding (see below) |
| `@httpResponseCode` | (response only) | `unmarshalledObject.{Prop} = (int)context.ResponseData.StatusCode;` (see below) |
| No HTTP trait | Body | Protocol-specific serialization |

Every query/header/label member is `IsSet`-guarded. A `@required` query member (an idempotency token
excepted) first throws `Amazon{BaseName}Exception("Request object does not have required field {Prop} set")`
when unset: `string.IsNullOrEmpty` for a string/enum, `== null` for anything else. Body members get no
required check.

A label whose property is listed in the `skipUriPropertyValidation` customization gets no required check
and is sent empty when unset: `request.AddPathResource("{name}", publicRequest.IsSetProp() ? <conversion> : string.Empty)`.
Glacier lists `AccountId`, which its `ProcessRequestHandler` then replaces with `-` (the caller's account).

S3 sets three `service` keys that change label handling:

- `endpointResolvedLabel` (`Bucket`): `/{Bucket}` is left out of `ResourcePath` and gets no `AddPathResource`,
  because the endpoint resolver adds the bucket to the URL.
- `keepGreedyLabelLeadingSlash`: no `TrimStart('/')`, so a key can start with `/`.
- `requiredLabelServiceExceptionOperations` (restXml only): an unset string label throws `System.ArgumentException`
  on `string.IsNullOrEmpty`, as C2J's S3 marshallers do. The listed operations keep the `IsSet` check with the
  service exception.

List query/header bindings accept `list<string>`/`list<enum>` (an enum element is a plain `string`, see
type-mapping) and value-type element lists (int, long, bool, double, float, timestamp, intEnum), matching
C2J. A **non-scalar** element (blob, structure, nested list/map) fails loud in both positions, as does a
`@sparse` value-type list (a sparse string/enum list is accepted). A header `list<timestamp>` is only
supported with the default/`http-date` format (the runtime helper always emits RFC822).

A single member may carry `@httpQueryParams`: a `map<string, string>` or `map<string, list<string>>`
whose entries each become query params under the `@httpQuery` rules (a `list<string>` value repeats the
key via `request.ParameterCollection`; a `map<string, string>` adds `StringUtils.FromString(kvp.Value)`
via `request.Parameters`). It's emitted **after** the explicit `@httpQuery` members, each entry guarded
by a `ContainsKey` check that skips keys already set, so an explicit `@httpQuery` wins the collision per
the Smithy precedence rule. The guard intentionally does NOT cover query literals in the `@http` uri
(those live in `request.SubResources`), matching C2J so migration doesn't change wire behavior. The map
is request-only and never enters the body; its presence sets `request.UseQueryString = true`.

A single member may carry `@httpPrefixHeaders`: a `map<string, string>` whose entries each become a
header `{prefix}{key}` (an `IsSet` guard, then a `foreach` assigning
`request.Headers[$"{prefix}{kvp.Key}"] = kvp.Value;`). It's emitted **before** the explicit `@httpHeader`
members, so a colliding name (only possible with an empty prefix) is overwritten by the later
`@httpHeader` assignment, per the Smithy precedence rule. Valid on request, response **and error**
structures. The map value must be a string (anything else fails loud).

## Wire Name Resolution

`@jsonName` if present, else the Smithy member name verbatim. awsJson1.x ignores `@jsonName` (see below).

## Request Body Serialization

### JSON (restJson1, awsJson1.x)

When any member is body-bound, or the `@httpPayload` is a structure or document, the marshaller writes
a `Utf8JsonWriter` body over a `PooledContentStream` (`#if NETFRAMEWORK`: a `MemoryStream` copied to
`request.Content`). Each body member is `IsSet`-guarded, then written per Type → Marshal/Unmarshal under
its wire name.

- Structures dispatch to `{Shape}Marshaller.Instance`; lists/maps loop and recurse to any depth. Map keys
  are always strings.
- Collection leaves: string, value-type scalar, structure, document, or non-streaming blob. Non-sparse
  value-type leaves are non-nullable (see type-mapping), so they write bare: no `.Value` unwrap and no
  float/double NaN guard (both are member-only). `@timestampFormat` is honored on leaves.
- `@sparse` leaves are nullable and JSON nulls are written, matching C2J. A sparse list null-guards its
  value-type and blob elements (a null string/structure/document already serializes as null); a sparse
  map null-guards every value kind.
- Float/double **members** branch through `StringUtils.IsSpecial{Float,Double}Value` so NaN/±Infinity
  serialize as strings.

Structure marshallers loop the structure's own members with the same rules. A request event-stream
**event** is the one exception: the publisher marshaller calls `{Event}Marshaller` with the JSON object
already open, then reads `context.Request.EventHeaders` and `context.Request.Content`. Event members
route by trait:

- `@eventHeader` → `IsSet`-guarded `EventStreamHeader("{memberName}")` (never `@jsonName`) with the typed
  setter for the target shape (`SetString` string/enum, `SetBool`/`SetInt32`/`SetInt64`/`SetSByte` (byte)/
  `SetInt16` (short)/`SetTimestamp` with `.Value`, `SetByteBuf(….ToArray())` blob), added to `EventHeaders`. Any
  other target (bigInteger/bigDecimal have no header encoding) fails loud.
- `@eventPayload` → `IsSet`-guarded: blob `Request.Content = ….ToArray()`, string/enum
  `Encoding.UTF8.GetBytes(…)` (publisher sends octet-stream / text/plain, C2J parity); structure/union
  `{Type}Marshaller.Instance.Marshall(…, context)` into the open object (the protocol tests expect the bare
  structure as the payload, not one wrapped under the member name). List/map fail loud.
- Everything else is an ordinary body member (the implicit payload).

### `@httpPayload` (request)

A `@httpPayload` member IS the entire body: no wrapping object/property name, no other member in the body
(Smithy: all others are header/query/label). No `IsSet` guard (matches C2J), except string/enum.

- **String** (enum too) → `text/plain` (or the target's `@mediaType` value when present), no writer scaffold: `if (publicRequest.IsSet{Prop}()) { request.Content = System.Text.Encoding.UTF8.GetBytes(publicRequest.{Prop}); }`. The guard diverges from C2J, whose unguarded `GetBytes` throws on an unset optional payload (DOTNET-8852).
- **Structure** (a union too) → `application/json`; the scaffold, then the target's marshaller as the body object (`WriteStartObject` → `{Type}Marshaller.Instance.Marshall(publicRequest.{Prop}, context)` → `WriteEndObject`).
- **Document** → `application/json`; the scaffold, then `Amazon.Runtime.Documents.Internal.Transform.DocumentMarshaller.Instance.Write(writer, publicRequest.{Prop});` with NO `WriteStartObject`/`WriteEndObject` wrapping (the document is the whole JSON value). No C2J precedent.
- **Blob** (`MemoryStream`, or `Stream` when `@streaming`) → `application/octet-stream` (or the target's `@mediaType` value; overrides the top `application/json`). Always assigns `request.ContentStream = publicRequest.{Prop} ?? new MemoryStream();` first and ends with the Content-Type override, except when the input also has an `@httpHeader("Content-Type")` member: that header is emitted before the blob block and must win, so the blob's type moves to the top `Content-Type` line and the trailing override is dropped (restJson1 `TestPayloadBlob`). The Content-Length handling in between branches on the operation's `aws.auth#unsignedPayload` and the blob's `@requiresLength` (C2J parity):
  - **`@streaming` + `@unsignedPayload`, no `@requiresLength`** → seek to start and set Content-Length when the stream is seekable, else `Transfer-Encoding: chunked`.
  - **`@streaming` + `@requiresLength`** → the stream MUST be seekable (throws `InvalidOperationException` otherwise), then always sets Content-Length. `@requiresLength` wins over the unsigned chunked path.
  - **otherwise** → seek when seekable, always set Content-Length (no chunked).

  Separately, `aws.auth#unsignedPayload` on the operation emits `request.DisablePayloadSigning = true;` after the body block, for **any** body kind.

List and map payloads fail loud.

### `@requestCompression` and request checksums (request)

Both are one emitted call to a runtime helper in `Amazon.Runtime.Internal.Util`, at opposite ends of the body.

- `@requestCompression` → `CompressionAlgorithmUtils.SetCompressionAlgorithm(request, CompressionEncodingAlgorithm.{encoding});`
  right after `new DefaultRequest(...)`. `encodings` is a preference list: the first **supported** entry
  wins and unsupported ones are skipped (`["br", "gzip"]` emits gzip); `gzip` is the whole supported set
  (`CompressionEncodingAlgorithm` has only `NONE` and `gzip`). When nothing in the list is supported we
  throw, where C2J warns and emits no call: silently dropping compression changes wire behavior with no
  signal. A `@streaming` `@requiresLength` payload is rejected (Smithy forbids it; the compressed length
  isn't known until the stream has been read).
- `aws.protocols#httpChecksum` / `@httpChecksumRequired` → one `ChecksumUtils.SetChecksumData(...)` call, the same
  arguments C2J emits, **after** body serialization and only for an operation with a body (S3Control has the legacy
  trait on GETs). restXml emits it after `PostMarshallCustomization`, as C2J does, so the modeled checksum wins over a
  hand-written hook. `skipChecksumDuringMarshalling` suppresses it; a response-only `httpChecksum` emits nothing.

### `@endpoint` host prefix (request)

An operation's `@endpoint` trait sets `request.HostPrefix` (the resolver prepends it to the endpoint host). Emitted last, after `UseQueryString`, before `return`.

- **Static** (no labels) → `request.HostPrefix = $"data.";`
- **Labeled** → each `@hostLabel` member is captured into an anonymous `hostPrefixLabels` object (field = modeled member name, value = `StringUtils.FromString(publicRequest.{Prop})`), validated with `HostPrefixUtils.IsValidLabelValue` (throws `Amazon{Service}Exception` naming the label and the 1–63 alphanumeric/dash rule), then interpolated into the prefix (`{name}` → `{hostPrefixLabels.name}`).

## Response Unmarshaller Body

The body loop is `while (context.ReadAtDepth(targetDepth, ref reader))` with a
`context.TestExpression("{wireName}", targetDepth, ref reader)` guard per member assigning
`unmarshalledObject.{Prop} = {Unmarshaller}.Instance.Unmarshall(context, ref reader)` then `continue`.
A response whose members are all headers (or empty) emits no reader loop at all.

- Lists: `new JsonListUnmarshaller<T, TUnmarshaller>(TUnmarshaller.Instance)`
- Maps: `new JsonDictionaryUnmarshaller<string, V, StringUnmarshaller, VU>(StringUnmarshaller.Instance, VU.Instance)`
  (key is always `string`/`StringUnmarshaller`).
- Scalars per Type → Marshal/Unmarshal. Body timestamps are read format-agnostically, so epoch and
  date-time collections unmarshal identically.
- Nested collections compose recursively: a map-of-list is
  `JsonDictionaryUnmarshaller<string, List<T>, StringUnmarshaller, JsonListUnmarshaller<T, TU>>(...)`. An
  enum leaf (and an enum key) is `string`/`StringUnmarshaller`, never a ConstantClass generic argument; a
  non-streaming blob leaf is `MemoryStream`/`MemoryStreamUnmarshaller`.

### `@httpPayload` (response)

A `@httpPayload` output member IS the whole body (replaces the named-field loop; other members are header-bound), into `unmarshalledObject`:

- **String** → `using (var sr = new StreamReader(context.Stream)) { unmarshalledObject.Body = sr.ReadToEnd(); }`
- **Structure** → reader + `if (reader.Reader.IsFinalBlock) return unmarshalledObject;` + `{Type}Unmarshaller.Instance.Unmarshall(context, ref reader)`.
- **Document** → the structure scaffold with `Amazon.Runtime.Documents.Internal.Transform.DocumentUnmarshaller.Instance`. C2J models a document as a structure flagged `document: true`, so its output takes the structure-payload branch; we emit the same (bedrock-agentcore `GetAgentCardResponse`).
- **Blob** (non-streaming, `MemoryStream`) → `Amazon.Util.AWSSDKUtils.CopyStream(context.Stream, ms)` into a new `MemoryStream`; assigned only when `ms.Length > 0`, so an empty body leaves the property null (matches C2J).
- **Streaming blob** (`@streaming`, `Stream`) → assigns the raw `context.Stream` unbuffered (to the base's `ResponseStream` under `service.streamingResponseBaseClass`) and the unmarshaller class overrides `public override bool HasStreamingProperty => true` (matches C2J, see Polly `SynthesizeSpeech`).

`@httpHeader` members read from `context.ResponseData` after. An `@httpPayload` **error** member fails
loud: C2J never bound an error body to a payload, and emitting a never-populated property would be worse.

### `@httpResponseCode` (response)

An `@httpResponseCode` output member (an integer) is populated from the HTTP status code itself,
`unmarshalledObject.{Prop} = (int)context.ResponseData.StatusCode;`, **not** read from the body or a
header. Matches C2J. On an error the trait "is simply ignored" (Smithy spec) and the member falls through
to the body like any ordinary member.

### Event streams (response)

An output member targeting a `@streaming` union/structure is an event stream. It owns the HTTP body: the
unmarshaller hands `context.Stream` to `{UnionClass}` instead of reading that stream as a normal JSON body
(C2J parity), and the class overrides `HasStreamingProperty => true` and
`ShouldReadEntireResponse(...) => false` so Core never buffers the body. On RPC protocols, output
siblings arrive in the `initial-response` event ahead of the modeled events and are decoded into the
response when the stream is processed. `InitialResponseEvent` is still raised through `EventReceived`,
so enumeration yields it before the modeled events. The `{UnionClass}` itself, and everything else event
streams emit, is in sdk-conventions → Event Streams.

Each non-error union member targets an **event structure** that gets its own `{Event}Unmarshaller`,
invoked per event from the event-stream class's `EventMapping`. A member carries at most one of
`@eventPayload`/`@eventHeader`:

- **`@eventPayload`** (≤1 per event) → the raw message payload, no JSON body loop for it. Blob →
  `unmarshalledObject.{Prop} = context.Stream as MemoryStream;`; string →
  `using (var sr = new StreamReader(context.Stream)) { unmarshalledObject.{Prop} = sr.ReadToEnd(); }`; structure →
  `unmarshalledObject.{Prop} = {Type}Unmarshaller.Instance.Unmarshall(context, ref reader);`. The SEP
  requires all other members to carry `@eventHeader` when a payload member exists.
- **`@eventHeader`** → read from the event-message header via `context.ResponseData`, guarded by
  `IsEventHeaderPresent("{ModeledName}")` (the wire header key is the member name verbatim). The accessor on
  `GetEventStreamHeader("{ModeledName}")` follows the target shape: string/enum → `AsString()`, boolean →
  `AsBool()`, integer/intEnum → `AsInt32()`, long → `AsInt64()`, byte → `AsSByte()`, short → `AsInt16()`,
  timestamp → `AsTimestamp()`, blob → `new MemoryStream(...AsByteBuf())`. Any other target fails loud.
- **unbound** → the JSON body, read through the ordinary reader loop.

An event can carry `@eventHeader` members **without** an `@eventPayload` member: a headers-only event (only
header reads, no reader loop) or an implicit-payload event (headers from headers, the rest from the JSON
body). This is **not** an all-or-nothing branch (C2J gets this wrong; the Smithy protocol tests
`HeadersEvent`/`HeadersAndImplicitPayloadEvent` cover it). The reader loop is skipped **only** for events
with an explicit payload or headers alone; an ordinary structure with no members still runs it, so the
`{}` tokens are consumed and the parent's remaining members are not misread.

### Event streams (request)

A request event stream adds a publisher marshaller on top of the marker interface and per-event partials
described in sdk-conventions. The union gets no plain model class or structure marshaller, but its event
members still get marshallers.

- `{Union}PublisherMarshaller`: `NextEventAsync` pulls the consumer's next event, dispatches on
  `evnt is {Event}`, marshals it with `{Event}Marshaller.Instance`, and sets `eventType` to the union
  member name verbatim (the wire `:event-type`, not the shape name). The wire `:content-type` follows the
  event's `@eventPayload` member: a blob payload → `application/octet-stream`, a string payload →
  `text/plain`, both read from `context.Request.Content`; a structure payload or an implicit body →
  `application/json` from the JSON writer's stream. (C2J emits `text/plain` for a structure payload too,
  but the event marshaller writes it as JSON, so JSON is kept here.) An event whose members are all
  `@eventHeader` (or that has none) has no payload: empty bytes and a null content type, so the runtime
  omits `:content-type` (event-streams SEP). On rpcv2Cbor the class derives from
  `CborEventStreamPublisher` and the body is a CBOR map (`application/cbor`).
- The request member becomes a `Func<Task<I{Union}Event>> {Member}Publisher` property (keeps any modeled
  `[AWSProperty]`/`[Obsolete]`, no `IsSet`). The request marshaller wires it:
  `request.EventStreamPublisher = new {Union}PublisherMarshaller(publicRequest.{Member}Publisher)` with
  `Content-Type: application/vnd.amazon.eventstream`, replacing body serialization.
- On RPC protocols, input siblings are serialized into an `initial-request` event before the first modeled event.
  It is always sent, as an empty map/object when the stream is the only member (Amazon Event Stream
  specification, Initial Message Events; pinned by the rpcv2Cbor corpus protocol tests).
- An output event may arrive with an empty payload: an event with no body members is then the empty event, and
  an unset structure `@eventPayload` is left unset. The generated unmarshaller checks for it before reading
  (`CborReaderState.Finished` on rpcv2Cbor, a zero-length payload stream on JSON).

## Response Header Unmarshalling

Output and error members bound with `@httpHeader` are read from the HTTP response headers via
`context.ResponseData`, **not** the body reader; they're extracted after the reader loop, into
`unmarshalledObject` on both the response and the exception path.

Each member is guarded by `context.ResponseData.IsHeaderPresent("x-foo")` and assigned a `<conversion>`:

| Member target | `<conversion>` (with `value` = `context.ResponseData.GetHeaderValue("x-foo")`) |
|---|---|
| string / enum | `value` (direct; enum rides the string path via implicit ConstantClass conversion) |
| boolean | `bool.Parse(value)` (no culture: its two literals are culture-invariant) |
| integer / intEnum | `int.Parse(value, CultureInfo.InvariantCulture)` |
| long | `long.Parse(value, CultureInfo.InvariantCulture)` |
| float | `float.Parse(value, CultureInfo.InvariantCulture)` |
| double | `double.Parse(value, CultureInfo.InvariantCulture)` |
| timestamp, date-time / http-date | `DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal \| DateTimeStyles.AdjustToUniversal)` |
| timestamp, epoch-seconds | `Amazon.Util.AWSSDKUtils.ConvertFromUnixEpochSeconds(int.Parse(value, CultureInfo.InvariantCulture))` |
| `list<string>` / `list<enum>` | `MultiValueHeaderParser.ToStringList(value)` |
| `list<value-type>` (int/long/bool/double/float) | `MultiValueHeaderParser.ToValueTypeList<T>(value)` (T = the non-nullable element type, e.g. `int`) |
| byte / short / bigInteger / bigDecimal | `{T}.Parse(value, CultureInfo.InvariantCulture)` with T `sbyte`, `short`, `System.Numerics.BigInteger`, `Amazon.Extensions.Numerics.BigDecimal` |
| `list<byte/short/bigInteger/bigDecimal>` | `MultiValueHeaderParser.ToValueTypeList<T>(value, s => T.Parse(s, CultureInfo.InvariantCulture))` (BigInteger/BigDecimal are not `IConvertible`) |
| `list<timestamp>` | `MultiValueHeaderParser.ToDateTimeList(value, "FMT")`, where `FMT` is the runtime's format name (`RFC822`/`ISO8601`/`UnixTimestamp`, header default `RFC822`), **not** the Smithy token |

A non-scalar list element fails loud, as does a `@sparse` value-type element.
`MultiValueHeaderParser` lives in `Amazon.Runtime.Internal.Util`; `CultureInfo`/`DateTimeStyles` come from
`System.Globalization`. Both namespaces are imported unconditionally.

### `@httpPrefixHeaders` (response / error)

A `map<string, string>` member bound with `@httpPrefixHeaders` collects every response header whose name
starts with the prefix into a local dictionary named `headersFor{Property}` (matching C2J), stripping the
prefix from each key. An empty prefix collects all headers. Assigned only when non-empty (matches C2J).
Same output on the response and exception unmarshallers.

## Type → Marshal/Unmarshal

| Smithy target | .NET | JSON Marshal | JSON Unmarshal |
|---|---|---|---|
| string / enum | `string` / ConstantClass | `WriteStringValue` | `StringUnmarshaller` |
| integer / intEnum | `int?` | `WriteNumberValue` | `IntUnmarshaller` |
| long | `long?` | `WriteNumberValue` | `LongUnmarshaller` |
| boolean | `bool?` | `WriteBooleanValue` | `BoolUnmarshaller` |
| float | `float?` | `WriteNumberValue` (NaN/∞ as strings, members only) | `FloatUnmarshaller` |
| double | `double?` | `WriteNumberValue` (NaN/∞ as strings, members only) | `DoubleUnmarshaller` |
| timestamp | `DateTime?` | Format-dependent (see below) | `DateTimeUnmarshaller` |
| byte | `sbyte?` | `WriteNumberValue` | `SByteUnmarshaller` (out of range throws `OverflowException`) |
| short | `short?` | `WriteNumberValue` | `ShortUnmarshaller` (out of range throws `OverflowException`) |
| bigInteger | `System.Numerics.BigInteger?` | `StringUtils.WriteBigIntegerValue(context.Writer, ...)` (raw JSON number, every digit) | `BigIntegerUnmarshaller` (parses the raw token text, never via double) |
| bigDecimal | `Amazon.Extensions.Numerics.BigDecimal?` | `StringUtils.WriteBigDecimalValue(context.Writer, ...)` (raw JSON number, plain decimal) | `BigDecimalUnmarshaller` (parses the raw token text, never via double) |
| blob | `MemoryStream` | `StringUtils.WriteBase64StringValue(context.Writer, ...)` | `MemoryStreamUnmarshaller` |
| document | `Amazon.Runtime.Documents.Document` | `DocumentMarshaller.Instance.Write` | `DocumentUnmarshaller.Instance` |
| list | `List<T>` | Array loop | `JsonListUnmarshaller<ElementType, ElementUnmarshaller>` |
| map | `Dictionary<string,V>` | Object loop | `JsonDictionaryUnmarshaller<string, V, StringUnmarshaller, ValueUnmarshaller>` |
| structure / union | Generated class | `{Shape}Marshaller.Instance` | `{Shape}Unmarshaller.Instance` |

A value type that is nullable in its position (a member, or a `@sparse` element; see type-mapping →
Nullability Rules) unwraps with `.Value` before the write and takes the `Nullable*Unmarshaller`; a
non-sparse element writes bare and takes the plain unmarshaller.

### Timestamp Formats

An explicit `@timestampFormat` (on the member or its target) always wins. When unset, the default is
**per binding**, not one per protocol.

| `@timestampFormat` | Marshal (body) | Marshal (header/query/label) |
|---|---|---|
| `date-time` | `WriteStringValue(StringUtils.FromDateTimeToISO8601WithOptionalMs(value))` | `StringUtils.FromDateTimeToISO8601WithOptionalMs(value)` |
| `http-date` | `WriteStringValue(StringUtils.FromDateTimeToRFC822(value))` | `StringUtils.FromDateTimeToRFC822(value)` |
| `epoch-seconds` | `WriteNumberValue(Amazon.Util.AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(value.Value))` | `StringUtils.FromDateTimeToUnixTimestamp(value)` |

restJson1 defaults when `@timestampFormat` is unset (matches C2J's output). They apply when marshalling
and when reading headers; body reads auto-detect the wire format.

| Binding | Default |
|---|---|
| Body / structure member | `epoch-seconds` (restJson1's document-timestamp default per the Smithy spec) |
| `@httpHeader` | `http-date` |
| `@httpQuery`, `@httpLabel` | `date-time` |

String forms pass the nullable `DateTime?` straight to the `StringUtils` overload; the epoch form
unwraps with `.Value`. `epoch-seconds` in a **body** is a JSON number that may carry a fraction, so it
goes through `ConvertToUnixEpochSecondsDecimal` (millisecond precision, `decimal` for identical digits on
every TFM), not the whole-second `StringUtils.FromDateTimeToUnixTimestamp`. Header/query/label positions
are whole seconds, matching C2J.

## Data Type Swaps

A `dataTypeSwap` member (see type-mapping → Data Type Swaps) carries `MarshallerOverride` /
`UnmarshallerOverride` on its `TypeDescriptor`. Only the shared scalar helpers honor them, so a new protocol
writer gets swaps by reusing those helpers; an omitted override keeps the modeled conversion:

- JSON body (`JsonScalarMarshaller.WriteScalar`): `context.Writer.WriteStringValue({Marshaller}(x))`, or
  `WriteNumberValue` when the marshaller is `Amazon.Util.AWSSDKUtils.ConvertToUnixEpochMilliseconds` (C2J
  keys on the name, assuming every other returns a string). `.Value` is unwrapped first when the modeled type
  is a value type and the swapped type is nullable.
- Query / header (`JsonRequestMarshallerWriter.StringConversion`, and the header branch that assigns strings
  directly): `{Marshaller}(publicRequest.X)`, passed the property as-is (no `.Value`). A required swapped
  query member is checked with `== null`, since its type may not be a string.
- Unmarshal (`JsonBodyMemberUnmarshaller.ScalarUnmarshaller`): `var unmarshaller = {Unmarshaller}.Instance;`,
  emitted verbatim.
- CBOR body: `WriteInt64({Marshaller}(x))` for the epoch-millis marshaller, else `WriteTextString`; reads use
  `Cbor{Unmarshaller}.Instance` (as C2J). The wire type stays the modeled one, so a swap on a string member
  (the runtime cannot read a text string as another type) or a namespace-qualified name fails loud.
- Response headers ignore the swap's `Unmarshaller`, as in C2J.
- restXml swapped list: the unmarshaller reads each item with `{Unmarshaller}.Instance` (S3's `CommonPrefixes`) and
  fails loud without one. The marshaller writes a list of scalars as modeled, ignoring its `Marshaller`, as C2J does.
- restXml swapped structure: both writers fail loud (S3 reads and writes them with injected code). The marshaller also
  fails loud on a swapped list of structures.
- A swapped `@httpPrefixHeaders` request member fails loud; send it with `injectMarshallCode` or exclude it with
  `excludeFromMarshalling` (S3's `Metadata`).
- A path `alternateLocationName` (S3's `ErrorDocument/Key`) is read at that path; the marshaller fails loud on it.

## Error Dispatch

In `{Operation}ResponseUnmarshaller.UnmarshallException`, each error is matched with
`errorResponse.Code != null && errorResponse.Code.Equals("{smithyShapeName}")` (the Smithy shape name,
not the .NET exception name) and dispatched to
`{Exception}Unmarshaller.Instance.Unmarshall(contextCopy, errorResponse, ref readerCopy)`.
Fallback: `new Amazon{Service}Exception(errorResponse.Message, ...)`.

### Exception Unmarshaller

`Unmarshall(JsonUnmarshallerContext context, ErrorResponse errorResponse, ref StreamingUtf8JsonReader reader)`
constructs the exception from the six `errorResponse` fields (message, inner exception, type, code,
request id, status code). When the error has body-bound members beyond `message`, a single
`if (context.Stream.Length > 0)` wraps the first-token read and the body loop, so an empty error body
skips both. `@httpHeader` members are then read from `context.ResponseData` (see Response Header
Unmarshalling).

## awsJson1.0 / awsJson1.1

Same JSON body (un)marshalling as restJson1. Every operation is `POST /` with
`X-Amz-Target: {ServiceShapeName}.{OperationName}` (the service's shape name, not its sdkId) and
`Content-Type: application/x-amz-json-1.0|1.1`; an operation with no input members sends `{}`. HTTP binding
traits and `@jsonName` are ignored when a model carries them. Spec:
[protocol behaviors](https://smithy.io/2.0/aws/protocols/aws-json-1_1-protocol.html#protocol-behaviors).

1.0 and 1.1 differ only in the Content-Type version and the `__type` form of errors
([differences](https://smithy.io/2.0/aws/protocols/aws-json-1_0-protocol.html#differences-between-awsjson1-0-and-awsjson1-1));
Core handles the `__type` difference transparently, so the generator only varies the version string.

Every one of those decisions is gated on `GenerationContext.UsesHttpBindings`; `AwsJsonCodegenTests`
pins the emitted code and the JSONRPC10/JsonProtocol protocol tests verify it end to end.

Event stream siblings use `initial-request` and `initial-response` events. The publisher's `Content-Type` replaces the x-amz-json one. The rest is the restJson1 path.

## rpcv2Cbor

Spec: [Smithy RPC v2 CBOR](https://smithy.io/2.0/additional-specs/protocols/smithy-rpc-v2-cbor.html). Every
operation is `POST service/{ServiceShapeName}/operation/{OperationName}` with `smithy-protocol: rpc-v2-cbor`,
`Accept: application/cbor`, and a CBOR map body with `Content-Type: application/cbor` unless the input is
`Unit`. HTTP binding traits, `@jsonName` and `@timestampFormat` are ignored: keys are member names and
timestamps are tag 1. The output is wire-compatible with C2J's CBOR templates and formatted like the JSON
writers' output; the `Cbor*` writers mirror the JSON ones and are pinned by `RpcV2CborCodegenTests`.

byte/short are written with `WriteInt32` (smallest integer encoding) and read by `CborSByteUnmarshaller` /
`CborShortUnmarshaller` (out of range throws `OverflowException`). bigInteger is written with
`CborWriter.WriteBigInteger` (tag 2/3 bignum) and bigDecimal with the `WriteBigDecimal` extension (tag 4 decimal
fraction, bignum mantissa when it exceeds 64 bits), as the spec requires; the readers also accept a plain integer,
and reject floats so no value goes through a double.

A `@sparse` element writes CBOR null per the spec; C2J writes `{}` for a null structure element in a sparse
list, but no CBOR service model uses `@sparse`. Documents and streaming blobs are rejected by
`UnsupportedTraitValidator`.

Event streams follow the awsJson rules, plus `Accept: application/vnd.amazon.eventstream` for an output stream.
Initial messages and modeled events are CBOR maps. A modeled event is decoded through a `CborUnmarshallerContext` whose response data is the message's headers (`EventStreamUtils.ConvertMessageToResponseData`), so `@eventPayload`/`@eventHeader`/body members partition exactly as on awsJson.

## restXml

Spec: [aws.protocols#restXml](https://smithy.io/2.0/aws/protocols/aws-restxml-protocol.html). The HTTP
bindings (query/header/label/path, host prefix, `@httpPrefixHeaders`) are the same emitters as restJson1;
only the body differs — an XML document instead of JSON. Wire names come from `@xmlName` (member, then
target), with `@xmlFlattened`/`@xmlAttribute`/`@xmlNamespace` shaping elements; body timestamps default to
`date-time` per the spec. Every scalar (member, list element, or map value) goes through the same
`StringUtils.From*` conversion, so special floats serialize as `Infinity`/`-Infinity`/`NaN` and bools/
timestamps stay culture-invariant (never `XmlWriter.WriteValue(double)`'s `INF` or `kvp.Value.ToString()`).
Writers and their output are pinned by `RestXmlCodegenTests` and the restXml protocol tests.

- **Request body** — `XmlRequestMarshallerWriter` writes the body with `XmlWriter` over a
  `PooledContentStream` (`MemoryStream` on .NET Framework). The root element is the input shape (or the
  `@httpPayload` structure) carrying the service `@xmlNamespace`. The input's own members are written inline
  by `XmlBodyMemberMarshaller`, which delegates each nested structure to its generated marshaller
  (`XmlStructureMarshallerWriter`, a per-structure class like the JSON side has); a structure `@httpPayload`
  is marshalled by that structure's own marshaller into the root. `Content-Type: application/xml` and
  `x-amz-api-version` are set only when there is an XML body, inside a `try`/`catch` that maps an
  `EncoderFallbackException` to an `AmazonServiceException`. A structure/union `@httpPayload` is `IsSet`-guarded
  so an unset payload sends an empty body, not `<Root />`. With a request checksum only the root element is
  guarded and the stream is always created (C2J), so the checksum covers the empty body instead of nothing. A non-structure
  `@httpPayload` (string/blob) takes the raw-content path with `text/plain`/`application/octet-stream` (or
  `@mediaType`). The `@endpoint` host prefix is skipped when a `@hostLabel` member is also a `@contextParam`
  (the endpoint ruleset already consumes it into the host; only S3 Control matches today) — derived from the
  model, not hard-coded.
- **Response body** — `XmlResponseUnmarshallerWriter` (base `XmlResponseUnmarshaller`, or `service.customErrorHandling.responseUnmarshallerBaseClass`) reads the body
  through a `UnmarshallResult` element loop matching on `context.TestExpression("{xmlName}", targetDepth)`
  (C2J parity), not a JSON reader. A structure `@httpPayload` is matched by its root element name through
  that loop; string/blob/streaming payloads read the raw stream via the shared,
  protocol-aware `MarshallerCommon.WritePayloadUnmarshall`. Header/`@httpResponseCode` reads are the
  restJson1 emitters. `aws.customizations#s3UnwrappedXmlOutput` matches at depth 1. The s3control `allowEmptyResult` customization returns early on a successful empty
  body (the loop would otherwise throw); it is rejected at generation time on any non-restXml protocol.
- **S3 hooks** (restXml only) — `excludeFromMarshalling` / `excludeFromUnmarshalling` list members, by emitted
  name, that hand-written code sends or reads. `skipXmlIsSet` drops a member's `IsSet`, so its string body element
  is sent unguarded. `injectMarshallCode` lines replace a member's write, and
  `injectMarshallCodeInPayload` lines come before the payload's root.
  `injectUnmarshallCode` lines replace a member's read, `skipXmlTestExpression` drops the `TestExpression` around
  it, and `injectUnmarshallResultCode` lines are written in `UnmarshallResult`, before the first `context.Read()`.
- **Errors** — `XmlErrorResponseUnmarshaller` parses the `ErrorResponse/Error/Code` envelope; dispatch is
  on `errorResponse.Code` against the Smithy shape name, same structure as the JSON path. S3 supplies its own
  error handling through `service.customErrorHandling`, whose three parts are all required (a partial set fails at
  load): `responseUnmarshallerBaseClass` (which handles unmodeled errors, so only an operation with modeled errors
  overrides `UnmarshallException`), `errorResponseType` (parsed by `{type}Unmarshaller`; exception unmarshallers
  pass its `Id2`/`AmzCfId`) and `exceptionFactory` (the base's fallback for an unmatched code). Setting it also
  skips the generated service exception, since the hand-written one takes those ids. Modeled errors are dispatched
  only when the body is non-empty: S3's error response falls back to the status text for `Code`, so a body-less
  HEAD 404 would match HeadObject/HeadBucket's `NotFound` and fail reading XML; C2J returned the factory's exception.
- **S3 customizations** — `CustomizationTransform` folds these `inject` keys into the model, so the writers
  above handle them:
  - `inject.location` (only `header`) binds the member to `@httpHeader(locationName ?? member)`, or a map to
    `@httpPrefixHeaders(locationName ?? "")`; `locationName` is then not an `@xmlName`.
  - `inject.originalMember` names an excluded member of the same shape whose `@xmlName` and `@contextParam` the
    injected member takes, which is all C2J reads from it; its HTTP binding stays behind.
  - `inject.originalMemberIsOutsideContainingShape` + `outsideOriginalMember` (`"Shape,Member"`) make the injected
    member a copy of another shape's member, target included (`shape` must name that target as modeled), minus
    `@httpPayload`, which C2J keeps on the containing shape.

## awsQueryCompatible

Service trait for awsJson1.0 and rpcv2Cbor services that moved off awsQuery
([spec](https://smithy.io/2.0/aws/protocols/aws-query-protocol.html#aws-protocols-awsquerycompatible-trait)): the
request announces query mode and errors still dispatch on the shape name, not the rewritten query error code.

## awsQuery

Spec: [aws.protocols#awsQuery](https://smithy.io/2.0/aws/protocols/aws-query-protocol.html). Every
operation is a `POST /` whose body is a URL-encoded form; the response is XML wrapped in
`{Operation}Response`/`{Operation}Result`. There are no HTTP binding traits (every member is body-bound),
no per-operation Content-Type (the runtime sets `application/x-www-form-urlencoded`), and no XML request
body. Wire names reuse the XML naming traits via `XmlNames` (member `@xmlName` else member name;
`@xmlFlattened`; list item = list value `@xmlName` else `member`; map key/value `@xmlName` else `key`/
`value`). Pinned by `QueryCodegenTests`.

- **Request body** — `QueryRequestMarshallerWriter` sets `request.HttpMethod = "POST"`, adds
  `Action={Operation}` and `Version={apiVersion}`, then `QueryBodyMemberMarshaller` writes every input
  member inline into `request.Parameters` (awsQuery has **no** per-structure marshaller class — nested
  structures/lists/maps are expanded recursively here, so `ServiceGenerator` skips structure-marshaller
  emission for this protocol). Parameter names: a nested structure dot-joins (`Outer.Inner`); a list is
  `{name}.member.{i}` (or `{name}.{i}` flattened), an empty set-list emitting the bare `{name}` with an
  empty value (C2J); a map is `{name}.entry.{i}.key`/`.value` (or `{name}.{i}.*` flattened), a map-of-list
  value expanding under `.value.member.{j}`. Indices are 1-based. Scalars go through the same
  `StringUtils.From*` conversions as restXml (value types unwrap `.Value`; body timestamps default to
  `date-time`; blobs are base64; enums are `FromString`); an idempotency token fills a GUID when unset.
  Nested list-of-collection and map-of-map/map-of-struct-list fail loud (C2J has no path for them). The
  body is cached up front via `AWSSDKUtils.WriteParametersToPooledStream` / `GetRequestPayloadBytes`, except
  under metadata.json `signature-version: "v2"` (sdb), whose `QueryStringSigner` appends `SecurityToken` to
  the parameters after marshalling and so would miss a cached body. An
  `@endpoint` host prefix is emitted like restJson1; streaming (blobs and event streams) and documents are
  rejected.
- **Response body** — `QueryResponseUnmarshallerWriter` (base `XmlResponseUnmarshaller`) descends the
  outer loop into `{Operation}Result` (depth 2) and reads the output members through the shared
  `XmlBodyMemberUnmarshaller` (same element loop as restXml), and hands `ResponseMetadata` to
  `ResponseMetadataUnmarshaller`. An output with no members still emits `UnmarshallResult` and its dispatch
  (C2J parity), with the unused-parameter analyzer suppressed. Nested structures reuse
  `XmlStructureUnmarshallerWriter`.
- **Errors** — the runtime `XmlErrorResponseUnmarshaller` parses the `ErrorResponse/Error/Code` envelope;
  dispatch is on `errorResponse.Code` against the error's `@awsQueryError` `code` when present, else the
  Smithy shape name, handing off to the per-error unmarshaller from `XmlExceptionUnmarshallerWriter`
  (shared with restXml).

## ec2Query

Spec: [aws.protocols#ec2Query](https://smithy.io/2.0/aws/protocols/aws-ec2-query-protocol.html). The
awsQuery writers with EC2's differences; only EC2 and the EC2Protocol test client use it. Pinned by
`Ec2QueryCodegenTests` and the EC2Protocol protocol tests.

- **Request body** — as awsQuery, except a parameter name is the member's `@ec2QueryName` verbatim, else
  its `@xmlName` or member name with an upper-case first letter (`XmlNames.Ec2QueryName`), and every list
  is flattened (`{name}.{i}`, no `member` segment).
- **Response body** — `QueryResponseUnmarshallerWriter` with base `EC2ResponseUnmarshaller` (which reads
  the request id). The output members sit directly under `{Operation}Response`, read at depth 2 with no
  `Result` element and no `ResponseMetadata`. Element names are the `@xmlName` or member name with a
  lower-case first letter (`XmlNames.Ec2ResponseName`, used by every XML unmarshaller for this protocol):
  C2J emits them that way and the runtime matches case-insensitively. A `useWrappingResult` output reads its
  single member from the whole body (`TestExpression(".", targetDepth)`), as C2J's EC2 output does.
- **Errors** — `UnmarshallException` builds each modeled error straight from the envelope
  (`new {Error}Exception(errorResponse.Message, …)`), with no body copy or per-error unmarshaller call,
  matching C2J's `AWSQueryEC2ResponseUnmarshaller.tt`. The exception unmarshallers themselves are the awsQuery
  ones.
- **EC2 customizations** — `CustomizationTransform` folds most into the model (only EC2 uses them), so the
  writers above only add:
  - `emitAsShape` + `emitFromMember` (`AttributeValue` → `string`): `TypeMapper` types the member as the wrapper's
    value and sets `TypeDescriptor.Unwrapped`; the wire keeps the wrapper (`InstanceType.Value`, `instanceType/value`;
    a list item `Name.{i}.Value`, `name/item/value`). `listMemberSuffixExclusions` drops the item suffix for the
    listed operations' requests.
  - `emitAsShape` alone retargets members to another modeled shape. The old name's `shapeModifiers` are merged
    into the new shape's, since C2J applies them only while marshalling the substituted member; this fails when
    a request already sends the new shape, when a key would change the emitted class, or when the new shape has
    an `inject`, `locationName` or `customMarshall` the old name does not set with the same values or skip with
    `customMarshall`.
  - `inject` adds a real member; its `locationName` becomes `@xmlName`, so the request name upper-cases it and
    the response name lower-cases it, as C2J. An injected name a renamed member already has moves that member
    to its emitted name, keeping its wire name.
  - `modify.locationName` becomes `@ec2QueryName` (upper-cased): request only, ranked above the model's name.
  - `marshallNameOverrides` names a member for one operation's request, above every other rule (upper-cased).
  - `customMarshall` keeps the member on the class but out of the request; hand-written code sends it.
  - `suppressResultGeneration` makes the output Unit: an empty response class whose unmarshaller reads no
    members.
