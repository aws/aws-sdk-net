---
name: service-customizations
description: The hooks in a service's *.customizations.json that change what the generator emits for that service - renames, type swaps, injected or excluded members and code, paginators, convenience overloads, pipeline handlers. Use when adding or changing a hook under generator/ServiceModels/<service>/, or when generated code for one service has to differ from its Smithy model.
---

# Service customizations

`generator/ServiceModels/<service>/*.customizations*.json` is where one service's generated code is
made to differ from its Smithy model. The model (`smithy.json`) is shared with the other SDKs and is
not edited; `metadata.json` describes the package (names, namespace, dependencies), not the code.

Most hooks exist because the SDK already shipped with that difference and customers depend on it.
Before adding one to a new operation, check whether hand-written code in the service's `Custom/`
folder (the generated types are `partial`) does the job.

## Rules

- A service can have several files (`s3.customizations.json`, `s3.customizations.enums.json`); they
  are merged. The same shape or operation under the same section in two files fails, and `service`
  goes in one file.
- An unknown key at any depth fails generation. So does a hook naming an operation, shape or member
  the model does not have.
- Shapes are keyed by their modeled name, also when `renameShape` renames them.
- Operations are keyed by their modeled name. `simpleMethods`, `noArgOverloads` and
  `simpleConstructors` take the C# name instead, when `operationModifiers.name` changes it.
- Members under `modify` and `inject` are keyed by their modeled name. `dataTypeSwap`,
  `emitIsSetProperties`, `excludeMembers`, `excludeFromMarshalling` and `excludeFromUnmarshalling`
  list a member by its emitted name (its `emitPropertyName`, if it has one). `paginators` uses
  model names, as `@paginated` does.
- `shapeModifiers["*"]` applies its `modify` entries to the member of that name in every structure
  that has it, unless the structure's own entry modifies it. It takes nothing but `modify`.
- Injected code lines are C#, written verbatim. They refer to a member's backing field as `_` plus
  the camel-cased property name (`_ifMatch`).
- The records that read these files are the authority: `CustomizationsModel.cs` and `Sections/`
  under `generator/SmithyDotNet/SmithyDotNet.Generator/Generation/Customizations/`. Add a hook
  there, with its check in `CustomizationValidator`, then list it here.

After a change, regenerate (see `generator/SmithyDotNet/AGENTS.md`) and build the service's two
project files.

## Names and types

| Hook | Effect |
|---|---|
| `shapeSubstitutions.{Shape}.renameShape` | The class name for the shape. Wire error codes keep the modeled name. A `"Structure$member"` key instead gives that member's target its own copy under the new name. |
| `shapeModifiers.{Shape}.modify[].{member}.emitPropertyName` | The property name. The wire name does not change. The first letter is upper-cased. On an enum the key is the wire value and this names its constant. |
| `operationModifiers.{Op}.name` | The operation's C# name: client methods, request and response classes, marshallers, paginators. restXml and restJson1 only, since other protocols send the operation name. |
| `dataTypeSwap.{Shape}.{Member}` | `Type` is the property's .NET type. `Marshaller` and `Unmarshaller` name the method and the unmarshaller instance generated code calls; omitted, the modeled conversion stays. `alternateLocationName` is a path the restXml unmarshaller reads the member from (`ErrorDocument/Key`). |
| `overrideTreatEnumsAsString.{List}: false` | A member targeting this list of enums is `List<TheEnum>` instead of `List<string>`. |
| `mergedEnums.{Enum}` | The enum's values are added to the named enum, and it gets no class. A member targeting it is still typed by its own name, so `dataTypeSwap` it to the target. |
| `inheritAlternateBaseClass.{Shape}` | The base class for the structure, or for the request when the shape is an operation's input. |
| `shapeModifiers.{Shape}.modify[].{member}.overridesBaseMember` | The property is emitted with `override`, for a structure whose hand-written partial gives it a base class declaring the same member. |
| `shapeModifiers.{Shape}.modify[].{member}.accessModifier` | `internal` makes the property internal. |
| `emitIsSetProperties.{Shape}` | Each listed member also gets a public `bool Is{Property}Set { get; set; }`. |

## Adding, removing and reshaping

| Hook | Effect |
|---|---|
| `shapeModifiers.{Shape}.inject[].{member}` | Adds a member the model lacks, typed by `shape`, with optional `documentation`. `locationName` is its XML name; with `location: "header"` it is the header name, or the header prefix for a map. `originalMember` names an excluded member of the same shape whose XML name and `@contextParam` it takes. `originalMemberIsOutsideContainingShape` with `outsideOriginalMember: "Shape,Member"` copies another shape's member. On an enum the key is the value to add and the entry is empty. |
| `shapeModifiers.{Shape}.exclude` | Drops the members: not emitted, not sent, not read. |
| `operationModifiers.{Op}.exclude` | Drops the operation and the structures only it uses. |
| `excludeShapes` | The listed structures and enums are hand-written: no class and no (un)marshaller. Members still target them by name. |
| `excludeMembers.{Shape}` | The listed properties are hand-written: no property and no `IsSet`, but the (un)marshallers still use them. |
| `operationModifiers.{Op}.clientMethodOnly` | Only the client methods are emitted. The request and response classes, the marshallers and the structures only this operation uses are hand-written. |
| `flattenShapes.{InputOrOutput}` | The listed structure `@httpPayload` member is replaced by its target's members, which become request or response properties. The target keeps its class unless `excludeShapes` lists it. `shapeModifiers` then address the flattened members on the parent. |
| `operationModifiers.{Op}.useWrappingResult` | The response has one property, `wrappedResultMember`, holding the whole output, `wrappedResultShape`. |
| `suppressResultGeneration` | The listed operations get an empty response class. |
| `generateUnmarshaller` | The listed structures get an unmarshaller although no response returns them. |
| `shapeSubstitutions.{Shape}.emitAsShape` | Members targeting the shape target the named one instead. ec2Query only: with `emitFromMember`, the shape is a wrapper and members are typed as that member of it (`AttributeValue` is `string`), while the wire keeps the wrapper. `listMemberSuffixExclusions` lists operations whose requests send a list of the wrapper without the member suffix. |

## Properties

All under `shapeModifiers.{Shape}.modify[].{member}`.

| Hook | Effect |
|---|---|
| `injectPropertyGetter`, `injectPropertySetter` | Lines that replace the accessor. The member gets a backing field. |
| `injectPrivateMemberAssignment` | Lines that replace the backing field's declaration, to give it a default. |
| `injectIsSet` | Lines that replace the body of `IsSet{Property}()`. |
| `skipSetter` | No setter; the property is its injected getter. |
| `skipPrivateMember` | No backing field; the injected accessors keep the value elsewhere. |
| `additionalDocumentation` | Doc comment text written as it is after the property's `</summary>`. |
| `deprecatedMessage` | The `[Obsolete]` message. Applied only when the member is already `@deprecated`. Also accepted on a shape and on an operation. |

`shapeModifiers.{Shape}.shapeDocumentation` appends text to the shape's documentation, and
`operationModifiers.{Op}.documentation` replaces the operation's.

## Marshalling

| Hook | Protocol | Effect |
|---|---|---|
| `shapeModifiers.{Shape}.excludeFromMarshalling`, `excludeFromUnmarshalling` | restXml | Hand-written code sends or reads the listed members. |
| `modify[].{member}.injectMarshallCode`, `injectUnmarshallCode` | restXml | Lines written in place of the member's write or read. |
| `shapeModifiers.{Shape}.injectMarshallCodeInPayload` | restXml | Lines written before the payload's root element. |
| `shapeModifiers.{Shape}.injectUnmarshallResultCode` | restXml | Lines written before the response's body read loop. |
| `shapeModifiers.{Shape}.skipXmlTestExpression` | restXml | The listed members are read on whichever element comes first, without matching the name. |
| `modify[].{member}.skipXmlIsSet` | restXml | No `IsSet` for the member, so it is sent even when unset. |
| `retainOriginalMemberOrdering` | restXml | Members keep the model's order instead of being sorted by property name. Route 53 requires its XML elements in that order. |
| `operationModifiers.{Op}.allowEmptyResult` | restXml | A successful response with an empty body returns without parsing it. |
| `modify[].{member}.locationName` | ec2Query | The request parameter name, upper-cased. Responses keep the modeled name. |
| `modify[].{member}.customMarshall` | ec2Query | The member stays on the class but the marshaller skips it; hand-written code sends it. Also accepted on an `inject` entry. |
| `operationModifiers.{Op}.marshallNameOverrides` | ec2Query | Wire names (`marshallName`) for this operation's request, by shape then property. They win over every other naming rule. |
| `operationModifiers.{Op}.skipChecksumDuringMarshalling` | any | The marshaller sets no checksum; hand-written code does. |
| `overrideContentType` | restJson1, awsJson | The request `Content-Type` for every operation, except a restJson1 GET or DELETE and a request event stream. |
| `skipUriPropertyValidation` | any | The listed path-label properties are sent empty when unset instead of failing the request. |

## Paginators

`paginators.{Op}` supplies what `@paginated` lacks: `inputToken` and `outputToken` (arrays, since
some operations page on several members), `pageSize`, and `items` (dotted paths), which are added
to the modeled one. Tokens here make an operation with no trait paginated.

- `operationModifiers.{Op}.stopPaginationOnSameToken`: stop when the response repeats the token
  sent, for an operation that never returns an empty one (CloudWatch Logs `GetLogEvents`).
- `operationModifiers.{Op}.excludePaginators`: the paginator and its interface are hand-written.

## Convenience members

- `noArgOverloads`: operations that get a parameterless client overload.
- `simpleMethods.operations.{Op}.methodForms`: each form lists request members a client overload
  takes as parameters.
- `simpleConstructors.constructors.{Class}.constructorForms`: each form lists members a request or
  structure constructor takes.

A form names members by property name, ignoring case.

## Client and service

`runtimePipelineOverride.overrides[]` adds handlers in `CustomizeRuntimePipeline`, in file order:
`operation` (`addBefore`, `addAfter` or `replace`), `targetType`, `newType`, and optionally
`constructorInput` and `condition`, both C# written verbatim. The handler classes are hand-written.

`service` names what the service's hand-written code supplies in place of generated code. The
generator does not check service names for these; a service that needs one sets the key.

| Key | Effect |
|---|---|
| `skipClientContextParams` | The listed client context params get no generated config property. |
| `skipDocSamples` | No doc samples. |
| `requestBaseClass` | The base class of every request. |
| `streamingResponseBaseClass` | The base class of a response with a `@streaming` blob. The member is dropped and the unmarshaller assigns the base's `ResponseStream`. |
| `customErrorHandling` | `responseUnmarshallerBaseClass`, `errorResponseType` and `exceptionFactory`, all required. The service exception is then hand-written too. |
| `clientDisposeMethod` | A method the client's `Dispose(bool)` calls. |
| `retryPolicyRequestList` | Emits `Amazon{BaseName}RetryPolicy` with the list of requests that can fail with a 200. |
| `customPropertyValueRules` | The generated `PropertyValueRules.xml` is empty and the code-analysis project embeds `Custom/PropertyValueRules.xml`. |
| `endpointResolverPartial` | The endpoint resolver is `partial` and declares `BeforeInjectHostPrefix` and `TryMapNonGeneratedRequest`, which the hand-written half must implement. |
| `partialEnumsAndPaginators` | The enums, the paginator factory, its interface and the paginator interfaces are `partial`. |
| `endpointResolvedLabel` | A label the endpoint resolver adds to the URL (S3's `Bucket`): left out of the resource path. |
| `keepGreedyLabelLeadingSlash` | A greedy label's value keeps a leading `/`. |
| `requiredLabelServiceExceptionOperations` | When set, an unset string label throws `ArgumentException`; the listed operations keep the service exception. |

## C2J hooks that no longer exist

The files were first written for C2J, the generator the SDK used until 4.1.100 (see
`generator/SmithyDotNet/AGENTS.md` for its archive). Older notes and examples may use its names:

- `injectXmlIsSet`, `injectXmlMarshallCode`, `injectXmlPropertyGetter` and the other `injectXml*`
  keys are now spelled without `Xml`.
- `isFlattened` and `unwrapXmlOutput` are gone: the model's `@xmlFlattened` and
  `s3UnwrappedXmlOutput` traits say it.
- `excludeResultKey` is gone: leave the entry out of the operation's `paginators.items`.
- `predicateListUnmarshallers`, `skipContextTestExpressionUnmarshallingLogic` and
  `suppressSimpleMethodExceptionDocs` are gone.
