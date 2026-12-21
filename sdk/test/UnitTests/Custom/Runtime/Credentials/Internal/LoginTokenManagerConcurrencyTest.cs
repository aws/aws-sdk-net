using Amazon;
using Amazon.Runtime;
using Amazon.Runtime.Credentials.Internal;
using Amazon.Runtime.SharedInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AWSSDK.UnitTests
{
    [TestClass]
    public class LoginTokenManagerConcurrencyTest
    {
        private Mock<ICoreAmazonSignin> _mockSigninClient;
        private Mock<ILoginTokenFileCache> _mockFileCache;
        private LoginTokenManager _tokenManager;

        [TestInitialize]
        public void Setup()
        {
            _mockSigninClient = new Mock<ICoreAmazonSignin>();
            _mockFileCache = new Mock<ILoginTokenFileCache>();
            _tokenManager = new LoginTokenManager(_mockSigninClient.Object, _mockFileCache.Object);
        }

        [TestMethod]
        public async Task GetTokenAsync_ConcurrentRequests_SameSession_UsesLock()
        {
            var loginToken = new LoginToken
            {
                AccessToken = new LoginImmutableCredentials("key", "secret", "token", DateTime.UtcNow.AddHours(1), "123456789012"),
                // Required by the Login provider specification and validated when the token is loaded.
                ClientId = "arn:aws:signin:::devtools/same-device",
                RefreshToken = "refresh-token",
                DPoPKey = "dpop-key"
            };
            var options = new LoginTokenManagerGetTokenOptions { LoginSession = "test-session" };

            _mockFileCache.Setup(x => x.TryGetLoginTokenAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(new TryResponse<LoginToken> { Success = true, Value = loginToken });

            var task1 = _tokenManager.GetTokenAsync(options);
            var task2 = _tokenManager.GetTokenAsync(options);

            var results = await Task.WhenAll(task1, task2);

            Assert.AreEqual(loginToken, results[0]);
            Assert.AreEqual(loginToken, results[1]);
        }

        [TestMethod]
        public async Task GetTokenAsync_ConcurrentRequests_DifferentSessions_NoLockContention()
        {
            var loginToken1 = new LoginToken
            {
                AccessToken = new LoginImmutableCredentials("key1", "secret1", "token1", DateTime.UtcNow.AddHours(1), "123456789012"),
                ClientId = "arn:aws:signin:::devtools/same-device",
                RefreshToken = "refresh-token",
                DPoPKey = "dpop-key"
            };
            var loginToken2 = new LoginToken
            {
                AccessToken = new LoginImmutableCredentials("key2", "secret2", "token2", DateTime.UtcNow.AddHours(1), "123456789012"),
                ClientId = "arn:aws:signin:::devtools/same-device",
                RefreshToken = "refresh-token",
                DPoPKey = "dpop-key"
            };

            var options1 = new LoginTokenManagerGetTokenOptions { LoginSession = "test-session-1" };
            var options2 = new LoginTokenManagerGetTokenOptions { LoginSession = "test-session-2" };

            _mockFileCache.Setup(x => x.TryGetLoginTokenAsync("test-session-1", It.IsAny<string>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(new TryResponse<LoginToken> { Success = true, Value = loginToken1 });
            _mockFileCache.Setup(x => x.TryGetLoginTokenAsync("test-session-2", It.IsAny<string>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(new TryResponse<LoginToken> { Success = true, Value = loginToken2 });

            var task1 = _tokenManager.GetTokenAsync(options1);
            var task2 = _tokenManager.GetTokenAsync(options2);

            var results = await Task.WhenAll(task1, task2);

            Assert.AreEqual(loginToken1, results[0]);
            Assert.AreEqual(loginToken2, results[1]);
        }

        [TestMethod]
        public async Task GetTokenAsync_FailedRefreshOfExpiredToken_KeepsSessionLockForOtherCallers()
        {
            LoginToken NewToken(DateTime expiresAt) => new LoginToken
            {
                AccessToken = new LoginImmutableCredentials("key", "secret", "token", expiresAt, "123456789012"),
                ClientId = "arn:aws:signin:::devtools/same-device",
                RefreshToken = "refresh-token",
                DPoPKey = "dpop-key"
            };
            var refreshedToken = NewToken(DateTime.UtcNow.AddHours(1));
            var fileToken = NewToken(DateTime.UtcNow.AddHours(-1));
            var options = new LoginTokenManagerGetTokenOptions { LoginSession = Guid.NewGuid().ToString() };

            _mockFileCache.Setup(x => x.TryGetLoginTokenAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                          .ReturnsAsync(() => new TryResponse<LoginToken> { Success = true, Value = Volatile.Read(ref fileToken) });

            // Sign-In call 1 fails, call 2 holds the lock until released and then saves the refreshed token.
            var failFirst = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var secondEntered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var finishSecond = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var signinCalls = 0;
            async Task<CoreCreateOAuth2TokenResponse> SignIn()
            {
                if (Interlocked.Increment(ref signinCalls) == 1)
                {
                    await failFirst.Task;
                    throw new AmazonClientException("Sign-In failed");
                }
                secondEntered.TrySetResult(true);
                await finishSecond.Task;
                Volatile.Write(ref fileToken, refreshedToken);
                return new CoreCreateOAuth2TokenResponse();
            }
            _mockSigninClient.Setup(x => x.CreateOAuth2TokenAsync(It.IsAny<CoreCreateOAuth2TokenRequest>(), false, It.IsAny<CancellationToken>()))
                             .Returns(SignIn);

            var originalUseSdkCache = AWSConfigs.UseSdkCache;
            AWSConfigs.UseSdkCache = true; // the failed refresh caches the expired token, which evicts expired sessions
            try
            {
                var failing = _tokenManager.GetTokenAsync(options);
                var refreshing = _tokenManager.GetTokenAsync(options); // waits for the lock
                failFirst.SetResult(true);
                await Assert.ThrowsExactlyAsync<AmazonClientException>(() => failing);
                await secondEntered.Task;

                var waiting = _tokenManager.GetTokenAsync(options);
                Assert.AreEqual(2, Volatile.Read(ref signinCalls), "A caller refreshed while another held the session lock.");

                finishSecond.SetResult(true);
                Assert.AreEqual(refreshedToken, await refreshing);
                Assert.AreEqual(refreshedToken, await waiting);
                Assert.AreEqual(2, signinCalls);
            }
            finally
            {
                AWSConfigs.UseSdkCache = originalUseSdkCache;
            }
        }
    }
}