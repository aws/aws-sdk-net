/*
 * Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License").
 * You may not use this file except in compliance with the License.
 * A copy of the License is located at
 *
 *  http://aws.amazon.com/apache2.0
 *
 * or in the "license" file accompanying this file. This file is distributed
 * on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
 * express or implied. See the License for the specific language governing
 * permissions and limitations under the License.
 */

using Amazon.JsonRpc10DataPlane;
using Amazon.JsonRpc10DataPlane.Model;
using Amazon.Runtime;
using BenchmarkDotNet.Attributes;
using Fixtures = AWSSDK.Benchmarks.Serde.ModelFixtures.AwsJson10;

namespace AWSSDK.Benchmarks.Serde;

/// <summary>
/// Measures the per-call cost of recording User-Agent features and rendering the User-Agent header,
/// through header insertion, on warmed clients with mocked HTTP. Uses the smallest AWS JSON 1.0 operation
/// (Healthcheck) so the User-Agent work is a visible share of the call.
/// Only public APIs are used, so the same file can be run against two SDK builds to compare them.
///
/// Every call records at least two feature IDs: the credential source (repeated on every call) and the
/// retry mode.
/// </summary>
[MemoryDiagnoser]
[Config(typeof(E2EBenchmarkConfig))]
public class UserAgentE2EBenchmarks
{
    private const int MixedClientCount = 4;
    private const int ConcurrentCallers = 8;

    private AmazonJsonRpc10DataPlaneClient _sharedClient = null!;
    private AmazonJsonRpc10DataPlaneClient _appIdClient = null!;
    private AmazonJsonRpc10DataPlaneClient[] _mixedClients = null!;
    private HealthcheckRequest _request = null!;
    private Task[] _concurrentTasks = null!;

    private static AmazonJsonRpc10DataPlaneClient CreateClient(string? clientAppId = null, RequestRetryMode retryMode = RequestRetryMode.Standard)
    {
        var handler = new MockHttpHandler(Fixtures.HealthcheckResponse_Example, "application/x-amz-json-1.0");
        var config = new AmazonJsonRpc10DataPlaneConfig
        {
            RegionEndpoint = Amazon.RegionEndpoint.USWest2,
            HttpClientFactory = new MockHttpClientFactory(handler),
            RetryMode = retryMode,
        };
        if (clientAppId != null)
            config.ClientAppId = clientAppId;
        return new AmazonJsonRpc10DataPlaneClient(new BasicAWSCredentials("AKID", "SECRET"), config);
    }

    [GlobalSetup]
    public void Setup()
    {
        _request = Fixtures.HealthcheckRequest_Example();
        _sharedClient = CreateClient();
        _appIdClient = CreateClient("benchmark-app/1.0");

        // Different app IDs and different metric sets (standard vs adaptive retry mode).
        _mixedClients = new[]
        {
            CreateClient(null, RequestRetryMode.Standard),
            CreateClient("app-a", RequestRetryMode.Standard),
            CreateClient("app-b", RequestRetryMode.Adaptive),
            CreateClient("app c (needs sanitizing)", RequestRetryMode.Adaptive),
        };
        _concurrentTasks = new Task[ConcurrentCallers];

        // Warm every client so the first-call setup (credentials, endpoints, caches) is not measured.
        _sharedClient.HealthcheckAsync(_request).GetAwaiter().GetResult();
        _appIdClient.HealthcheckAsync(_request).GetAwaiter().GetResult();
        foreach (var client in _mixedClients)
            client.HealthcheckAsync(_request).GetAwaiter().GetResult();
    }

    /// <summary>One warmed shared client, no app ID.</summary>
    [Benchmark(Baseline = true)]
    public async Task ua_SharedClient() => await _sharedClient.HealthcheckAsync(_request);

    /// <summary>One warmed shared client with a configured app ID (adds the sanitized app/ component).</summary>
    [Benchmark]
    public async Task ua_SharedClient_AppId() => await _appIdClient.HealthcheckAsync(_request);

    /// <summary>Round-robin over clients with mixed app IDs and metric sets. Reported per call.</summary>
    [Benchmark(OperationsPerInvoke = MixedClientCount)]
    public async Task ua_MixedClients()
    {
        for (int i = 0; i < MixedClientCount; i++)
            await _mixedClients[i].HealthcheckAsync(_request);
    }

    /// <summary>Concurrent callers on one shared client. Reported per call.</summary>
    [Benchmark(OperationsPerInvoke = ConcurrentCallers)]
    public async Task ua_SharedClient_Concurrent()
    {
        for (int i = 0; i < ConcurrentCallers; i++)
            _concurrentTasks[i] = Task.Run(() => _sharedClient.HealthcheckAsync(_request));
        await Task.WhenAll(_concurrentTasks);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _sharedClient?.Dispose();
        _appIdClient?.Dispose();
        if (_mixedClients != null)
            foreach (var client in _mixedClients)
                client.Dispose();
    }
}
