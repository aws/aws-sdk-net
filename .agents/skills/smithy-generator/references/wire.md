# On the wire

Where a marshaller or unmarshaller does not simply follow the protocol spec. "Inherited", "fix"
and "limit" mean what `../SKILL.md` says. What is not listed here follows the spec:

- [restJson1](https://smithy.io/2.0/aws/protocols/aws-restjson1-protocol.html)
- [awsJson1.0](https://smithy.io/2.0/aws/protocols/aws-json-1_0-protocol.html) and
  [awsJson1.1](https://smithy.io/2.0/aws/protocols/aws-json-1_1-protocol.html)
- [restXml](https://smithy.io/2.0/aws/protocols/aws-restxml-protocol.html)
- [awsQuery](https://smithy.io/2.0/aws/protocols/aws-query-protocol.html) and
  [ec2Query](https://smithy.io/2.0/aws/protocols/aws-ec2-query-protocol.html)
- [rpcv2Cbor](https://smithy.io/2.0/additional-specs/protocols/smithy-rpc-v2-cbor.html)

Each protocol's output is pinned by a `*CodegenTests` class in the generator's tests and by the
generated protocol tests.

## Requests, any protocol with HTTP bindings

- An unset `@httpLabel`, or an unset `@required` `@httpQuery` member, throws the service exception
  before anything is sent. Body members are never checked. Inherited.
- A greedy label's value loses its leading `/`. Inherited.
- `@httpQueryParams` entries skip a key an `@httpQuery` member already set, as the spec requires.
  They do not skip a key that is a query literal in the `@http` uri. Inherited.
- A `list<timestamp>` header is supported only with the default `http-date` format: the runtime
  helper always writes RFC 822. Limit.
- A list bound to a header or query whose elements are not scalars is a limit, as is a `@sparse`
  list of value types there.

## Payloads

- restJson1 writes a structure or document `@httpPayload` without an `IsSet` check. Inherited. A
  string or enum payload is checked, which is a fix: C2J's unchecked `GetBytes` threw on an unset
  optional payload.
- A blob payload is always sent, as an empty stream when unset.
- restJson1 only: for a `@streaming` blob, `Content-Length` or chunked encoding depends on
  `aws.auth#unsignedPayload` and `@requiresLength`: unsigned without `@requiresLength` is chunked
  when the stream cannot seek; `@requiresLength` requires a seekable stream and throws otherwise.
  Inherited.
- A non-streaming blob response payload leaves the property `null` when the body is empty.
  Inherited.
- A list or map `@httpPayload` is a limit. So is an `@httpPayload` member on an error: C2J never
  had one, and a property that is never populated would be worse than failing.

## Compression and checksums

- `@requestCompression` picks the first encoding in the list that the runtime supports, and only
  gzip is. When none is, generation fails. Fix: C2J warned and emitted nothing, which drops
  compression without a signal.
- A request checksum is set only for an operation with a body, although S3 Control has the legacy
  trait on GETs.
- On restXml the checksum is set after `PostMarshallCustomization`, so the modeled checksum wins
  over a hand-written hook. Inherited.

## Event streams

- An event may have `@eventHeader` members and no `@eventPayload`: headers only, or headers plus
  an implicit body. Fix: C2J treated it as all or nothing. The Smithy protocol tests
  `HeadersEvent` and `HeadersAndImplicitPayloadEvent` cover it.
- A request event with a structure payload is sent with the protocol's body content type. Fix:
  C2J labelled it `text/plain` while writing JSON.
- On the RPC protocols the `initial-response` event is also raised through `EventReceived`, so
  enumerating the stream yields it before the modeled events.
- An event header of a type with no header encoding (`bigInteger`, `bigDecimal`) is a limit.

## restJson1 and awsJson

- A `float` or `double` member writes NaN and the infinities as strings. A list element or map
  value does not. Inherited.
- `epoch-seconds` in a body is written with millisecond precision. Everywhere else, and in the
  other protocols' bodies, it is whole seconds. Inherited.
- Body timestamps are read whatever their format, so a response is accepted even when it does not
  use the format the model declares.

## restXml

- Scalars are written through `StringUtils`, never `XmlWriter.WriteValue`, so special floats are
  `Infinity`, `-Infinity` and `NaN` and nothing depends on the culture.
- An unset structure payload sends an empty body, not an empty root element. With a request
  checksum the stream is still created, so the checksum covers the empty body. Inherited.
- The `@endpoint` host prefix is not applied when a `@hostLabel` member is also a `@contextParam`:
  the endpoint rules already put it in the host. Only S3 Control has this today.
- S3: modeled errors are matched only when the error body is not empty. S3's error response falls
  back to the status text for the code, so a HEAD 404 without a body would match `NotFound` and
  then fail reading XML.

## awsQuery and ec2Query

- An empty list is sent as the bare parameter name with an empty value. Inherited.
- A list of collections, a map of maps and a map of structure lists are limits. So are streaming
  blobs, event streams and documents.
- The body is built up front, except with `signature-version: "v2"` (sdb): its signer adds
  `SecurityToken` to the parameters after marshalling.
- ec2Query response element names start lower-case. Inherited; the runtime matches them ignoring
  case.
- ec2Query errors are built from the error envelope alone, with no per-error unmarshaller call.
  Inherited.

## rpcv2Cbor

- Documents and streaming blobs are limits.
- A null element of a `@sparse` collection is written as CBOR null, as the spec says. C2J wrote
  `{}` for a null structure element; no CBOR model uses `@sparse`.
- `bigInteger` and `bigDecimal` readers also accept a plain integer and reject floats, so no value
  passes through a `double`.

## Data type swaps

Nothing shared applies a `dataTypeSwap`: each protocol's scalar writer, and the HTTP bindings,
check the member's `MarshallerOverride` and `UnmarshallerOverride` themselves, so a new protocol
writer has to as well. Response headers ignore the swap's `Unmarshaller`. Inherited.
