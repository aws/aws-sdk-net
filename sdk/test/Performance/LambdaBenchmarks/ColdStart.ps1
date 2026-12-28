#Requires -Version 7
<#
.SYNOPSIS
    Deploys, measures or removes the Lambda cold start benchmark functions. See README.md.

.EXAMPLE
    ./ColdStart.ps1 Deploy
    ./ColdStart.ps1 Measure -Iterations 100
    ./ColdStart.ps1 Remove

.EXAMPLE
    ./ColdStart.ps1 Deploy -CompilationMode NativeAOT -Architecture arm64
#>
param(
    [Parameter(Mandatory, Position = 0)]
    [ValidateSet("Deploy", "Measure", "Remove")]
    [string]$Action,

    [ValidateSet("Standard", "R2R", "NativeAOT")]
    [string]$CompilationMode = "Standard",

    # NativeAOT does not cross-compile: pass the architecture of the Linux host you are on.
    [ValidateSet("x64", "arm64")]
    [string[]]$Architecture = @("x64", "arm64"),

    [string]$Region = "us-east-1",
    [string]$FunctionPrefix = "dotnet-perf",
    [int]$Iterations = 100,

    # Measure repeats for each memory size, in MB.
    [int[]]$MemorySize = @(512),

    # Role for the functions. Without it, Deploy uses the role named below and creates it if missing.
    [string]$RoleArn
)

$ErrorActionPreference = "Stop"
$roleName = "dotnet-perf-lambda-coldstart-role"
$project = Join-Path $PSScriptRoot "ColdStartFunction"

# The managed Lambda runtime follows the project's target framework: net10.0 runs on dotnet10.
$managedRuntime = "dotnet" + ([version](dotnet msbuild $project -getProperty:TargetFramework).Substring(3)).Major

$mode = @{
    Standard  = @{ Suffix = "";     Runtime = $managedRuntime;   Publish = @("--self-contained", "false") }
    R2R       = @{ Suffix = "-r2r"; Runtime = $managedRuntime;   Publish = @("--self-contained", "false", "-p:PublishReadyToRun=true") }
    NativeAOT = @{ Suffix = "-aot"; Runtime = "provided.al2023"; Publish = @("-p:PublishAot=true") }
}[$CompilationMode]
$handler = $CompilationMode -eq "NativeAOT" ? "bootstrap" : "ColdStartFunction::ColdStartBenchmark.Function::FunctionHandler"

# Runs a native command and stops the script if it fails.
function Invoke-Checked {
    $command, $arguments = $args
    & $command @arguments
    if ($LASTEXITCODE -ne 0) { throw "'$command $arguments' exited with $LASTEXITCODE." }
}

function Get-Role {
    $arn = aws iam get-role --role-name $roleName --query Role.Arn --output text 2>$null
    if ($LASTEXITCODE -eq 0) { return $arn }

    Write-Host "Creating role $roleName"
    $arn = Invoke-Checked aws iam create-role --role-name $roleName --query Role.Arn --output text `
        --assume-role-policy-document "file://$PSScriptRoot/role-trust-policy.json"
    Invoke-Checked aws iam attach-role-policy --role-name $roleName `
        --policy-arn "arn:aws:iam::aws:policy/service-role/AWSLambdaBasicExecutionRole"
    Invoke-Checked aws iam put-role-policy --role-name $roleName --policy-name ColdStartBenchmarkPermissions `
        --policy-document "file://$PSScriptRoot/role-permissions-policy.json"
    Start-Sleep -Seconds 10 # Lambda rejects a role it cannot see yet.
    return $arn
}

function Deploy-Function($name, $service, $arch) {
    $publishDir = Join-Path $project "bin" $name
    $zip = "$publishDir.zip"
    # The same project is published once per service, so nothing from the previous build may be reused.
    Remove-Item (Join-Path $project "obj"), $publishDir, $zip -Recurse -Force -ErrorAction Ignore

    Write-Host "Building $name"
    Invoke-Checked dotnet publish $project -c Release -r "linux-$arch" -o $publishDir "-p:Service=$($service.ToUpper())" @($mode.Publish) | Out-Null
    [IO.Compression.ZipFile]::CreateFromDirectory($publishDir, $zip)

    $lambdaArch = $arch -eq "x64" ? "x86_64" : "arm64"
    $configuration = @("--function-name", $name, "--handler", $handler, "--runtime", $mode.Runtime,
        "--memory-size", $MemorySize[0], "--timeout", 30, "--region", $Region, "--no-cli-pager")

    Write-Host "Deploying $name"
    aws lambda get-function --function-name $name --region $Region *> $null
    if ($LASTEXITCODE -eq 0) {
        Invoke-Checked aws lambda update-function-code --function-name $name --zip-file "fileb://$zip" `
            --architectures $lambdaArch --region $Region --no-cli-pager | Out-Null
        Invoke-Checked aws lambda wait function-updated --function-name $name --region $Region
        Invoke-Checked aws lambda update-function-configuration @configuration | Out-Null
    }
    else {
        Invoke-Checked aws lambda create-function @configuration --role $script:RoleArn --zip-file "fileb://$zip" `
            --architectures $lambdaArch | Out-Null
    }
    Invoke-Checked aws lambda wait function-active-v2 --function-name $name --region $Region
}

# Invokes the function in a new execution environment and returns its INIT and invoke times, in milliseconds.
function Invoke-ColdStart($name, $memory) {
    # Changing the configuration discards the warm execution environments.
    Invoke-Checked aws lambda update-function-configuration --function-name $name --region $Region --no-cli-pager `
        --memory-size $memory --environment "Variables={BENCHMARK_ITERATION=$(New-Guid)}" | Out-Null
    Invoke-Checked aws lambda wait function-updated --function-name $name --region $Region

    $responseFile = Join-Path ([IO.Path]::GetTempPath()) "coldstart-response.json" # The CLI requires one.
    $response = Invoke-Checked aws lambda invoke --function-name $name --region $Region --log-type Tail `
        --cli-binary-format raw-in-base64-out --payload "{}" --output json $responseFile | ConvertFrom-Json
    $log = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($response.LogResult))

    # A function that throws still reports a duration, so make sure the SDK call succeeded.
    if ($response.FunctionError) { throw "$name failed:`n$log" }

    # The log ends with: REPORT RequestId: ... Duration: 1413.71 ms ... Init Duration: 263.41 ms
    # Only a cold start has an Init Duration.
    if ($log -match '\tDuration: (?<invoke>[\d.]+) ms.*\tInit Duration: (?<init>[\d.]+) ms') {
        [pscustomobject]@{ Init = [double]$Matches.init; Invoke = [double]$Matches.invoke }
    }
    else {
        Write-Warning "$name was not a cold start, skipped."
    }
}

function Get-Mean($values) { [Math]::Round(($values | Measure-Object -Average).Average, 2) }

function Get-Percentile($sorted, $percentile) { $sorted[[Math]::Ceiling($sorted.Count * $percentile) - 1] }

# Returns one row of statistics over the function's cold starts.
function Measure-Function($name, $memory) {
    $samples = @(1..$Iterations | ForEach-Object { Invoke-ColdStart $name $memory })
    if (-not $samples) { throw "$name had no cold starts." }

    $totals = @($samples | ForEach-Object { $_.Init + $_.Invoke } | Sort-Object)
    [pscustomobject]@{
        Function   = $name
        MemoryMB   = $memory
        ColdStarts = $samples.Count
        InitMean   = Get-Mean $samples.Init
        InvokeMean = Get-Mean $samples.Invoke
        TotalMean  = Get-Mean $totals
        TotalP50   = Get-Percentile $totals 0.50
        TotalP90   = Get-Percentile $totals 0.90
        TotalP99   = Get-Percentile $totals 0.99
    }
}

if ($Action -eq "Deploy" -and -not $RoleArn) { $RoleArn = Get-Role }

foreach ($service in "sts", "s3", "ec2") {
    foreach ($arch in $Architecture) {
        $name = "$FunctionPrefix-$service-coldstart$($mode.Suffix)-$arch"
        switch ($Action) {
            "Deploy" { Deploy-Function $name $service $arch }
            "Measure" { $MemorySize | ForEach-Object { Measure-Function $name $_ } }
            "Remove" { Invoke-Checked aws lambda delete-function --function-name $name --region $Region }
        }
    }
}
