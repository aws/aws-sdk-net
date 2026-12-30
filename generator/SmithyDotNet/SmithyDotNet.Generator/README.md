# AWS.SmithyDotnet

> This package is in preview. Its command line can change between releases.

A .NET tool that generates an AWS SDK for .NET client project from the Smithy JSON AST model of an
AWS service. The generated project references `AWSSDK.Core` from NuGet and builds like any other SDK
package.

> **This is not a general-purpose Smithy code generator.** For now the model must describe an AWS
> service: the service shape needs the `aws.api#service` trait and one of the AWS protocols the AWS
> SDK for .NET supports. Models without them fail to generate.

## Install

```
dotnet tool install --global AWS.SmithyDotnet --prerelease
```

## Usage

```
smithy-dotnet --model <smithy-ast.json> --tfms <tfm[;tfm...]> --output <dir> [--core-version <version>] [--version <version>]
```

| Option | Description |
|---|---|
| `--model` | The Smithy JSON AST file. It must contain one service and all the shapes it uses. |
| `--tfms` | The target frameworks of the generated project, separated by `;`. |
| `--output` | The directory to generate into. Its `Generated/` folder is replaced on each run. |
| `--core-version` | The `AWSSDK.Core` version to reference. Defaults to the Core version this tool was released with, as a minimum. |
| `--version` | The version of the generated client. Defaults to `1.0.0.0`. |
