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
using Amazon.RestJsonProtocol.Model;
using Amazon.RestJsonProtocol.Model.Internal.MarshallTransformations;
using Amazon.RestJsonProtocol.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.RestJsonProtocol
{
    /// <summary>
    /// <para>Implementation for accessing RestJsonProtocol</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    /// </summary>
    public partial class AmazonRestJsonProtocolClient : AmazonServiceClient, IAmazonRestJsonProtocol
    {
        private static IServiceMetadata serviceMetadata = new AmazonRestJsonProtocolMetadata();
        /// <summary>
        /// Constructs AmazonRestJsonProtocolClient with the credentials loaded from the application's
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
        public AmazonRestJsonProtocolClient() : base(new AmazonRestJsonProtocolConfig()) { }

        /// <summary>
        /// Constructs AmazonRestJsonProtocolClient with the credentials loaded from the application's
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
        public AmazonRestJsonProtocolClient(RegionEndpoint region) : base(new AmazonRestJsonProtocolConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonRestJsonProtocolClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonRestJsonProtocolClient Configuration Object</param>
        public AmazonRestJsonProtocolClient(AmazonRestJsonProtocolConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonRestJsonProtocolClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonRestJsonProtocolClient(AWSCredentials credentials)
            : this(credentials, new AmazonRestJsonProtocolConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonProtocolClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonRestJsonProtocolClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonRestJsonProtocolConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonProtocolClient with AWS Credentials and an
        /// AmazonRestJsonProtocolClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonRestJsonProtocolClient Configuration Object</param>
        public AmazonRestJsonProtocolClient(AWSCredentials credentials, AmazonRestJsonProtocolConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonProtocolClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonRestJsonProtocolClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonRestJsonProtocolConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonProtocolClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonRestJsonProtocolClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonRestJsonProtocolConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonProtocolClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonRestJsonProtocolClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonRestJsonProtocolClient Configuration Object</param>
        public AmazonRestJsonProtocolClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonRestJsonProtocolConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonProtocolClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonRestJsonProtocolClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonRestJsonProtocolConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonProtocolClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonRestJsonProtocolClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonRestJsonProtocolConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonProtocolClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonRestJsonProtocolClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonRestJsonProtocolClient Configuration Object</param>
        public AmazonRestJsonProtocolClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonRestJsonProtocolConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, clientConfig)
        {
        }

        /// <summary>
        /// Customizes the runtime pipeline.
        /// </summary>
        /// <param name="pipeline">Runtime pipeline for the current client.</param>
        protected override void CustomizeRuntimePipeline(RuntimePipeline pipeline)
        {
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonRestJsonProtocolAuthSchemeHandler());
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
        /// This example uses all query string types.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AllQueryStringTypes service method.</param>
        /// <returns>The response from the AllQueryStringTypes service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/AllQueryStringTypes">REST API Reference for AllQueryStringTypes Operation</seealso>
        public virtual AllQueryStringTypesResponse AllQueryStringTypes(AllQueryStringTypesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AllQueryStringTypesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AllQueryStringTypesResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.AllQueryStringTypesRequest.OperationSchema;

            return Invoke<AllQueryStringTypesResponse>(request, options);
        }
#else
        internal virtual AllQueryStringTypesResponse AllQueryStringTypes(AllQueryStringTypesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AllQueryStringTypesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AllQueryStringTypesResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.AllQueryStringTypesRequest.OperationSchema;

            return Invoke<AllQueryStringTypesResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example uses all query string types.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AllQueryStringTypes service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AllQueryStringTypes service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/AllQueryStringTypes">REST API Reference for AllQueryStringTypes Operation</seealso>
        public virtual Task<AllQueryStringTypesResponse> AllQueryStringTypesAsync(AllQueryStringTypesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AllQueryStringTypesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AllQueryStringTypesResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.AllQueryStringTypesRequest.OperationSchema;

            return InvokeAsync<AllQueryStringTypesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example uses fixed query string params and variable query string params. The
        /// fixed query string parameters and variable parameters must both be serialized (implementations
        /// may need to merge them together).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ConstantAndVariableQueryString service method.</param>
        /// <returns>The response from the ConstantAndVariableQueryString service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/ConstantAndVariableQueryString">REST API Reference for ConstantAndVariableQueryString Operation</seealso>
        public virtual ConstantAndVariableQueryStringResponse ConstantAndVariableQueryString(ConstantAndVariableQueryStringRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ConstantAndVariableQueryStringRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ConstantAndVariableQueryStringResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ConstantAndVariableQueryStringRequest.OperationSchema;

            return Invoke<ConstantAndVariableQueryStringResponse>(request, options);
        }
#else
        internal virtual ConstantAndVariableQueryStringResponse ConstantAndVariableQueryString(ConstantAndVariableQueryStringRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ConstantAndVariableQueryStringRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ConstantAndVariableQueryStringResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ConstantAndVariableQueryStringRequest.OperationSchema;

            return Invoke<ConstantAndVariableQueryStringResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example uses fixed query string params and variable query string params. The
        /// fixed query string parameters and variable parameters must both be serialized (implementations
        /// may need to merge them together).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ConstantAndVariableQueryString service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ConstantAndVariableQueryString service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/ConstantAndVariableQueryString">REST API Reference for ConstantAndVariableQueryString Operation</seealso>
        public virtual Task<ConstantAndVariableQueryStringResponse> ConstantAndVariableQueryStringAsync(ConstantAndVariableQueryStringRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ConstantAndVariableQueryStringRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ConstantAndVariableQueryStringResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ConstantAndVariableQueryStringRequest.OperationSchema;

            return InvokeAsync<ConstantAndVariableQueryStringResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example uses a constant query string parameters and a label. This simply tests
        /// that labels and query string parameters are compatible. The fixed query string parameter
        /// named "hello" should in no way conflict with the label, `{hello}`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ConstantQueryString service method.</param>
        /// <returns>The response from the ConstantQueryString service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/ConstantQueryString">REST API Reference for ConstantQueryString Operation</seealso>
        public virtual ConstantQueryStringResponse ConstantQueryString(ConstantQueryStringRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ConstantQueryStringRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ConstantQueryStringResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ConstantQueryStringRequest.OperationSchema;

            return Invoke<ConstantQueryStringResponse>(request, options);
        }
#else
        internal virtual ConstantQueryStringResponse ConstantQueryString(ConstantQueryStringRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ConstantQueryStringRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ConstantQueryStringResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ConstantQueryStringRequest.OperationSchema;

            return Invoke<ConstantQueryStringResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example uses a constant query string parameters and a label. This simply tests
        /// that labels and query string parameters are compatible. The fixed query string parameter
        /// named "hello" should in no way conflict with the label, `{hello}`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ConstantQueryString service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ConstantQueryString service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/ConstantQueryString">REST API Reference for ConstantQueryString Operation</seealso>
        public virtual Task<ConstantQueryStringResponse> ConstantQueryStringAsync(ConstantQueryStringRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ConstantQueryStringRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ConstantQueryStringResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ConstantQueryStringRequest.OperationSchema;

            return InvokeAsync<ConstantQueryStringResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// The example tests how servers must support requests containing a `Content-Type` header
        /// with parameters.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ContentTypeParameters service method.</param>
        /// <returns>The response from the ContentTypeParameters service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/ContentTypeParameters">REST API Reference for ContentTypeParameters Operation</seealso>
        public virtual ContentTypeParametersResponse ContentTypeParameters(ContentTypeParametersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ContentTypeParametersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ContentTypeParametersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ContentTypeParametersRequest.OperationSchema;

            return Invoke<ContentTypeParametersResponse>(request, options);
        }
#else
        internal virtual ContentTypeParametersResponse ContentTypeParameters(ContentTypeParametersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ContentTypeParametersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ContentTypeParametersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ContentTypeParametersRequest.OperationSchema;

            return Invoke<ContentTypeParametersResponse>(request, options);
        }
#endif

        /// <summary>
        /// The example tests how servers must support requests containing a `Content-Type` header
        /// with parameters.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ContentTypeParameters service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ContentTypeParameters service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/ContentTypeParameters">REST API Reference for ContentTypeParameters Operation</seealso>
        public virtual Task<ContentTypeParametersResponse> ContentTypeParametersAsync(ContentTypeParametersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ContentTypeParametersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ContentTypeParametersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ContentTypeParametersRequest.OperationSchema;

            return InvokeAsync<ContentTypeParametersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DatetimeOffsets service method.</param>
        /// <returns>The response from the DatetimeOffsets service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/DatetimeOffsets">REST API Reference for DatetimeOffsets Operation</seealso>
        public virtual DatetimeOffsetsResponse DatetimeOffsets(DatetimeOffsetsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DatetimeOffsetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DatetimeOffsetsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.DatetimeOffsetsRequest.OperationSchema;

            return Invoke<DatetimeOffsetsResponse>(request, options);
        }
#else
        internal virtual DatetimeOffsetsResponse DatetimeOffsets(DatetimeOffsetsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DatetimeOffsetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DatetimeOffsetsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.DatetimeOffsetsRequest.OperationSchema;

            return Invoke<DatetimeOffsetsResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DatetimeOffsets service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DatetimeOffsets service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/DatetimeOffsets">REST API Reference for DatetimeOffsets Operation</seealso>
        public virtual Task<DatetimeOffsetsResponse> DatetimeOffsetsAsync(DatetimeOffsetsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DatetimeOffsetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DatetimeOffsetsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.DatetimeOffsetsRequest.OperationSchema;

            return InvokeAsync<DatetimeOffsetsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example serializes a document as part of the payload.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DocumentType service method.</param>
        /// <returns>The response from the DocumentType service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/DocumentType">REST API Reference for DocumentType Operation</seealso>
        public virtual DocumentTypeResponse DocumentType(DocumentTypeRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DocumentTypeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DocumentTypeResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.DocumentTypeRequest.OperationSchema;

            return Invoke<DocumentTypeResponse>(request, options);
        }
#else
        internal virtual DocumentTypeResponse DocumentType(DocumentTypeRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DocumentTypeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DocumentTypeResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.DocumentTypeRequest.OperationSchema;

            return Invoke<DocumentTypeResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example serializes a document as part of the payload.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DocumentType service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DocumentType service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/DocumentType">REST API Reference for DocumentType Operation</seealso>
        public virtual Task<DocumentTypeResponse> DocumentTypeAsync(DocumentTypeRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DocumentTypeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DocumentTypeResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.DocumentTypeRequest.OperationSchema;

            return InvokeAsync<DocumentTypeResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example serializes documents as the value of maps.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DocumentTypeAsMapValue service method.</param>
        /// <returns>The response from the DocumentTypeAsMapValue service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/DocumentTypeAsMapValue">REST API Reference for DocumentTypeAsMapValue Operation</seealso>
        public virtual DocumentTypeAsMapValueResponse DocumentTypeAsMapValue(DocumentTypeAsMapValueRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DocumentTypeAsMapValueRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DocumentTypeAsMapValueResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.DocumentTypeAsMapValueRequest.OperationSchema;

            return Invoke<DocumentTypeAsMapValueResponse>(request, options);
        }
#else
        internal virtual DocumentTypeAsMapValueResponse DocumentTypeAsMapValue(DocumentTypeAsMapValueRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DocumentTypeAsMapValueRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DocumentTypeAsMapValueResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.DocumentTypeAsMapValueRequest.OperationSchema;

            return Invoke<DocumentTypeAsMapValueResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example serializes documents as the value of maps.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DocumentTypeAsMapValue service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DocumentTypeAsMapValue service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/DocumentTypeAsMapValue">REST API Reference for DocumentTypeAsMapValue Operation</seealso>
        public virtual Task<DocumentTypeAsMapValueResponse> DocumentTypeAsMapValueAsync(DocumentTypeAsMapValueRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DocumentTypeAsMapValueRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DocumentTypeAsMapValueResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.DocumentTypeAsMapValueRequest.OperationSchema;

            return InvokeAsync<DocumentTypeAsMapValueResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example serializes a document as the entire HTTP payload.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DocumentTypeAsPayload service method.</param>
        /// <returns>The response from the DocumentTypeAsPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/DocumentTypeAsPayload">REST API Reference for DocumentTypeAsPayload Operation</seealso>
        public virtual DocumentTypeAsPayloadResponse DocumentTypeAsPayload(DocumentTypeAsPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DocumentTypeAsPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DocumentTypeAsPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.DocumentTypeAsPayloadRequest.OperationSchema;

            return Invoke<DocumentTypeAsPayloadResponse>(request, options);
        }
#else
        internal virtual DocumentTypeAsPayloadResponse DocumentTypeAsPayload(DocumentTypeAsPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DocumentTypeAsPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DocumentTypeAsPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.DocumentTypeAsPayloadRequest.OperationSchema;

            return Invoke<DocumentTypeAsPayloadResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example serializes a document as the entire HTTP payload.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DocumentTypeAsPayload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DocumentTypeAsPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/DocumentTypeAsPayload">REST API Reference for DocumentTypeAsPayload Operation</seealso>
        public virtual Task<DocumentTypeAsPayloadResponse> DocumentTypeAsPayloadAsync(DocumentTypeAsPayloadRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DocumentTypeAsPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DocumentTypeAsPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.DocumentTypeAsPayloadRequest.OperationSchema;

            return InvokeAsync<DocumentTypeAsPayloadResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DuplexStream service method.</param>
        /// <returns>The response from the DuplexStream service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/DuplexStream">REST API Reference for DuplexStream Operation</seealso>
        public virtual DuplexStreamResponse DuplexStream(DuplexStreamRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DuplexStreamRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DuplexStreamResponseUnmarshaller.Instance;

            return Invoke<DuplexStreamResponse>(request, options);
        }
#else
        internal virtual DuplexStreamResponse DuplexStream(DuplexStreamRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DuplexStreamRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DuplexStreamResponseUnmarshaller.Instance;

            return Invoke<DuplexStreamResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DuplexStream service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DuplexStream service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/DuplexStream">REST API Reference for DuplexStream Operation</seealso>
        public virtual Task<DuplexStreamResponse> DuplexStreamAsync(DuplexStreamRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DuplexStreamRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DuplexStreamResponseUnmarshaller.Instance;

            return InvokeAsync<DuplexStreamResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DuplexStreamWithInitialMessages service method.</param>
        /// <returns>The response from the DuplexStreamWithInitialMessages service method, as returned by RestJsonProtocol.</returns>
        /// <exception cref="Amazon.RestJsonProtocol.Model.ServiceUnavailableErrorException">
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/DuplexStreamWithInitialMessages">REST API Reference for DuplexStreamWithInitialMessages Operation</seealso>
        public virtual DuplexStreamWithInitialMessagesResponse DuplexStreamWithInitialMessages(DuplexStreamWithInitialMessagesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DuplexStreamWithInitialMessagesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DuplexStreamWithInitialMessagesResponseUnmarshaller.Instance;

            return Invoke<DuplexStreamWithInitialMessagesResponse>(request, options);
        }
#else
        internal virtual DuplexStreamWithInitialMessagesResponse DuplexStreamWithInitialMessages(DuplexStreamWithInitialMessagesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DuplexStreamWithInitialMessagesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DuplexStreamWithInitialMessagesResponseUnmarshaller.Instance;

            return Invoke<DuplexStreamWithInitialMessagesResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DuplexStreamWithInitialMessages service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DuplexStreamWithInitialMessages service method, as returned by RestJsonProtocol.</returns>
        /// <exception cref="Amazon.RestJsonProtocol.Model.ServiceUnavailableErrorException">
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/DuplexStreamWithInitialMessages">REST API Reference for DuplexStreamWithInitialMessages Operation</seealso>
        public virtual Task<DuplexStreamWithInitialMessagesResponse> DuplexStreamWithInitialMessagesAsync(DuplexStreamWithInitialMessagesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DuplexStreamWithInitialMessagesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DuplexStreamWithInitialMessagesResponseUnmarshaller.Instance;

            return InvokeAsync<DuplexStreamWithInitialMessagesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// The example tests how requests and responses are serialized when there's no request
        /// or response payload because the operation has an empty input and empty output structure
        /// that reuses the same shape. While this should be rare, code generators must support
        /// this.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EmptyInputAndEmptyOutput service method.</param>
        /// <returns>The response from the EmptyInputAndEmptyOutput service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/EmptyInputAndEmptyOutput">REST API Reference for EmptyInputAndEmptyOutput Operation</seealso>
        public virtual EmptyInputAndEmptyOutputResponse EmptyInputAndEmptyOutput(EmptyInputAndEmptyOutputRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EmptyInputAndEmptyOutputRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EmptyInputAndEmptyOutputResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.EmptyInputAndEmptyOutputRequest.OperationSchema;

            return Invoke<EmptyInputAndEmptyOutputResponse>(request, options);
        }
#else
        internal virtual EmptyInputAndEmptyOutputResponse EmptyInputAndEmptyOutput(EmptyInputAndEmptyOutputRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EmptyInputAndEmptyOutputRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EmptyInputAndEmptyOutputResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.EmptyInputAndEmptyOutputRequest.OperationSchema;

            return Invoke<EmptyInputAndEmptyOutputResponse>(request, options);
        }
#endif

        /// <summary>
        /// The example tests how requests and responses are serialized when there's no request
        /// or response payload because the operation has an empty input and empty output structure
        /// that reuses the same shape. While this should be rare, code generators must support
        /// this.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EmptyInputAndEmptyOutput service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the EmptyInputAndEmptyOutput service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/EmptyInputAndEmptyOutput">REST API Reference for EmptyInputAndEmptyOutput Operation</seealso>
        public virtual Task<EmptyInputAndEmptyOutputResponse> EmptyInputAndEmptyOutputAsync(EmptyInputAndEmptyOutputRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EmptyInputAndEmptyOutputRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EmptyInputAndEmptyOutputResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.EmptyInputAndEmptyOutputRequest.OperationSchema;

            return InvokeAsync<EmptyInputAndEmptyOutputResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EndpointOperation service method.</param>
        /// <returns>The response from the EndpointOperation service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/EndpointOperation">REST API Reference for EndpointOperation Operation</seealso>
        public virtual EndpointOperationResponse EndpointOperation(EndpointOperationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EndpointOperationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EndpointOperationResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.EndpointOperationRequest.OperationSchema;

            return Invoke<EndpointOperationResponse>(request, options);
        }
#else
        internal virtual EndpointOperationResponse EndpointOperation(EndpointOperationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EndpointOperationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EndpointOperationResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.EndpointOperationRequest.OperationSchema;

            return Invoke<EndpointOperationResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EndpointOperation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the EndpointOperation service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/EndpointOperation">REST API Reference for EndpointOperation Operation</seealso>
        public virtual Task<EndpointOperationResponse> EndpointOperationAsync(EndpointOperationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EndpointOperationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EndpointOperationResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.EndpointOperationRequest.OperationSchema;

            return InvokeAsync<EndpointOperationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EndpointWithHostLabelOperation service method.</param>
        /// <returns>The response from the EndpointWithHostLabelOperation service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/EndpointWithHostLabelOperation">REST API Reference for EndpointWithHostLabelOperation Operation</seealso>
        public virtual EndpointWithHostLabelOperationResponse EndpointWithHostLabelOperation(EndpointWithHostLabelOperationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EndpointWithHostLabelOperationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EndpointWithHostLabelOperationResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.EndpointWithHostLabelOperationRequest.OperationSchema;

            return Invoke<EndpointWithHostLabelOperationResponse>(request, options);
        }
#else
        internal virtual EndpointWithHostLabelOperationResponse EndpointWithHostLabelOperation(EndpointWithHostLabelOperationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EndpointWithHostLabelOperationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EndpointWithHostLabelOperationResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.EndpointWithHostLabelOperationRequest.OperationSchema;

            return Invoke<EndpointWithHostLabelOperationResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EndpointWithHostLabelOperation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the EndpointWithHostLabelOperation service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/EndpointWithHostLabelOperation">REST API Reference for EndpointWithHostLabelOperation Operation</seealso>
        public virtual Task<EndpointWithHostLabelOperationResponse> EndpointWithHostLabelOperationAsync(EndpointWithHostLabelOperationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EndpointWithHostLabelOperationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EndpointWithHostLabelOperationResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.EndpointWithHostLabelOperationRequest.OperationSchema;

            return InvokeAsync<EndpointWithHostLabelOperationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the FractionalSeconds service method.</param>
        /// <returns>The response from the FractionalSeconds service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/FractionalSeconds">REST API Reference for FractionalSeconds Operation</seealso>
        public virtual FractionalSecondsResponse FractionalSeconds(FractionalSecondsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = FractionalSecondsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = FractionalSecondsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.FractionalSecondsRequest.OperationSchema;

            return Invoke<FractionalSecondsResponse>(request, options);
        }
#else
        internal virtual FractionalSecondsResponse FractionalSeconds(FractionalSecondsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = FractionalSecondsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = FractionalSecondsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.FractionalSecondsRequest.OperationSchema;

            return Invoke<FractionalSecondsResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the FractionalSeconds service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the FractionalSeconds service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/FractionalSeconds">REST API Reference for FractionalSeconds Operation</seealso>
        public virtual Task<FractionalSecondsResponse> FractionalSecondsAsync(FractionalSecondsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = FractionalSecondsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = FractionalSecondsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.FractionalSecondsRequest.OperationSchema;

            return InvokeAsync<FractionalSecondsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This operation has four possible return values: 1. A successful response in the form
        /// of GreetingWithErrorsOutput 2. An InvalidGreeting error. 3. A BadRequest error. 4.
        /// A FooError. Implementations must be able to successfully take a response and properly
        /// (de)serialize successful and error responses based on the the presence of the
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GreetingWithErrors service method.</param>
        /// <returns>The response from the GreetingWithErrors service method, as returned by RestJsonProtocol.</returns>
        /// <exception cref="Amazon.RestJsonProtocol.Model.ComplexErrorException">
        /// This error is thrown when a request is invalid.
        /// </exception>
        /// <exception cref="Amazon.RestJsonProtocol.Model.FooErrorException">
        /// This error has test cases that test some of the dark corners of Amazon service framework
        /// history. It should only be implemented by clients.
        /// </exception>
        /// <exception cref="Amazon.RestJsonProtocol.Model.InvalidGreetingException">
        /// This error is thrown when an invalid greeting value is provided.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/GreetingWithErrors">REST API Reference for GreetingWithErrors Operation</seealso>
        public virtual GreetingWithErrorsResponse GreetingWithErrors(GreetingWithErrorsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GreetingWithErrorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GreetingWithErrorsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.GreetingWithErrorsRequest.OperationSchema;

            return Invoke<GreetingWithErrorsResponse>(request, options);
        }
#else
        internal virtual GreetingWithErrorsResponse GreetingWithErrors(GreetingWithErrorsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GreetingWithErrorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GreetingWithErrorsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.GreetingWithErrorsRequest.OperationSchema;

            return Invoke<GreetingWithErrorsResponse>(request, options);
        }
#endif

        /// <summary>
        /// This operation has four possible return values: 1. A successful response in the form
        /// of GreetingWithErrorsOutput 2. An InvalidGreeting error. 3. A BadRequest error. 4.
        /// A FooError. Implementations must be able to successfully take a response and properly
        /// (de)serialize successful and error responses based on the the presence of the
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GreetingWithErrors service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GreetingWithErrors service method, as returned by RestJsonProtocol.</returns>
        /// <exception cref="Amazon.RestJsonProtocol.Model.ComplexErrorException">
        /// This error is thrown when a request is invalid.
        /// </exception>
        /// <exception cref="Amazon.RestJsonProtocol.Model.FooErrorException">
        /// This error has test cases that test some of the dark corners of Amazon service framework
        /// history. It should only be implemented by clients.
        /// </exception>
        /// <exception cref="Amazon.RestJsonProtocol.Model.InvalidGreetingException">
        /// This error is thrown when an invalid greeting value is provided.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/GreetingWithErrors">REST API Reference for GreetingWithErrors Operation</seealso>
        public virtual Task<GreetingWithErrorsResponse> GreetingWithErrorsAsync(GreetingWithErrorsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GreetingWithErrorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GreetingWithErrorsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.GreetingWithErrorsRequest.OperationSchema;

            return InvokeAsync<GreetingWithErrorsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HostWithPathOperation service method.</param>
        /// <returns>The response from the HostWithPathOperation service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HostWithPathOperation">REST API Reference for HostWithPathOperation Operation</seealso>
        public virtual HostWithPathOperationResponse HostWithPathOperation(HostWithPathOperationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HostWithPathOperationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HostWithPathOperationResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HostWithPathOperationRequest.OperationSchema;

            return Invoke<HostWithPathOperationResponse>(request, options);
        }
#else
        internal virtual HostWithPathOperationResponse HostWithPathOperation(HostWithPathOperationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HostWithPathOperationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HostWithPathOperationResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HostWithPathOperationRequest.OperationSchema;

            return Invoke<HostWithPathOperationResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HostWithPathOperation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HostWithPathOperation service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HostWithPathOperation">REST API Reference for HostWithPathOperation Operation</seealso>
        public virtual Task<HostWithPathOperationResponse> HostWithPathOperationAsync(HostWithPathOperationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HostWithPathOperationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HostWithPathOperationResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HostWithPathOperationRequest.OperationSchema;

            return InvokeAsync<HostWithPathOperationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example tests httpChecksumRequired trait
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpChecksumRequired service method.</param>
        /// <returns>The response from the HttpChecksumRequired service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpChecksumRequired">REST API Reference for HttpChecksumRequired Operation</seealso>
        public virtual HttpChecksumRequiredResponse HttpChecksumRequired(HttpChecksumRequiredRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpChecksumRequiredRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpChecksumRequiredResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpChecksumRequiredRequest.OperationSchema;

            return Invoke<HttpChecksumRequiredResponse>(request, options);
        }
#else
        internal virtual HttpChecksumRequiredResponse HttpChecksumRequired(HttpChecksumRequiredRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpChecksumRequiredRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpChecksumRequiredResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpChecksumRequiredRequest.OperationSchema;

            return Invoke<HttpChecksumRequiredResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example tests httpChecksumRequired trait
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpChecksumRequired service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpChecksumRequired service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpChecksumRequired">REST API Reference for HttpChecksumRequired Operation</seealso>
        public virtual Task<HttpChecksumRequiredResponse> HttpChecksumRequiredAsync(HttpChecksumRequiredRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpChecksumRequiredRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpChecksumRequiredResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpChecksumRequiredRequest.OperationSchema;

            return InvokeAsync<HttpChecksumRequiredResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Clients that perform this test extract all headers from the response.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpEmptyPrefixHeaders service method.</param>
        /// <returns>The response from the HttpEmptyPrefixHeaders service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpEmptyPrefixHeaders">REST API Reference for HttpEmptyPrefixHeaders Operation</seealso>
        public virtual HttpEmptyPrefixHeadersResponse HttpEmptyPrefixHeaders(HttpEmptyPrefixHeadersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpEmptyPrefixHeadersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpEmptyPrefixHeadersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpEmptyPrefixHeadersRequest.OperationSchema;

            return Invoke<HttpEmptyPrefixHeadersResponse>(request, options);
        }
#else
        internal virtual HttpEmptyPrefixHeadersResponse HttpEmptyPrefixHeaders(HttpEmptyPrefixHeadersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpEmptyPrefixHeadersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpEmptyPrefixHeadersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpEmptyPrefixHeadersRequest.OperationSchema;

            return Invoke<HttpEmptyPrefixHeadersResponse>(request, options);
        }
#endif

        /// <summary>
        /// Clients that perform this test extract all headers from the response.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpEmptyPrefixHeaders service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpEmptyPrefixHeaders service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpEmptyPrefixHeaders">REST API Reference for HttpEmptyPrefixHeaders Operation</seealso>
        public virtual Task<HttpEmptyPrefixHeadersResponse> HttpEmptyPrefixHeadersAsync(HttpEmptyPrefixHeadersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpEmptyPrefixHeadersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpEmptyPrefixHeadersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpEmptyPrefixHeadersRequest.OperationSchema;

            return InvokeAsync<HttpEmptyPrefixHeadersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpEnumPayload service method.</param>
        /// <returns>The response from the HttpEnumPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpEnumPayload">REST API Reference for HttpEnumPayload Operation</seealso>
        public virtual HttpEnumPayloadResponse HttpEnumPayload(HttpEnumPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpEnumPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpEnumPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpEnumPayloadRequest.OperationSchema;

            return Invoke<HttpEnumPayloadResponse>(request, options);
        }
#else
        internal virtual HttpEnumPayloadResponse HttpEnumPayload(HttpEnumPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpEnumPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpEnumPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpEnumPayloadRequest.OperationSchema;

            return Invoke<HttpEnumPayloadResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpEnumPayload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpEnumPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpEnumPayload">REST API Reference for HttpEnumPayload Operation</seealso>
        public virtual Task<HttpEnumPayloadResponse> HttpEnumPayloadAsync(HttpEnumPayloadRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpEnumPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpEnumPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpEnumPayloadRequest.OperationSchema;

            return InvokeAsync<HttpEnumPayloadResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example serializes a blob shape in the payload. In this example, no JSON document
        /// is synthesized because the payload is not a structure or a union type.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpPayloadTraits service method.</param>
        /// <returns>The response from the HttpPayloadTraits service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpPayloadTraits">REST API Reference for HttpPayloadTraits Operation</seealso>
        public virtual HttpPayloadTraitsResponse HttpPayloadTraits(HttpPayloadTraitsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPayloadTraitsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPayloadTraitsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPayloadTraitsRequest.OperationSchema;

            return Invoke<HttpPayloadTraitsResponse>(request, options);
        }
#else
        internal virtual HttpPayloadTraitsResponse HttpPayloadTraits(HttpPayloadTraitsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPayloadTraitsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPayloadTraitsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPayloadTraitsRequest.OperationSchema;

            return Invoke<HttpPayloadTraitsResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example serializes a blob shape in the payload. In this example, no JSON document
        /// is synthesized because the payload is not a structure or a union type.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpPayloadTraits service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpPayloadTraits service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpPayloadTraits">REST API Reference for HttpPayloadTraits Operation</seealso>
        public virtual Task<HttpPayloadTraitsResponse> HttpPayloadTraitsAsync(HttpPayloadTraitsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPayloadTraitsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPayloadTraitsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPayloadTraitsRequest.OperationSchema;

            return InvokeAsync<HttpPayloadTraitsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example serializes a structure in the payload. Note that serializing a structure
        /// changes the wrapper element name to match the targeted structure.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpPayloadWithStructure service method.</param>
        /// <returns>The response from the HttpPayloadWithStructure service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpPayloadWithStructure">REST API Reference for HttpPayloadWithStructure Operation</seealso>
        public virtual HttpPayloadWithStructureResponse HttpPayloadWithStructure(HttpPayloadWithStructureRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPayloadWithStructureRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPayloadWithStructureResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPayloadWithStructureRequest.OperationSchema;

            return Invoke<HttpPayloadWithStructureResponse>(request, options);
        }
#else
        internal virtual HttpPayloadWithStructureResponse HttpPayloadWithStructure(HttpPayloadWithStructureRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPayloadWithStructureRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPayloadWithStructureResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPayloadWithStructureRequest.OperationSchema;

            return Invoke<HttpPayloadWithStructureResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example serializes a structure in the payload. Note that serializing a structure
        /// changes the wrapper element name to match the targeted structure.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpPayloadWithStructure service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpPayloadWithStructure service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpPayloadWithStructure">REST API Reference for HttpPayloadWithStructure Operation</seealso>
        public virtual Task<HttpPayloadWithStructureResponse> HttpPayloadWithStructureAsync(HttpPayloadWithStructureRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPayloadWithStructureRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPayloadWithStructureResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPayloadWithStructureRequest.OperationSchema;

            return InvokeAsync<HttpPayloadWithStructureResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example serializes a union in the payload.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpPayloadWithUnion service method.</param>
        /// <returns>The response from the HttpPayloadWithUnion service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpPayloadWithUnion">REST API Reference for HttpPayloadWithUnion Operation</seealso>
        public virtual HttpPayloadWithUnionResponse HttpPayloadWithUnion(HttpPayloadWithUnionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPayloadWithUnionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPayloadWithUnionResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPayloadWithUnionRequest.OperationSchema;

            return Invoke<HttpPayloadWithUnionResponse>(request, options);
        }
#else
        internal virtual HttpPayloadWithUnionResponse HttpPayloadWithUnion(HttpPayloadWithUnionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPayloadWithUnionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPayloadWithUnionResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPayloadWithUnionRequest.OperationSchema;

            return Invoke<HttpPayloadWithUnionResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example serializes a union in the payload.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpPayloadWithUnion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpPayloadWithUnion service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpPayloadWithUnion">REST API Reference for HttpPayloadWithUnion Operation</seealso>
        public virtual Task<HttpPayloadWithUnionResponse> HttpPayloadWithUnionAsync(HttpPayloadWithUnionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPayloadWithUnionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPayloadWithUnionResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPayloadWithUnionRequest.OperationSchema;

            return InvokeAsync<HttpPayloadWithUnionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This examples adds headers to the input of a request and response by prefix.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpPrefixHeaders service method.</param>
        /// <returns>The response from the HttpPrefixHeaders service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpPrefixHeaders">REST API Reference for HttpPrefixHeaders Operation</seealso>
        public virtual HttpPrefixHeadersResponse HttpPrefixHeaders(HttpPrefixHeadersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPrefixHeadersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPrefixHeadersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPrefixHeadersRequest.OperationSchema;

            return Invoke<HttpPrefixHeadersResponse>(request, options);
        }
#else
        internal virtual HttpPrefixHeadersResponse HttpPrefixHeaders(HttpPrefixHeadersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPrefixHeadersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPrefixHeadersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPrefixHeadersRequest.OperationSchema;

            return Invoke<HttpPrefixHeadersResponse>(request, options);
        }
#endif

        /// <summary>
        /// This examples adds headers to the input of a request and response by prefix.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpPrefixHeaders service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpPrefixHeaders service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpPrefixHeaders">REST API Reference for HttpPrefixHeaders Operation</seealso>
        public virtual Task<HttpPrefixHeadersResponse> HttpPrefixHeadersAsync(HttpPrefixHeadersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPrefixHeadersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPrefixHeadersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPrefixHeadersRequest.OperationSchema;

            return InvokeAsync<HttpPrefixHeadersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Clients that perform this test extract all headers from the response.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpPrefixHeadersInResponse service method.</param>
        /// <returns>The response from the HttpPrefixHeadersInResponse service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpPrefixHeadersInResponse">REST API Reference for HttpPrefixHeadersInResponse Operation</seealso>
        public virtual HttpPrefixHeadersInResponseResponse HttpPrefixHeadersInResponse(HttpPrefixHeadersInResponseRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPrefixHeadersInResponseRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPrefixHeadersInResponseResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPrefixHeadersInResponseRequest.OperationSchema;

            return Invoke<HttpPrefixHeadersInResponseResponse>(request, options);
        }
#else
        internal virtual HttpPrefixHeadersInResponseResponse HttpPrefixHeadersInResponse(HttpPrefixHeadersInResponseRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPrefixHeadersInResponseRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPrefixHeadersInResponseResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPrefixHeadersInResponseRequest.OperationSchema;

            return Invoke<HttpPrefixHeadersInResponseResponse>(request, options);
        }
#endif

        /// <summary>
        /// Clients that perform this test extract all headers from the response.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpPrefixHeadersInResponse service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpPrefixHeadersInResponse service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpPrefixHeadersInResponse">REST API Reference for HttpPrefixHeadersInResponse Operation</seealso>
        public virtual Task<HttpPrefixHeadersInResponseResponse> HttpPrefixHeadersInResponseAsync(HttpPrefixHeadersInResponseRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpPrefixHeadersInResponseRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpPrefixHeadersInResponseResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpPrefixHeadersInResponseRequest.OperationSchema;

            return InvokeAsync<HttpPrefixHeadersInResponseResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example tests httpQueryParams when no other query parameters exist.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpQueryParamsOnlyOperation service method.</param>
        /// <returns>The response from the HttpQueryParamsOnlyOperation service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpQueryParamsOnlyOperation">REST API Reference for HttpQueryParamsOnlyOperation Operation</seealso>
        public virtual HttpQueryParamsOnlyOperationResponse HttpQueryParamsOnlyOperation(HttpQueryParamsOnlyOperationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpQueryParamsOnlyOperationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpQueryParamsOnlyOperationResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpQueryParamsOnlyOperationRequest.OperationSchema;

            return Invoke<HttpQueryParamsOnlyOperationResponse>(request, options);
        }
#else
        internal virtual HttpQueryParamsOnlyOperationResponse HttpQueryParamsOnlyOperation(HttpQueryParamsOnlyOperationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpQueryParamsOnlyOperationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpQueryParamsOnlyOperationResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpQueryParamsOnlyOperationRequest.OperationSchema;

            return Invoke<HttpQueryParamsOnlyOperationResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example tests httpQueryParams when no other query parameters exist.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpQueryParamsOnlyOperation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpQueryParamsOnlyOperation service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpQueryParamsOnlyOperation">REST API Reference for HttpQueryParamsOnlyOperation Operation</seealso>
        public virtual Task<HttpQueryParamsOnlyOperationResponse> HttpQueryParamsOnlyOperationAsync(HttpQueryParamsOnlyOperationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpQueryParamsOnlyOperationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpQueryParamsOnlyOperationResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpQueryParamsOnlyOperationRequest.OperationSchema;

            return InvokeAsync<HttpQueryParamsOnlyOperationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpRequestWithFloatLabels service method.</param>
        /// <returns>The response from the HttpRequestWithFloatLabels service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpRequestWithFloatLabels">REST API Reference for HttpRequestWithFloatLabels Operation</seealso>
        public virtual HttpRequestWithFloatLabelsResponse HttpRequestWithFloatLabels(HttpRequestWithFloatLabelsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithFloatLabelsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithFloatLabelsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithFloatLabelsRequest.OperationSchema;

            return Invoke<HttpRequestWithFloatLabelsResponse>(request, options);
        }
#else
        internal virtual HttpRequestWithFloatLabelsResponse HttpRequestWithFloatLabels(HttpRequestWithFloatLabelsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithFloatLabelsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithFloatLabelsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithFloatLabelsRequest.OperationSchema;

            return Invoke<HttpRequestWithFloatLabelsResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpRequestWithFloatLabels service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpRequestWithFloatLabels service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpRequestWithFloatLabels">REST API Reference for HttpRequestWithFloatLabels Operation</seealso>
        public virtual Task<HttpRequestWithFloatLabelsResponse> HttpRequestWithFloatLabelsAsync(HttpRequestWithFloatLabelsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithFloatLabelsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithFloatLabelsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithFloatLabelsRequest.OperationSchema;

            return InvokeAsync<HttpRequestWithFloatLabelsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpRequestWithGreedyLabelInPath service method.</param>
        /// <returns>The response from the HttpRequestWithGreedyLabelInPath service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpRequestWithGreedyLabelInPath">REST API Reference for HttpRequestWithGreedyLabelInPath Operation</seealso>
        public virtual HttpRequestWithGreedyLabelInPathResponse HttpRequestWithGreedyLabelInPath(HttpRequestWithGreedyLabelInPathRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithGreedyLabelInPathRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithGreedyLabelInPathResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithGreedyLabelInPathRequest.OperationSchema;

            return Invoke<HttpRequestWithGreedyLabelInPathResponse>(request, options);
        }
#else
        internal virtual HttpRequestWithGreedyLabelInPathResponse HttpRequestWithGreedyLabelInPath(HttpRequestWithGreedyLabelInPathRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithGreedyLabelInPathRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithGreedyLabelInPathResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithGreedyLabelInPathRequest.OperationSchema;

            return Invoke<HttpRequestWithGreedyLabelInPathResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpRequestWithGreedyLabelInPath service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpRequestWithGreedyLabelInPath service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpRequestWithGreedyLabelInPath">REST API Reference for HttpRequestWithGreedyLabelInPath Operation</seealso>
        public virtual Task<HttpRequestWithGreedyLabelInPathResponse> HttpRequestWithGreedyLabelInPathAsync(HttpRequestWithGreedyLabelInPathRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithGreedyLabelInPathRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithGreedyLabelInPathResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithGreedyLabelInPathRequest.OperationSchema;

            return InvokeAsync<HttpRequestWithGreedyLabelInPathResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// The example tests how requests are serialized when there's no input payload but there
        /// are HTTP labels.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpRequestWithLabels service method.</param>
        /// <returns>The response from the HttpRequestWithLabels service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpRequestWithLabels">REST API Reference for HttpRequestWithLabels Operation</seealso>
        public virtual HttpRequestWithLabelsResponse HttpRequestWithLabels(HttpRequestWithLabelsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithLabelsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithLabelsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithLabelsRequest.OperationSchema;

            return Invoke<HttpRequestWithLabelsResponse>(request, options);
        }
#else
        internal virtual HttpRequestWithLabelsResponse HttpRequestWithLabels(HttpRequestWithLabelsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithLabelsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithLabelsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithLabelsRequest.OperationSchema;

            return Invoke<HttpRequestWithLabelsResponse>(request, options);
        }
#endif

        /// <summary>
        /// The example tests how requests are serialized when there's no input payload but there
        /// are HTTP labels.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpRequestWithLabels service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpRequestWithLabels service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpRequestWithLabels">REST API Reference for HttpRequestWithLabels Operation</seealso>
        public virtual Task<HttpRequestWithLabelsResponse> HttpRequestWithLabelsAsync(HttpRequestWithLabelsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithLabelsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithLabelsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithLabelsRequest.OperationSchema;

            return InvokeAsync<HttpRequestWithLabelsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// The example tests how requests serialize different timestamp formats in the URI path.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpRequestWithLabelsAndTimestampFormat service method.</param>
        /// <returns>The response from the HttpRequestWithLabelsAndTimestampFormat service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpRequestWithLabelsAndTimestampFormat">REST API Reference for HttpRequestWithLabelsAndTimestampFormat Operation</seealso>
        public virtual HttpRequestWithLabelsAndTimestampFormatResponse HttpRequestWithLabelsAndTimestampFormat(HttpRequestWithLabelsAndTimestampFormatRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithLabelsAndTimestampFormatRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithLabelsAndTimestampFormatResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithLabelsAndTimestampFormatRequest.OperationSchema;

            return Invoke<HttpRequestWithLabelsAndTimestampFormatResponse>(request, options);
        }
#else
        internal virtual HttpRequestWithLabelsAndTimestampFormatResponse HttpRequestWithLabelsAndTimestampFormat(HttpRequestWithLabelsAndTimestampFormatRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithLabelsAndTimestampFormatRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithLabelsAndTimestampFormatResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithLabelsAndTimestampFormatRequest.OperationSchema;

            return Invoke<HttpRequestWithLabelsAndTimestampFormatResponse>(request, options);
        }
#endif

        /// <summary>
        /// The example tests how requests serialize different timestamp formats in the URI path.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpRequestWithLabelsAndTimestampFormat service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpRequestWithLabelsAndTimestampFormat service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpRequestWithLabelsAndTimestampFormat">REST API Reference for HttpRequestWithLabelsAndTimestampFormat Operation</seealso>
        public virtual Task<HttpRequestWithLabelsAndTimestampFormatResponse> HttpRequestWithLabelsAndTimestampFormatAsync(HttpRequestWithLabelsAndTimestampFormatRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithLabelsAndTimestampFormatRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithLabelsAndTimestampFormatResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithLabelsAndTimestampFormatRequest.OperationSchema;

            return InvokeAsync<HttpRequestWithLabelsAndTimestampFormatResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpRequestWithRegexLiteral service method.</param>
        /// <returns>The response from the HttpRequestWithRegexLiteral service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpRequestWithRegexLiteral">REST API Reference for HttpRequestWithRegexLiteral Operation</seealso>
        public virtual HttpRequestWithRegexLiteralResponse HttpRequestWithRegexLiteral(HttpRequestWithRegexLiteralRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithRegexLiteralRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithRegexLiteralResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithRegexLiteralRequest.OperationSchema;

            return Invoke<HttpRequestWithRegexLiteralResponse>(request, options);
        }
#else
        internal virtual HttpRequestWithRegexLiteralResponse HttpRequestWithRegexLiteral(HttpRequestWithRegexLiteralRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithRegexLiteralRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithRegexLiteralResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithRegexLiteralRequest.OperationSchema;

            return Invoke<HttpRequestWithRegexLiteralResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpRequestWithRegexLiteral service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpRequestWithRegexLiteral service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpRequestWithRegexLiteral">REST API Reference for HttpRequestWithRegexLiteral Operation</seealso>
        public virtual Task<HttpRequestWithRegexLiteralResponse> HttpRequestWithRegexLiteralAsync(HttpRequestWithRegexLiteralRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpRequestWithRegexLiteralRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpRequestWithRegexLiteralResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpRequestWithRegexLiteralRequest.OperationSchema;

            return InvokeAsync<HttpRequestWithRegexLiteralResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpResponseCode service method.</param>
        /// <returns>The response from the HttpResponseCode service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpResponseCode">REST API Reference for HttpResponseCode Operation</seealso>
        public virtual HttpResponseCodeResponse HttpResponseCode(HttpResponseCodeRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpResponseCodeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpResponseCodeResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpResponseCodeRequest.OperationSchema;

            return Invoke<HttpResponseCodeResponse>(request, options);
        }
#else
        internal virtual HttpResponseCodeResponse HttpResponseCode(HttpResponseCodeRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpResponseCodeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpResponseCodeResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpResponseCodeRequest.OperationSchema;

            return Invoke<HttpResponseCodeResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpResponseCode service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpResponseCode service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpResponseCode">REST API Reference for HttpResponseCode Operation</seealso>
        public virtual Task<HttpResponseCodeResponse> HttpResponseCodeAsync(HttpResponseCodeRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpResponseCodeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpResponseCodeResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpResponseCodeRequest.OperationSchema;

            return InvokeAsync<HttpResponseCodeResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpStringPayload service method.</param>
        /// <returns>The response from the HttpStringPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpStringPayload">REST API Reference for HttpStringPayload Operation</seealso>
        public virtual HttpStringPayloadResponse HttpStringPayload(HttpStringPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpStringPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpStringPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpStringPayloadRequest.OperationSchema;

            return Invoke<HttpStringPayloadResponse>(request, options);
        }
#else
        internal virtual HttpStringPayloadResponse HttpStringPayload(HttpStringPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpStringPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpStringPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpStringPayloadRequest.OperationSchema;

            return Invoke<HttpStringPayloadResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HttpStringPayload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HttpStringPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/HttpStringPayload">REST API Reference for HttpStringPayload Operation</seealso>
        public virtual Task<HttpStringPayloadResponse> HttpStringPayloadAsync(HttpStringPayloadRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HttpStringPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HttpStringPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.HttpStringPayloadRequest.OperationSchema;

            return InvokeAsync<HttpStringPayloadResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example ensures that query string bound request parameters are serialized in
        /// the body of responses if the structure is used in both the request and response.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the IgnoreQueryParamsInResponse service method.</param>
        /// <returns>The response from the IgnoreQueryParamsInResponse service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/IgnoreQueryParamsInResponse">REST API Reference for IgnoreQueryParamsInResponse Operation</seealso>
        public virtual IgnoreQueryParamsInResponseResponse IgnoreQueryParamsInResponse(IgnoreQueryParamsInResponseRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = IgnoreQueryParamsInResponseRequestMarshaller.Instance;
            options.ResponseUnmarshaller = IgnoreQueryParamsInResponseResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.IgnoreQueryParamsInResponseRequest.OperationSchema;

            return Invoke<IgnoreQueryParamsInResponseResponse>(request, options);
        }
#else
        internal virtual IgnoreQueryParamsInResponseResponse IgnoreQueryParamsInResponse(IgnoreQueryParamsInResponseRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = IgnoreQueryParamsInResponseRequestMarshaller.Instance;
            options.ResponseUnmarshaller = IgnoreQueryParamsInResponseResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.IgnoreQueryParamsInResponseRequest.OperationSchema;

            return Invoke<IgnoreQueryParamsInResponseResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example ensures that query string bound request parameters are serialized in
        /// the body of responses if the structure is used in both the request and response.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the IgnoreQueryParamsInResponse service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the IgnoreQueryParamsInResponse service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/IgnoreQueryParamsInResponse">REST API Reference for IgnoreQueryParamsInResponse Operation</seealso>
        public virtual Task<IgnoreQueryParamsInResponseResponse> IgnoreQueryParamsInResponseAsync(IgnoreQueryParamsInResponseRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = IgnoreQueryParamsInResponseRequestMarshaller.Instance;
            options.ResponseUnmarshaller = IgnoreQueryParamsInResponseResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.IgnoreQueryParamsInResponseRequest.OperationSchema;

            return InvokeAsync<IgnoreQueryParamsInResponseResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// The example tests how requests and responses are serialized when there is no input
        /// or output payload but there are HTTP header bindings.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the InputAndOutputWithHeaders service method.</param>
        /// <returns>The response from the InputAndOutputWithHeaders service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/InputAndOutputWithHeaders">REST API Reference for InputAndOutputWithHeaders Operation</seealso>
        public virtual InputAndOutputWithHeadersResponse InputAndOutputWithHeaders(InputAndOutputWithHeadersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = InputAndOutputWithHeadersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = InputAndOutputWithHeadersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.InputAndOutputWithHeadersRequest.OperationSchema;

            return Invoke<InputAndOutputWithHeadersResponse>(request, options);
        }
#else
        internal virtual InputAndOutputWithHeadersResponse InputAndOutputWithHeaders(InputAndOutputWithHeadersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = InputAndOutputWithHeadersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = InputAndOutputWithHeadersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.InputAndOutputWithHeadersRequest.OperationSchema;

            return Invoke<InputAndOutputWithHeadersResponse>(request, options);
        }
#endif

        /// <summary>
        /// The example tests how requests and responses are serialized when there is no input
        /// or output payload but there are HTTP header bindings.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the InputAndOutputWithHeaders service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the InputAndOutputWithHeaders service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/InputAndOutputWithHeaders">REST API Reference for InputAndOutputWithHeaders Operation</seealso>
        public virtual Task<InputAndOutputWithHeadersResponse> InputAndOutputWithHeadersAsync(InputAndOutputWithHeadersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = InputAndOutputWithHeadersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = InputAndOutputWithHeadersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.InputAndOutputWithHeadersRequest.OperationSchema;

            return InvokeAsync<InputAndOutputWithHeadersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the InputStream service method.</param>
        /// <returns>The response from the InputStream service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/InputStream">REST API Reference for InputStream Operation</seealso>
        public virtual InputStreamResponse InputStream(InputStreamRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = InputStreamRequestMarshaller.Instance;
            options.ResponseUnmarshaller = InputStreamResponseUnmarshaller.Instance;

            return Invoke<InputStreamResponse>(request, options);
        }
#else
        internal virtual InputStreamResponse InputStream(InputStreamRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = InputStreamRequestMarshaller.Instance;
            options.ResponseUnmarshaller = InputStreamResponseUnmarshaller.Instance;

            return Invoke<InputStreamResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the InputStream service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the InputStream service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/InputStream">REST API Reference for InputStream Operation</seealso>
        public virtual Task<InputStreamResponse> InputStreamAsync(InputStreamRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = InputStreamRequestMarshaller.Instance;
            options.ResponseUnmarshaller = InputStreamResponseUnmarshaller.Instance;

            return InvokeAsync<InputStreamResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the InputStreamWithInitialRequest service method.</param>
        /// <returns>The response from the InputStreamWithInitialRequest service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/InputStreamWithInitialRequest">REST API Reference for InputStreamWithInitialRequest Operation</seealso>
        public virtual InputStreamWithInitialRequestResponse InputStreamWithInitialRequest(InputStreamWithInitialRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = InputStreamWithInitialRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = InputStreamWithInitialRequestResponseUnmarshaller.Instance;

            return Invoke<InputStreamWithInitialRequestResponse>(request, options);
        }
#else
        internal virtual InputStreamWithInitialRequestResponse InputStreamWithInitialRequest(InputStreamWithInitialRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = InputStreamWithInitialRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = InputStreamWithInitialRequestResponseUnmarshaller.Instance;

            return Invoke<InputStreamWithInitialRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the InputStreamWithInitialRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the InputStreamWithInitialRequest service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/InputStreamWithInitialRequest">REST API Reference for InputStreamWithInitialRequest Operation</seealso>
        public virtual Task<InputStreamWithInitialRequestResponse> InputStreamWithInitialRequestAsync(InputStreamWithInitialRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = InputStreamWithInitialRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = InputStreamWithInitialRequestResponseUnmarshaller.Instance;

            return InvokeAsync<InputStreamWithInitialRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Blobs are base64 encoded
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonBlobs service method.</param>
        /// <returns>The response from the JsonBlobs service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonBlobs">REST API Reference for JsonBlobs Operation</seealso>
        public virtual JsonBlobsResponse JsonBlobs(JsonBlobsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonBlobsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonBlobsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonBlobsRequest.OperationSchema;

            return Invoke<JsonBlobsResponse>(request, options);
        }
#else
        internal virtual JsonBlobsResponse JsonBlobs(JsonBlobsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonBlobsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonBlobsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonBlobsRequest.OperationSchema;

            return Invoke<JsonBlobsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Blobs are base64 encoded
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonBlobs service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the JsonBlobs service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonBlobs">REST API Reference for JsonBlobs Operation</seealso>
        public virtual Task<JsonBlobsResponse> JsonBlobsAsync(JsonBlobsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonBlobsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonBlobsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonBlobsRequest.OperationSchema;

            return InvokeAsync<JsonBlobsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example serializes enums as top level properties, in lists, sets, and maps.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonEnums service method.</param>
        /// <returns>The response from the JsonEnums service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonEnums">REST API Reference for JsonEnums Operation</seealso>
        public virtual JsonEnumsResponse JsonEnums(JsonEnumsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonEnumsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonEnumsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonEnumsRequest.OperationSchema;

            return Invoke<JsonEnumsResponse>(request, options);
        }
#else
        internal virtual JsonEnumsResponse JsonEnums(JsonEnumsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonEnumsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonEnumsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonEnumsRequest.OperationSchema;

            return Invoke<JsonEnumsResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example serializes enums as top level properties, in lists, sets, and maps.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonEnums service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the JsonEnums service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonEnums">REST API Reference for JsonEnums Operation</seealso>
        public virtual Task<JsonEnumsResponse> JsonEnumsAsync(JsonEnumsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonEnumsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonEnumsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonEnumsRequest.OperationSchema;

            return InvokeAsync<JsonEnumsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example serializes intEnums as top level properties, in lists, sets, and maps.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonIntEnums service method.</param>
        /// <returns>The response from the JsonIntEnums service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonIntEnums">REST API Reference for JsonIntEnums Operation</seealso>
        public virtual JsonIntEnumsResponse JsonIntEnums(JsonIntEnumsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonIntEnumsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonIntEnumsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonIntEnumsRequest.OperationSchema;

            return Invoke<JsonIntEnumsResponse>(request, options);
        }
#else
        internal virtual JsonIntEnumsResponse JsonIntEnums(JsonIntEnumsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonIntEnumsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonIntEnumsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonIntEnumsRequest.OperationSchema;

            return Invoke<JsonIntEnumsResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example serializes intEnums as top level properties, in lists, sets, and maps.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonIntEnums service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the JsonIntEnums service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonIntEnums">REST API Reference for JsonIntEnums Operation</seealso>
        public virtual Task<JsonIntEnumsResponse> JsonIntEnumsAsync(JsonIntEnumsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonIntEnumsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonIntEnumsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonIntEnumsRequest.OperationSchema;

            return InvokeAsync<JsonIntEnumsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This test case serializes JSON lists for the following cases for both input and output:
        /// 1. Normal JSON lists. 2. Normal JSON sets. 3. JSON lists of lists. 4. Lists of structures.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonLists service method.</param>
        /// <returns>The response from the JsonLists service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonLists">REST API Reference for JsonLists Operation</seealso>
        public virtual JsonListsResponse JsonLists(JsonListsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonListsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonListsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonListsRequest.OperationSchema;

            return Invoke<JsonListsResponse>(request, options);
        }
#else
        internal virtual JsonListsResponse JsonLists(JsonListsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonListsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonListsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonListsRequest.OperationSchema;

            return Invoke<JsonListsResponse>(request, options);
        }
#endif

        /// <summary>
        /// This test case serializes JSON lists for the following cases for both input and output:
        /// 1. Normal JSON lists. 2. Normal JSON sets. 3. JSON lists of lists. 4. Lists of structures.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonLists service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the JsonLists service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonLists">REST API Reference for JsonLists Operation</seealso>
        public virtual Task<JsonListsResponse> JsonListsAsync(JsonListsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonListsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonListsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonListsRequest.OperationSchema;

            return InvokeAsync<JsonListsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// The example tests basic map serialization.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonMaps service method.</param>
        /// <returns>The response from the JsonMaps service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonMaps">REST API Reference for JsonMaps Operation</seealso>
        public virtual JsonMapsResponse JsonMaps(JsonMapsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonMapsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonMapsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonMapsRequest.OperationSchema;

            return Invoke<JsonMapsResponse>(request, options);
        }
#else
        internal virtual JsonMapsResponse JsonMaps(JsonMapsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonMapsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonMapsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonMapsRequest.OperationSchema;

            return Invoke<JsonMapsResponse>(request, options);
        }
#endif

        /// <summary>
        /// The example tests basic map serialization.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonMaps service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the JsonMaps service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonMaps">REST API Reference for JsonMaps Operation</seealso>
        public virtual Task<JsonMapsResponse> JsonMapsAsync(JsonMapsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonMapsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonMapsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonMapsRequest.OperationSchema;

            return InvokeAsync<JsonMapsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This tests how timestamps are serialized, including using the default format of date-time
        /// and various @timestampFormat trait values.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonTimestamps service method.</param>
        /// <returns>The response from the JsonTimestamps service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonTimestamps">REST API Reference for JsonTimestamps Operation</seealso>
        public virtual JsonTimestampsResponse JsonTimestamps(JsonTimestampsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonTimestampsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonTimestampsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonTimestampsRequest.OperationSchema;

            return Invoke<JsonTimestampsResponse>(request, options);
        }
#else
        internal virtual JsonTimestampsResponse JsonTimestamps(JsonTimestampsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonTimestampsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonTimestampsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonTimestampsRequest.OperationSchema;

            return Invoke<JsonTimestampsResponse>(request, options);
        }
#endif

        /// <summary>
        /// This tests how timestamps are serialized, including using the default format of date-time
        /// and various @timestampFormat trait values.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonTimestamps service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the JsonTimestamps service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonTimestamps">REST API Reference for JsonTimestamps Operation</seealso>
        public virtual Task<JsonTimestampsResponse> JsonTimestampsAsync(JsonTimestampsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonTimestampsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonTimestampsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonTimestampsRequest.OperationSchema;

            return InvokeAsync<JsonTimestampsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This operation uses unions for inputs and outputs.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonUnions service method.</param>
        /// <returns>The response from the JsonUnions service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonUnions">REST API Reference for JsonUnions Operation</seealso>
        public virtual JsonUnionsResponse JsonUnions(JsonUnionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonUnionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonUnionsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonUnionsRequest.OperationSchema;

            return Invoke<JsonUnionsResponse>(request, options);
        }
#else
        internal virtual JsonUnionsResponse JsonUnions(JsonUnionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonUnionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonUnionsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonUnionsRequest.OperationSchema;

            return Invoke<JsonUnionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// This operation uses unions for inputs and outputs.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the JsonUnions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the JsonUnions service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/JsonUnions">REST API Reference for JsonUnions Operation</seealso>
        public virtual Task<JsonUnionsResponse> JsonUnionsAsync(JsonUnionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = JsonUnionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = JsonUnionsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.JsonUnionsRequest.OperationSchema;

            return InvokeAsync<JsonUnionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example ensures that mediaType strings are base64 encoded in headers.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the MediaTypeHeader service method.</param>
        /// <returns>The response from the MediaTypeHeader service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/MediaTypeHeader">REST API Reference for MediaTypeHeader Operation</seealso>
        public virtual MediaTypeHeaderResponse MediaTypeHeader(MediaTypeHeaderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = MediaTypeHeaderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = MediaTypeHeaderResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.MediaTypeHeaderRequest.OperationSchema;

            return Invoke<MediaTypeHeaderResponse>(request, options);
        }
#else
        internal virtual MediaTypeHeaderResponse MediaTypeHeader(MediaTypeHeaderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = MediaTypeHeaderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = MediaTypeHeaderResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.MediaTypeHeaderRequest.OperationSchema;

            return Invoke<MediaTypeHeaderResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example ensures that mediaType strings are base64 encoded in headers.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the MediaTypeHeader service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the MediaTypeHeader service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/MediaTypeHeader">REST API Reference for MediaTypeHeader Operation</seealso>
        public virtual Task<MediaTypeHeaderResponse> MediaTypeHeaderAsync(MediaTypeHeaderRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = MediaTypeHeaderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = MediaTypeHeaderResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.MediaTypeHeaderRequest.OperationSchema;

            return InvokeAsync<MediaTypeHeaderResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// The example tests how requests and responses are serialized when there's no request
        /// or response payload because the operation has no input or output. While this should
        /// be rare, code generators must support this.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the NoInputAndNoOutput service method.</param>
        /// <returns>The response from the NoInputAndNoOutput service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/NoInputAndNoOutput">REST API Reference for NoInputAndNoOutput Operation</seealso>
        public virtual NoInputAndNoOutputResponse NoInputAndNoOutput(NoInputAndNoOutputRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = NoInputAndNoOutputRequestMarshaller.Instance;
            options.ResponseUnmarshaller = NoInputAndNoOutputResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.NoInputAndNoOutputRequest.OperationSchema;

            return Invoke<NoInputAndNoOutputResponse>(request, options);
        }
#else
        internal virtual NoInputAndNoOutputResponse NoInputAndNoOutput(NoInputAndNoOutputRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = NoInputAndNoOutputRequestMarshaller.Instance;
            options.ResponseUnmarshaller = NoInputAndNoOutputResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.NoInputAndNoOutputRequest.OperationSchema;

            return Invoke<NoInputAndNoOutputResponse>(request, options);
        }
#endif

        /// <summary>
        /// The example tests how requests and responses are serialized when there's no request
        /// or response payload because the operation has no input or output. While this should
        /// be rare, code generators must support this.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the NoInputAndNoOutput service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the NoInputAndNoOutput service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/NoInputAndNoOutput">REST API Reference for NoInputAndNoOutput Operation</seealso>
        public virtual Task<NoInputAndNoOutputResponse> NoInputAndNoOutputAsync(NoInputAndNoOutputRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = NoInputAndNoOutputRequestMarshaller.Instance;
            options.ResponseUnmarshaller = NoInputAndNoOutputResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.NoInputAndNoOutputRequest.OperationSchema;

            return InvokeAsync<NoInputAndNoOutputResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// The example tests how requests and responses are serialized when there's no request
        /// or response payload because the operation has no input and the output is empty. While
        /// this should be rare, code generators must support this.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the NoInputAndOutput service method.</param>
        /// <returns>The response from the NoInputAndOutput service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/NoInputAndOutput">REST API Reference for NoInputAndOutput Operation</seealso>
        public virtual NoInputAndOutputResponse NoInputAndOutput(NoInputAndOutputRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = NoInputAndOutputRequestMarshaller.Instance;
            options.ResponseUnmarshaller = NoInputAndOutputResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.NoInputAndOutputRequest.OperationSchema;

            return Invoke<NoInputAndOutputResponse>(request, options);
        }
#else
        internal virtual NoInputAndOutputResponse NoInputAndOutput(NoInputAndOutputRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = NoInputAndOutputRequestMarshaller.Instance;
            options.ResponseUnmarshaller = NoInputAndOutputResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.NoInputAndOutputRequest.OperationSchema;

            return Invoke<NoInputAndOutputResponse>(request, options);
        }
#endif

        /// <summary>
        /// The example tests how requests and responses are serialized when there's no request
        /// or response payload because the operation has no input and the output is empty. While
        /// this should be rare, code generators must support this.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the NoInputAndOutput service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the NoInputAndOutput service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/NoInputAndOutput">REST API Reference for NoInputAndOutput Operation</seealso>
        public virtual Task<NoInputAndOutputResponse> NoInputAndOutputAsync(NoInputAndOutputRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = NoInputAndOutputRequestMarshaller.Instance;
            options.ResponseUnmarshaller = NoInputAndOutputResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.NoInputAndOutputRequest.OperationSchema;

            return InvokeAsync<NoInputAndOutputResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Null headers are not sent over the wire, empty headers are serialized to ""
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the NullAndEmptyHeadersClient service method.</param>
        /// <returns>The response from the NullAndEmptyHeadersClient service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/NullAndEmptyHeadersClient">REST API Reference for NullAndEmptyHeadersClient Operation</seealso>
        public virtual NullAndEmptyHeadersClientResponse NullAndEmptyHeadersClient(NullAndEmptyHeadersClientRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = NullAndEmptyHeadersClientRequestMarshaller.Instance;
            options.ResponseUnmarshaller = NullAndEmptyHeadersClientResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.NullAndEmptyHeadersClientRequest.OperationSchema;

            return Invoke<NullAndEmptyHeadersClientResponse>(request, options);
        }
#else
        internal virtual NullAndEmptyHeadersClientResponse NullAndEmptyHeadersClient(NullAndEmptyHeadersClientRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = NullAndEmptyHeadersClientRequestMarshaller.Instance;
            options.ResponseUnmarshaller = NullAndEmptyHeadersClientResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.NullAndEmptyHeadersClientRequest.OperationSchema;

            return Invoke<NullAndEmptyHeadersClientResponse>(request, options);
        }
#endif

        /// <summary>
        /// Null headers are not sent over the wire, empty headers are serialized to ""
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the NullAndEmptyHeadersClient service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the NullAndEmptyHeadersClient service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/NullAndEmptyHeadersClient">REST API Reference for NullAndEmptyHeadersClient Operation</seealso>
        public virtual Task<NullAndEmptyHeadersClientResponse> NullAndEmptyHeadersClientAsync(NullAndEmptyHeadersClientRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = NullAndEmptyHeadersClientRequestMarshaller.Instance;
            options.ResponseUnmarshaller = NullAndEmptyHeadersClientResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.NullAndEmptyHeadersClientRequest.OperationSchema;

            return InvokeAsync<NullAndEmptyHeadersClientResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Null headers are not sent over the wire, empty headers are serialized to ""
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the NullAndEmptyHeadersServer service method.</param>
        /// <returns>The response from the NullAndEmptyHeadersServer service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/NullAndEmptyHeadersServer">REST API Reference for NullAndEmptyHeadersServer Operation</seealso>
        public virtual NullAndEmptyHeadersServerResponse NullAndEmptyHeadersServer(NullAndEmptyHeadersServerRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = NullAndEmptyHeadersServerRequestMarshaller.Instance;
            options.ResponseUnmarshaller = NullAndEmptyHeadersServerResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.NullAndEmptyHeadersServerRequest.OperationSchema;

            return Invoke<NullAndEmptyHeadersServerResponse>(request, options);
        }
#else
        internal virtual NullAndEmptyHeadersServerResponse NullAndEmptyHeadersServer(NullAndEmptyHeadersServerRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = NullAndEmptyHeadersServerRequestMarshaller.Instance;
            options.ResponseUnmarshaller = NullAndEmptyHeadersServerResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.NullAndEmptyHeadersServerRequest.OperationSchema;

            return Invoke<NullAndEmptyHeadersServerResponse>(request, options);
        }
#endif

        /// <summary>
        /// Null headers are not sent over the wire, empty headers are serialized to ""
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the NullAndEmptyHeadersServer service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the NullAndEmptyHeadersServer service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/NullAndEmptyHeadersServer">REST API Reference for NullAndEmptyHeadersServer Operation</seealso>
        public virtual Task<NullAndEmptyHeadersServerResponse> NullAndEmptyHeadersServerAsync(NullAndEmptyHeadersServerRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = NullAndEmptyHeadersServerRequestMarshaller.Instance;
            options.ResponseUnmarshaller = NullAndEmptyHeadersServerResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.NullAndEmptyHeadersServerRequest.OperationSchema;

            return InvokeAsync<NullAndEmptyHeadersServerResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Omits null, but serializes empty string value.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the OmitsNullSerializesEmptyString service method.</param>
        /// <returns>The response from the OmitsNullSerializesEmptyString service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/OmitsNullSerializesEmptyString">REST API Reference for OmitsNullSerializesEmptyString Operation</seealso>
        public virtual OmitsNullSerializesEmptyStringResponse OmitsNullSerializesEmptyString(OmitsNullSerializesEmptyStringRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = OmitsNullSerializesEmptyStringRequestMarshaller.Instance;
            options.ResponseUnmarshaller = OmitsNullSerializesEmptyStringResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.OmitsNullSerializesEmptyStringRequest.OperationSchema;

            return Invoke<OmitsNullSerializesEmptyStringResponse>(request, options);
        }
#else
        internal virtual OmitsNullSerializesEmptyStringResponse OmitsNullSerializesEmptyString(OmitsNullSerializesEmptyStringRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = OmitsNullSerializesEmptyStringRequestMarshaller.Instance;
            options.ResponseUnmarshaller = OmitsNullSerializesEmptyStringResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.OmitsNullSerializesEmptyStringRequest.OperationSchema;

            return Invoke<OmitsNullSerializesEmptyStringResponse>(request, options);
        }
#endif

        /// <summary>
        /// Omits null, but serializes empty string value.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the OmitsNullSerializesEmptyString service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the OmitsNullSerializesEmptyString service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/OmitsNullSerializesEmptyString">REST API Reference for OmitsNullSerializesEmptyString Operation</seealso>
        public virtual Task<OmitsNullSerializesEmptyStringResponse> OmitsNullSerializesEmptyStringAsync(OmitsNullSerializesEmptyStringRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = OmitsNullSerializesEmptyStringRequestMarshaller.Instance;
            options.ResponseUnmarshaller = OmitsNullSerializesEmptyStringResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.OmitsNullSerializesEmptyStringRequest.OperationSchema;

            return InvokeAsync<OmitsNullSerializesEmptyStringResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Omits serializing empty lists. Because empty strings are serilized as `Foo=`, empty
        /// lists cannot also be serialized as `Foo=` and instead must be omitted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the OmitsSerializingEmptyLists service method.</param>
        /// <returns>The response from the OmitsSerializingEmptyLists service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/OmitsSerializingEmptyLists">REST API Reference for OmitsSerializingEmptyLists Operation</seealso>
        public virtual OmitsSerializingEmptyListsResponse OmitsSerializingEmptyLists(OmitsSerializingEmptyListsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = OmitsSerializingEmptyListsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = OmitsSerializingEmptyListsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.OmitsSerializingEmptyListsRequest.OperationSchema;

            return Invoke<OmitsSerializingEmptyListsResponse>(request, options);
        }
#else
        internal virtual OmitsSerializingEmptyListsResponse OmitsSerializingEmptyLists(OmitsSerializingEmptyListsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = OmitsSerializingEmptyListsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = OmitsSerializingEmptyListsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.OmitsSerializingEmptyListsRequest.OperationSchema;

            return Invoke<OmitsSerializingEmptyListsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Omits serializing empty lists. Because empty strings are serilized as `Foo=`, empty
        /// lists cannot also be serialized as `Foo=` and instead must be omitted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the OmitsSerializingEmptyLists service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the OmitsSerializingEmptyLists service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/OmitsSerializingEmptyLists">REST API Reference for OmitsSerializingEmptyLists Operation</seealso>
        public virtual Task<OmitsSerializingEmptyListsResponse> OmitsSerializingEmptyListsAsync(OmitsSerializingEmptyListsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = OmitsSerializingEmptyListsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = OmitsSerializingEmptyListsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.OmitsSerializingEmptyListsRequest.OperationSchema;

            return InvokeAsync<OmitsSerializingEmptyListsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the OutputStream service method.</param>
        /// <returns>The response from the OutputStream service method, as returned by RestJsonProtocol.</returns>
        /// <exception cref="Amazon.RestJsonProtocol.Model.ServiceUnavailableErrorException">
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/OutputStream">REST API Reference for OutputStream Operation</seealso>
        public virtual OutputStreamResponse OutputStream(OutputStreamRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = OutputStreamRequestMarshaller.Instance;
            options.ResponseUnmarshaller = OutputStreamResponseUnmarshaller.Instance;

            return Invoke<OutputStreamResponse>(request, options);
        }
#else
        internal virtual OutputStreamResponse OutputStream(OutputStreamRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = OutputStreamRequestMarshaller.Instance;
            options.ResponseUnmarshaller = OutputStreamResponseUnmarshaller.Instance;

            return Invoke<OutputStreamResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the OutputStream service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the OutputStream service method, as returned by RestJsonProtocol.</returns>
        /// <exception cref="Amazon.RestJsonProtocol.Model.ServiceUnavailableErrorException">
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/OutputStream">REST API Reference for OutputStream Operation</seealso>
        public virtual Task<OutputStreamResponse> OutputStreamAsync(OutputStreamRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = OutputStreamRequestMarshaller.Instance;
            options.ResponseUnmarshaller = OutputStreamResponseUnmarshaller.Instance;

            return InvokeAsync<OutputStreamResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the OutputStreamWithInitialResponse service method.</param>
        /// <returns>The response from the OutputStreamWithInitialResponse service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/OutputStreamWithInitialResponse">REST API Reference for OutputStreamWithInitialResponse Operation</seealso>
        public virtual OutputStreamWithInitialResponseResponse OutputStreamWithInitialResponse(OutputStreamWithInitialResponseRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = OutputStreamWithInitialResponseRequestMarshaller.Instance;
            options.ResponseUnmarshaller = OutputStreamWithInitialResponseResponseUnmarshaller.Instance;

            return Invoke<OutputStreamWithInitialResponseResponse>(request, options);
        }
#else
        internal virtual OutputStreamWithInitialResponseResponse OutputStreamWithInitialResponse(OutputStreamWithInitialResponseRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = OutputStreamWithInitialResponseRequestMarshaller.Instance;
            options.ResponseUnmarshaller = OutputStreamWithInitialResponseResponseUnmarshaller.Instance;

            return Invoke<OutputStreamWithInitialResponseResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the OutputStreamWithInitialResponse service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the OutputStreamWithInitialResponse service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/OutputStreamWithInitialResponse">REST API Reference for OutputStreamWithInitialResponse Operation</seealso>
        public virtual Task<OutputStreamWithInitialResponseResponse> OutputStreamWithInitialResponseAsync(OutputStreamWithInitialResponseRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = OutputStreamWithInitialResponseRequestMarshaller.Instance;
            options.ResponseUnmarshaller = OutputStreamWithInitialResponseResponseUnmarshaller.Instance;

            return InvokeAsync<OutputStreamWithInitialResponseResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This operation defines a union that uses jsonName on some members.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PostUnionWithJsonName service method.</param>
        /// <returns>The response from the PostUnionWithJsonName service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/PostUnionWithJsonName">REST API Reference for PostUnionWithJsonName Operation</seealso>
        public virtual PostUnionWithJsonNameResponse PostUnionWithJsonName(PostUnionWithJsonNameRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PostUnionWithJsonNameRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PostUnionWithJsonNameResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.PostUnionWithJsonNameRequest.OperationSchema;

            return Invoke<PostUnionWithJsonNameResponse>(request, options);
        }
#else
        internal virtual PostUnionWithJsonNameResponse PostUnionWithJsonName(PostUnionWithJsonNameRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PostUnionWithJsonNameRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PostUnionWithJsonNameResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.PostUnionWithJsonNameRequest.OperationSchema;

            return Invoke<PostUnionWithJsonNameResponse>(request, options);
        }
#endif

        /// <summary>
        /// This operation defines a union that uses jsonName on some members.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PostUnionWithJsonName service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PostUnionWithJsonName service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/PostUnionWithJsonName">REST API Reference for PostUnionWithJsonName Operation</seealso>
        public virtual Task<PostUnionWithJsonNameResponse> PostUnionWithJsonNameAsync(PostUnionWithJsonNameRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PostUnionWithJsonNameRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PostUnionWithJsonNameResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.PostUnionWithJsonNameRequest.OperationSchema;

            return InvokeAsync<PostUnionWithJsonNameResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutWithContentEncoding service method.</param>
        /// <returns>The response from the PutWithContentEncoding service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/PutWithContentEncoding">REST API Reference for PutWithContentEncoding Operation</seealso>
        public virtual PutWithContentEncodingResponse PutWithContentEncoding(PutWithContentEncodingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutWithContentEncodingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutWithContentEncodingResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.PutWithContentEncodingRequest.OperationSchema;

            return Invoke<PutWithContentEncodingResponse>(request, options);
        }
#else
        internal virtual PutWithContentEncodingResponse PutWithContentEncoding(PutWithContentEncodingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutWithContentEncodingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutWithContentEncodingResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.PutWithContentEncodingRequest.OperationSchema;

            return Invoke<PutWithContentEncodingResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutWithContentEncoding service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutWithContentEncoding service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/PutWithContentEncoding">REST API Reference for PutWithContentEncoding Operation</seealso>
        public virtual Task<PutWithContentEncodingResponse> PutWithContentEncodingAsync(PutWithContentEncodingRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutWithContentEncodingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutWithContentEncodingResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.PutWithContentEncodingRequest.OperationSchema;

            return InvokeAsync<PutWithContentEncodingResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Automatically adds idempotency tokens.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the QueryIdempotencyTokenAutoFill service method.</param>
        /// <returns>The response from the QueryIdempotencyTokenAutoFill service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/QueryIdempotencyTokenAutoFill">REST API Reference for QueryIdempotencyTokenAutoFill Operation</seealso>
        public virtual QueryIdempotencyTokenAutoFillResponse QueryIdempotencyTokenAutoFill(QueryIdempotencyTokenAutoFillRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = QueryIdempotencyTokenAutoFillRequestMarshaller.Instance;
            options.ResponseUnmarshaller = QueryIdempotencyTokenAutoFillResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.QueryIdempotencyTokenAutoFillRequest.OperationSchema;

            return Invoke<QueryIdempotencyTokenAutoFillResponse>(request, options);
        }
#else
        internal virtual QueryIdempotencyTokenAutoFillResponse QueryIdempotencyTokenAutoFill(QueryIdempotencyTokenAutoFillRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = QueryIdempotencyTokenAutoFillRequestMarshaller.Instance;
            options.ResponseUnmarshaller = QueryIdempotencyTokenAutoFillResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.QueryIdempotencyTokenAutoFillRequest.OperationSchema;

            return Invoke<QueryIdempotencyTokenAutoFillResponse>(request, options);
        }
#endif

        /// <summary>
        /// Automatically adds idempotency tokens.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the QueryIdempotencyTokenAutoFill service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the QueryIdempotencyTokenAutoFill service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/QueryIdempotencyTokenAutoFill">REST API Reference for QueryIdempotencyTokenAutoFill Operation</seealso>
        public virtual Task<QueryIdempotencyTokenAutoFillResponse> QueryIdempotencyTokenAutoFillAsync(QueryIdempotencyTokenAutoFillRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = QueryIdempotencyTokenAutoFillRequestMarshaller.Instance;
            options.ResponseUnmarshaller = QueryIdempotencyTokenAutoFillResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.QueryIdempotencyTokenAutoFillRequest.OperationSchema;

            return InvokeAsync<QueryIdempotencyTokenAutoFillResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the QueryParamsAsStringListMap service method.</param>
        /// <returns>The response from the QueryParamsAsStringListMap service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/QueryParamsAsStringListMap">REST API Reference for QueryParamsAsStringListMap Operation</seealso>
        public virtual QueryParamsAsStringListMapResponse QueryParamsAsStringListMap(QueryParamsAsStringListMapRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = QueryParamsAsStringListMapRequestMarshaller.Instance;
            options.ResponseUnmarshaller = QueryParamsAsStringListMapResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.QueryParamsAsStringListMapRequest.OperationSchema;

            return Invoke<QueryParamsAsStringListMapResponse>(request, options);
        }
#else
        internal virtual QueryParamsAsStringListMapResponse QueryParamsAsStringListMap(QueryParamsAsStringListMapRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = QueryParamsAsStringListMapRequestMarshaller.Instance;
            options.ResponseUnmarshaller = QueryParamsAsStringListMapResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.QueryParamsAsStringListMapRequest.OperationSchema;

            return Invoke<QueryParamsAsStringListMapResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the QueryParamsAsStringListMap service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the QueryParamsAsStringListMap service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/QueryParamsAsStringListMap">REST API Reference for QueryParamsAsStringListMap Operation</seealso>
        public virtual Task<QueryParamsAsStringListMapResponse> QueryParamsAsStringListMapAsync(QueryParamsAsStringListMapRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = QueryParamsAsStringListMapRequestMarshaller.Instance;
            options.ResponseUnmarshaller = QueryParamsAsStringListMapResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.QueryParamsAsStringListMapRequest.OperationSchema;

            return InvokeAsync<QueryParamsAsStringListMapResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the QueryPrecedence service method.</param>
        /// <returns>The response from the QueryPrecedence service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/QueryPrecedence">REST API Reference for QueryPrecedence Operation</seealso>
        public virtual QueryPrecedenceResponse QueryPrecedence(QueryPrecedenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = QueryPrecedenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = QueryPrecedenceResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.QueryPrecedenceRequest.OperationSchema;

            return Invoke<QueryPrecedenceResponse>(request, options);
        }
#else
        internal virtual QueryPrecedenceResponse QueryPrecedence(QueryPrecedenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = QueryPrecedenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = QueryPrecedenceResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.QueryPrecedenceRequest.OperationSchema;

            return Invoke<QueryPrecedenceResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the QueryPrecedence service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the QueryPrecedence service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/QueryPrecedence">REST API Reference for QueryPrecedence Operation</seealso>
        public virtual Task<QueryPrecedenceResponse> QueryPrecedenceAsync(QueryPrecedenceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = QueryPrecedenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = QueryPrecedenceResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.QueryPrecedenceRequest.OperationSchema;

            return InvokeAsync<QueryPrecedenceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Recursive shapes
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RecursiveShapes service method.</param>
        /// <returns>The response from the RecursiveShapes service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/RecursiveShapes">REST API Reference for RecursiveShapes Operation</seealso>
        public virtual RecursiveShapesResponse RecursiveShapes(RecursiveShapesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RecursiveShapesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RecursiveShapesResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.RecursiveShapesRequest.OperationSchema;

            return Invoke<RecursiveShapesResponse>(request, options);
        }
#else
        internal virtual RecursiveShapesResponse RecursiveShapes(RecursiveShapesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RecursiveShapesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RecursiveShapesResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.RecursiveShapesRequest.OperationSchema;

            return Invoke<RecursiveShapesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Recursive shapes
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RecursiveShapes service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RecursiveShapes service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/RecursiveShapes">REST API Reference for RecursiveShapes Operation</seealso>
        public virtual Task<RecursiveShapesResponse> RecursiveShapesAsync(RecursiveShapesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RecursiveShapesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RecursiveShapesResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.RecursiveShapesRequest.OperationSchema;

            return InvokeAsync<RecursiveShapesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ResponseCodeHttpFallback service method.</param>
        /// <returns>The response from the ResponseCodeHttpFallback service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/ResponseCodeHttpFallback">REST API Reference for ResponseCodeHttpFallback Operation</seealso>
        public virtual ResponseCodeHttpFallbackResponse ResponseCodeHttpFallback(ResponseCodeHttpFallbackRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ResponseCodeHttpFallbackRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ResponseCodeHttpFallbackResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ResponseCodeHttpFallbackRequest.OperationSchema;

            return Invoke<ResponseCodeHttpFallbackResponse>(request, options);
        }
#else
        internal virtual ResponseCodeHttpFallbackResponse ResponseCodeHttpFallback(ResponseCodeHttpFallbackRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ResponseCodeHttpFallbackRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ResponseCodeHttpFallbackResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ResponseCodeHttpFallbackRequest.OperationSchema;

            return Invoke<ResponseCodeHttpFallbackResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ResponseCodeHttpFallback service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ResponseCodeHttpFallback service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/ResponseCodeHttpFallback">REST API Reference for ResponseCodeHttpFallback Operation</seealso>
        public virtual Task<ResponseCodeHttpFallbackResponse> ResponseCodeHttpFallbackAsync(ResponseCodeHttpFallbackRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ResponseCodeHttpFallbackRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ResponseCodeHttpFallbackResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ResponseCodeHttpFallbackRequest.OperationSchema;

            return InvokeAsync<ResponseCodeHttpFallbackResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ResponseCodeRequired service method.</param>
        /// <returns>The response from the ResponseCodeRequired service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/ResponseCodeRequired">REST API Reference for ResponseCodeRequired Operation</seealso>
        public virtual ResponseCodeRequiredResponse ResponseCodeRequired(ResponseCodeRequiredRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ResponseCodeRequiredRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ResponseCodeRequiredResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ResponseCodeRequiredRequest.OperationSchema;

            return Invoke<ResponseCodeRequiredResponse>(request, options);
        }
#else
        internal virtual ResponseCodeRequiredResponse ResponseCodeRequired(ResponseCodeRequiredRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ResponseCodeRequiredRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ResponseCodeRequiredResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ResponseCodeRequiredRequest.OperationSchema;

            return Invoke<ResponseCodeRequiredResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ResponseCodeRequired service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ResponseCodeRequired service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/ResponseCodeRequired">REST API Reference for ResponseCodeRequired Operation</seealso>
        public virtual Task<ResponseCodeRequiredResponse> ResponseCodeRequiredAsync(ResponseCodeRequiredRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ResponseCodeRequiredRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ResponseCodeRequiredResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.ResponseCodeRequiredRequest.OperationSchema;

            return InvokeAsync<ResponseCodeRequiredResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SimpleScalarProperties service method.</param>
        /// <returns>The response from the SimpleScalarProperties service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/SimpleScalarProperties">REST API Reference for SimpleScalarProperties Operation</seealso>
        public virtual SimpleScalarPropertiesResponse SimpleScalarProperties(SimpleScalarPropertiesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SimpleScalarPropertiesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SimpleScalarPropertiesResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.SimpleScalarPropertiesRequest.OperationSchema;

            return Invoke<SimpleScalarPropertiesResponse>(request, options);
        }
#else
        internal virtual SimpleScalarPropertiesResponse SimpleScalarProperties(SimpleScalarPropertiesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SimpleScalarPropertiesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SimpleScalarPropertiesResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.SimpleScalarPropertiesRequest.OperationSchema;

            return Invoke<SimpleScalarPropertiesResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SimpleScalarProperties service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SimpleScalarProperties service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/SimpleScalarProperties">REST API Reference for SimpleScalarProperties Operation</seealso>
        public virtual Task<SimpleScalarPropertiesResponse> SimpleScalarPropertiesAsync(SimpleScalarPropertiesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SimpleScalarPropertiesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SimpleScalarPropertiesResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.SimpleScalarPropertiesRequest.OperationSchema;

            return InvokeAsync<SimpleScalarPropertiesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SparseJsonLists service method.</param>
        /// <returns>The response from the SparseJsonLists service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/SparseJsonLists">REST API Reference for SparseJsonLists Operation</seealso>
        public virtual SparseJsonListsResponse SparseJsonLists(SparseJsonListsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SparseJsonListsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SparseJsonListsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.SparseJsonListsRequest.OperationSchema;

            return Invoke<SparseJsonListsResponse>(request, options);
        }
#else
        internal virtual SparseJsonListsResponse SparseJsonLists(SparseJsonListsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SparseJsonListsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SparseJsonListsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.SparseJsonListsRequest.OperationSchema;

            return Invoke<SparseJsonListsResponse>(request, options);
        }
#endif

        /// <summary>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SparseJsonLists service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SparseJsonLists service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/SparseJsonLists">REST API Reference for SparseJsonLists Operation</seealso>
        public virtual Task<SparseJsonListsResponse> SparseJsonListsAsync(SparseJsonListsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SparseJsonListsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SparseJsonListsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.SparseJsonListsRequest.OperationSchema;

            return InvokeAsync<SparseJsonListsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example tests sparse map serialization.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SparseJsonMaps service method.</param>
        /// <returns>The response from the SparseJsonMaps service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/SparseJsonMaps">REST API Reference for SparseJsonMaps Operation</seealso>
        public virtual SparseJsonMapsResponse SparseJsonMaps(SparseJsonMapsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SparseJsonMapsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SparseJsonMapsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.SparseJsonMapsRequest.OperationSchema;

            return Invoke<SparseJsonMapsResponse>(request, options);
        }
#else
        internal virtual SparseJsonMapsResponse SparseJsonMaps(SparseJsonMapsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SparseJsonMapsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SparseJsonMapsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.SparseJsonMapsRequest.OperationSchema;

            return Invoke<SparseJsonMapsResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example tests sparse map serialization.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SparseJsonMaps service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SparseJsonMaps service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/SparseJsonMaps">REST API Reference for SparseJsonMaps Operation</seealso>
        public virtual Task<SparseJsonMapsResponse> SparseJsonMapsAsync(SparseJsonMapsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SparseJsonMapsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SparseJsonMapsResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.SparseJsonMapsRequest.OperationSchema;

            return InvokeAsync<SparseJsonMapsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example operation serializes a structure in the HTTP body. It should ensure Content-Type:
        /// application/json is used in all requests and that an "empty" body is an empty JSON
        /// document ({}).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestBodyStructure service method.</param>
        /// <returns>The response from the TestBodyStructure service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestBodyStructure">REST API Reference for TestBodyStructure Operation</seealso>
        public virtual TestBodyStructureResponse TestBodyStructure(TestBodyStructureRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestBodyStructureRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestBodyStructureResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestBodyStructureRequest.OperationSchema;

            return Invoke<TestBodyStructureResponse>(request, options);
        }
#else
        internal virtual TestBodyStructureResponse TestBodyStructure(TestBodyStructureRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestBodyStructureRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestBodyStructureResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestBodyStructureRequest.OperationSchema;

            return Invoke<TestBodyStructureResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example operation serializes a structure in the HTTP body. It should ensure Content-Type:
        /// application/json is used in all requests and that an "empty" body is an empty JSON
        /// document ({}).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestBodyStructure service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TestBodyStructure service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestBodyStructure">REST API Reference for TestBodyStructure Operation</seealso>
        public virtual Task<TestBodyStructureResponse> TestBodyStructureAsync(TestBodyStructureRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestBodyStructureRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestBodyStructureResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestBodyStructureRequest.OperationSchema;

            return InvokeAsync<TestBodyStructureResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example GET operation has no input and serializes a request without a HTTP body.
        /// These tests are to ensure we do not attach a body or related headers (Content-Length,
        /// Content-Type) to operations that semantically cannot produce an HTTP body.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestGetNoInputNoPayload service method.</param>
        /// <returns>The response from the TestGetNoInputNoPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestGetNoInputNoPayload">REST API Reference for TestGetNoInputNoPayload Operation</seealso>
        public virtual TestGetNoInputNoPayloadResponse TestGetNoInputNoPayload(TestGetNoInputNoPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestGetNoInputNoPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestGetNoInputNoPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestGetNoInputNoPayloadRequest.OperationSchema;

            return Invoke<TestGetNoInputNoPayloadResponse>(request, options);
        }
#else
        internal virtual TestGetNoInputNoPayloadResponse TestGetNoInputNoPayload(TestGetNoInputNoPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestGetNoInputNoPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestGetNoInputNoPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestGetNoInputNoPayloadRequest.OperationSchema;

            return Invoke<TestGetNoInputNoPayloadResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example GET operation has no input and serializes a request without a HTTP body.
        /// These tests are to ensure we do not attach a body or related headers (Content-Length,
        /// Content-Type) to operations that semantically cannot produce an HTTP body.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestGetNoInputNoPayload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TestGetNoInputNoPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestGetNoInputNoPayload">REST API Reference for TestGetNoInputNoPayload Operation</seealso>
        public virtual Task<TestGetNoInputNoPayloadResponse> TestGetNoInputNoPayloadAsync(TestGetNoInputNoPayloadRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestGetNoInputNoPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestGetNoInputNoPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestGetNoInputNoPayloadRequest.OperationSchema;

            return InvokeAsync<TestGetNoInputNoPayloadResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example GET operation serializes a request without a modeled HTTP body. These
        /// tests are to ensure we do not attach a body or related headers (Content-Length, Content-Type)
        /// to operations that semantically cannot produce an HTTP body.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestGetNoPayload service method.</param>
        /// <returns>The response from the TestGetNoPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestGetNoPayload">REST API Reference for TestGetNoPayload Operation</seealso>
        public virtual TestGetNoPayloadResponse TestGetNoPayload(TestGetNoPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestGetNoPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestGetNoPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestGetNoPayloadRequest.OperationSchema;

            return Invoke<TestGetNoPayloadResponse>(request, options);
        }
#else
        internal virtual TestGetNoPayloadResponse TestGetNoPayload(TestGetNoPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestGetNoPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestGetNoPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestGetNoPayloadRequest.OperationSchema;

            return Invoke<TestGetNoPayloadResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example GET operation serializes a request without a modeled HTTP body. These
        /// tests are to ensure we do not attach a body or related headers (Content-Length, Content-Type)
        /// to operations that semantically cannot produce an HTTP body.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestGetNoPayload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TestGetNoPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestGetNoPayload">REST API Reference for TestGetNoPayload Operation</seealso>
        public virtual Task<TestGetNoPayloadResponse> TestGetNoPayloadAsync(TestGetNoPayloadRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestGetNoPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestGetNoPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestGetNoPayloadRequest.OperationSchema;

            return InvokeAsync<TestGetNoPayloadResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example operation serializes a payload targeting a blob. The Blob shape is not
        /// structured content and we cannot make assumptions about what data will be sent. This
        /// test ensures only a generic "Content-Type: application/octet-stream" header is used,
        /// and that we are not treating an empty body as an empty JSON document.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestPayloadBlob service method.</param>
        /// <returns>The response from the TestPayloadBlob service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestPayloadBlob">REST API Reference for TestPayloadBlob Operation</seealso>
        public virtual TestPayloadBlobResponse TestPayloadBlob(TestPayloadBlobRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestPayloadBlobRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestPayloadBlobResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestPayloadBlobRequest.OperationSchema;

            return Invoke<TestPayloadBlobResponse>(request, options);
        }
#else
        internal virtual TestPayloadBlobResponse TestPayloadBlob(TestPayloadBlobRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestPayloadBlobRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestPayloadBlobResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestPayloadBlobRequest.OperationSchema;

            return Invoke<TestPayloadBlobResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example operation serializes a payload targeting a blob. The Blob shape is not
        /// structured content and we cannot make assumptions about what data will be sent. This
        /// test ensures only a generic "Content-Type: application/octet-stream" header is used,
        /// and that we are not treating an empty body as an empty JSON document.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestPayloadBlob service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TestPayloadBlob service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestPayloadBlob">REST API Reference for TestPayloadBlob Operation</seealso>
        public virtual Task<TestPayloadBlobResponse> TestPayloadBlobAsync(TestPayloadBlobRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestPayloadBlobRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestPayloadBlobResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestPayloadBlobRequest.OperationSchema;

            return InvokeAsync<TestPayloadBlobResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example operation serializes a payload targeting a structure. This enforces the
        /// same requirements as TestBodyStructure but with the body specified by the @httpPayload
        /// trait.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestPayloadStructure service method.</param>
        /// <returns>The response from the TestPayloadStructure service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestPayloadStructure">REST API Reference for TestPayloadStructure Operation</seealso>
        public virtual TestPayloadStructureResponse TestPayloadStructure(TestPayloadStructureRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestPayloadStructureRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestPayloadStructureResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestPayloadStructureRequest.OperationSchema;

            return Invoke<TestPayloadStructureResponse>(request, options);
        }
#else
        internal virtual TestPayloadStructureResponse TestPayloadStructure(TestPayloadStructureRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestPayloadStructureRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestPayloadStructureResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestPayloadStructureRequest.OperationSchema;

            return Invoke<TestPayloadStructureResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example operation serializes a payload targeting a structure. This enforces the
        /// same requirements as TestBodyStructure but with the body specified by the @httpPayload
        /// trait.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestPayloadStructure service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TestPayloadStructure service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestPayloadStructure">REST API Reference for TestPayloadStructure Operation</seealso>
        public virtual Task<TestPayloadStructureResponse> TestPayloadStructureAsync(TestPayloadStructureRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestPayloadStructureRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestPayloadStructureResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestPayloadStructureRequest.OperationSchema;

            return InvokeAsync<TestPayloadStructureResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example POST operation has no input and serializes a request without a HTTP body.
        /// These tests are to ensure we do not attach a body or related headers (Content-Type)
        /// to a POST operation with no modeled input.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestPostNoInputNoPayload service method.</param>
        /// <returns>The response from the TestPostNoInputNoPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestPostNoInputNoPayload">REST API Reference for TestPostNoInputNoPayload Operation</seealso>
        public virtual TestPostNoInputNoPayloadResponse TestPostNoInputNoPayload(TestPostNoInputNoPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestPostNoInputNoPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestPostNoInputNoPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestPostNoInputNoPayloadRequest.OperationSchema;

            return Invoke<TestPostNoInputNoPayloadResponse>(request, options);
        }
#else
        internal virtual TestPostNoInputNoPayloadResponse TestPostNoInputNoPayload(TestPostNoInputNoPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestPostNoInputNoPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestPostNoInputNoPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestPostNoInputNoPayloadRequest.OperationSchema;

            return Invoke<TestPostNoInputNoPayloadResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example POST operation has no input and serializes a request without a HTTP body.
        /// These tests are to ensure we do not attach a body or related headers (Content-Type)
        /// to a POST operation with no modeled input.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestPostNoInputNoPayload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TestPostNoInputNoPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestPostNoInputNoPayload">REST API Reference for TestPostNoInputNoPayload Operation</seealso>
        public virtual Task<TestPostNoInputNoPayloadResponse> TestPostNoInputNoPayloadAsync(TestPostNoInputNoPayloadRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestPostNoInputNoPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestPostNoInputNoPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestPostNoInputNoPayloadRequest.OperationSchema;

            return InvokeAsync<TestPostNoInputNoPayloadResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example POST operation serializes a request without a modeled HTTP body. These
        /// tests are to ensure we do not attach a body or related headers (Content-Type) to a
        /// POST operation with no modeled payload.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestPostNoPayload service method.</param>
        /// <returns>The response from the TestPostNoPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestPostNoPayload">REST API Reference for TestPostNoPayload Operation</seealso>
        public virtual TestPostNoPayloadResponse TestPostNoPayload(TestPostNoPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestPostNoPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestPostNoPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestPostNoPayloadRequest.OperationSchema;

            return Invoke<TestPostNoPayloadResponse>(request, options);
        }
#else
        internal virtual TestPostNoPayloadResponse TestPostNoPayload(TestPostNoPayloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestPostNoPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestPostNoPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestPostNoPayloadRequest.OperationSchema;

            return Invoke<TestPostNoPayloadResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example POST operation serializes a request without a modeled HTTP body. These
        /// tests are to ensure we do not attach a body or related headers (Content-Type) to a
        /// POST operation with no modeled payload.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestPostNoPayload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TestPostNoPayload service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TestPostNoPayload">REST API Reference for TestPostNoPayload Operation</seealso>
        public virtual Task<TestPostNoPayloadResponse> TestPostNoPayloadAsync(TestPostNoPayloadRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TestPostNoPayloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TestPostNoPayloadResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TestPostNoPayloadRequest.OperationSchema;

            return InvokeAsync<TestPostNoPayloadResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This example tests how timestamp request and response headers are serialized.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TimestampFormatHeaders service method.</param>
        /// <returns>The response from the TimestampFormatHeaders service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TimestampFormatHeaders">REST API Reference for TimestampFormatHeaders Operation</seealso>
        public virtual TimestampFormatHeadersResponse TimestampFormatHeaders(TimestampFormatHeadersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TimestampFormatHeadersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TimestampFormatHeadersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TimestampFormatHeadersRequest.OperationSchema;

            return Invoke<TimestampFormatHeadersResponse>(request, options);
        }
#else
        internal virtual TimestampFormatHeadersResponse TimestampFormatHeaders(TimestampFormatHeadersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TimestampFormatHeadersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TimestampFormatHeadersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TimestampFormatHeadersRequest.OperationSchema;

            return Invoke<TimestampFormatHeadersResponse>(request, options);
        }
#endif

        /// <summary>
        /// This example tests how timestamp request and response headers are serialized.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TimestampFormatHeaders service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TimestampFormatHeaders service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/TimestampFormatHeaders">REST API Reference for TimestampFormatHeaders Operation</seealso>
        public virtual Task<TimestampFormatHeadersResponse> TimestampFormatHeadersAsync(TimestampFormatHeadersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TimestampFormatHeadersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TimestampFormatHeadersResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.TimestampFormatHeadersRequest.OperationSchema;

            return InvokeAsync<TimestampFormatHeadersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This test is similar to NoInputAndNoOutput, but uses explicit Unit types.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UnitInputAndOutput service method.</param>
        /// <returns>The response from the UnitInputAndOutput service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/UnitInputAndOutput">REST API Reference for UnitInputAndOutput Operation</seealso>
        public virtual UnitInputAndOutputResponse UnitInputAndOutput(UnitInputAndOutputRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UnitInputAndOutputRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UnitInputAndOutputResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.UnitInputAndOutputRequest.OperationSchema;

            return Invoke<UnitInputAndOutputResponse>(request, options);
        }
#else
        internal virtual UnitInputAndOutputResponse UnitInputAndOutput(UnitInputAndOutputRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UnitInputAndOutputRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UnitInputAndOutputResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.UnitInputAndOutputRequest.OperationSchema;

            return Invoke<UnitInputAndOutputResponse>(request, options);
        }
#endif

        /// <summary>
        /// This test is similar to NoInputAndNoOutput, but uses explicit Unit types.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UnitInputAndOutput service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UnitInputAndOutput service method, as returned by RestJsonProtocol.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/rest-json-protocol-2019-12-16/UnitInputAndOutput">REST API Reference for UnitInputAndOutput Operation</seealso>
        public virtual Task<UnitInputAndOutputResponse> UnitInputAndOutputAsync(UnitInputAndOutputRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UnitInputAndOutputRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UnitInputAndOutputResponseUnmarshaller.Instance;
            options.OperationSchema = Amazon.RestJsonProtocol.Model.UnitInputAndOutputRequest.OperationSchema;

            return InvokeAsync<UnitInputAndOutputResponse>(request, options, cancellationToken);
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
