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

using Amazon.Runtime;
using AWSSDK_DotNet.CommonTest.Utils;
using AWSSDK_DotNet.IntegrationTests.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AWSSDK.UnitTests
{
    [TestClass]
    public class GenericContainerCredentialsTest
    {
        private string cachedRelativeUriVariable;
        private string cachedFullUriVariable;
        private string cachedTokenValueVariable;
        private string cachedTokenFileVariable;

        private string _tempFile;
        private readonly string staticTokenValue = "Basic static%20token";

        [TestInitialize]
        public void TestSetup()
        {
            cachedRelativeUriVariable = Environment.GetEnvironmentVariable(GenericContainerCredentials.RelativeURIEnvVariable);
            cachedFullUriVariable = Environment.GetEnvironmentVariable(GenericContainerCredentials.FullURIEnvVariable);
            cachedTokenValueVariable = Environment.GetEnvironmentVariable(GenericContainerCredentials.AuthorizationTokenEnvVariable);
            cachedTokenFileVariable = Environment.GetEnvironmentVariable(GenericContainerCredentials.AuthorizationTokenFileEnvVariable);

            // If running these tests on ECS or CodeBuild, the environment variables may already be set.
            // We'll temporarily remove them for the test cases in this class.
            Environment.SetEnvironmentVariable(GenericContainerCredentials.RelativeURIEnvVariable, string.Empty);
            Environment.SetEnvironmentVariable(GenericContainerCredentials.FullURIEnvVariable, string.Empty);
            Environment.SetEnvironmentVariable(GenericContainerCredentials.AuthorizationTokenEnvVariable, string.Empty);
            Environment.SetEnvironmentVariable(GenericContainerCredentials.AuthorizationTokenFileEnvVariable, string.Empty);
        }

        [TestCleanup]
        public void TestCleanup()
        {
            Environment.SetEnvironmentVariable(GenericContainerCredentials.RelativeURIEnvVariable, cachedRelativeUriVariable);
            Environment.SetEnvironmentVariable(GenericContainerCredentials.FullURIEnvVariable, cachedFullUriVariable);
            Environment.SetEnvironmentVariable(GenericContainerCredentials.AuthorizationTokenEnvVariable, cachedTokenValueVariable);
            Environment.SetEnvironmentVariable(GenericContainerCredentials.AuthorizationTokenFileEnvVariable, cachedTokenFileVariable);

            if (File.Exists(_tempFile))
            {
                File.Delete(_tempFile);
            }
        }

        [TestMethod]
        [DataRow("", false)]
        [DataRow("http://192.168.1.1/endpoint", false)] // Forbidden host
        [DataRow("http://169.254.170.3/endpoint", false)] // Forbidden link-local host
        [DataRow("https://awscredentials.amazonaws.com/credentials", true)] // HTTPS URI
        [DataRow("http://127.0.0.2/credentials", true)] // HTTP loopback(v4) URI
        [DataRow("http://[::1]/credentials", true)] // HTTP loopback(v6) URI
        [DataRow("http://169.254.170.2/credentials", true)] // HTTP link-local ECS URI
        [DataRow("http://169.254.170.23/credentials", true)] // HTTP link-local EKS URI
        [DataRow("http://127.0.0.1:8080/credentials?foo=bar%20baz", true)] // Complex URI
        public void TestValidateHost_FullUri(string fullUri, bool isValid)
        {
            Environment.SetEnvironmentVariable(GenericContainerCredentials.FullURIEnvVariable, fullUri);

            if (isValid)
            {
                var expectedEndpoint = new Uri(fullUri);

                var provider = new GenericContainerCredentials();
                provider.DetermineEndpoint();
                Assert.AreEqual(expectedEndpoint, provider.ResolvedEndpointUri);
            }
            else
            {
                Assert.ThrowsExactly<ArgumentException>(() => new GenericContainerCredentials());
            }
        }

        [TestMethod]
        public void TestValidateHost_RelativeUri()
        {
            var expectedEndpoint = new Uri("http://169.254.170.2/endpoint");
            Environment.SetEnvironmentVariable(GenericContainerCredentials.RelativeURIEnvVariable, "/endpoint");

            var provider = new GenericContainerCredentials();
            provider.DetermineEndpoint();
            Assert.IsNotNull(provider.ResolvedEndpointUri);
            Assert.AreEqual(expectedEndpoint, provider.ResolvedEndpointUri);
        }

        [TestMethod]
        public void TestAuthorizationHeader_InvalidPath()
        {
            var nonExistentPath = Guid.NewGuid().ToString();
            Environment.SetEnvironmentVariable(GenericContainerCredentials.AuthorizationTokenFileEnvVariable, nonExistentPath);

            Assert.ThrowsExactly<FileNotFoundException>(() => GenericContainerCredentials.CreateAuthorizationHeader());
        }

        [TestMethod]
        public void TestAuthorizationHeader_InvalidSequence()
        {
            Environment.SetEnvironmentVariable(GenericContainerCredentials.AuthorizationTokenEnvVariable, "basic\r\ntoken");

            Assert.ThrowsExactly<InvalidOperationException>(() => GenericContainerCredentials.CreateAuthorizationHeader());
        }

        [TestMethod]
        public void TestAuthorizationHeader_ValidPath()
        {
            _tempFile = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            File.WriteAllText(_tempFile, staticTokenValue);

            Environment.SetEnvironmentVariable(GenericContainerCredentials.AuthorizationTokenFileEnvVariable, _tempFile);

            var headers = GenericContainerCredentials.CreateAuthorizationHeader();
            ValidateHeaders(headers);
        }

        [TestMethod]
        public void TestAuthorizationHeader_ValidToken()
        {
            Environment.SetEnvironmentVariable(GenericContainerCredentials.AuthorizationTokenEnvVariable, staticTokenValue);

            var headers = GenericContainerCredentials.CreateAuthorizationHeader();
            ValidateHeaders(headers);
        }

        [TestMethod]
        public void TestParsingResponse_200Result()
        {
            var relativeUri = "/LocalTest/Endpoint/";
            var expiration = DateTime.UtcNow.AddHours(1).ToString("s") + "Z";

            using (var servlet = new ResponseTestServlet(relativeUri))
            {
                var baseUri = "http://localhost:" + servlet.Port;
                Environment.SetEnvironmentVariable(GenericContainerCredentials.FullURIEnvVariable, $"{baseUri}{relativeUri}");

                servlet.Response =
$@"{{
    ""Foo"": ""bar"",
    ""AccessKeyId"" : ""foo"",
    ""SecretAccessKey"" : ""bar"",
    ""AccountId"" : ""qux"",
    ""Token"" : ""baz"",
    ""Expiration"" : ""{expiration}""
}}";

                var provider = new GenericContainerCredentials();
                ImmutableCredentials credentials = provider.GetCredentials();

                Assert.IsNotNull(credentials);
                Assert.AreEqual("foo", credentials.AccessKey);
                Assert.AreEqual("bar", credentials.SecretKey);
                Assert.AreEqual("baz", credentials.Token);
            }
        }

        [TestMethod]
        [DataRow(301)]
        [DataRow(401)]
        [DataRow(429)]
        [DataRow(500)]
        public void TestParsingResponse_Non200Result(int statusCode)
        {
            // The provider will return a message similar to:
            // Unable to retrieve credentials. Message = "The remote server returned an error: (301) Moved Permanently Redirect."
            var errorMessageRegex = new Regex($"({statusCode})");

            using (var servlet = new ErrorServlet(statusCode))
            {
                var fullUri = "http://localhost:" + servlet.Port;
                Environment.SetEnvironmentVariable(GenericContainerCredentials.FullURIEnvVariable, fullUri);

                if (statusCode == 401)
                {
                    // Unauthorized responses may contain extra details in the body
                    servlet.Response = "{\"Code\":\"TokenNotFound\"}";
                }

                // Skip the retry backoff; the provider still makes all attempts before throwing.
                var provider = new GenericContainerCredentials { RetryBaseDelay = TimeSpan.Zero };
                AssertExtensions.ExpectException(() => provider.GetCredentials(), typeof(AmazonServiceException), errorMessageRegex);
            }
        }

        /// <summary>
        /// A successful response that carries no credentials -- a 200 whose body is the JSON literal <c>null</c>, as
        /// a faulty proxy or a custom <c>AWS_CONTAINER_CREDENTIALS_FULL_URI</c> endpoint can return -- must end the
        /// retry loop, not run forever. It is neither a success (there is nothing to return) nor an exception (so
        /// the loop's catch, which held the only attempt bound, never saw it), and before the fix the loop counter
        /// ran past MaxRetries, after which every later exception was swallowed too.
        /// <para />
        /// The hang matters more than it did before the credential refresh work: this provider is now on the managed
        /// refresh lifecycle, so the fetch also runs inside a background refresh that holds the refresh lock across
        /// the whole source call. A non-terminating fetch there wedges the provider for every later caller, with no
        /// caller of its own involved.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void SuccessfulResponseWithNoCredentials_FailsAfterTheAttemptBound_RatherThanLoopingForever(bool useAsync)
        {
            using (var servlet = new CountingNullBodyServlet())
            {
                Environment.SetEnvironmentVariable(GenericContainerCredentials.FullURIEnvVariable, servlet.Url.AbsoluteUri);

                // Skip the retry backoff; the provider still makes all of its attempts.
                var provider = new GenericContainerCredentials { RetryBaseDelay = TimeSpan.Zero };

                // The failure is captured rather than thrown, so that a hang shows up as the timeout below instead
                // of as a test that never returns.
                var call = Task.Run<Exception>(async () =>
                {
                    try
                    {
                        if (useAsync)
                        {
                            await provider.GetCredentialsAsync().ConfigureAwait(false);
                        }
                        else
                        {
                            provider.GetCredentials();
                        }
                        return null;
                    }
                    catch (Exception e)
                    {
                        return e;
                    }
                });

                Assert.IsTrue(call.Wait(TimeSpan.FromSeconds(30)),
                    $"the container credentials fetch did not terminate; the endpoint received {servlet.Requests} requests");

                Assert.IsInstanceOfType<AmazonServiceException>(call.Result,
                    "a response that carries no credentials must be reported, not retried forever");
                StringAssert.Contains(call.Result.Message, "contained no credentials");
                Assert.AreEqual(5, servlet.Requests,
                    "the provider makes exactly MaxRetries attempts before reporting the empty response");
            }
        }

        /// <summary>
        /// Answers every request with HTTP 200 and the JSON literal <c>null</c>, which deserializes to no
        /// credentials at all, and counts the requests it received. Loopback only, inside the test process.
        /// </summary>
        private sealed class CountingNullBodyServlet : Servlet
        {
            private int _requests;

            public int Requests => Volatile.Read(ref _requests);

            protected override void HandleRequest(HttpListenerContext context)
            {
                Interlocked.Increment(ref _requests);
                WriteResponse(context.Response, "null", 200);
            }
        }

        private void ValidateHeaders(Dictionary<string, string> headers)
        {
            Assert.IsNotNull(headers);
            Assert.AreEqual(1, headers.Count);

            var header = headers.First();
            Assert.AreEqual("Authorization", header.Key);
            Assert.AreEqual(staticTokenValue, header.Value);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task TokenFileError_FailsWithoutRetrying(bool useAsync)
        {
            Environment.SetEnvironmentVariable(GenericContainerCredentials.RelativeURIEnvVariable, "/endpoint");
            Environment.SetEnvironmentVariable(GenericContainerCredentials.AuthorizationTokenFileEnvVariable, Guid.NewGuid().ToString());

            var provider = new GenericContainerCredentials { RetryBaseDelay = TimeSpan.Zero };

            var exception = useAsync
                ? await Assert.ThrowsExactlyAsync<AmazonServiceException>(() => provider.GetCredentialsAsync())
                : Assert.ThrowsExactly<AmazonServiceException>(() => provider.GetCredentials());

            StringAssert.StartsWith(exception.Message, "Unable to retrieve credentials.");
        }
    }
}
