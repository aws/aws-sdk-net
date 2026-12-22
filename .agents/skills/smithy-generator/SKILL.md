---
name: smithy-generator
description: Why the code generated for the AWS SDK for .NET differs from what the Smithy model or spec alone would give - .NET SDK conventions, output inherited from the previous generator (C2J) that customers depend on, deliberate fixes, and what is not supported. Use before changing type mapping, naming, a writer, a protocol's (un)marshalling or the schema serde output under generator/SmithyDotNet, or when generated code looks wrong.
---

# Why the generated code is the way it is

The writers under `generator/SmithyDotNet/` and their tests say what is emitted. This records why,
for the cases where Smithy is not the answer. Each entry is one of:

- a **convention** of the .NET SDK;
- **inherited**: C2J, the generator the SDK used until 4.1.100, emitted it, customers compiled
  against it, and it cannot change in V4. Its archive is linked from
  `generator/SmithyDotNet/AGENTS.md`;
- a **fix**: C2J did something else and this generator deliberately does not;
- a **limit**: generation fails, because nothing needs it yet.

Add an entry when you make such a choice, and remove one when it stops being true. Do not describe
what the code does.

Wire-level entries, by protocol, are in `references/wire.md`. Per-service overrides are in the
`service-customizations` skill.

## Types

- Every value-type member is nullable (`int?`, `bool?`, `DateTime?`), whatever `@required` and
  `@default` say. Convention (V4).
- Collection elements and map values are not nullable (`List<int>`), unless the collection is
  `@sparse`. Inherited.
- Collections default to `null`. With `AWSConfigs.InitializeCollections` (V3 compatibility) they
  default to empty, and `IsSet` then treats an empty collection as not set; without it, an empty
  collection is set, because the caller cleared it. Convention.
- An `enum` is its `ConstantClass` only as a member's own type. As a list element, a map key or a
  map value it is `string`. Inherited: `Amazon.Lambda.Model.CreateFunctionRequest.Architectures` is
  `List<string>`, and typing the element would break it.
- An `intEnum` is typed as an integer (`int?`, or `int` as a collection element), with no
  `ConstantClass`. C2J had no `intEnum`.
- A `union` is a plain class, like a structure, unless it is `@streaming`. Inherited.
- `byte` is `sbyte?`, because Smithy's byte is signed.
- A `blob` is `MemoryStream`; a `@streaming` blob is `Stream` and only allowed as `@httpPayload`.
- A constrained simple shape (`Uuid`, a `string` with `@length`) gets no type of its own. Its
  constraints go on `[AWSProperty]` of the member that targets it.
- A `@required` member that is also an `@idempotencyToken` is not `Required`: the SDK fills it.
- A union member targeting `smithy.api#Unit` gets a per-service empty `Unit` class. Inherited.

## Names

- A property name is the member name with its first letter upper-cased, nothing more: `eventID` is
  `EventID`.
- A service has two names, usually equal. `BaseName` (metadata.json `base-name`) names the client,
  config, exception and request base types. `ServiceName` (the namespace without `Amazon.`) names
  the package, the folders, the solution and the paginator factory types. sesv2 has
  `AmazonSimpleEmailServiceV2Client` but `AWSSDK.SimpleEmailV2` and `ISimpleEmailV2PaginatorFactory`.
  Before using either in a writer, check which one the existing output uses. Inherited.
- An error shape's class ends in `Exception`: a `Fault` suffix is replaced, anything else gets the
  suffix appended. The wire error code stays the Smithy shape name. Inherited.
- `Amazon{BaseName}Config.cs` has no `.g.cs` suffix, because the release automation stages
  `Amazon*Config.cs` by that name.
- An event stream's marker interface is `I{Union}Event`, named after the union and never after the
  operation, and names are not adjusted for collisions. A union named `EventStream` therefore
  yields `IEventStreamEvent`, the same simple name as the runtime's interface, and under
  `{Namespace}.Model` the service's one wins silently. Every writer that needs the runtime's emits
  `using RuntimeEvent = Amazon.Runtime.EventStreams.IEventStreamEvent;` and uses `RuntimeEvent`.

## Members and classes

- Every member has an `internal bool IsSet{Property}()`, except a request event stream. The public
  `AWSSDKUtils.IsPropertySet` and hand-written marshallers call it by name.
- Properties are auto-properties. C2J emitted backing fields, which are not public surface. A field
  comes back only where a customization injects code that names it.
- An error shape's `message` is not a property: it is `Exception.Message`.
- An error member named `errorType` is the property `RequestErrorType`, so that it does not hide
  `AmazonServiceException.ErrorType`. Its wire name is unchanged.
- Error members `RequestId` and `ErrorCode` get no property, since the base class declares them,
  but are still read from the error body and serialized. Inherited.
- A response member named `ContentLength` gets no property: `AmazonWebServiceResponse` declares
  it, and the unmarshaller assigns the inherited one. Inherited.
- A member named `Equals` is emitted with `new`.
- Public sync client methods exist only on .NET Framework; on the other targets they are
  `internal`. Convention.
- An HTTP/2 operation exists only under `#if NET8_0_OR_GREATER`, sync and async, client and
  interface. Inherited.

## Schema serde

A service listed in `generator/ServiceModels/_schema-serde-services.json` also gets a schema on each
model type, with `Write` and `ReadMember` that use it, a service schema, and an `OperationSchema` on
each request. This is new, so each entry is a convention or a limit.

- Listing adds schemas and, for a protocol Core implements (`ProtocolResolver.ClientProtocolClass`), sets
  `ClientConfig.Protocol` in the generated config, so the client takes the schema path. The
  marshallers are still generated; setting `Protocol` to null goes back to them. Convention.
- The protocol tests of a listed service run on both paths: `HttpProtocolTestGenerator.java` emits
  `[DataRow(false)]` (schema) and `[DataRow(true)]` (marshallers) for the services in its
  `SCHEMA_SERDE_SERVICES`, which must match the listed ones. Convention.
- An operation's host prefix is emitted as `HostPrefixTrait` (the literals and each label's input
  member index), and a request with host labels or a checksum algorithm member also implements
  `ITraitMemberValues`, so the protocol reads those values without a second `Write`. Convention.
- The classes implement `Amazon.Runtime.Serde.ISerializableStruct` with explicit members, so no
  public member is added, but the interface is in the base list: a visible API change for those
  services. Convention.
- Types are named `Amazon.Runtime.Serde.X`, and a structure target `{Namespace}.Model.{Type}.ShapeSchema`,
  never bare: a model type can shadow a Serde type under a `using` (CleanRooms `Schema`, Odb
  `ShapeType`), and a property can share a model type's name. Only the first segment can be hidden,
  in an expression, by a class member named `Amazon`; that is a limit.
- Members are in the marshallers' order (`TypeMapper.ResolveMembers`), so `Write` produces the same
  bytes. Convention.
- A static field initializes in textual order, so the `OperationSchema` follows the request's
  `ShapeSchema`, which it reads, and a reference between structures on one cycle is lazy
  (`() => ...ShapeSchema`): an initializer that reads a schema still being initialized reads null.
  Convention.
- A member the base class declares (a response's `ContentLength`, an exception's `RequestId` and
  `ErrorCode`) is in the schema but not on the class, so `Write` and `ReadMember` go through the
  base property, with no `IsSet`. Inherited.
- Member traits are emitted in groups (`Json`, `Http`, `Streaming`): `MemberSchema` holds one
  reference per group, so a member with none of a group pays nothing for it. Convention.
- The schema states the model and the protocol applies it: a checksum only with a body, and so on,
  belong to the protocol in Core. Convention.
- An operation with an event stream member in its input or output has no schema on its request and
  response and no `OperationSchema`, so the pipeline sends it through the generated marshallers.
  Limit.
- Generation fails for a protocol other than awsJson1_0, awsJson1_1 and restJson1, a `dataTypeSwap`,
  a member that targets an error shape, and a class or member named `ShapeSchema` or
  `OperationSchema`. Limit.

## Documentation

- HTML entities in `@documentation` are not decoded in doc comments. Inherited.
- A `<code>` span holding XML with prefixed attributes (S3's `<Grantee xmlns:xsi=... xsi:type=...>`)
  is escaped to text. SDKDocGenerator fails on a prefixed attribute name, and since the code still
  compiles, only the docs build would catch it.
- Doc samples come from `smithy.api#examples`. Fixes over C2J's: each `#region` id is unique
  (`{Operation}-{n}`), where C2J repeated `example-1` and the docs build showed the first sample
  for every later one; string literals are fully escaped; response locals have the property's real
  type. The samples file is written unformatted, because it is never compiled and holds
  placeholders the formatter would mangle. A request event stream is left out: its publisher
  property cannot be written from example data.

## Auth and endpoints

These have no Smithy trait, so each service that needs one sets a key in its metadata.json:

- `signature-version`: a signer other than SigV4 (sdb's SigV2, S3, S3 Control).
- `endpoint-resolves-auth`: the auth scheme comes from the endpoint rules first (S3, EventBridge,
  SESv2, CloudFront KeyValueStore). Other rule sets carry `authSchemes` too but are not consulted.
  Inherited.
- `default-region`: the config's region when the environment gives none (iam, a partition-global
  service that still needs a region to sign).

`aws.api#clientEndpointDiscovery` is legacy. Only dynamodb, timestream-query and timestream-write
use it; anything they do not model is a limit.

## Core and repo-level files

Each run also writes Core's generated files and the SDK solutions, as C2J did.

- Core's files have no final newline. Inherited.
- `RegionEndpoint` names keep the existing `NorthWest` and `GovCloud` spellings, and `S3Region`
  keeps S3's legacy values: `""` for `us-east-1` and `"EU"` for `eu-west-1`.
- Solution GUIDs are read back from the existing solution by project name, so only a new project
  gets a new one.
- A folder under `sdk/src/Services`, `sdk/code-analysis/ServiceAnalysis` or `sdk/test/Services`
  that no model generates is deleted, so deleting a service's model deletes its generated output.
  Inherited, with fixes: names compare ignoring case on a case-insensitive volume, so a case-only
  rename cannot delete the folder just generated into; a test service keeps only its
  `sdk/test/Services` folder; a removed service's doc samples go too, matched by folder name only,
  because `AWSSDKDocSamples` also holds hand-written folders no service is named after (`SES`,
  `SNS`, `Util`). With no shipping model nothing is deleted: that is a broken checkout, not every
  service removed.
- Removing a service also needs what the generator does not do: drop its `_sdk-versions.json`
  entry, add its name to `_removed-services.json`, remove its references from hand-written files
  (such as `sdk/test/IntegrationTests/AWSSDK.IntegrationTests.csproj` and the legacy VSIX project in
  `sdk/code-analysis/AWSCodeAnalysisTestExtension`), and add a DevConfig. Commit `c67557ff` (Proton
  and Lookout for Equipment) is an example; it predates the sweep, so it also deletes generated
  folders by hand.

## The model

- Mixins are not resolved. Models arrive flattened; a reachable shape with `mixins` is a limit.
- A `string` with the legacy `smithy.api#enum` trait becomes an `enum` shape at load. Nothing
  downstream sees the trait.
- An operation's input and output are recognized both by the `@input`/`@output` traits and by
  being referenced from the operation, because some models lack the traits.
- An enum no operation reaches is still emitted when it is in the service's namespace. Inherited
  (the orphan `*ExceptionReason` enums).
- Only the customization transform changes the model after load, and it runs before the service
  index is built. Every other customization is looked up where it applies, never stored on a shape.
- To query a model, use the Smithy CLI: `smithy select --allow-unknown-traits --selector '<sel>'
  <smithy.json>`. The flag is needed because the AWS trait definitions are not bundled with it.
