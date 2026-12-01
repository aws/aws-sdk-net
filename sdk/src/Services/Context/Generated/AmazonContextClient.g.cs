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

/*
 * Do not modify this file. This file is generated from the smithy.json service model.
 */
using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net;
using Amazon.Context.Model;
using Amazon.Context.Model.Internal.MarshallTransformations;
using Amazon.Context.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.Context
{
    /// <summary>
    /// <para>Implementation for accessing Context</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// AWS Context is a service that connects to your data where it already lives and builds
    /// an agent context that maps your business: what your terms mean, how your numbers are
    /// calculated, and which rules apply. AI agents use an agent context to find and interpret
    /// the information they need. This API reference describes the operations that you use
    /// to connect data sources, create agent contexts, describe your data with ontologies,
    /// govern changes with curation policies and proposals, and search, traverse, query,
    /// or ask questions of an agent context.
    /// </summary>
    public partial class AmazonContextClient : AmazonServiceClient, IAmazonContext
    {
        private static IServiceMetadata serviceMetadata = new AmazonContextMetadata();
        private IContextPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IContextPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new ContextPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonContextClient with the credentials loaded from the application's
        /// default configuration, and if unsuccessful from the Instance Profile service on an EC2 instance.
        /// 
        /// Example App.config with credentials set. 
        /// <code>
        /// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
        /// &lt;configuration&gt;
        ///     &lt;appSettings&gt;
        ///         &lt;add key="AWSProfileName" value="AWS Default"/&gt;
        ///     &lt;/appSettings&gt;
        /// &lt;/configuration&gt;
        /// </code>
        /// 
        /// </summary>
        public AmazonContextClient() : base(new AmazonContextConfig()) { }

        /// <summary>
        /// Constructs AmazonContextClient with the credentials loaded from the application's
        /// default configuration, and if unsuccessful from the Instance Profile service on an EC2 instance.
        /// 
        /// Example App.config with credentials set. 
        /// <code>
        /// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
        /// &lt;configuration&gt;
        ///     &lt;appSettings&gt;
        ///         &lt;add key="AWSProfileName" value="AWS Default"/&gt;
        ///     &lt;/appSettings&gt;
        /// &lt;/configuration&gt;
        /// </code>
        /// 
        /// </summary>
        /// <param name="region">The region to connect.</param>
        public AmazonContextClient(RegionEndpoint region) : base(new AmazonContextConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonContextClient with the credentials loaded from the application's
        /// default configuration, and if unsuccessful from the Instance Profile service on an EC2 instance.
        /// 
        /// Example App.config with credentials set. 
        /// <code>
        /// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
        /// &lt;configuration&gt;
        ///     &lt;appSettings&gt;
        ///         &lt;add key="AWSProfileName" value="AWS Default"/&gt;
        ///     &lt;/appSettings&gt;
        /// &lt;/configuration&gt;
        /// </code>
        /// 
        /// </summary>
        /// <param name="config">The AmazonContextClient Configuration Object</param>
        public AmazonContextClient(AmazonContextConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonContextClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonContextClient(AWSCredentials credentials)
            : this(credentials, new AmazonContextConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonContextClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonContextClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonContextConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonContextClient with AWS Credentials and an
        /// AmazonContextClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonContextClient Configuration Object</param>
        public AmazonContextClient(AWSCredentials credentials, AmazonContextConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonContextClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonContextClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonContextConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonContextClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonContextClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonContextConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonContextClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonContextClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonContextClient Configuration Object</param>
        public AmazonContextClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonContextConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonContextClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonContextClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonContextConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonContextClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonContextClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonContextConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonContextClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonContextClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonContextClient Configuration Object</param>
        public AmazonContextClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonContextConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, clientConfig)
        {
        }

        /// <summary>
        /// Customizes the runtime pipeline.
        /// </summary>
        /// <param name="pipeline">Runtime pipeline for the current client.</param>
        protected override void CustomizeRuntimePipeline(RuntimePipeline pipeline)
        {
            pipeline.RemoveHandler<Amazon.Runtime.Internal.EndpointResolver>();
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonContextEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonContextAuthSchemeHandler());
        }

        /// <summary>
        /// Capture metadata for the service.
        /// </summary>
        protected override IServiceMetadata ServiceMetadata
        {
            get
            {
                return serviceMetadata;
            }
        }

        /// <summary>
        /// Disposes the service client.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Accepts a curation proposal and applies its change to the agent context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptCurationProposal service method.</param>
        /// <returns>The response from the AcceptCurationProposal service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AcceptCurationProposal">REST API Reference for AcceptCurationProposal Operation</seealso>
        public virtual AcceptCurationProposalResponse AcceptCurationProposal(AcceptCurationProposalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptCurationProposalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptCurationProposalResponseUnmarshaller.Instance;

            return Invoke<AcceptCurationProposalResponse>(request, options);
        }
#else
        internal virtual AcceptCurationProposalResponse AcceptCurationProposal(AcceptCurationProposalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptCurationProposalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptCurationProposalResponseUnmarshaller.Instance;

            return Invoke<AcceptCurationProposalResponse>(request, options);
        }
#endif

        /// <summary>
        /// Accepts a curation proposal and applies its change to the agent context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptCurationProposal service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptCurationProposal service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AcceptCurationProposal">REST API Reference for AcceptCurationProposal Operation</seealso>
        public virtual Task<AcceptCurationProposalResponse> AcceptCurationProposalAsync(AcceptCurationProposalRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptCurationProposalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptCurationProposalResponseUnmarshaller.Instance;

            return InvokeAsync<AcceptCurationProposalResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves ranked context from an agent context for a natural-language question, in
        /// a single response. Send the question as a user message in `messages` and read the
        /// ranked `retrievedContext`. AWS Context searches and traverses the agent context for
        /// you until it has gathered enough context or reaches `maxIterations`. Prefer this over
        /// SearchAgentContext when finding the context needs more than one search or hop. To
        /// stream progress and receive a generated answer, use AgenticRetrieveStream.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AgenticRetrieve service method.</param>
        /// <returns>The response from the AgenticRetrieve service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AgenticRetrieve">REST API Reference for AgenticRetrieve Operation</seealso>
        public virtual AgenticRetrieveResponse AgenticRetrieve(AgenticRetrieveRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AgenticRetrieveRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AgenticRetrieveResponseUnmarshaller.Instance;

            return Invoke<AgenticRetrieveResponse>(request, options);
        }
#else
        internal virtual AgenticRetrieveResponse AgenticRetrieve(AgenticRetrieveRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AgenticRetrieveRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AgenticRetrieveResponseUnmarshaller.Instance;

            return Invoke<AgenticRetrieveResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves ranked context from an agent context for a natural-language question, in
        /// a single response. Send the question as a user message in `messages` and read the
        /// ranked `retrievedContext`. AWS Context searches and traverses the agent context for
        /// you until it has gathered enough context or reaches `maxIterations`. Prefer this over
        /// SearchAgentContext when finding the context needs more than one search or hop. To
        /// stream progress and receive a generated answer, use AgenticRetrieveStream.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AgenticRetrieve service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AgenticRetrieve service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AgenticRetrieve">REST API Reference for AgenticRetrieve Operation</seealso>
        public virtual Task<AgenticRetrieveResponse> AgenticRetrieveAsync(AgenticRetrieveRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AgenticRetrieveRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AgenticRetrieveResponseUnmarshaller.Instance;

            return InvokeAsync<AgenticRetrieveResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Answers a natural-language question against an agent context and streams the work
        /// as it happens. The response is an event stream that contains progress events while
        /// AWS Context searches the agent context, the answer in chunks as it is generated, and
        /// a final result. The final result contains the answer and the ranked retrieved context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AgenticRetrieveStream service method.</param>
        /// <returns>The response from the AgenticRetrieveStream service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AgenticRetrieveStream">REST API Reference for AgenticRetrieveStream Operation</seealso>
        public virtual AgenticRetrieveStreamResponse AgenticRetrieveStream(AgenticRetrieveStreamRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AgenticRetrieveStreamRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AgenticRetrieveStreamResponseUnmarshaller.Instance;

            return Invoke<AgenticRetrieveStreamResponse>(request, options);
        }
#else
        internal virtual AgenticRetrieveStreamResponse AgenticRetrieveStream(AgenticRetrieveStreamRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AgenticRetrieveStreamRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AgenticRetrieveStreamResponseUnmarshaller.Instance;

            return Invoke<AgenticRetrieveStreamResponse>(request, options);
        }
#endif

        /// <summary>
        /// Answers a natural-language question against an agent context and streams the work
        /// as it happens. The response is an event stream that contains progress events while
        /// AWS Context searches the agent context, the answer in chunks as it is generated, and
        /// a final result. The final result contains the answer and the ranked retrieved context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AgenticRetrieveStream service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AgenticRetrieveStream service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AgenticRetrieveStream">REST API Reference for AgenticRetrieveStream Operation</seealso>
        public virtual Task<AgenticRetrieveStreamResponse> AgenticRetrieveStreamAsync(AgenticRetrieveStreamRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AgenticRetrieveStreamRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AgenticRetrieveStreamResponseUnmarshaller.Instance;

            return InvokeAsync<AgenticRetrieveStreamResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Associates a curation policy with an agent context. The agent context enforces the
        /// policy's latest published version, including versions published later. Returns the
        /// association.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateCurationPolicy service method.</param>
        /// <returns>The response from the AssociateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AssociateCurationPolicy">REST API Reference for AssociateCurationPolicy Operation</seealso>
        public virtual AssociateCurationPolicyResponse AssociateCurationPolicy(AssociateCurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateCurationPolicyResponseUnmarshaller.Instance;

            return Invoke<AssociateCurationPolicyResponse>(request, options);
        }
#else
        internal virtual AssociateCurationPolicyResponse AssociateCurationPolicy(AssociateCurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateCurationPolicyResponseUnmarshaller.Instance;

            return Invoke<AssociateCurationPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Associates a curation policy with an agent context. The agent context enforces the
        /// policy's latest published version, including versions published later. Returns the
        /// association.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateCurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssociateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AssociateCurationPolicy">REST API Reference for AssociateCurationPolicy Operation</seealso>
        public virtual Task<AssociateCurationPolicyResponse> AssociateCurationPolicyAsync(AssociateCurationPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateCurationPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<AssociateCurationPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Cancels an ontology induction that is still <c>INDUCING</c>. The induction's status
        /// changes to <c>CANCELLED</c>, and no ontology is created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelOntologyInduction service method.</param>
        /// <returns>The response from the CancelOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CancelOntologyInduction">REST API Reference for CancelOntologyInduction Operation</seealso>
        public virtual CancelOntologyInductionResponse CancelOntologyInduction(CancelOntologyInductionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelOntologyInductionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelOntologyInductionResponseUnmarshaller.Instance;

            return Invoke<CancelOntologyInductionResponse>(request, options);
        }
#else
        internal virtual CancelOntologyInductionResponse CancelOntologyInduction(CancelOntologyInductionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelOntologyInductionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelOntologyInductionResponseUnmarshaller.Instance;

            return Invoke<CancelOntologyInductionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Cancels an ontology induction that is still <c>INDUCING</c>. The induction's status
        /// changes to <c>CANCELLED</c>, and no ontology is created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelOntologyInduction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CancelOntologyInduction">REST API Reference for CancelOntologyInduction Operation</seealso>
        public virtual Task<CancelOntologyInductionResponse> CancelOntologyInductionAsync(CancelOntologyInductionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelOntologyInductionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelOntologyInductionResponseUnmarshaller.Instance;

            return InvokeAsync<CancelOntologyInductionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Cancels a task that is <c>PENDING</c> or <c>IN_PROGRESS</c>. The task moves to <c>CANCELLING</c>,
        /// and then to <c>CANCELLED</c> when it stops. AWS Context keeps the change sets that
        /// the task already created. Canceling a <c>CANCELLED</c> task returns it unchanged.
        /// Canceling a <c>CANCELLING</c> task returns it unchanged, unless the task's work has
        /// already stopped, in which case the cancel completes and the task is returned as <c>CANCELLED</c>.
        /// Canceling a <c>COMPLETED</c> or <c>FAILED</c> task fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelTask service method.</param>
        /// <returns>The response from the CancelTask service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CancelTask">REST API Reference for CancelTask Operation</seealso>
        public virtual CancelTaskResponse CancelTask(CancelTaskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelTaskResponseUnmarshaller.Instance;

            return Invoke<CancelTaskResponse>(request, options);
        }
#else
        internal virtual CancelTaskResponse CancelTask(CancelTaskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelTaskResponseUnmarshaller.Instance;

            return Invoke<CancelTaskResponse>(request, options);
        }
#endif

        /// <summary>
        /// Cancels a task that is <c>PENDING</c> or <c>IN_PROGRESS</c>. The task moves to <c>CANCELLING</c>,
        /// and then to <c>CANCELLED</c> when it stops. AWS Context keeps the change sets that
        /// the task already created. Canceling a <c>CANCELLED</c> task returns it unchanged.
        /// Canceling a <c>CANCELLING</c> task returns it unchanged, unless the task's work has
        /// already stopped, in which case the cancel completes and the task is returned as <c>CANCELLED</c>.
        /// Canceling a <c>COMPLETED</c> or <c>FAILED</c> task fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelTask service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelTask service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CancelTask">REST API Reference for CancelTask Operation</seealso>
        public virtual Task<CancelTaskResponse> CancelTaskAsync(CancelTaskRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelTaskResponseUnmarshaller.Instance;

            return InvokeAsync<CancelTaskResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an agent context over one or more connections. Creation is asynchronous. GetAgentContext
        /// returns its status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAgentContext service method.</param>
        /// <returns>The response from the CreateAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateAgentContext">REST API Reference for CreateAgentContext Operation</seealso>
        public virtual CreateAgentContextResponse CreateAgentContext(CreateAgentContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAgentContextResponseUnmarshaller.Instance;

            return Invoke<CreateAgentContextResponse>(request, options);
        }
#else
        internal virtual CreateAgentContextResponse CreateAgentContext(CreateAgentContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAgentContextResponseUnmarshaller.Instance;

            return Invoke<CreateAgentContextResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an agent context over one or more connections. Creation is asynchronous. GetAgentContext
        /// returns its status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAgentContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateAgentContext">REST API Reference for CreateAgentContext Operation</seealso>
        public virtual Task<CreateAgentContextResponse> CreateAgentContextAsync(CreateAgentContextRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAgentContextResponseUnmarshaller.Instance;

            return InvokeAsync<CreateAgentContextResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Proposes a change to an agent context, as ChangeSetOperation items (the same items
        /// that ListChangeSetOperations returns), each setting one of <c>put</c>, <c>update</c>,
        /// or <c>delete</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateChangeSet service method.</param>
        /// <returns>The response from the CreateChangeSet service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateChangeSet">REST API Reference for CreateChangeSet Operation</seealso>
        public virtual CreateChangeSetResponse CreateChangeSet(CreateChangeSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateChangeSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateChangeSetResponseUnmarshaller.Instance;

            return Invoke<CreateChangeSetResponse>(request, options);
        }
#else
        internal virtual CreateChangeSetResponse CreateChangeSet(CreateChangeSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateChangeSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateChangeSetResponseUnmarshaller.Instance;

            return Invoke<CreateChangeSetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Proposes a change to an agent context, as ChangeSetOperation items (the same items
        /// that ListChangeSetOperations returns), each setting one of <c>put</c>, <c>update</c>,
        /// or <c>delete</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateChangeSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateChangeSet service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateChangeSet">REST API Reference for CreateChangeSet Operation</seealso>
        public virtual Task<CreateChangeSetResponse> CreateChangeSetAsync(CreateChangeSetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateChangeSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateChangeSetResponseUnmarshaller.Instance;

            return InvokeAsync<CreateChangeSetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a connection to a data source, such as an AWS Glue Data Catalog, an Amazon
        /// Bedrock knowledge base, or a third-party data catalog through an AWS Glue connection.
        /// GetConnection returns the connection's status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateConnection service method.</param>
        /// <returns>The response from the CreateConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateConnection">REST API Reference for CreateConnection Operation</seealso>
        public virtual CreateConnectionResponse CreateConnection(CreateConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateConnectionResponseUnmarshaller.Instance;

            return Invoke<CreateConnectionResponse>(request, options);
        }
#else
        internal virtual CreateConnectionResponse CreateConnection(CreateConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateConnectionResponseUnmarshaller.Instance;

            return Invoke<CreateConnectionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a connection to a data source, such as an AWS Glue Data Catalog, an Amazon
        /// Bedrock knowledge base, or a third-party data catalog through an AWS Glue connection.
        /// GetConnection returns the connection's status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateConnection">REST API Reference for CreateConnection Operation</seealso>
        public virtual Task<CreateConnectionResponse> CreateConnectionAsync(CreateConnectionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateConnectionResponseUnmarshaller.Instance;

            return InvokeAsync<CreateConnectionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a curation policy, which decides which changes to an agent context are held
        /// for review as curation proposals instead of applied automatically. The policy starts
        /// as an unpublished draft. The agent contexts associated with it enforce it once CreateCurationPolicyVersion
        /// publishes it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCurationPolicy service method.</param>
        /// <returns>The response from the CreateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateCurationPolicy">REST API Reference for CreateCurationPolicy Operation</seealso>
        public virtual CreateCurationPolicyResponse CreateCurationPolicy(CreateCurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCurationPolicyResponseUnmarshaller.Instance;

            return Invoke<CreateCurationPolicyResponse>(request, options);
        }
#else
        internal virtual CreateCurationPolicyResponse CreateCurationPolicy(CreateCurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCurationPolicyResponseUnmarshaller.Instance;

            return Invoke<CreateCurationPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a curation policy, which decides which changes to an agent context are held
        /// for review as curation proposals instead of applied automatically. The policy starts
        /// as an unpublished draft. The agent contexts associated with it enforce it once CreateCurationPolicyVersion
        /// publishes it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateCurationPolicy">REST API Reference for CreateCurationPolicy Operation</seealso>
        public virtual Task<CreateCurationPolicyResponse> CreateCurationPolicyAsync(CreateCurationPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCurationPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCurationPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Publishes a curation policy's working copy as a new, immutable version. The agent
        /// contexts associated with the policy start enforcing the new version. Returns the updated
        /// policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCurationPolicyVersion service method.</param>
        /// <returns>The response from the CreateCurationPolicyVersion service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateCurationPolicyVersion">REST API Reference for CreateCurationPolicyVersion Operation</seealso>
        public virtual CreateCurationPolicyVersionResponse CreateCurationPolicyVersion(CreateCurationPolicyVersionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCurationPolicyVersionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCurationPolicyVersionResponseUnmarshaller.Instance;

            return Invoke<CreateCurationPolicyVersionResponse>(request, options);
        }
#else
        internal virtual CreateCurationPolicyVersionResponse CreateCurationPolicyVersion(CreateCurationPolicyVersionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCurationPolicyVersionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCurationPolicyVersionResponseUnmarshaller.Instance;

            return Invoke<CreateCurationPolicyVersionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Publishes a curation policy's working copy as a new, immutable version. The agent
        /// contexts associated with the policy start enforcing the new version. Returns the updated
        /// policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCurationPolicyVersion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCurationPolicyVersion service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateCurationPolicyVersion">REST API Reference for CreateCurationPolicyVersion Operation</seealso>
        public virtual Task<CreateCurationPolicyVersionResponse> CreateCurationPolicyVersionAsync(CreateCurationPolicyVersionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCurationPolicyVersionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCurationPolicyVersionResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCurationPolicyVersionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an ontology from an OWL ontology document. An ontology defines the types of
        /// nodes and edges in an agent context. Returns the new ontology's ID and ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOntology service method.</param>
        /// <returns>The response from the CreateOntology service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateOntology">REST API Reference for CreateOntology Operation</seealso>
        public virtual CreateOntologyResponse CreateOntology(CreateOntologyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateOntologyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateOntologyResponseUnmarshaller.Instance;

            return Invoke<CreateOntologyResponse>(request, options);
        }
#else
        internal virtual CreateOntologyResponse CreateOntology(CreateOntologyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateOntologyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateOntologyResponseUnmarshaller.Instance;

            return Invoke<CreateOntologyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an ontology from an OWL ontology document. An ontology defines the types of
        /// nodes and edges in an agent context. Returns the new ontology's ID and ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOntology service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateOntology service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateOntology">REST API Reference for CreateOntology Operation</seealso>
        public virtual Task<CreateOntologyResponse> CreateOntologyAsync(CreateOntologyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateOntologyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateOntologyResponseUnmarshaller.Instance;

            return InvokeAsync<CreateOntologyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an agent context. Deletion is asynchronous. An agent context that does not
        /// exist or is already being deleted returns ResourceNotFoundException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAgentContext service method.</param>
        /// <returns>The response from the DeleteAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteAgentContext">REST API Reference for DeleteAgentContext Operation</seealso>
        public virtual DeleteAgentContextResponse DeleteAgentContext(DeleteAgentContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAgentContextResponseUnmarshaller.Instance;

            return Invoke<DeleteAgentContextResponse>(request, options);
        }
#else
        internal virtual DeleteAgentContextResponse DeleteAgentContext(DeleteAgentContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAgentContextResponseUnmarshaller.Instance;

            return Invoke<DeleteAgentContextResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes an agent context. Deletion is asynchronous. An agent context that does not
        /// exist or is already being deleted returns ResourceNotFoundException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAgentContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteAgentContext">REST API Reference for DeleteAgentContext Operation</seealso>
        public virtual Task<DeleteAgentContextResponse> DeleteAgentContextAsync(DeleteAgentContextRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAgentContextResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteAgentContextResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a connection. While any agent context still uses the connection, the request
        /// fails with <c>ConflictException</c>. Remove the connection from each agent context
        /// with UpdateAgentContext, and wait until AWS Context has removed the connection's data
        /// from the agent context, before you retry. For a <c>DATABRICKS</c> or <c>SNOWFLAKE</c>
        /// connection, <c>deletionMode</c> specifies whether AWS Context also deletes the AWS
        /// Glue connection. If the connection stays <c>DELETING</c>, call DeleteConnection again
        /// to finish the cleanup. Deleting a connection that doesn't exist or is already being
        /// deleted succeeds, so you can safely retry.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteConnection service method.</param>
        /// <returns>The response from the DeleteConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteConnection">REST API Reference for DeleteConnection Operation</seealso>
        public virtual DeleteConnectionResponse DeleteConnection(DeleteConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteConnectionResponseUnmarshaller.Instance;

            return Invoke<DeleteConnectionResponse>(request, options);
        }
#else
        internal virtual DeleteConnectionResponse DeleteConnection(DeleteConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteConnectionResponseUnmarshaller.Instance;

            return Invoke<DeleteConnectionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a connection. While any agent context still uses the connection, the request
        /// fails with <c>ConflictException</c>. Remove the connection from each agent context
        /// with UpdateAgentContext, and wait until AWS Context has removed the connection's data
        /// from the agent context, before you retry. For a <c>DATABRICKS</c> or <c>SNOWFLAKE</c>
        /// connection, <c>deletionMode</c> specifies whether AWS Context also deletes the AWS
        /// Glue connection. If the connection stays <c>DELETING</c>, call DeleteConnection again
        /// to finish the cleanup. Deleting a connection that doesn't exist or is already being
        /// deleted succeeds, so you can safely retry.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteConnection">REST API Reference for DeleteConnection Operation</seealso>
        public virtual Task<DeleteConnectionResponse> DeleteConnectionAsync(DeleteConnectionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteConnectionResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteConnectionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a curation policy. While the policy is associated with any agent context,
        /// the request fails with <c>ConflictException</c>. Disassociate it with DisassociateCurationPolicy
        /// first. You can't delete a default policy that AWS Context created in your account:
        /// the request fails with <c>ConflictException</c>. Disassociate it instead. After the
        /// delete, GetCurationPolicy returns the policy with status <c>DELETED</c>, and ListCurationPolicies
        /// doesn't return it. Deleting a policy that is already deleted succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCurationPolicy service method.</param>
        /// <returns>The response from the DeleteCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteCurationPolicy">REST API Reference for DeleteCurationPolicy Operation</seealso>
        public virtual DeleteCurationPolicyResponse DeleteCurationPolicy(DeleteCurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCurationPolicyResponseUnmarshaller.Instance;

            return Invoke<DeleteCurationPolicyResponse>(request, options);
        }
#else
        internal virtual DeleteCurationPolicyResponse DeleteCurationPolicy(DeleteCurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCurationPolicyResponseUnmarshaller.Instance;

            return Invoke<DeleteCurationPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a curation policy. While the policy is associated with any agent context,
        /// the request fails with <c>ConflictException</c>. Disassociate it with DisassociateCurationPolicy
        /// first. You can't delete a default policy that AWS Context created in your account:
        /// the request fails with <c>ConflictException</c>. Disassociate it instead. After the
        /// delete, GetCurationPolicy returns the policy with status <c>DELETED</c>, and ListCurationPolicies
        /// doesn't return it. Deleting a policy that is already deleted succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteCurationPolicy">REST API Reference for DeleteCurationPolicy Operation</seealso>
        public virtual Task<DeleteCurationPolicyResponse> DeleteCurationPolicyAsync(DeleteCurationPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCurationPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteCurationPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an ontology that you own and all of its versions. You can't delete an AWS
        /// managed ontology. While an agent context maps the ontology, the request fails with
        /// <c>ConflictException</c>. Remove the ontology from the agent context's connection
        /// mappings with UpdateAgentContext first. If an agent context mapped the ontology in
        /// the last 5 minutes, the request also fails with <c>ConflictException</c>, and you
        /// can retry later. A <c>DRAFT</c> ontology that an induction created is deleted together
        /// with its induction. Deleting an ontology that is already deleted succeeds. AWS Context
        /// never reuses the ID of a deleted ontology.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOntology service method.</param>
        /// <returns>The response from the DeleteOntology service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteOntology">REST API Reference for DeleteOntology Operation</seealso>
        public virtual DeleteOntologyResponse DeleteOntology(DeleteOntologyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteOntologyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteOntologyResponseUnmarshaller.Instance;

            return Invoke<DeleteOntologyResponse>(request, options);
        }
#else
        internal virtual DeleteOntologyResponse DeleteOntology(DeleteOntologyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteOntologyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteOntologyResponseUnmarshaller.Instance;

            return Invoke<DeleteOntologyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes an ontology that you own and all of its versions. You can't delete an AWS
        /// managed ontology. While an agent context maps the ontology, the request fails with
        /// <c>ConflictException</c>. Remove the ontology from the agent context's connection
        /// mappings with UpdateAgentContext first. If an agent context mapped the ontology in
        /// the last 5 minutes, the request also fails with <c>ConflictException</c>, and you
        /// can retry later. A <c>DRAFT</c> ontology that an induction created is deleted together
        /// with its induction. Deleting an ontology that is already deleted succeeds. AWS Context
        /// never reuses the ID of a deleted ontology.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOntology service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteOntology service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteOntology">REST API Reference for DeleteOntology Operation</seealso>
        public virtual Task<DeleteOntologyResponse> DeleteOntologyAsync(DeleteOntologyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteOntologyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteOntologyResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteOntologyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an ontology induction. You can delete a <c>FAILED</c> or <c>CANCELLED</c>
        /// induction, or one whose ontology is <c>PUBLISHED</c> or was deleted after it was published.
        /// While the induction is <c>INDUCING</c>, or while its ontology is still a <c>DRAFT</c>,
        /// the request fails with <c>ConflictException</c>. To stop a running induction, call
        /// CancelOntologyInduction first. To delete a draft ontology and its induction together,
        /// call DeleteOntology. Deleting an induction doesn't change its published ontology.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOntologyInduction service method.</param>
        /// <returns>The response from the DeleteOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteOntologyInduction">REST API Reference for DeleteOntologyInduction Operation</seealso>
        public virtual DeleteOntologyInductionResponse DeleteOntologyInduction(DeleteOntologyInductionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteOntologyInductionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteOntologyInductionResponseUnmarshaller.Instance;

            return Invoke<DeleteOntologyInductionResponse>(request, options);
        }
#else
        internal virtual DeleteOntologyInductionResponse DeleteOntologyInduction(DeleteOntologyInductionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteOntologyInductionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteOntologyInductionResponseUnmarshaller.Instance;

            return Invoke<DeleteOntologyInductionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes an ontology induction. You can delete a <c>FAILED</c> or <c>CANCELLED</c>
        /// induction, or one whose ontology is <c>PUBLISHED</c> or was deleted after it was published.
        /// While the induction is <c>INDUCING</c>, or while its ontology is still a <c>DRAFT</c>,
        /// the request fails with <c>ConflictException</c>. To stop a running induction, call
        /// CancelOntologyInduction first. To delete a draft ontology and its induction together,
        /// call DeleteOntology. Deleting an induction doesn't change its published ontology.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOntologyInduction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteOntologyInduction">REST API Reference for DeleteOntologyInduction Operation</seealso>
        public virtual Task<DeleteOntologyInductionResponse> DeleteOntologyInductionAsync(DeleteOntologyInductionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteOntologyInductionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteOntologyInductionResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteOntologyInductionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes the resource-based policy from an agent context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteResourcePolicy service method.</param>
        /// <returns>The response from the DeleteResourcePolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteResourcePolicy">REST API Reference for DeleteResourcePolicy Operation</seealso>
        public virtual DeleteResourcePolicyResponse DeleteResourcePolicy(DeleteResourcePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteResourcePolicyResponseUnmarshaller.Instance;

            return Invoke<DeleteResourcePolicyResponse>(request, options);
        }
#else
        internal virtual DeleteResourcePolicyResponse DeleteResourcePolicy(DeleteResourcePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteResourcePolicyResponseUnmarshaller.Instance;

            return Invoke<DeleteResourcePolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes the resource-based policy from an agent context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteResourcePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteResourcePolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteResourcePolicy">REST API Reference for DeleteResourcePolicy Operation</seealso>
        public virtual Task<DeleteResourcePolicyResponse> DeleteResourcePolicyAsync(DeleteResourcePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteResourcePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteResourcePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disassociates a curation policy from an agent context, so the agent context stops
        /// enforcing it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateCurationPolicy service method.</param>
        /// <returns>The response from the DisassociateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DisassociateCurationPolicy">REST API Reference for DisassociateCurationPolicy Operation</seealso>
        public virtual DisassociateCurationPolicyResponse DisassociateCurationPolicy(DisassociateCurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateCurationPolicyResponseUnmarshaller.Instance;

            return Invoke<DisassociateCurationPolicyResponse>(request, options);
        }
#else
        internal virtual DisassociateCurationPolicyResponse DisassociateCurationPolicy(DisassociateCurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateCurationPolicyResponseUnmarshaller.Instance;

            return Invoke<DisassociateCurationPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disassociates a curation policy from an agent context, so the agent context stops
        /// enforcing it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateCurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisassociateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DisassociateCurationPolicy">REST API Reference for DisassociateCurationPolicy Operation</seealso>
        public virtual Task<DisassociateCurationPolicyResponse> DisassociateCurationPolicyAsync(DisassociateCurationPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateCurationPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<DisassociateCurationPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Runs one read-only SQL query over the tables of a connection in an agent context,
        /// and returns the result as typed columns and rows. Use this to read structured data
        /// directly when you can write the query yourself. If the result's rows are larger than
        /// 5 MiB, the call fails with <c>ValidationException</c>. Add a <c>LIMIT</c> clause or
        /// select fewer columns.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ExecuteSql service method.</param>
        /// <returns>The response from the ExecuteSql service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ExecuteSql">REST API Reference for ExecuteSql Operation</seealso>
        public virtual ExecuteSqlResponse ExecuteSql(ExecuteSqlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ExecuteSqlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ExecuteSqlResponseUnmarshaller.Instance;

            return Invoke<ExecuteSqlResponse>(request, options);
        }
#else
        internal virtual ExecuteSqlResponse ExecuteSql(ExecuteSqlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ExecuteSqlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ExecuteSqlResponseUnmarshaller.Instance;

            return Invoke<ExecuteSqlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Runs one read-only SQL query over the tables of a connection in an agent context,
        /// and returns the result as typed columns and rows. Use this to read structured data
        /// directly when you can write the query yourself. If the result's rows are larger than
        /// 5 MiB, the call fails with <c>ValidationException</c>. Add a <c>LIMIT</c> clause or
        /// select fewer columns.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ExecuteSql service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ExecuteSql service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ExecuteSql">REST API Reference for ExecuteSql Operation</seealso>
        public virtual Task<ExecuteSqlResponse> ExecuteSqlAsync(ExecuteSqlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ExecuteSqlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ExecuteSqlResponseUnmarshaller.Instance;

            return InvokeAsync<ExecuteSqlResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns an agent context's configuration and status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgentContext service method.</param>
        /// <returns>The response from the GetAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetAgentContext">REST API Reference for GetAgentContext Operation</seealso>
        public virtual GetAgentContextResponse GetAgentContext(GetAgentContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgentContextResponseUnmarshaller.Instance;

            return Invoke<GetAgentContextResponse>(request, options);
        }
#else
        internal virtual GetAgentContextResponse GetAgentContext(GetAgentContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgentContextResponseUnmarshaller.Instance;

            return Invoke<GetAgentContextResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns an agent context's configuration and status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgentContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetAgentContext">REST API Reference for GetAgentContext Operation</seealso>
        public virtual Task<GetAgentContextResponse> GetAgentContextAsync(GetAgentContextRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgentContextResponseUnmarshaller.Instance;

            return InvokeAsync<GetAgentContextResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns one change set's metadata: its <c>status</c> and the other fields of the change
        /// set, without its operations. To see what the change set wrote, list its operations
        /// with ListChangeSetOperations. For <c>changeSetId</c>, pass a change set's <c>id</c>
        /// from ListChangeSets.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetChangeSet service method.</param>
        /// <returns>The response from the GetChangeSet service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetChangeSet">REST API Reference for GetChangeSet Operation</seealso>
        public virtual GetChangeSetResponse GetChangeSet(GetChangeSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetChangeSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetChangeSetResponseUnmarshaller.Instance;

            return Invoke<GetChangeSetResponse>(request, options);
        }
#else
        internal virtual GetChangeSetResponse GetChangeSet(GetChangeSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetChangeSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetChangeSetResponseUnmarshaller.Instance;

            return Invoke<GetChangeSetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns one change set's metadata: its <c>status</c> and the other fields of the change
        /// set, without its operations. To see what the change set wrote, list its operations
        /// with ListChangeSetOperations. For <c>changeSetId</c>, pass a change set's <c>id</c>
        /// from ListChangeSets.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetChangeSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetChangeSet service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetChangeSet">REST API Reference for GetChangeSet Operation</seealso>
        public virtual Task<GetChangeSetResponse> GetChangeSetAsync(GetChangeSetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetChangeSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetChangeSetResponseUnmarshaller.Instance;

            return InvokeAsync<GetChangeSetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a connection's configuration and status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConnection service method.</param>
        /// <returns>The response from the GetConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetConnection">REST API Reference for GetConnection Operation</seealso>
        public virtual GetConnectionResponse GetConnection(GetConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConnectionResponseUnmarshaller.Instance;

            return Invoke<GetConnectionResponse>(request, options);
        }
#else
        internal virtual GetConnectionResponse GetConnection(GetConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConnectionResponseUnmarshaller.Instance;

            return Invoke<GetConnectionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a connection's configuration and status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetConnection">REST API Reference for GetConnection Operation</seealso>
        public virtual Task<GetConnectionResponse> GetConnectionAsync(GetConnectionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConnectionResponseUnmarshaller.Instance;

            return InvokeAsync<GetConnectionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a curation policy's configuration, status, and policy document.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCurationPolicy service method.</param>
        /// <returns>The response from the GetCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetCurationPolicy">REST API Reference for GetCurationPolicy Operation</seealso>
        public virtual GetCurationPolicyResponse GetCurationPolicy(GetCurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCurationPolicyResponseUnmarshaller.Instance;

            return Invoke<GetCurationPolicyResponse>(request, options);
        }
#else
        internal virtual GetCurationPolicyResponse GetCurationPolicy(GetCurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCurationPolicyResponseUnmarshaller.Instance;

            return Invoke<GetCurationPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a curation policy's configuration, status, and policy document.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetCurationPolicy">REST API Reference for GetCurationPolicy Operation</seealso>
        public virtual Task<GetCurationPolicyResponse> GetCurationPolicyAsync(GetCurationPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCurationPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<GetCurationPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a curation proposal and a summary of the change that it holds for review.
        /// ListChangeSetOperations returns the change's individual operations.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCurationProposal service method.</param>
        /// <returns>The response from the GetCurationProposal service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetCurationProposal">REST API Reference for GetCurationProposal Operation</seealso>
        public virtual GetCurationProposalResponse GetCurationProposal(GetCurationProposalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCurationProposalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCurationProposalResponseUnmarshaller.Instance;

            return Invoke<GetCurationProposalResponse>(request, options);
        }
#else
        internal virtual GetCurationProposalResponse GetCurationProposal(GetCurationProposalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCurationProposalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCurationProposalResponseUnmarshaller.Instance;

            return Invoke<GetCurationProposalResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a curation proposal and a summary of the change that it holds for review.
        /// ListChangeSetOperations returns the change's individual operations.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCurationProposal service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCurationProposal service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetCurationProposal">REST API Reference for GetCurationProposal Operation</seealso>
        public virtual Task<GetCurationProposalResponse> GetCurationProposalAsync(GetCurationProposalRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCurationProposalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCurationProposalResponseUnmarshaller.Instance;

            return InvokeAsync<GetCurationProposalResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns an ontology's status and one of its versions.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOntology service method.</param>
        /// <returns>The response from the GetOntology service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetOntology">REST API Reference for GetOntology Operation</seealso>
        public virtual GetOntologyResponse GetOntology(GetOntologyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOntologyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOntologyResponseUnmarshaller.Instance;

            return Invoke<GetOntologyResponse>(request, options);
        }
#else
        internal virtual GetOntologyResponse GetOntology(GetOntologyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOntologyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOntologyResponseUnmarshaller.Instance;

            return Invoke<GetOntologyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns an ontology's status and one of its versions.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOntology service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetOntology service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetOntology">REST API Reference for GetOntology Operation</seealso>
        public virtual Task<GetOntologyResponse> GetOntologyAsync(GetOntologyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOntologyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOntologyResponseUnmarshaller.Instance;

            return InvokeAsync<GetOntologyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns an ontology induction's status, and, once it is a draft, the ontology it created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOntologyInduction service method.</param>
        /// <returns>The response from the GetOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetOntologyInduction">REST API Reference for GetOntologyInduction Operation</seealso>
        public virtual GetOntologyInductionResponse GetOntologyInduction(GetOntologyInductionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOntologyInductionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOntologyInductionResponseUnmarshaller.Instance;

            return Invoke<GetOntologyInductionResponse>(request, options);
        }
#else
        internal virtual GetOntologyInductionResponse GetOntologyInduction(GetOntologyInductionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOntologyInductionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOntologyInductionResponseUnmarshaller.Instance;

            return Invoke<GetOntologyInductionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns an ontology induction's status, and, once it is a draft, the ontology it created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOntologyInduction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetOntologyInduction">REST API Reference for GetOntologyInduction Operation</seealso>
        public virtual Task<GetOntologyInductionResponse> GetOntologyInductionAsync(GetOntologyInductionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOntologyInductionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOntologyInductionResponseUnmarshaller.Instance;

            return InvokeAsync<GetOntologyInductionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the resource-based policy attached to an agent context, with its revision
        /// ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcePolicy service method.</param>
        /// <returns>The response from the GetResourcePolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetResourcePolicy">REST API Reference for GetResourcePolicy Operation</seealso>
        public virtual GetResourcePolicyResponse GetResourcePolicy(GetResourcePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcePolicyResponseUnmarshaller.Instance;

            return Invoke<GetResourcePolicyResponse>(request, options);
        }
#else
        internal virtual GetResourcePolicyResponse GetResourcePolicy(GetResourcePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcePolicyResponseUnmarshaller.Instance;

            return Invoke<GetResourcePolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the resource-based policy attached to an agent context, with its revision
        /// ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResourcePolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetResourcePolicy">REST API Reference for GetResourcePolicy Operation</seealso>
        public virtual Task<GetResourcePolicyResponse> GetResourcePolicyAsync(GetResourcePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<GetResourcePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a task's configuration, status, and results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTask service method.</param>
        /// <returns>The response from the GetTask service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetTask">REST API Reference for GetTask Operation</seealso>
        public virtual GetTaskResponse GetTask(GetTaskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTaskResponseUnmarshaller.Instance;

            return Invoke<GetTaskResponse>(request, options);
        }
#else
        internal virtual GetTaskResponse GetTask(GetTaskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTaskResponseUnmarshaller.Instance;

            return Invoke<GetTaskResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a task's configuration, status, and results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTask service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTask service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetTask">REST API Reference for GetTask Operation</seealso>
        public virtual Task<GetTaskResponse> GetTaskAsync(GetTaskRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTaskResponseUnmarshaller.Instance;

            return InvokeAsync<GetTaskResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the agent contexts in your account. A page can hold fewer items than <c>maxResults</c>,
        /// or none, and still return a <c>nextToken</c>. Keep paging until <c>nextToken</c> is
        /// absent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgentContexts service method.</param>
        /// <returns>The response from the ListAgentContexts service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListAgentContexts">REST API Reference for ListAgentContexts Operation</seealso>
        public virtual ListAgentContextsResponse ListAgentContexts(ListAgentContextsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgentContextsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgentContextsResponseUnmarshaller.Instance;

            return Invoke<ListAgentContextsResponse>(request, options);
        }
#else
        internal virtual ListAgentContextsResponse ListAgentContexts(ListAgentContextsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgentContextsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgentContextsResponseUnmarshaller.Instance;

            return Invoke<ListAgentContextsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the agent contexts in your account. A page can hold fewer items than <c>maxResults</c>,
        /// or none, and still return a <c>nextToken</c>. Keep paging until <c>nextToken</c> is
        /// absent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgentContexts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgentContexts service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListAgentContexts">REST API Reference for ListAgentContexts Operation</seealso>
        public virtual Task<ListAgentContextsResponse> ListAgentContextsAsync(ListAgentContextsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgentContextsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgentContextsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAgentContextsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns what one change set wrote: every operation it holds (the nodes and relationships
        /// it adds, updates, or deletes), one page at a time, in order. This is the only read
        /// that returns a change set's contents.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListChangeSetOperations service method.</param>
        /// <returns>The response from the ListChangeSetOperations service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListChangeSetOperations">REST API Reference for ListChangeSetOperations Operation</seealso>
        public virtual ListChangeSetOperationsResponse ListChangeSetOperations(ListChangeSetOperationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListChangeSetOperationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListChangeSetOperationsResponseUnmarshaller.Instance;

            return Invoke<ListChangeSetOperationsResponse>(request, options);
        }
#else
        internal virtual ListChangeSetOperationsResponse ListChangeSetOperations(ListChangeSetOperationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListChangeSetOperationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListChangeSetOperationsResponseUnmarshaller.Instance;

            return Invoke<ListChangeSetOperationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns what one change set wrote: every operation it holds (the nodes and relationships
        /// it adds, updates, or deletes), one page at a time, in order. This is the only read
        /// that returns a change set's contents.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListChangeSetOperations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListChangeSetOperations service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListChangeSetOperations">REST API Reference for ListChangeSetOperations Operation</seealso>
        public virtual Task<ListChangeSetOperationsResponse> ListChangeSetOperationsAsync(ListChangeSetOperationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListChangeSetOperationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListChangeSetOperationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListChangeSetOperationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists an agent context's change sets that have the specified <c>status</c>, newest
        /// first. Each item is a summary of the change set, without its operations. To see what
        /// a change set wrote, call ListChangeSetOperations with its <c>id</c> as <c>changeSetId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListChangeSets service method.</param>
        /// <returns>The response from the ListChangeSets service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListChangeSets">REST API Reference for ListChangeSets Operation</seealso>
        public virtual ListChangeSetsResponse ListChangeSets(ListChangeSetsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListChangeSetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListChangeSetsResponseUnmarshaller.Instance;

            return Invoke<ListChangeSetsResponse>(request, options);
        }
#else
        internal virtual ListChangeSetsResponse ListChangeSets(ListChangeSetsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListChangeSetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListChangeSetsResponseUnmarshaller.Instance;

            return Invoke<ListChangeSetsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists an agent context's change sets that have the specified <c>status</c>, newest
        /// first. Each item is a summary of the change set, without its operations. To see what
        /// a change set wrote, call ListChangeSetOperations with its <c>id</c> as <c>changeSetId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListChangeSets service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListChangeSets service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListChangeSets">REST API Reference for ListChangeSets Operation</seealso>
        public virtual Task<ListChangeSetsResponse> ListChangeSetsAsync(ListChangeSetsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListChangeSetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListChangeSetsResponseUnmarshaller.Instance;

            return InvokeAsync<ListChangeSetsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the connections in your account, most recently updated first.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConnections service method.</param>
        /// <returns>The response from the ListConnections service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListConnections">REST API Reference for ListConnections Operation</seealso>
        public virtual ListConnectionsResponse ListConnections(ListConnectionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConnectionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConnectionsResponseUnmarshaller.Instance;

            return Invoke<ListConnectionsResponse>(request, options);
        }
#else
        internal virtual ListConnectionsResponse ListConnections(ListConnectionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConnectionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConnectionsResponseUnmarshaller.Instance;

            return Invoke<ListConnectionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the connections in your account, most recently updated first.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConnections service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListConnections service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListConnections">REST API Reference for ListConnections Operation</seealso>
        public virtual Task<ListConnectionsResponse> ListConnectionsAsync(ListConnectionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConnectionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConnectionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListConnectionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the curation policies in your account, or the ones associated with an agent
        /// context. Each item is a summary without the policy document. GetCurationPolicy returns
        /// the document. If <c>agentContextId</c> doesn't name an agent context in your account,
        /// the operation returns an empty page instead of an error.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCurationPolicies service method.</param>
        /// <returns>The response from the ListCurationPolicies service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListCurationPolicies">REST API Reference for ListCurationPolicies Operation</seealso>
        public virtual ListCurationPoliciesResponse ListCurationPolicies(ListCurationPoliciesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCurationPoliciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCurationPoliciesResponseUnmarshaller.Instance;

            return Invoke<ListCurationPoliciesResponse>(request, options);
        }
#else
        internal virtual ListCurationPoliciesResponse ListCurationPolicies(ListCurationPoliciesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCurationPoliciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCurationPoliciesResponseUnmarshaller.Instance;

            return Invoke<ListCurationPoliciesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the curation policies in your account, or the ones associated with an agent
        /// context. Each item is a summary without the policy document. GetCurationPolicy returns
        /// the document. If <c>agentContextId</c> doesn't name an agent context in your account,
        /// the operation returns an empty page instead of an error.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCurationPolicies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCurationPolicies service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListCurationPolicies">REST API Reference for ListCurationPolicies Operation</seealso>
        public virtual Task<ListCurationPoliciesResponse> ListCurationPoliciesAsync(ListCurationPoliciesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCurationPoliciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCurationPoliciesResponseUnmarshaller.Instance;

            return InvokeAsync<ListCurationPoliciesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists an agent context's curation proposals, newest first. A curation proposal holds
        /// a change to the agent context for review.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCurationProposals service method.</param>
        /// <returns>The response from the ListCurationProposals service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListCurationProposals">REST API Reference for ListCurationProposals Operation</seealso>
        public virtual ListCurationProposalsResponse ListCurationProposals(ListCurationProposalsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCurationProposalsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCurationProposalsResponseUnmarshaller.Instance;

            return Invoke<ListCurationProposalsResponse>(request, options);
        }
#else
        internal virtual ListCurationProposalsResponse ListCurationProposals(ListCurationProposalsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCurationProposalsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCurationProposalsResponseUnmarshaller.Instance;

            return Invoke<ListCurationProposalsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists an agent context's curation proposals, newest first. A curation proposal holds
        /// a change to the agent context for review.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCurationProposals service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCurationProposals service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListCurationProposals">REST API Reference for ListCurationProposals Operation</seealso>
        public virtual Task<ListCurationProposalsResponse> ListCurationProposalsAsync(ListCurationProposalsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCurationProposalsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCurationProposalsResponseUnmarshaller.Instance;

            return InvokeAsync<ListCurationProposalsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the ontologies in your account, with the status of each.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOntologies service method.</param>
        /// <returns>The response from the ListOntologies service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListOntologies">REST API Reference for ListOntologies Operation</seealso>
        public virtual ListOntologiesResponse ListOntologies(ListOntologiesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOntologiesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOntologiesResponseUnmarshaller.Instance;

            return Invoke<ListOntologiesResponse>(request, options);
        }
#else
        internal virtual ListOntologiesResponse ListOntologies(ListOntologiesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOntologiesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOntologiesResponseUnmarshaller.Instance;

            return Invoke<ListOntologiesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the ontologies in your account, with the status of each.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOntologies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListOntologies service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListOntologies">REST API Reference for ListOntologies Operation</seealso>
        public virtual Task<ListOntologiesResponse> ListOntologiesAsync(ListOntologiesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOntologiesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOntologiesResponseUnmarshaller.Instance;

            return InvokeAsync<ListOntologiesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the ontology inductions in your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOntologyInductions service method.</param>
        /// <returns>The response from the ListOntologyInductions service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListOntologyInductions">REST API Reference for ListOntologyInductions Operation</seealso>
        public virtual ListOntologyInductionsResponse ListOntologyInductions(ListOntologyInductionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOntologyInductionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOntologyInductionsResponseUnmarshaller.Instance;

            return Invoke<ListOntologyInductionsResponse>(request, options);
        }
#else
        internal virtual ListOntologyInductionsResponse ListOntologyInductions(ListOntologyInductionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOntologyInductionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOntologyInductionsResponseUnmarshaller.Instance;

            return Invoke<ListOntologyInductionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the ontology inductions in your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOntologyInductions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListOntologyInductions service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListOntologyInductions">REST API Reference for ListOntologyInductions Operation</seealso>
        public virtual Task<ListOntologyInductionsResponse> ListOntologyInductionsAsync(ListOntologyInductionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOntologyInductionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOntologyInductionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListOntologyInductionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the tags on an agent context, connection, curation policy, customer-owned
        /// ontology, or ontology induction.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return Invoke<ListTagsForResourceResponse>(request, options);
        }
#else
        internal virtual ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return Invoke<ListTagsForResourceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the tags on an agent context, connection, curation policy, customer-owned
        /// ontology, or ontology induction.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists an agent context's tasks, newest first.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTasks service method.</param>
        /// <returns>The response from the ListTasks service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListTasks">REST API Reference for ListTasks Operation</seealso>
        public virtual ListTasksResponse ListTasks(ListTasksRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTasksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTasksResponseUnmarshaller.Instance;

            return Invoke<ListTasksResponse>(request, options);
        }
#else
        internal virtual ListTasksResponse ListTasks(ListTasksRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTasksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTasksResponseUnmarshaller.Instance;

            return Invoke<ListTasksResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists an agent context's tasks, newest first.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTasks service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTasks service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListTasks">REST API Reference for ListTasks Operation</seealso>
        public virtual Task<ListTasksResponse> ListTasksAsync(ListTasksRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTasksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTasksResponseUnmarshaller.Instance;

            return InvokeAsync<ListTasksResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Attaches a resource-based policy to an agent context, or replaces the one it has.
        /// The policy controls which other accounts can call operations on the agent context.
        /// Returns the policy's revision ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutResourcePolicy service method.</param>
        /// <returns>The response from the PutResourcePolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/PutResourcePolicy">REST API Reference for PutResourcePolicy Operation</seealso>
        public virtual PutResourcePolicyResponse PutResourcePolicy(PutResourcePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutResourcePolicyResponseUnmarshaller.Instance;

            return Invoke<PutResourcePolicyResponse>(request, options);
        }
#else
        internal virtual PutResourcePolicyResponse PutResourcePolicy(PutResourcePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutResourcePolicyResponseUnmarshaller.Instance;

            return Invoke<PutResourcePolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Attaches a resource-based policy to an agent context, or replaces the one it has.
        /// The policy controls which other accounts can call operations on the agent context.
        /// Returns the policy's revision ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutResourcePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutResourcePolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/PutResourcePolicy">REST API Reference for PutResourcePolicy Operation</seealso>
        public virtual Task<PutResourcePolicyResponse> PutResourcePolicyAsync(PutResourcePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutResourcePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<PutResourcePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Submits an agent's execution traces so that AWS Context can extract reusable knowledge
        /// and skills from them. Call it when an agent finishes a task or session that is worth
        /// learning from. In <c>agentContextArns</c>, name the agent contexts that the traces
        /// are about. AWS Context analyzes the traces for each of them.
        /// 
        ///  
        /// <para>
        /// Each <c>traceDocuments</c> entry is one raw trace document in the trace schema that
        /// <c>format</c> selects. You can send 1–100 documents per call. Each document can be
        /// up to 5 MiB before encoding. If you use an AWS SDK, pass each document's raw bytes.
        /// If you call PutTrace through the agent context's MCP server or another JSON client,
        /// send each document as a base64-encoded string. To send a larger trace, split it across
        /// calls that share a <c>sessionId</c>.
        /// </para>
        ///  
        /// <para>
        ///  <c>sessionId</c> groups related calls into one session. If you omit it, AWS Context
        /// generates one and returns it in the response so that you can reuse it.
        /// </para>
        ///  
        /// <para>
        /// Each agent context can hold up to 100,000 trace documents. If a request would exceed
        /// this quota, it fails with <c>ServiceQuotaExceededException</c>, and AWS Context stores
        /// no documents. If a request fails for any other reason, AWS Context might have stored
        /// some of its documents. To store the rest without duplicates, retry with the same <c>clientToken</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTrace service method.</param>
        /// <returns>The response from the PutTrace service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/PutTrace">REST API Reference for PutTrace Operation</seealso>
        public virtual PutTraceResponse PutTrace(PutTraceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTraceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTraceResponseUnmarshaller.Instance;

            return Invoke<PutTraceResponse>(request, options);
        }
#else
        internal virtual PutTraceResponse PutTrace(PutTraceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTraceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTraceResponseUnmarshaller.Instance;

            return Invoke<PutTraceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Submits an agent's execution traces so that AWS Context can extract reusable knowledge
        /// and skills from them. Call it when an agent finishes a task or session that is worth
        /// learning from. In <c>agentContextArns</c>, name the agent contexts that the traces
        /// are about. AWS Context analyzes the traces for each of them.
        /// 
        ///  
        /// <para>
        /// Each <c>traceDocuments</c> entry is one raw trace document in the trace schema that
        /// <c>format</c> selects. You can send 1–100 documents per call. Each document can be
        /// up to 5 MiB before encoding. If you use an AWS SDK, pass each document's raw bytes.
        /// If you call PutTrace through the agent context's MCP server or another JSON client,
        /// send each document as a base64-encoded string. To send a larger trace, split it across
        /// calls that share a <c>sessionId</c>.
        /// </para>
        ///  
        /// <para>
        ///  <c>sessionId</c> groups related calls into one session. If you omit it, AWS Context
        /// generates one and returns it in the response so that you can reuse it.
        /// </para>
        ///  
        /// <para>
        /// Each agent context can hold up to 100,000 trace documents. If a request would exceed
        /// this quota, it fails with <c>ServiceQuotaExceededException</c>, and AWS Context stores
        /// no documents. If a request fails for any other reason, AWS Context might have stored
        /// some of its documents. To store the rest without duplicates, retry with the same <c>clientToken</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTrace service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTrace service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/PutTrace">REST API Reference for PutTrace Operation</seealso>
        public virtual Task<PutTraceResponse> PutTraceAsync(PutTraceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTraceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTraceResponseUnmarshaller.Instance;

            return InvokeAsync<PutTraceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Rejects a curation proposal. Its change is not applied to the agent context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectCurationProposal service method.</param>
        /// <returns>The response from the RejectCurationProposal service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/RejectCurationProposal">REST API Reference for RejectCurationProposal Operation</seealso>
        public virtual RejectCurationProposalResponse RejectCurationProposal(RejectCurationProposalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectCurationProposalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectCurationProposalResponseUnmarshaller.Instance;

            return Invoke<RejectCurationProposalResponse>(request, options);
        }
#else
        internal virtual RejectCurationProposalResponse RejectCurationProposal(RejectCurationProposalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectCurationProposalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectCurationProposalResponseUnmarshaller.Instance;

            return Invoke<RejectCurationProposalResponse>(request, options);
        }
#endif

        /// <summary>
        /// Rejects a curation proposal. Its change is not applied to the agent context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectCurationProposal service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectCurationProposal service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/RejectCurationProposal">REST API Reference for RejectCurationProposal Operation</seealso>
        public virtual Task<RejectCurationProposalResponse> RejectCurationProposalAsync(RejectCurationProposalRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectCurationProposalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectCurationProposalResponseUnmarshaller.Instance;

            return InvokeAsync<RejectCurationProposalResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Searches an agent context for entities matching a query. Returns ranked entities with
        /// relevance scores and metadata. To see the edges around a result node, pass its node
        /// ID to TraverseAgentContext.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchAgentContext service method.</param>
        /// <returns>The response from the SearchAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/SearchAgentContext">REST API Reference for SearchAgentContext Operation</seealso>
        public virtual SearchAgentContextResponse SearchAgentContext(SearchAgentContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SearchAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SearchAgentContextResponseUnmarshaller.Instance;

            return Invoke<SearchAgentContextResponse>(request, options);
        }
#else
        internal virtual SearchAgentContextResponse SearchAgentContext(SearchAgentContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SearchAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SearchAgentContextResponseUnmarshaller.Instance;

            return Invoke<SearchAgentContextResponse>(request, options);
        }
#endif

        /// <summary>
        /// Searches an agent context for entities matching a query. Returns ranked entities with
        /// relevance scores and metadata. To see the edges around a result node, pass its node
        /// ID to TraverseAgentContext.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchAgentContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SearchAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/SearchAgentContext">REST API Reference for SearchAgentContext Operation</seealso>
        public virtual Task<SearchAgentContextResponse> SearchAgentContextAsync(SearchAgentContextRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SearchAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SearchAgentContextResponseUnmarshaller.Instance;

            return InvokeAsync<SearchAgentContextResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts an ontology induction, which induces a draft ontology from the documents that
        /// you provide. The induction runs asynchronously. To get its status, call GetOntologyInduction.
        /// When the induction's status is <c>DRAFT</c>, AWS Context has created the ontology
        /// as a <c>DRAFT</c>: GetOntologyInduction returns the ontology's ID, and GetOntology
        /// returns the draft. To publish the draft, use the AWS Context console. Because AWS
        /// Context creates the ontology on your behalf, you need <c>context:CreateOntology</c>
        /// permission in addition to <c>context:StartOntologyInduction</c>. If you specify tags,
        /// you also need <c>context:TagResource</c> permission.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartOntologyInduction service method.</param>
        /// <returns>The response from the StartOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/StartOntologyInduction">REST API Reference for StartOntologyInduction Operation</seealso>
        public virtual StartOntologyInductionResponse StartOntologyInduction(StartOntologyInductionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartOntologyInductionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartOntologyInductionResponseUnmarshaller.Instance;

            return Invoke<StartOntologyInductionResponse>(request, options);
        }
#else
        internal virtual StartOntologyInductionResponse StartOntologyInduction(StartOntologyInductionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartOntologyInductionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartOntologyInductionResponseUnmarshaller.Instance;

            return Invoke<StartOntologyInductionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts an ontology induction, which induces a draft ontology from the documents that
        /// you provide. The induction runs asynchronously. To get its status, call GetOntologyInduction.
        /// When the induction's status is <c>DRAFT</c>, AWS Context has created the ontology
        /// as a <c>DRAFT</c>: GetOntologyInduction returns the ontology's ID, and GetOntology
        /// returns the draft. To publish the draft, use the AWS Context console. Because AWS
        /// Context creates the ontology on your behalf, you need <c>context:CreateOntology</c>
        /// permission in addition to <c>context:StartOntologyInduction</c>. If you specify tags,
        /// you also need <c>context:TagResource</c> permission.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartOntologyInduction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/StartOntologyInduction">REST API Reference for StartOntologyInduction Operation</seealso>
        public virtual Task<StartOntologyInductionResponse> StartOntologyInductionAsync(StartOntologyInductionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartOntologyInductionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartOntologyInductionResponseUnmarshaller.Instance;

            return InvokeAsync<StartOntologyInductionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts a task that imports a data dictionary, verified queries, or ontologies into
        /// an agent context. The task runs asynchronously and records the changes it makes as
        /// change sets. GetTask returns its status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTask service method.</param>
        /// <returns>The response from the StartTask service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/StartTask">REST API Reference for StartTask Operation</seealso>
        public virtual StartTaskResponse StartTask(StartTaskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartTaskResponseUnmarshaller.Instance;

            return Invoke<StartTaskResponse>(request, options);
        }
#else
        internal virtual StartTaskResponse StartTask(StartTaskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartTaskResponseUnmarshaller.Instance;

            return Invoke<StartTaskResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts a task that imports a data dictionary, verified queries, or ontologies into
        /// an agent context. The task runs asynchronously and records the changes it makes as
        /// change sets. GetTask returns its status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTask service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartTask service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/StartTask">REST API Reference for StartTask Operation</seealso>
        public virtual Task<StartTaskResponse> StartTaskAsync(StartTaskRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartTaskResponseUnmarshaller.Instance;

            return InvokeAsync<StartTaskResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds tags to an agent context, connection, curation policy, customer-owned ontology,
        /// or ontology induction.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual TagResourceResponse TagResource(TagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return Invoke<TagResourceResponse>(request, options);
        }
#else
        internal virtual TagResourceResponse TagResource(TagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return Invoke<TagResourceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Adds tags to an agent context, connection, curation policy, customer-owned ontology,
        /// or ontology induction.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the neighbors of a seed node in an agent context, each with its properties,
        /// hop distance, and the edges that connect it to the seed. To get the seed node ID,
        /// call SearchAgentContext.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TraverseAgentContext service method.</param>
        /// <returns>The response from the TraverseAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/TraverseAgentContext">REST API Reference for TraverseAgentContext Operation</seealso>
        public virtual TraverseAgentContextResponse TraverseAgentContext(TraverseAgentContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TraverseAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TraverseAgentContextResponseUnmarshaller.Instance;

            return Invoke<TraverseAgentContextResponse>(request, options);
        }
#else
        internal virtual TraverseAgentContextResponse TraverseAgentContext(TraverseAgentContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TraverseAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TraverseAgentContextResponseUnmarshaller.Instance;

            return Invoke<TraverseAgentContextResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the neighbors of a seed node in an agent context, each with its properties,
        /// hop distance, and the edges that connect it to the seed. To get the seed node ID,
        /// call SearchAgentContext.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TraverseAgentContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TraverseAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/TraverseAgentContext">REST API Reference for TraverseAgentContext Operation</seealso>
        public virtual Task<TraverseAgentContextResponse> TraverseAgentContextAsync(TraverseAgentContextRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TraverseAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TraverseAgentContextResponseUnmarshaller.Instance;

            return InvokeAsync<TraverseAgentContextResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes tags from an agent context, connection, curation policy, customer-owned ontology,
        /// or ontology induction.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual UntagResourceResponse UntagResource(UntagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return Invoke<UntagResourceResponse>(request, options);
        }
#else
        internal virtual UntagResourceResponse UntagResource(UntagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return Invoke<UntagResourceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes tags from an agent context, connection, curation policy, customer-owned ontology,
        /// or ontology induction.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an agent context's configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAgentContext service method.</param>
        /// <returns>The response from the UpdateAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateAgentContext">REST API Reference for UpdateAgentContext Operation</seealso>
        public virtual UpdateAgentContextResponse UpdateAgentContext(UpdateAgentContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAgentContextResponseUnmarshaller.Instance;

            return Invoke<UpdateAgentContextResponse>(request, options);
        }
#else
        internal virtual UpdateAgentContextResponse UpdateAgentContext(UpdateAgentContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAgentContextResponseUnmarshaller.Instance;

            return Invoke<UpdateAgentContextResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an agent context's configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAgentContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateAgentContext">REST API Reference for UpdateAgentContext Operation</seealso>
        public virtual Task<UpdateAgentContextResponse> UpdateAgentContextAsync(UpdateAgentContextRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAgentContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAgentContextResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateAgentContextResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Drops operations from a change set that is held for curator review. Returns the updated
        /// change set.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateChangeSet service method.</param>
        /// <returns>The response from the UpdateChangeSet service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateChangeSet">REST API Reference for UpdateChangeSet Operation</seealso>
        public virtual UpdateChangeSetResponse UpdateChangeSet(UpdateChangeSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateChangeSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateChangeSetResponseUnmarshaller.Instance;

            return Invoke<UpdateChangeSetResponse>(request, options);
        }
#else
        internal virtual UpdateChangeSetResponse UpdateChangeSet(UpdateChangeSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateChangeSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateChangeSetResponseUnmarshaller.Instance;

            return Invoke<UpdateChangeSetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Drops operations from a change set that is held for curator review. Returns the updated
        /// change set.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateChangeSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateChangeSet service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateChangeSet">REST API Reference for UpdateChangeSet Operation</seealso>
        public virtual Task<UpdateChangeSetResponse> UpdateChangeSetAsync(UpdateChangeSetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateChangeSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateChangeSetResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateChangeSetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a connection's configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateConnection service method.</param>
        /// <returns>The response from the UpdateConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateConnection">REST API Reference for UpdateConnection Operation</seealso>
        public virtual UpdateConnectionResponse UpdateConnection(UpdateConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateConnectionResponseUnmarshaller.Instance;

            return Invoke<UpdateConnectionResponse>(request, options);
        }
#else
        internal virtual UpdateConnectionResponse UpdateConnection(UpdateConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateConnectionResponseUnmarshaller.Instance;

            return Invoke<UpdateConnectionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a connection's configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateConnection">REST API Reference for UpdateConnection Operation</seealso>
        public virtual Task<UpdateConnectionResponse> UpdateConnectionAsync(UpdateConnectionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateConnectionResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateConnectionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a curation policy's working copy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCurationPolicy service method.</param>
        /// <returns>The response from the UpdateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateCurationPolicy">REST API Reference for UpdateCurationPolicy Operation</seealso>
        public virtual UpdateCurationPolicyResponse UpdateCurationPolicy(UpdateCurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCurationPolicyResponseUnmarshaller.Instance;

            return Invoke<UpdateCurationPolicyResponse>(request, options);
        }
#else
        internal virtual UpdateCurationPolicyResponse UpdateCurationPolicy(UpdateCurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCurationPolicyResponseUnmarshaller.Instance;

            return Invoke<UpdateCurationPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a curation policy's working copy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateCurationPolicy">REST API Reference for UpdateCurationPolicy Operation</seealso>
        public virtual Task<UpdateCurationPolicyResponse> UpdateCurationPolicyAsync(UpdateCurationPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCurationPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateCurationPolicyResponse>(request, options, cancellationToken);
        }

        /// <summary>
        /// Returns the endpoint that will be used for a particular request.
        /// </summary>
        /// <param name="request">Request for the desired service operation.</param>
        /// <returns>The resolved endpoint for the given request.</returns>
        public Amazon.Runtime.Endpoints.Endpoint DetermineServiceOperationEndpoint(AmazonWebServiceRequest request)
        {
            var parameters = new ServiceOperationEndpointParameters(request);
            return Config.DetermineServiceOperationEndpoint(parameters);
        }
    }
}
