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

using Amazon.Runtime.Identity;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.UserAgent;
using Amazon.Runtime.Internal.Util;
using System;
using System.Collections.Generic;

namespace Amazon.Runtime
{
    [AWSIsBackwardsCompatible]
    public interface IRequestContext
    {
        AmazonWebServiceRequest OriginalRequest { get; set; }
        string RequestName { get; }
        IMarshaller<IRequest, AmazonWebServiceRequest> Marshaller { get; }
        ResponseUnmarshaller Unmarshaller { get; }
        InvokeOptionsBase Options { get; }
        RequestMetrics Metrics { get; }
        ISigner Signer { get; set; }

        /// <summary>
        /// The identity the auth scheme resolved for this request: the credentials provider for AWS signing, or the
        /// token for bearer authentication. A provider can refresh after the request is signed, so
        /// <see cref="ResolvedCredentials"/> records the credentials that signed it.
        /// </summary>
        BaseIdentity Identity { get; set; }

        /// <summary>
        /// The credentials passed to the service client's constructor, or <c>null</c> when none were passed.
        /// </summary>
        AWSCredentials ExplicitAWSCredentials { get; }

        /// <summary>
        /// The credentials the signer resolved and signed this request with, or <c>null</c> when the request was not
        /// signed with AWS credentials. Set on each signing, so a retry that is signed again records the credentials it
        /// used. The SDK uses it to invalidate exactly those credentials if the service rejects them as expired.
        /// </summary>
        ImmutableCredentials ResolvedCredentials { get; set; }
        IClientConfig ClientConfig { get; }
        IRequest Request { get; set; }
        bool IsSigned { get; set; }
        bool IsAsync { get; }
        int Retries { get; set; }
        CapacityManager.CapacityType LastCapacityType { get; set; }
        int EndpointDiscoveryRetries { get; set; }
        System.Threading.CancellationToken CancellationToken { get; }
        MonitoringAPICallAttempt CSMCallAttempt { get; set; }
        MonitoringAPICallEvent CSMCallEvent { get; set; }
        IServiceMetadata ServiceMetaData { get; }

        bool CSMEnabled { get; }
        bool IsLastExceptionRetryable { get; set; }

        Guid InvocationId { get; }

        IDictionary<string, object> ContextAttributes { get; }

        IHttpRequestStreamHandle RequestStreamHandle {get;set;}
        UserAgentDetails UserAgentDetails { get; }
    }

    public interface IResponseContext
    {
        AmazonWebServiceResponse Response { get; set; }
        IWebResponseData HttpResponse { get; set; }
    }

    public interface IExecutionContext
    {
        IResponseContext ResponseContext { get; }
        IRequestContext RequestContext { get; }
    }
}

namespace Amazon.Runtime.Internal
{
    public class RequestContext : IRequestContext
    {
        private IServiceMetadata _serviceMetadata;
        private IDictionary<string, object> _contextAttributes;
        private UserAgentDetails _userAgentDetails;

        /// <summary>
        /// Fast-path storage for the Clock Skew Correction specification's per-attempt candidate
        /// skew (see <see cref="ClockSkewPipelineHelper"/>). Recorded from every response, so it
        /// is kept as a typed field rather than boxed into <see cref="ContextAttributes"/> to
        /// avoid a per-request heap allocation.
        /// </summary>
        internal TimeSpan? ClockSkewAttemptCandidate;

        /// <summary>
        /// The endpoint most recently resolved for this request by <see cref="BaseEndpointResolver"/>, together with
        /// the parameters it was resolved from and its URL before any normalization. Lets the endpoint resolver reuse
        /// the result when the auth resolver already evaluated the endpoint rules for the same parameters.
        /// </summary>
        internal Amazon.Runtime.Endpoints.Endpoint ResolvedEndpoint;
        internal Amazon.Runtime.Endpoints.EndpointParameters ResolvedEndpointParameters;
        internal string ResolvedEndpointUrl;

        /// <summary>
        /// Set by <see cref="GzipResponseHandler"/> to have <see cref="ResponseUnmarshaller"/> decompress a
        /// response with a gzip Content-Encoding.
        /// </summary>
        internal bool DecompressGzipResponse;

        public RequestContext(bool enableMetric)
            : this(enableMetric, null)
        {
        }

        public RequestContext(bool enableMetrics, ISigner clientSigner)
        {
            this.Signer = clientSigner;
            this.Metrics = new RequestMetrics();
            this.Metrics.IsEnabled = enableMetrics;
            this.InvocationId = Guid.NewGuid();
        }

        public IRequest Request { get; set; }
        public RequestMetrics Metrics { get; private set; }
        public IClientConfig ClientConfig { get; set; }
        public int Retries { get; set; }
        public CapacityManager.CapacityType LastCapacityType { get; set; } = CapacityManager.CapacityType.Increment;
        public int EndpointDiscoveryRetries { get; set; }
        public bool IsSigned { get; set; }
        public bool IsAsync { get; set; }
        public AmazonWebServiceRequest OriginalRequest { get; set; }
        public IMarshaller<IRequest, AmazonWebServiceRequest> Marshaller { get; set; }
        public ResponseUnmarshaller Unmarshaller { get; set; }
        public InvokeOptionsBase Options { get; set; }
        public ISigner Signer { get; set; }
        public BaseIdentity Identity { get; set; }
        public AWSCredentials ExplicitAWSCredentials { get; set; }

        /// <inheritdoc/>
        public ImmutableCredentials ResolvedCredentials { get; set; }
        public UserAgentDetails UserAgentDetails
        {
            get
            {
                if (_userAgentDetails != null)
                    return _userAgentDetails;

                _userAgentDetails = new UserAgentDetails();
                return _userAgentDetails;
            }
        }

        public System.Threading.CancellationToken CancellationToken { get; set; }

        public string RequestName
        {
            get { return this.OriginalRequest.GetType().Name; }
        }
        public MonitoringAPICallAttempt CSMCallAttempt { get; set; }

        public MonitoringAPICallEvent CSMCallEvent { get; set; }
        public IServiceMetadata ServiceMetaData
        {
            get
            {
                return _serviceMetadata;
            }
            internal set
            {
                _serviceMetadata = value;
                // The CSMEnabled flag is referred in the runtime pipeline before capturing any CSM data.
                // Along with the customer set CSMEnabled flag, the ServiceMetadata.ServiceId needs to be set
                // to capture client side metrics. Older service nuget packages might not have a ServiceMetadata
                // implementation and in such cases client side metrics will not be captured.
                CSMEnabled = DeterminedCSMConfiguration.Instance.CSMConfiguration.Enabled && !string.IsNullOrEmpty(_serviceMetadata.ServiceId);
            }
        }

        public bool CSMEnabled { get; private set; }
        /// <summary>
        /// Property to denote that the last exception returned by an AWS Service
        /// was retryable or not.
        /// </summary>
        public bool IsLastExceptionRetryable { get; set; }

        public Guid InvocationId { get; private set; }

        public IDictionary<string, object> ContextAttributes
        {
            get
            {
                if (_contextAttributes == null)
                {
                    _contextAttributes = new Dictionary<string, object>();
                }

                return _contextAttributes;
            }
        }

        /// <summary>
        /// Returns the backing <see cref="ContextAttributes"/> dictionary without forcing it to be
        /// created, or null if nothing has used it yet. Lets <see cref="ClockSkewPipelineHelper"/>
        /// check for a directly-set <see cref="ClockSkewPipelineHelper.AttemptSkewCandidateKey"/>
        /// entry (e.g. from tests, or other pipeline handlers) without allocating a dictionary that
        /// the normal request flow, which uses <see cref="ClockSkewAttemptCandidate"/> instead,
        /// would otherwise never need.
        /// </summary>
        internal IDictionary<string, object> ContextAttributesIfCreated => _contextAttributes;

        public IHttpRequestStreamHandle RequestStreamHandle { get; set; }
    }

    public class ResponseContext : IResponseContext
    {
        public AmazonWebServiceResponse Response { get; set; }
        public IWebResponseData HttpResponse { get; set; }
    }

    public class ExecutionContext : IExecutionContext
    {
        public IRequestContext RequestContext { get; private set; }
        public IResponseContext ResponseContext { get; private set; }

        public ExecutionContext(bool enableMetrics, ISigner clientSigner)
        {
            this.RequestContext = new RequestContext(enableMetrics, clientSigner);
            this.ResponseContext = new ResponseContext();
        }

        public ExecutionContext(IRequestContext requestContext, IResponseContext responseContext)
        {
            this.RequestContext = requestContext;
            this.ResponseContext = responseContext;
        }
    }
}
