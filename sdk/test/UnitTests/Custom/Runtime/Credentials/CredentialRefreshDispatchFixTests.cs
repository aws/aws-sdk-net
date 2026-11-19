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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Amazon.Runtime;
using Amazon.Runtime.Credentials.Internal;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Logging;
using Amazon.Util.Internal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// Covers the background-refresh dispatch conditions and the non-recoverable classification walk.
    /// <para />
    /// Each test pins one condition that a code path knew about at dispatch but a sibling path did not re-check:
    /// the disposed flag, the sign-in deferral record, the advisory-unreachable flag, a cleared cache, and a
    /// classification that has to survive the wrapper a provider's client adds.
    /// </summary>
    [TestClass]
    public class CredentialRefreshDispatchFixTests
    {
        private static readonly DateTime T0 = new DateTime(2026, 11, 19, 12, 0, 0, DateTimeKind.Utc);
        private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(60);
        private static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(5);
        private const string BackgroundRefreshFailedText = "Exception occurred performing background credentials refresh.";

        private static DateTime At(int minutes) => T0 + TimeSpan.FromMinutes(minutes);

        private static Task<ImmutableCredentials> Get(RefreshingAWSCredentials creds, bool useAsync)
            => useAsync ? creds.GetCredentialsAsync() : Task.FromResult(creds.GetCredentials());

        // ------------------------------------------------------------------ dispatch conditions

        /// <summary>
        /// An advisory call on a disposed provider must not dispatch a background refresh: the refresh semaphore is
        /// gone, so the task could only fail on it and log, once per call.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task DisposedProvider_AdvisoryCalls_DispatchNoBackgroundRefresh(bool useAsync)
        {
            using (var log = new LogCapture())
            {
                var clock = new TestClock(T0);
                var creds = new DispatchTestCredentials(clock) { PreemptExpiryTime = TimeSpan.FromMinutes(15) };
                var first = await Get(creds, useAsync);
                creds.Dispose();

                clock.Now = At(50);   // inside the 15-minute advisory window
                for (var i = 0; i < 5; i++)
                    Assert.AreSame(first, await Get(creds, useAsync), "a disposed provider still serves its cached credentials");

                // The dispatched task fails on the disposed refresh semaphore before it reaches the source, so the
                // observable cost is a thread-pool task and a logged failure per call -- not a source call.
                Assert.IsTrue(SpinWait.SpinUntil(() => RefreshingCredentialsTestProbes.IsIdle(creds), WaitTimeout),
                    "a background refresh was still in flight");
                var failures = log.Entries.Count(e => e.Message == BackgroundRefreshFailedText);
                Assert.AreEqual(0, failures,
                    $"5 advisory calls on a disposed provider dispatched {failures} background refreshes, each failing " +
                    "on the disposed refresh semaphore and logging it");
                Assert.AreEqual(1, creds.SourceCalls, "the credential source is not contacted");
            }
        }

        /// <summary>
        /// A provider that does not opt in to the refresh lifecycle keeps the background refresh of earlier versions of
        /// the SDK, where one that ends without new credentials is started again by the next call inside
        /// PreemptExpiryTime. Recording a sign-in deferral must not stop that, because the deferral record belongs to
        /// the managed lifecycle those providers are not on.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task NonOptInProvider_AfterADeferredBackgroundRefresh_StartsAnotherOnTheNextCall(bool useAsync)
        {
            var clock = new TestClock(T0);
            var creds = new DispatchTestCredentials(clock, usesLifecycle: false)
            {
                PreemptExpiryTime = TimeSpan.FromMinutes(15),
                DeferEveryBackgroundRefresh = true
            };
            var first = await Get(creds, useAsync);

            clock.Now = At(50);   // inside the 15-minute window: dispatches a background refresh, which defers
            Assert.AreSame(first, await Get(creds, useAsync));
            Assert.IsTrue(SpinWait.SpinUntil(() => RefreshingCredentialsTestProbes.IsIdle(creds), WaitTimeout),
                "the first background refresh did not finish");
            Assert.AreEqual(1, creds.BackgroundDispatches, "the first call inside the window dispatches one");

            Assert.AreSame(first, await Get(creds, useAsync));
            Assert.IsTrue(SpinWait.SpinUntil(() => creds.BackgroundDispatches >= 2, WaitTimeout),
                "a provider that does not opt in to the refresh lifecycle must start another background refresh on " +
                "the next call inside PreemptExpiryTime, even after one ended with a deferral");
        }

        /// <summary>
        /// A background refresh whose state was cleared while the task was being scheduled must not call the source:
        /// there is nothing cached to refresh, and no caller is waiting for the result.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task ClearedWhileDispatching_BackgroundRefresh_DoesNotContactTheSource(bool useAsync)
        {
            var clock = new TestClock(T0);
            var creds = new DispatchTestCredentials(clock);
            await Get(creds, useAsync);

            // Clear between the dispatch decision and the task taking the lock, which is the window the locked
            // recheck has to cover.
            creds._backgroundRefreshStartingHookForTests = () => creds.ClearCredentials();

            clock.Now = At(50);
            var afterFirst = creds.SourceCalls;
            await Get(creds, useAsync);
            Assert.IsTrue(SpinWait.SpinUntil(() => RefreshingCredentialsTestProbes.IsIdle(creds), WaitTimeout),
                "the background refresh did not finish");

            Assert.AreEqual(afterFirst, creds.SourceCalls,
                "a background refresh with nothing cached must not contact the credential source");
        }

        // ------------------------------------------------------------------ classification walk

        /// <summary>
        /// A non-recoverable failure recorded in any slot of an <see cref="AggregateException"/> must be found, not
        /// only the first one (which is all <see cref="Exception.InnerException"/> exposes).
        /// </summary>
        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        public void NonRecoverableInAnyAggregateSlot_IsNonRecoverable(int slot)
        {
            var inners = new List<Exception>
            {
                new InvalidOperationException("first"),
                new InvalidOperationException("second"),
                new InvalidOperationException("third")
            };
            inners[slot] = new AmazonNonRecoverableCredentialsException("the session is gone");

            Assert.IsTrue(CredentialRefreshPolicy.IsNonRecoverableError(new AggregateException(inners)),
                $"a non-recoverable failure in slot {slot} of an AggregateException must be classified non-recoverable");
        }

        /// <summary>
        /// The documented precedence rule is unchanged: with no explicit non-recoverable marker present, the first
        /// service exception that carries an error code decides.
        /// </summary>
        [TestMethod]
        public void CodedServiceExceptionStillDecides_WhenNoMarkerIsPresent()
        {
            var inner = new AmazonServiceException("access denied") { ErrorCode = "AccessDenied" };
            var outer = new AmazonServiceException("slow down", inner) { ErrorCode = "Throttling" };

            Assert.IsFalse(CredentialRefreshPolicy.IsNonRecoverableError(outer),
                "the outermost service exception with a code is the credential source's answer");
        }

        /// <summary>
        /// A provider's own non-recoverable classification must survive the wrapper its client adds, so that a
        /// provider using those credentials as its source reaches the same verdict. Before the fix the verdict was
        /// known only inside the provider that made it.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task ProviderClassification_SurvivesTheClientWrapper(bool useAsync)
        {
            var clock = new TestClock(T0);
            var source = new ProviderClassifiedFailureCredentials(clock);

            // The provider raises its own service exception type, classified non-recoverable by its override.
            Exception raised = null;
            try { await Get(source, useAsync); } catch (Exception e) { raised = e; }

            Assert.IsInstanceOfType<AmazonServiceException>(raised,
                "the provider's own exception type must still reach the caller unchanged");

            // Wrapped as the STS client wraps a source failure, the base classifier must still see it.
            var wrapped = new AmazonClientException("Error calling AssumeRole for role someRoleArn", raised);
            Assert.IsTrue(CredentialRefreshPolicy.IsNonRecoverableError(wrapped),
                "a provider's non-recoverable classification must survive the wrapper its client adds");
        }

        // ------------------------------------------------------------------ doubles

        /// <summary>
        /// Stands in for a provider that classifies its own service exception as non-recoverable, as
        /// CognitoAWSCredentials does for NotAuthorizedException and ResourceNotFoundException.
        /// </summary>
        private sealed class ProviderClassifiedFailureCredentials : RefreshingAWSCredentials
        {
            public ProviderClassifiedFailureCredentials(ITimeProvider clock) : base(clock) { }

            protected override bool UsesManagedRefreshLifecycle => true;

            protected override bool IsNonRecoverableError(Exception exception)
                => exception is AmazonServiceException service && service.ErrorCode == "NotAuthorized";

            protected override CredentialsRefreshState GenerateNewCredentials()
                => throw new AmazonServiceException("Access to Identity is forbidden.") { ErrorCode = "NotAuthorized" };

            protected override Task<CredentialsRefreshState> GenerateNewCredentialsAsync()
                => Task.FromResult(GenerateNewCredentials());
        }

        private sealed class LogCapture : IDisposable
        {
            public sealed class Entry
            {
                public SdkLogLevel Level { get; set; }
                public string Message { get; set; }
                public Exception Exception { get; set; }
            }

            private readonly string _factoryName = "credential-dispatch-fix-capture-" + Guid.NewGuid().ToString("N");
            private readonly List<Entry> _entries = new List<Entry>();
            private readonly object _sync = new object();

            public LogCapture() => Logger.RegisterAdaptorLoggerFactory(new Factory(_factoryName, this));

            public IReadOnlyList<Entry> Entries
            {
                get { lock (_sync) { return _entries.ToList(); } }
            }

            public void Dispose()
            {
                Logger.DeregisterAdaptorLoggerFactory(_factoryName);
                Logger.ClearLoggerCache();
            }

            private void Add(SdkLogLevel level, string message, Exception ex)
            {
                lock (_sync) { _entries.Add(new Entry { Level = level, Message = message, Exception = ex }); }
            }

            private sealed class Factory : IAdaptorLoggerFactory
            {
                private readonly LogCapture _owner;
                public Factory(string name, LogCapture owner) { Name = name; _owner = owner; }
                public string Name { get; }
                public IAdaptorLogger CreateAdaptorLogger(Type type) => new Adaptor(_owner);
            }

            private sealed class Adaptor : IAdaptorLogger
            {
                private readonly LogCapture _owner;
                public Adaptor(LogCapture owner) { _owner = owner; }
                public bool IsEnabled(SdkLogLevel level) => true;
                public void Log(SdkLogLevel level, string message, Exception ex, params object[] parameters)
                    => _owner.Add(level, parameters == null || parameters.Length == 0
                        ? message
                        : string.Format(System.Globalization.CultureInfo.InvariantCulture, message, parameters), ex);
            }
        }

        private sealed class TestClock : ITimeProvider
        {
            private long _nowTicks;

            public TestClock(DateTime now)
            {
                Now = now;
            }

            public DateTime Now
            {
                get => new DateTime(Interlocked.Read(ref _nowTicks), DateTimeKind.Utc);
                set => Interlocked.Exchange(ref _nowTicks, value.ToUniversalTime().Ticks);
            }

            public DateTime CorrectedUtcNow => Now;
        }

        private sealed class DispatchTestCredentials : RefreshingAWSCredentials
        {
            private readonly bool _usesLifecycle;
            private int _sourceCalls;
            private int _backgroundDispatches;

            public DispatchTestCredentials(ITimeProvider clock, bool usesLifecycle = true) : base(clock)
            {
                _usesLifecycle = usesLifecycle;
            }

            public int SourceCalls => Volatile.Read(ref _sourceCalls);
            public int BackgroundDispatches => Volatile.Read(ref _backgroundDispatches);
            public bool DeferEveryBackgroundRefresh { get; set; }

            protected override bool UsesManagedRefreshLifecycle => _usesLifecycle;

            protected override CredentialsRefreshState GenerateNewCredentials()
            {
                if (IsBackgroundRefresh)
                {
                    Interlocked.Increment(ref _backgroundDispatches);
                    if (DeferEveryBackgroundRefresh)
                        throw new CredentialRefreshDeferredException("an interactive sign-in is needed");
                }
                var n = Interlocked.Increment(ref _sourceCalls);
                return new CredentialsRefreshState(
                    new ImmutableCredentials("AKIA_DISPATCH_" + n, "secret_" + n, "token_" + n),
                    _timeProvider.CorrectedUtcNow + Lifetime, _timeProvider);
            }

            protected override Task<CredentialsRefreshState> GenerateNewCredentialsAsync()
                => Task.FromResult(GenerateNewCredentials());
        }

    }
}
