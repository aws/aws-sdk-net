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
using Amazon.JsonRpc10DataPlane.Model;

#pragma warning disable CS1570

namespace Amazon.JsonRpc10DataPlane
{
    /// <summary>
    /// <para>Interface for accessing JsonRpc10DataPlane</para>
    /// </summary>
    public partial interface IAmazonJsonRpc10DataPlane : IAmazonService, IDisposable
    {
#if NETFRAMEWORK
        /// <summary>
        /// From Amazon DynamoDB. Deserialization of recursive structures.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetItem service method.</param>
        /// <returns>The response from the GetItem service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/GetItem">REST API Reference for GetItem Operation</seealso>
        GetItemResponse GetItem(GetItemRequest request);
#endif

        /// <summary>
        /// From Amazon DynamoDB. Deserialization of recursive structures.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetItem service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetItem service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/GetItem">REST API Reference for GetItem Operation</seealso>
        Task<GetItemResponse> GetItemAsync(GetItemRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon CloudWatch
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetricData service method.</param>
        /// <returns>The response from the GetMetricData service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/GetMetricData">REST API Reference for GetMetricData Operation</seealso>
        GetMetricDataResponse GetMetricData(GetMetricDataRequest request);
#endif

        /// <summary>
        /// As seen in Amazon CloudWatch
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetricData service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetMetricData service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/GetMetricData">REST API Reference for GetMetricData Operation</seealso>
        Task<GetMetricDataResponse> GetMetricDataAsync(GetMetricDataRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// A response that only says "OK", if it can.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the Healthcheck service method.</param>
        /// <returns>The response from the Healthcheck service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/Healthcheck">REST API Reference for Healthcheck Operation</seealso>
        HealthcheckResponse Healthcheck(HealthcheckRequest request);
#endif

        /// <summary>
        /// A response that only says "OK", if it can.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the Healthcheck service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the Healthcheck service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/Healthcheck">REST API Reference for Healthcheck Operation</seealso>
        Task<HealthcheckResponse> HealthcheckAsync(HealthcheckRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// From Amazon DynamoDB. Serialization of recursive structures.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutItem service method.</param>
        /// <returns>The response from the PutItem service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/PutItem">REST API Reference for PutItem Operation</seealso>
        PutItemResponse PutItem(PutItemRequest request);
#endif

        /// <summary>
        /// From Amazon DynamoDB. Serialization of recursive structures.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutItem service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutItem service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/PutItem">REST API Reference for PutItem Operation</seealso>
        Task<PutItemResponse> PutItemAsync(PutItemRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon CloudWatch.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutMetricData service method.</param>
        /// <returns>The response from the PutMetricData service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/PutMetricData">REST API Reference for PutMetricData Operation</seealso>
        PutMetricDataResponse PutMetricData(PutMetricDataRequest request);
#endif

        /// <summary>
        /// As seen in Amazon CloudWatch.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutMetricData service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutMetricData service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/PutMetricData">REST API Reference for PutMetricData Operation</seealso>
        Task<PutMetricDataResponse> PutMetricDataAsync(PutMetricDataRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonJsonRpc10DataPlaneConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonJsonRpc10DataPlaneConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonJsonRpc10DataPlaneConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonJsonRpc10DataPlaneConfig to create AmazonJsonRpc10DataPlaneClient");
            }

            return awsCredentials == null ?
                    new AmazonJsonRpc10DataPlaneClient(serviceClientConfig) :
                    new AmazonJsonRpc10DataPlaneClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
