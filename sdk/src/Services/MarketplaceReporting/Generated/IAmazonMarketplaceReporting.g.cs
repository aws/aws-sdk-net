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
using Amazon.MarketplaceReporting.Model;

#pragma warning disable CS1570

namespace Amazon.MarketplaceReporting
{
    /// <summary>
    /// <para>Interface for accessing MarketplaceReporting</para>
    ///
    /// The Amazon Web Services Marketplace <c>GetBuyerDashboard</c> API enables you to get
    /// a procurement insights dashboard programmatically. The API gets the agreement and
    /// cost analysis dashboards with data for all of the Amazon Web Services accounts in
    /// your Amazon Web Services Organization. 
    /// 
    ///  
    /// <para>
    /// To use the Amazon Web Services Marketplace Reporting API, you must complete the following
    /// prerequisites:
    /// </para>
    ///  <ul> <li> 
    /// <para>
    /// Enable all features for your organization. For more information, see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_manage_org_support-all-features.html">Enabling
    /// all features for an organization with Organizations</a>, in the <i>Organizations User
    /// Guide</i>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// Call the service as the Organizations management account or an account registered
    /// as a delegated administrator for the procurement insights service.
    /// </para>
    ///  
    /// <para>
    /// For more information about management accounts, see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_tutorials_basic.html">Tutorial:
    /// Creating and configuring an organization</a> and <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs-manage_accounts_management.html">Managing
    /// the management account with Organizations</a>, both in the <i>Organizations User Guide</i>.
    /// </para>
    ///  
    /// <para>
    /// For more information about delegated administrators, see <a href="https://docs.aws.amazon.com/marketplace/latest/buyerguide/management-delegates.html">Using
    /// delegated administrators</a>, in the <i>Amazon Web Services Marketplace Buyer Guide</i>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// Create an IAM policy that enables the <c>aws-marketplace:GetBuyerDashboard</c> and
    /// <c>organizations:DescribeOrganization</c> permissions. In addition, the management
    /// account requires the <c>organizations:EnableAWSServiceAccess</c> and <c>iam:CreateServiceLinkedRole</c>
    /// permissions to create. For more information about creating the policy, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html">Policies
    /// and permissions in Identity and Access Management</a>, in the <i>IAM User Guide</i>.
    /// </para>
    ///  <note> 
    /// <para>
    /// Access can be shared only by registering the desired linked account as a delegated
    /// administrator. That requires <c>organizations:RegisterDelegatedAdministrator</c> <c>organizations:ListDelegatedAdministrators</c>
    /// and <c>organizations:DeregisterDelegatedAdministrator</c> permissions.
    /// </para>
    ///  </note> </li> <li> 
    /// <para>
    /// Use the Amazon Web Services Marketplace console to create the <c>AWSServiceRoleForProcurementInsightsPolicy</c>
    /// service-linked role. The role enables Amazon Web Services Marketplace procurement
    /// visibility integration. The management account requires an IAM policy with the <c>organizations:EnableAWSServiceAccess</c>
    /// and <c>iam:CreateServiceLinkedRole</c> permissions to create the service-linked role
    /// and enable the service access. For more information, see <a href="https://docs.aws.amazon.com/marketplace/latest/buyerguide/orgs-access-slr.html">Granting
    /// access to Organizations</a> and <a href="https://docs.aws.amazon.com/marketplace/latest/buyerguide/buyer-service-linked-role-procurement.html">Service-linked
    /// role to share procurement data</a> in the <i>Amazon Web Services Marketplace Buyer
    /// Guide</i>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// After creating the service-linked role, you must enable trusted access that grants
    /// Amazon Web Services Marketplace permission to access data from your Organizations.
    /// For more information, see <a href="https://docs.aws.amazon.com/marketplace/latest/buyerguide/orgs-access-slr.html">Granting
    /// access to Organizations</a> in the <i>Amazon Web Services Marketplace Buyer Guide</i>.
    /// </para>
    ///  </li> </ul>
    /// </summary>
    public partial interface IAmazonMarketplaceReporting : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IMarketplaceReportingPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a data subscription that delivers a seller dataset to an S3 bucket in the
        /// caller's AWS account on a schedule. The delivery destination is validated before the
        /// subscription is created: the service performs a test write to the bucket as its delivery
        /// principal using the supplied KMS key. Subscriptions are immutable; delete and recreate
        /// to change one.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDataSubscription service method.</param>
        /// <returns>The response from the CreateDataSubscription service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ConflictException">
        /// An active data subscription with the same dataset, delivery method, and destination
        /// already exists for the caller.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.IdempotentParameterMismatchException">
        /// The supplied clientToken was used on a prior successful request with different parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.KmsKeyAccessException">
        /// The KMS key is not usable by the delivery principal for the destination bucket. Check
        /// the key policy.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.S3AccessException">
        /// The destination S3 bucket is not accessible to the delivery principal. Check the bucket
        /// policy and ownership.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ServiceQuotaExceededException">
        /// Creating the data subscription would exceed the per-dataset subscription quota for
        /// the caller.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/CreateDataSubscription">REST API Reference for CreateDataSubscription Operation</seealso>
        CreateDataSubscriptionResponse CreateDataSubscription(CreateDataSubscriptionRequest request);
#endif

        /// <summary>
        /// Creates a data subscription that delivers a seller dataset to an S3 bucket in the
        /// caller's AWS account on a schedule. The delivery destination is validated before the
        /// subscription is created: the service performs a test write to the bucket as its delivery
        /// principal using the supplied KMS key. Subscriptions are immutable; delete and recreate
        /// to change one.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDataSubscription service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateDataSubscription service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ConflictException">
        /// An active data subscription with the same dataset, delivery method, and destination
        /// already exists for the caller.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.IdempotentParameterMismatchException">
        /// The supplied clientToken was used on a prior successful request with different parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.KmsKeyAccessException">
        /// The KMS key is not usable by the delivery principal for the destination bucket. Check
        /// the key policy.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.S3AccessException">
        /// The destination S3 bucket is not accessible to the delivery principal. Check the bucket
        /// policy and ownership.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ServiceQuotaExceededException">
        /// Creating the data subscription would exceed the per-dataset subscription quota for
        /// the caller.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/CreateDataSubscription">REST API Reference for CreateDataSubscription Operation</seealso>
        Task<CreateDataSubscriptionResponse> CreateDataSubscriptionAsync(CreateDataSubscriptionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a data subscription owned by the calling account. Delivery stops immediately;
        /// data already delivered stays in the caller's bucket. Deleting an already-deleted subscription
        /// succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDataSubscription service method.</param>
        /// <returns>The response from the DeleteDataSubscription service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ResourceNotFoundException">
        /// The requested data subscription does not exist or is not owned by the calling account.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/DeleteDataSubscription">REST API Reference for DeleteDataSubscription Operation</seealso>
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
        /// <returns>The response from the DeleteDataSubscription service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ResourceNotFoundException">
        /// The requested data subscription does not exist or is not owned by the calling account.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/DeleteDataSubscription">REST API Reference for DeleteDataSubscription Operation</seealso>
        Task<DeleteDataSubscriptionResponse> DeleteDataSubscriptionAsync(DeleteDataSubscriptionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Generates an embedding URL for an Amazon QuickSight dashboard for an anonymous user.
        /// 
        ///  <note> 
        /// <para>
        /// This API is available only to Amazon Web Services Organization management accounts
        /// or delegated administrators registered for the procurement insights (<c>procurement-insights.marketplace.amazonaws.com</c>)
        /// feature.
        /// </para>
        ///  </note> 
        /// <para>
        /// The following rules apply to a generated URL:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// It contains a temporary bearer token, valid for 5 minutes after it is generated. Once
        /// redeemed within that period, it cannot be re-used again.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// It has a session lifetime of one hour. The 5-minute validity period runs separately
        /// from the session lifetime.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetBuyerDashboard service method.</param>
        /// <returns>The response from the GetBuyerDashboard service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/GetBuyerDashboard">REST API Reference for GetBuyerDashboard Operation</seealso>
        GetBuyerDashboardResponse GetBuyerDashboard(GetBuyerDashboardRequest request);
#endif

        /// <summary>
        /// Generates an embedding URL for an Amazon QuickSight dashboard for an anonymous user.
        /// 
        ///  <note> 
        /// <para>
        /// This API is available only to Amazon Web Services Organization management accounts
        /// or delegated administrators registered for the procurement insights (<c>procurement-insights.marketplace.amazonaws.com</c>)
        /// feature.
        /// </para>
        ///  </note> 
        /// <para>
        /// The following rules apply to a generated URL:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// It contains a temporary bearer token, valid for 5 minutes after it is generated. Once
        /// redeemed within that period, it cannot be re-used again.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// It has a session lifetime of one hour. The 5-minute validity period runs separately
        /// from the session lifetime.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetBuyerDashboard service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetBuyerDashboard service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/GetBuyerDashboard">REST API Reference for GetBuyerDashboard Operation</seealso>
        Task<GetBuyerDashboardResponse> GetBuyerDashboardAsync(GetBuyerDashboardRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the full details of a data subscription owned by the calling account, including
        /// its delivery status and how far delivery has progressed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDataSubscription service method.</param>
        /// <returns>The response from the GetDataSubscription service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ResourceNotFoundException">
        /// The requested data subscription does not exist or is not owned by the calling account.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/GetDataSubscription">REST API Reference for GetDataSubscription Operation</seealso>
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
        /// <returns>The response from the GetDataSubscription service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ResourceNotFoundException">
        /// The requested data subscription does not exist or is not owned by the calling account.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/GetDataSubscription">REST API Reference for GetDataSubscription Operation</seealso>
        Task<GetDataSubscriptionResponse> GetDataSubscriptionAsync(GetDataSubscriptionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the data subscriptions owned by the calling account. Deleted subscriptions are
        /// not listed; use GetDataSubscription to retrieve a deleted subscription by its ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDataSubscriptions service method.</param>
        /// <returns>The response from the ListDataSubscriptions service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/ListDataSubscriptions">REST API Reference for ListDataSubscriptions Operation</seealso>
        ListDataSubscriptionsResponse ListDataSubscriptions(ListDataSubscriptionsRequest request);
#endif

        /// <summary>
        /// Lists the data subscriptions owned by the calling account. Deleted subscriptions are
        /// not listed; use GetDataSubscription to retrieve a deleted subscription by its ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDataSubscriptions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDataSubscriptions service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/ListDataSubscriptions">REST API Reference for ListDataSubscriptions Operation</seealso>
        Task<ListDataSubscriptionsResponse> ListDataSubscriptionsAsync(ListDataSubscriptionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags on a data subscription owned by the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ResourceNotFoundException">
        /// The requested data subscription does not exist or is not owned by the calling account.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request);
#endif

        /// <summary>
        /// Lists the tags on a data subscription owned by the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ResourceNotFoundException">
        /// The requested data subscription does not exist or is not owned by the calling account.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds or overwrites tags on a data subscription owned by the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ResourceNotFoundException">
        /// The requested data subscription does not exist or is not owned by the calling account.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/TagResource">REST API Reference for TagResource Operation</seealso>
        TagResourceResponse TagResource(TagResourceRequest request);
#endif

        /// <summary>
        /// Adds or overwrites tags on a data subscription owned by the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ResourceNotFoundException">
        /// The requested data subscription does not exist or is not owned by the calling account.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/TagResource">REST API Reference for TagResource Operation</seealso>
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes the named tag keys from a data subscription owned by the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ResourceNotFoundException">
        /// The requested data subscription does not exist or is not owned by the calling account.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/UntagResource">REST API Reference for UntagResource Operation</seealso>
        UntagResourceResponse UntagResource(UntagResourceRequest request);
#endif

        /// <summary>
        /// Removes the named tag keys from a data subscription owned by the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by MarketplaceReporting.</returns>
        /// <exception cref="Amazon.MarketplaceReporting.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.BadRequestException">
        /// The request is malformed, or it contains an error such as an invalid parameter. Ensure
        /// the request has all required parameters.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.InternalServerException">
        /// The operation failed due to a server error.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ResourceNotFoundException">
        /// The requested data subscription does not exist or is not owned by the calling account.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.ThrottlingException">
        /// The request was throttled. Retry with exponential backoff.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceReporting.Model.UnauthorizedException">
        /// You do not have permission to perform this action.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-reporting-2018-05-10/UntagResource">REST API Reference for UntagResource Operation</seealso>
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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonMarketplaceReportingConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonMarketplaceReportingConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonMarketplaceReportingConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonMarketplaceReportingConfig to create AmazonMarketplaceReportingClient");
            }

            return awsCredentials == null ?
                    new AmazonMarketplaceReportingClient(serviceClientConfig) :
                    new AmazonMarketplaceReportingClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
