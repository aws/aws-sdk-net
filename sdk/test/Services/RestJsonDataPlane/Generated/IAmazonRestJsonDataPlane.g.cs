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
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Amazon.Runtime;
using Amazon.RestJsonDataPlane.Model;

#pragma warning disable CS1570

namespace Amazon.RestJsonDataPlane
{
    /// <summary>
    /// <para>Interface for accessing RestJsonDataPlane</para>
    /// </summary>
    public partial interface IAmazonRestJsonDataPlane : IAmazonService, IDisposable
    {
#if NETFRAMEWORK
        /// <summary>
        /// From Amazon S3. CopyObject serializes a large set of headers.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CopyObject service method.</param>
        /// <returns>The response from the CopyObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/CopyObject">REST API Reference for CopyObject Operation</seealso>
        CopyObjectResponse CopyObject(CopyObjectRequest request);
#endif

        /// <summary>
        /// From Amazon S3. CopyObject serializes a large set of headers.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CopyObject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CopyObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/CopyObject">REST API Reference for CopyObject Operation</seealso>
        Task<CopyObjectResponse> CopyObjectAsync(CopyObjectRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon CloudWatch
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetricData service method.</param>
        /// <returns>The response from the GetMetricData service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/GetMetricData">REST API Reference for GetMetricData Operation</seealso>
        GetMetricDataResponse GetMetricData(GetMetricDataRequest request);
#endif

        /// <summary>
        /// As seen in Amazon CloudWatch
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetricData service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetMetricData service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/GetMetricData">REST API Reference for GetMetricData Operation</seealso>
        Task<GetMetricDataResponse> GetMetricDataAsync(GetMetricDataRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon S3 but with a buffered response payload to benchmark that path as
        /// well.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetObject service method.</param>
        /// <returns>The response from the GetObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/GetObject">REST API Reference for GetObject Operation</seealso>
        GetObjectResponse GetObject(GetObjectRequest request);
#endif

        /// <summary>
        /// As seen in Amazon S3 but with a buffered response payload to benchmark that path as
        /// well.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetObject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/GetObject">REST API Reference for GetObject Operation</seealso>
        Task<GetObjectResponse> GetObjectAsync(GetObjectRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon S3. Object I/O is HTTP payload I/O, and is more of a function of
        /// network and checksum performance than serde. It is here because it's an important
        /// operation, for completeness.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetObjectStreaming service method.</param>
        /// <returns>The response from the GetObjectStreaming service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/GetObjectStreaming">REST API Reference for GetObjectStreaming Operation</seealso>
        GetObjectStreamingResponse GetObjectStreaming(GetObjectStreamingRequest request);
#endif

        /// <summary>
        /// As seen in Amazon S3. Object I/O is HTTP payload I/O, and is more of a function of
        /// network and checksum performance than serde. It is here because it's an important
        /// operation, for completeness.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetObjectStreaming service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetObjectStreaming service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/GetObjectStreaming">REST API Reference for GetObjectStreaming Operation</seealso>
        Task<GetObjectStreamingResponse> GetObjectStreamingAsync(GetObjectStreamingRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// From Amazon S3. HeadObject deserializes a large set of headers.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HeadObject service method.</param>
        /// <returns>The response from the HeadObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/HeadObject">REST API Reference for HeadObject Operation</seealso>
        HeadObjectResponse HeadObject(HeadObjectRequest request);
#endif

        /// <summary>
        /// From Amazon S3. HeadObject deserializes a large set of headers.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HeadObject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HeadObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/HeadObject">REST API Reference for HeadObject Operation</seealso>
        Task<HeadObjectResponse> HeadObjectAsync(HeadObjectRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// A response that only says "OK", if it can.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the Healthcheck service method.</param>
        /// <returns>The response from the Healthcheck service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/Healthcheck">REST API Reference for Healthcheck Operation</seealso>
        HealthcheckResponse Healthcheck(HealthcheckRequest request);
#endif

        /// <summary>
        /// A response that only says "OK", if it can.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the Healthcheck service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the Healthcheck service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/Healthcheck">REST API Reference for Healthcheck Operation</seealso>
        Task<HealthcheckResponse> HealthcheckAsync(HealthcheckRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon CloudWatch.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutMetricData service method.</param>
        /// <returns>The response from the PutMetricData service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/PutMetricData">REST API Reference for PutMetricData Operation</seealso>
        PutMetricDataResponse PutMetricData(PutMetricDataRequest request);
#endif

        /// <summary>
        /// As seen in Amazon CloudWatch.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutMetricData service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutMetricData service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/PutMetricData">REST API Reference for PutMetricData Operation</seealso>
        Task<PutMetricDataResponse> PutMetricDataAsync(PutMetricDataRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon S3. Object I/O is HTTP payload I/O, and is more of a function of
        /// network and checksum performance than serde. It is here because it's an important
        /// operation, for completeness.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutObject service method.</param>
        /// <returns>The response from the PutObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/PutObject">REST API Reference for PutObject Operation</seealso>
        PutObjectResponse PutObject(PutObjectRequest request);
#endif

        /// <summary>
        /// As seen in Amazon S3. Object I/O is HTTP payload I/O, and is more of a function of
        /// network and checksum performance than serde. It is here because it's an important
        /// operation, for completeness.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutObject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/PutObject">REST API Reference for PutObject Operation</seealso>
        Task<PutObjectResponse> PutObjectAsync(PutObjectRequest request, CancellationToken cancellationToken = default(CancellationToken));

        /// <summary>
        /// Returns the endpoint that will be used for a particular request.
        /// </summary>
        /// <param name="request">Request for the desired service operation.</param>
        /// <returns>The resolved endpoint for the given request.</returns>
        Amazon.Runtime.Endpoints.Endpoint DetermineServiceOperationEndpoint(AmazonWebServiceRequest request);

#if NET8_0_OR_GREATER
        // Warning CA1033 is issued when the child types can not call the method defined in parent types.
        // In this use case the intended caller is only meant to be the interface as a factory
        // method to create the child types. Given the SDK use case the warning can be ignored.
#pragma warning disable CA1033
        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonRestJsonDataPlaneConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonRestJsonDataPlaneConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonRestJsonDataPlaneConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonRestJsonDataPlaneConfig to create AmazonRestJsonDataPlaneClient");
            }

            return awsCredentials == null ?
                    new AmazonRestJsonDataPlaneClient(serviceClientConfig) :
                    new AmazonRestJsonDataPlaneClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
