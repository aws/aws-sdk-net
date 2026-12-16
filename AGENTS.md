# AGENTS.md

AWS SDK for .NET V4: `AWSSDK.Core` plus one package per service. Customers upgrade without reading
release notes, so the bar for every change is that existing code keeps compiling and behaving the same.

## Layout

- `sdk/src/Core/` - shared runtime.
- `sdk/src/Services/<Service>/Generated/` - generator output (`*.g.cs`). Fix the generator, not the output.
  Service project files, solutions and service test project files are generated too.
- `sdk/src/Services/<Service>/Custom/` - handwritten service code.
- `sdk/test/UnitTests/` - Core tests (`AWSSDK.UnitTests.Core.csproj`).
- `sdk/test/Services/<Service>/UnitTests/Custom/` - handwritten service tests.
- `generator/SmithyDotNet/` - the code generator; also read its `AGENTS.md` when working there.
- `generator/ServiceModels/<service>/` - the Smithy model, `metadata.json` and customizations.
- `extensions/` - extension packages.

Before changing the DynamoDB DataModel (`sdk/src/Services/DynamoDBv2/Custom/DataModel/`), read
`.agents/skills/dynamodb-datamodel/SKILL.md`.

Before adding or changing a hook in a service's `*.customizations.json`, read
`.agents/skills/service-customizations/SKILL.md`.

Before adding or moving a pipeline handler, read `AmazonServiceClient.cs` and `RuntimePipeline.cs`
in `sdk/src/Core/Amazon.Runtime/`: the order handlers are registered is not the order they run.

If the same fix would repeat across services, it belongs in Core or the generator.

## Build and test

Build and test only the project you touched. The `sdk/AWSSDK.*.sln` solutions build every service
and take far too long for a local loop.

```
dotnet test sdk/test/UnitTests/AWSSDK.UnitTests.Core.csproj -f <tfm> --filter "FullyQualifiedName~<TestClass>"
dotnet test sdk/test/Services/<Service>/UnitTests/AWSSDK.UnitTests.<Service>.csproj -f <tfm>
dotnet test generator/SmithyDotNet/SmithyDotNet.Generator.sln
```

`-f <tfm>` runs one target framework for a quick loop; the supported ones are listed in
`sdk/Directory.Build.props`. The SDK ships for all of them, often through `#if` branches, so before
calling a change done, build both project files of what you changed (Core and each service have a
`*.NetFramework.csproj` and a `*.NetStandard.csproj`):

```
dotnet build sdk/src/Core/AWSSDK.Core.NetFramework.csproj
dotnet build sdk/src/Core/AWSSDK.Core.NetStandard.csproj
```

- Integration tests create real AWS resources. Do not run them unless asked.
- Do not run the generator (`buildtools/build.proj /t:run-generator`) unless the task changes the
  generator or a service model; it rewrites every service.

Less common:

- Protocol tests are generated: run `./gradlew :smithy-dotnet-protocol-test:build` in
  `generator/ProtocolTestsGenerator` (needs a JDK). To change one, update the
  protocol test models or that generator, not the output.
- Packages are built from nuspecs with `buildtools/create-nuget-packages.ps1` and `NuGet.exe pack`,
  not `dotnet pack`.
- A service's `nuget-readme.md` is generated and git-ignored; hand-written content goes in
  `Custom/nuget-readme.md`.
- `AssemblyVersion` is fixed at major.minor; only `AssemblyFileVersion` carries the full version.

## Backward compatibility

- Public API is frozen within a major version. Do not remove, rename or change a signature; add an
  overload, and mark the old member `[Obsolete("...")]` if it should go away. Namespaces containing
  `Internal` are the exception, even when their types are public. So are Core interfaces marked
  `[AWSIsBackwardsCompatible]`: only Core implements them, so members can be added.
- Behavior is frozen too. A fix must not change what existing callers observe beyond the bug itself:
  defaults, which exception is thrown, what is sent on the wire. If something does change, say so
  when you report the work.
- Change every sibling of what you touch: sync and async, each overload, each `#if` branch.
- Collection properties on requests and responses default to `null`, not empty. Null-check them in
  handwritten code, and do not start initializing one that was `null` before.
- Do not add package dependencies, test projects included, without asking.

## Keep changes small

- Make the smallest change that solves the problem. No options nobody asked for, no helper with one
  caller, no abstraction for a future case.
- Search for an existing helper before writing one.
- Added complexity for performance needs a measured gain (`sdk/test/Performance/SerdeBenchmarks`).
- Stay in scope: no drive-by refactors or reformatting.

## Check before you claim

- Do not state unverified assumptions about the repo, the branch, a build or a bug.
  Run the command; do not rely on memory or on what you saw earlier.
- For a bug report, reproduce it before explaining it.
- If you could not check something, say so instead of guessing.

## Be brief

Applies to everything you write: code comments, XML docs, commit messages, PR descriptions, replies.

- Say it once, in as few words as it takes. No preamble, no recap, no list of what you checked.
- Comments say why, in a line or two, and must still be true after your change. Do not narrate the
  code or the history of the change.
- A PR description says what changed and any behavior difference. Nothing else.

## Tests

- One regression test per fix. It must fail without the change.
- Prefer adding it to an existing test class; a new class is rarely needed.
- Similar cases go in one test with `[DataRow]` / `[Theory]`, not copies.
- Do not re-implement the code under test, and do not use reflection to reach private members.
- Reuse the fixtures and helpers already in the test project.

## DevConfig

Every PR that changes shipped code needs `generator/.DevConfigs/<guid>.json`; the format is in
`CONTRIBUTING.md`. Write the JSON by hand (the wizard is interactive).

- `patch` unless the change is a new feature. An added overload that changes nothing for existing
  callers is `patch`.
- Include a `core` section only when Core changed.
- The changelog message tells a customer what changed for them, in one sentence.

PRs target `development`, not `main`.
