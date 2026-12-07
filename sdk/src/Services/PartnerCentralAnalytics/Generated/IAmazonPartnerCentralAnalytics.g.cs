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
using Amazon.PartnerCentralAnalytics.Model;

#pragma warning disable CS1570

namespace Amazon.PartnerCentralAnalytics
{
    /// <summary>
    /// <para>Interface for accessing PartnerCentralAnalytics</para>
    ///
    /// Partner Central Analytics Service
    /// </summary>
    public partial interface IAmazonPartnerCentralAnalytics : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IPartnerCentralAnalyticsPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a data subscription that delivers a partner analytics dataset to an S3 bucket
        /// in the caller's AWS account on a schedule. The delivery destination is validated before
        /// the subscription is created: the service performs a test write to the bucket as its
        /// delivery principal using the supplied KMS key. Subscriptions are immutable; delete
        /// and recreate to change one.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDataSubscription service method.</param>
        /// <returns>The response from the CreateDataSubscription service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ConflictException">
        /// An active data subscription with the same dataset, delivery method, and destination
        /// already exists for the caller.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.IdempotentParameterMismatchException">
        /// The supplied clientToken was used on a prior successful request with different parameters.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.KmsKeyAccessException">
        /// The KMS key is not usable by the delivery principal for the destination bucket. Check
        /// the key policy.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.S3AccessException">
        /// The destination S3 bucket is not accessible to the delivery principal. Check the bucket
        /// policy and ownership.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ServiceQuotaExceededException">
        /// Creating the data subscription would exceed the per-dataset subscription quota for
        /// the caller.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/CreateDataSubscription">REST API Reference for CreateDataSubscription Operation</seealso>
        CreateDataSubscriptionResponse CreateDataSubscription(CreateDataSubscriptionRequest request);
#endif

        /// <summary>
        /// Creates a data subscription that delivers a partner analytics dataset to an S3 bucket
        /// in the caller's AWS account on a schedule. The delivery destination is validated before
        /// the subscription is created: the service performs a test write to the bucket as its
        /// delivery principal using the supplied KMS key. Subscriptions are immutable; delete
        /// and recreate to change one.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDataSubscription service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateDataSubscription service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ConflictException">
        /// An active data subscription with the same dataset, delivery method, and destination
        /// already exists for the caller.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.IdempotentParameterMismatchException">
        /// The supplied clientToken was used on a prior successful request with different parameters.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.KmsKeyAccessException">
        /// The KMS key is not usable by the delivery principal for the destination bucket. Check
        /// the key policy.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.S3AccessException">
        /// The destination S3 bucket is not accessible to the delivery principal. Check the bucket
        /// policy and ownership.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ServiceQuotaExceededException">
        /// Creating the data subscription would exceed the per-dataset subscription quota for
        /// the caller.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/CreateDataSubscription">REST API Reference for CreateDataSubscription Operation</seealso>
        Task<CreateDataSubscriptionResponse> CreateDataSubscriptionAsync(CreateDataSubscriptionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a data subscription owned by the calling account. Delivery stops immediately;
        /// data already delivered stays in the caller's bucket. Deleting an already-deleted subscription
        /// succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDataSubscription service method.</param>
        /// <returns>The response from the DeleteDataSubscription service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ResourceNotFoundException">
        /// Thrown when the requested resource does not exist
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/DeleteDataSubscription">REST API Reference for DeleteDataSubscription Operation</seealso>
        DeleteDataSubscriptionResponse DeleteDataSubscription(DeleteDataSubscriptionRequest request);
#endif

        /// <summary>
        /// Deletes a data subscription owned by the calling account. Delivery stops immediately;
        /// data already delivered stays in the caller's bucket. Deleting an already-deleted subscription
        /// succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDataSubscription service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteDataSubscription service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ResourceNotFoundException">
        /// Thrown when the requested resource does not exist
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/DeleteDataSubscription">REST API Reference for DeleteDataSubscription Operation</seealso>
        Task<DeleteDataSubscriptionResponse> DeleteDataSubscriptionAsync(DeleteDataSubscriptionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the full details of a data subscription owned by the calling account, including
        /// its delivery status and how far delivery has progressed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDataSubscription service method.</param>
        /// <returns>The response from the GetDataSubscription service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ResourceNotFoundException">
        /// Thrown when the requested resource does not exist
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/GetDataSubscription">REST API Reference for GetDataSubscription Operation</seealso>
        GetDataSubscriptionResponse GetDataSubscription(GetDataSubscriptionRequest request);
#endif

        /// <summary>
        /// Returns the full details of a data subscription owned by the calling account, including
        /// its delivery status and how far delivery has progressed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDataSubscription service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetDataSubscription service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ResourceNotFoundException">
        /// Thrown when the requested resource does not exist
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/GetDataSubscription">REST API Reference for GetDataSubscription Operation</seealso>
        Task<GetDataSubscriptionResponse> GetDataSubscriptionAsync(GetDataSubscriptionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the data subscriptions owned by the calling account in the given catalog. Deleted
        /// subscriptions are not listed; use GetDataSubscription to retrieve a deleted subscription
        /// by its ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDataSubscriptions service method.</param>
        /// <returns>The response from the ListDataSubscriptions service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/ListDataSubscriptions">REST API Reference for ListDataSubscriptions Operation</seealso>
        ListDataSubscriptionsResponse ListDataSubscriptions(ListDataSubscriptionsRequest request);
#endif

        /// <summary>
        /// Lists the data subscriptions owned by the calling account in the given catalog. Deleted
        /// subscriptions are not listed; use GetDataSubscription to retrieve a deleted subscription
        /// by its ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDataSubscriptions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDataSubscriptions service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/ListDataSubscriptions">REST API Reference for ListDataSubscriptions Operation</seealso>
        Task<ListDataSubscriptionsResponse> ListDataSubscriptionsAsync(ListDataSubscriptionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags on a data subscription owned by the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ResourceNotFoundException">
        /// Thrown when the requested resource does not exist
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request);
#endif

        /// <summary>
        /// Lists the tags on a data subscription owned by the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ResourceNotFoundException">
        /// Thrown when the requested resource does not exist
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds or overwrites tags on a data subscription owned by the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ResourceNotFoundException">
        /// Thrown when the requested resource does not exist
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/TagResource">REST API Reference for TagResource Operation</seealso>
        TagResourceResponse TagResource(TagResourceRequest request);
#endif

        /// <summary>
        /// Adds or overwrites tags on a data subscription owned by the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ResourceNotFoundException">
        /// Thrown when the requested resource does not exist
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/TagResource">REST API Reference for TagResource Operation</seealso>
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes the named tag keys from a data subscription owned by the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ResourceNotFoundException">
        /// Thrown when the requested resource does not exist
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/UntagResource">REST API Reference for UntagResource Operation</seealso>
        UntagResourceResponse UntagResource(UntagResourceRequest request);
#endif

        /// <summary>
        /// Removes the named tag keys from a data subscription owned by the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by PartnerCentralAnalytics.</returns>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.AccessDeniedException">
        /// This exception is thrown when the client is not authorized to perform an action
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.BadRequestException">
        /// This exception is thrown when the request is not formatted correctly.
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.InternalServerException">
        /// Thrown when an unexpected error occurs while processing the request
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.ResourceNotFoundException">
        /// Thrown when the requested resource does not exist
        /// </exception>
        /// <exception cref="Amazon.PartnerCentralAnalytics.Model.TooManyRequestsException">
        /// The request was denied due to request throttling. Reduce your request rate and retry
        /// with exponential backoff.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/partnercentral-analytics-2018-05-10/UntagResource">REST API Reference for UntagResource Operation</seealso>
        Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonPartnerCentralAnalyticsConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonPartnerCentralAnalyticsConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonPartnerCentralAnalyticsConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonPartnerCentralAnalyticsConfig to create AmazonPartnerCentralAnalyticsClient");
            }

            return awsCredentials == null ?
                    new AmazonPartnerCentralAnalyticsClient(serviceClientConfig) :
                    new AmazonPartnerCentralAnalyticsClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
