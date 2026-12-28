# Lambda cold start benchmarks

Measures the cold start of a Lambda function that makes one SDK call: STS `GetCallerIdentity`,
S3 `ListBuckets` or EC2 `DescribeRegions`, on `x86_64` and `arm64`.

`ColdStartFunction` references the SDK packages published on NuGet (`Version="4.*"`), not this
repository, so this measures a release, not a local change. It creates real Lambda functions and
an IAM role, and is run by hand. It needs PowerShell 7, the AWS CLI v2 and credentials.

```powershell
./ColdStart.ps1 Deploy                    # build and deploy the six functions
./ColdStart.ps1 Measure -Iterations 100   # one row per function; pipe to Export-Csv to keep it
./ColdStart.ps1 Remove                    # delete the functions
```

`Measure -MemorySize 256, 512, 1024` measures each memory size in turn; the default is 512 MB.

Pass `-CompilationMode R2R` or `-CompilationMode NativeAOT` to all three for the other builds.
NativeAOT does not cross-compile, so deploy it from a Linux host of each architecture with
`-Architecture x64` or `-Architecture arm64`.

Functions are named `dotnet-perf-{sts|s3|ec2}-coldstart[-r2r|-aot]-{x64|arm64}`. `Deploy` uses the
`dotnet-perf-lambda-coldstart-role` role, creating it from the two `role-*.json` files if it does
not exist; `Remove` leaves the role in place.

## What is measured

Each iteration changes an environment variable on the function, which discards its warm execution
environments, then invokes it and reads the `REPORT` line of the log. An invocation counts only if
that line has an `Init Duration`. `Init` is the INIT phase, `Invoke` is the `Duration` of the first
invocation, which is where the SDK makes its first call, and `Total` is their sum.
