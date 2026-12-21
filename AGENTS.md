# AGENTS.md

AWS SDK for .NET V4: `AWSSDK.Core` plus one package per service. Customers upgrade without reading
release notes, so the bar for every change is that existing code keeps compiling and behaving the same.

## What is generated

`sdk/src/Services/<Service>/Generated/` (`*.g.cs`), the service project files, the solutions and the
service test project files are generator output. Fix the generator (`generator/SmithyDotNet/`, which
has its own `AGENTS.md`) or the model under `generator/ServiceModels/<service>/`, not the output.
A fix that would repeat across services belongs in Core or the generator.

Read first, when changing:

- the DynamoDB DataModel: `.agents/skills/dynamodb-datamodel/SKILL.md`.
- a hook in a `*.customizations.json`: `.agents/skills/service-customizations/SKILL.md`.
- a pipeline handler: `AmazonServiceClient.cs` and `RuntimePipeline.cs` in
  `sdk/src/Core/Amazon.Runtime/`. The order handlers are registered is not the order they run.

## Build and test

Build and test only the project you touched; the `sdk/AWSSDK.*.sln` solutions build every service.

```
dotnet test sdk/test/UnitTests/AWSSDK.UnitTests.Core.csproj -f <tfm> --filter "FullyQualifiedName~<TestClass>"
dotnet test sdk/test/Services/<Service>/UnitTests/AWSSDK.UnitTests.<Service>.csproj -f <tfm>
dotnet test generator/SmithyDotNet/SmithyDotNet.Generator.sln
```

`-f <tfm>` runs one of the target frameworks in `sdk/Directory.Build.props`. The SDK ships for all of
them, often through `#if` branches, so also build both project files of what you changed:

```
dotnet build sdk/src/Core/AWSSDK.Core.NetFramework.csproj
dotnet build sdk/src/Core/AWSSDK.Core.NetStandard.csproj
```

The unit tests pass on `development`. A failure comes from your change or your environment, such as
an `AWS_*` variable in the shell; find out which instead of changing the test.

The build that gates a PR goes further: every target framework with analyzers on, the generator
re-run with no resulting difference allowed, the whole unit test suite, then integration tests.

- Integration tests create real AWS resources. Run them only when asked.
- The generator (`buildtools/build.proj /t:run-generator`) rewrites every service. Run it only when
  the task changes the generator or a service model.
- Protocol tests are generated: `./gradlew :smithy-dotnet-protocol-test:build` in
  `generator/ProtocolTestsGenerator` (needs a JDK). Change the protocol test models or that
  generator, not the output.
- Packages are built from nuspecs with `buildtools/create-nuget-packages.ps1` and `NuGet.exe pack`,
  not `dotnet pack`.
- A service's `nuget-readme.md` is generated and git-ignored; hand-written content goes in
  `Custom/nuget-readme.md`.
- `AssemblyVersion` is fixed at major.minor; only `AssemblyFileVersion` carries the full version.

## Backward compatibility

- Public API is frozen within a major version. Add an overload instead of changing a signature, and
  mark the old member `[Obsolete("...")]` if it should go away.
- In Core the freeze covers every public or protected member, `Internal` namespaces included:
  customers often update `AWSSDK.Core` alone, so a new Core has to work with service packages built
  against an older one. The PR build compares Core with the last released version and fails on a
  break. It also fails on a renamed parameter, a changed or removed default value, and a new
  overload with as many parameters as an existing one, since each can stop existing calls from
  compiling. `buildtools/build.proj /t:local-check-compatibility` runs the same comparison for
  those who have the build tools it needs.
- The exception is a Core interface marked `[AWSIsBackwardsCompatible]`: only Core implements it, so
  members can be added.
- Behavior is frozen too: defaults, which exception is thrown, what is sent on the wire. If a fix
  changes any of it beyond the bug itself, say so when you report the work.
- Change every sibling of what you touch: sync and async, each overload, each `#if` branch, the
  error path, and every other place that does the same job. Search for them all before proposing
  a fix; the first match is rarely the only one.
- Collection properties on requests and responses default to `null`, not empty. Null-check them in
  handwritten code, and do not start initializing one that was `null` before.
- Ask before adding a package dependency, test projects included.

## Conventions a review here will hold you to

- Complexity added for performance needs a measured gain for that change on its own
  (`sdk/test/Performance/SerdeBenchmarks`).
- New `#if` blocks use `NETFRAMEWORK`, not `BCL`, which only our projects define and is on its way out.
- Files have mixed line endings. Keep each file's, or the whole file shows up in the diff.

## Check before you claim

- Do not state unverified assumptions about the repo, the branch, a build or a bug.
  Run the command; do not rely on memory or on what you saw earlier.
- For a bug report, reproduce it before explaining it.
- If you could not check something, say so instead of guessing.

## Tests

Reviewers here keep sending back tests that are larger than the change they cover.

- One regression test per fix. It must fail without the change.
- Add it to an existing test class; a new class is rarely needed.
- Similar cases go in one test with `[DataRow]` / `[Theory]`, not copies.
- Do not re-implement the code under test, use reflection to reach private members, or assert on
  elapsed time.
- Reuse the fixtures and helpers already in the test project.

## DevConfig

Every PR that changes shipped code needs `generator/.DevConfigs/<guid>.json`, or the PR build fails;
the format is in `CONTRIBUTING.md`. Write the JSON by hand, since the wizard is interactive.

- `patch` unless the change is a new feature. An added overload that changes nothing for existing
  callers is `patch`.
- Include a `core` section only when Core changed.
- The changelog message tells a customer what changed for them, in one sentence.

PRs target `development`, not `main`.
