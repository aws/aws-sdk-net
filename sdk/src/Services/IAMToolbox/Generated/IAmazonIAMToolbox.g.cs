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
using Amazon.IAMToolbox.Model;

#pragma warning disable CS1570

namespace Amazon.IAMToolbox
{
    /// <summary>
    /// <para>Interface for accessing IAMToolbox</para>
    ///
    /// Contains APIs to work with AWS Identity and Access Management (IAM).
    /// </summary>
    public partial interface IAmazonIAMToolbox : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IIAMToolboxPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the authorization details for a specific access denied request. The details
        /// include the request context, the evaluations performed, and the policies that were
        /// evaluated.
        /// 
        ///  
        /// <para>
        /// Use this operation to understand why a request was denied. Supported services include
        /// an authorization ID in the access denied error message. Pass that ID to this operation
        /// to retrieve the details.
        /// </para>
        ///  
        /// <para>
        /// To retrieve the content for a policy in the <c>policies</c> list, call <c>GetRequestAuthorizationPolicy</c>.
        /// </para>
        ///  
        /// <para>
        /// To test how the request would evaluate with one or more replacement policy documents,
        /// call <c>TestRequestAuthorizationPolicies</c>.
        /// </para>
        ///  
        /// <para>
        /// Authorization details are available for at least 24 hours after the denial.
        /// </para>
        ///  
        /// <para>
        /// To use this operation, you must have the <c>iam:GetRequestAuthorizationDetails</c>
        /// permission.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRequestAuthorizationDetails service method.</param>
        /// <returns>The response from the GetRequestAuthorizationDetails service method, as returned by IAMToolbox.</returns>
        /// <exception cref="Amazon.IAMToolbox.Model.AccessDeniedException">
        /// The caller does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.InternalServerException">
        /// An unexpected error occurred while processing the request. Try again.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.ResourceNotFoundException">
        /// The requested policy or authorization details do not exist in this region or have
        /// expired. Verify that the authorization ID from the access denied error message is
        /// correct and the call is made in the region where the denial occurred. Ensure that
        /// the calling principal belongs to the same account or organization as the original
        /// denied request. If you specified a policy URI, verify that it is from the <c>policies</c>
        /// list that <c>GetRequestAuthorizationDetails</c> returns for the same authorization
        /// ID.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.ValidationException">
        /// The request is malformed or is missing one or more required parameters. Check the
        /// request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/iam-toolbox-2018-05-10/GetRequestAuthorizationDetails">REST API Reference for GetRequestAuthorizationDetails Operation</seealso>
        GetRequestAuthorizationDetailsResponse GetRequestAuthorizationDetails(GetRequestAuthorizationDetailsRequest request);
#endif

        /// <summary>
        /// Retrieves the authorization details for a specific access denied request. The details
        /// include the request context, the evaluations performed, and the policies that were
        /// evaluated.
        /// 
        ///  
        /// <para>
        /// Use this operation to understand why a request was denied. Supported services include
        /// an authorization ID in the access denied error message. Pass that ID to this operation
        /// to retrieve the details.
        /// </para>
        ///  
        /// <para>
        /// To retrieve the content for a policy in the <c>policies</c> list, call <c>GetRequestAuthorizationPolicy</c>.
        /// </para>
        ///  
        /// <para>
        /// To test how the request would evaluate with one or more replacement policy documents,
        /// call <c>TestRequestAuthorizationPolicies</c>.
        /// </para>
        ///  
        /// <para>
        /// Authorization details are available for at least 24 hours after the denial.
        /// </para>
        ///  
        /// <para>
        /// To use this operation, you must have the <c>iam:GetRequestAuthorizationDetails</c>
        /// permission.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRequestAuthorizationDetails service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetRequestAuthorizationDetails service method, as returned by IAMToolbox.</returns>
        /// <exception cref="Amazon.IAMToolbox.Model.AccessDeniedException">
        /// The caller does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.InternalServerException">
        /// An unexpected error occurred while processing the request. Try again.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.ResourceNotFoundException">
        /// The requested policy or authorization details do not exist in this region or have
        /// expired. Verify that the authorization ID from the access denied error message is
        /// correct and the call is made in the region where the denial occurred. Ensure that
        /// the calling principal belongs to the same account or organization as the original
        /// denied request. If you specified a policy URI, verify that it is from the <c>policies</c>
        /// list that <c>GetRequestAuthorizationDetails</c> returns for the same authorization
        /// ID.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.ValidationException">
        /// The request is malformed or is missing one or more required parameters. Check the
        /// request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/iam-toolbox-2018-05-10/GetRequestAuthorizationDetails">REST API Reference for GetRequestAuthorizationDetails Operation</seealso>
        Task<GetRequestAuthorizationDetailsResponse> GetRequestAuthorizationDetailsAsync(GetRequestAuthorizationDetailsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a policy that was evaluated for a specific access denied request. The operation
        /// returns the structured JSON document of the policy that was captured with the original
        /// authorization request. It doesn't retrieve the current version of the policy.
        /// 
        ///  
        /// <para>
        /// For some AWS services and policy types, IAM might internally use an optimized version
        /// of the policy. The optimized policy contains only the parts of the policy that are
        /// necessary to evaluate the request. The optimization doesn't change the result of the
        /// evaluation. The returned policy document can differ from the original policy in the
        /// following ways:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Statements that apply to services that aren't involved in the authorization might
        /// be missing.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// In the statements that remain, the <c>Action</c> element might list only the actions
        /// required by the service to authorize your request.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If no statement is necessary to evaluate the request, IAM might replace the entire
        /// content of the policy with a single statement that has the <c>Sid</c> value <c>DummyImplicitDeny</c>.
        /// This statement uses <c>"Effect": "Allow"</c> with <c>"NotAction": "*"</c>, so it allows
        /// nothing.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// A <c>DummyImplicitDeny</c> statement doesn't mean that your policy is empty. Don't
        /// conclude from an optimized policy that a statement is missing from your policy, and
        /// don't use the returned document as a new version of the policy. To see the complete
        /// policy, use its source or its current version.
        /// </para>
        ///  
        /// <para>
        /// Specify the authorization ID from the access denied error message and the policy URI
        /// returned by <c>GetRequestAuthorizationDetails</c> for the same authorization ID.
        /// </para>
        ///  
        /// <para>
        /// To call <c>GetRequestAuthorizationPolicy</c>, the calling principal must belong to
        /// the organization recorded for the principal that made the denied request. If no organization
        /// was recorded, the calling principal must belong to the recorded account.
        /// </para>
        ///  
        /// <para>
        /// To use this operation, you must have the <c>iam:GetRequestAuthorizationPolicy</c>
        /// permission.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRequestAuthorizationPolicy service method.</param>
        /// <returns>The response from the GetRequestAuthorizationPolicy service method, as returned by IAMToolbox.</returns>
        /// <exception cref="Amazon.IAMToolbox.Model.AccessDeniedException">
        /// The caller does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.InternalServerException">
        /// An unexpected error occurred while processing the request. Try again.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.ResourceNotFoundException">
        /// The requested policy or authorization details do not exist in this region or have
        /// expired. Verify that the authorization ID from the access denied error message is
        /// correct and the call is made in the region where the denial occurred. Ensure that
        /// the calling principal belongs to the same account or organization as the original
        /// denied request. If you specified a policy URI, verify that it is from the <c>policies</c>
        /// list that <c>GetRequestAuthorizationDetails</c> returns for the same authorization
        /// ID.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.ValidationException">
        /// The request is malformed or is missing one or more required parameters. Check the
        /// request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/iam-toolbox-2018-05-10/GetRequestAuthorizationPolicy">REST API Reference for GetRequestAuthorizationPolicy Operation</seealso>
        GetRequestAuthorizationPolicyResponse GetRequestAuthorizationPolicy(GetRequestAuthorizationPolicyRequest request);
#endif

        /// <summary>
        /// Retrieves a policy that was evaluated for a specific access denied request. The operation
        /// returns the structured JSON document of the policy that was captured with the original
        /// authorization request. It doesn't retrieve the current version of the policy.
        /// 
        ///  
        /// <para>
        /// For some AWS services and policy types, IAM might internally use an optimized version
        /// of the policy. The optimized policy contains only the parts of the policy that are
        /// necessary to evaluate the request. The optimization doesn't change the result of the
        /// evaluation. The returned policy document can differ from the original policy in the
        /// following ways:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Statements that apply to services that aren't involved in the authorization might
        /// be missing.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// In the statements that remain, the <c>Action</c> element might list only the actions
        /// required by the service to authorize your request.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If no statement is necessary to evaluate the request, IAM might replace the entire
        /// content of the policy with a single statement that has the <c>Sid</c> value <c>DummyImplicitDeny</c>.
        /// This statement uses <c>"Effect": "Allow"</c> with <c>"NotAction": "*"</c>, so it allows
        /// nothing.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// A <c>DummyImplicitDeny</c> statement doesn't mean that your policy is empty. Don't
        /// conclude from an optimized policy that a statement is missing from your policy, and
        /// don't use the returned document as a new version of the policy. To see the complete
        /// policy, use its source or its current version.
        /// </para>
        ///  
        /// <para>
        /// Specify the authorization ID from the access denied error message and the policy URI
        /// returned by <c>GetRequestAuthorizationDetails</c> for the same authorization ID.
        /// </para>
        ///  
        /// <para>
        /// To call <c>GetRequestAuthorizationPolicy</c>, the calling principal must belong to
        /// the organization recorded for the principal that made the denied request. If no organization
        /// was recorded, the calling principal must belong to the recorded account.
        /// </para>
        ///  
        /// <para>
        /// To use this operation, you must have the <c>iam:GetRequestAuthorizationPolicy</c>
        /// permission.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRequestAuthorizationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetRequestAuthorizationPolicy service method, as returned by IAMToolbox.</returns>
        /// <exception cref="Amazon.IAMToolbox.Model.AccessDeniedException">
        /// The caller does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.InternalServerException">
        /// An unexpected error occurred while processing the request. Try again.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.ResourceNotFoundException">
        /// The requested policy or authorization details do not exist in this region or have
        /// expired. Verify that the authorization ID from the access denied error message is
        /// correct and the call is made in the region where the denial occurred. Ensure that
        /// the calling principal belongs to the same account or organization as the original
        /// denied request. If you specified a policy URI, verify that it is from the <c>policies</c>
        /// list that <c>GetRequestAuthorizationDetails</c> returns for the same authorization
        /// ID.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.ValidationException">
        /// The request is malformed or is missing one or more required parameters. Check the
        /// request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/iam-toolbox-2018-05-10/GetRequestAuthorizationPolicy">REST API Reference for GetRequestAuthorizationPolicy Operation</seealso>
        Task<GetRequestAuthorizationPolicyResponse> GetRequestAuthorizationPolicyAsync(GetRequestAuthorizationPolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Re-evaluates a copy of a captured authorization request after replacing one or more
        /// policies that were evaluated for the request. The operation uses the replacement documents
        /// that you provide and the captured versions of policies that you don't replace.
        /// 
        ///  
        /// <para>
        /// This operation doesn't update any policy, change the captured authorization data,
        /// or make the original AWS API request.
        /// </para>
        ///  
        /// <para>
        /// For each replacement, specify a policy URI returned by <c>GetRequestAuthorizationDetails</c>
        /// for the same authorization ID. For a managed policy, the URI is the policy ARN. For
        /// an inline policy, the URI is an identifier generated by AWS. Provide a complete replacement
        /// policy document as a JSON object. You can replace up to 10 policies in one request.
        /// </para>
        ///  
        /// <para>
        /// Returns the request context and the evaluations the service produces with the replacement
        /// documents and the captured versions of policies that you don't replace. The response
        /// doesn't include the policy list. Call <c>GetRequestAuthorizationDetails</c> to retrieve
        /// the original policy list.
        /// </para>
        ///  
        /// <para>
        /// To call <c>TestRequestAuthorizationPolicies</c>, the calling principal must belong
        /// to the organization recorded for the principal that made the denied request. If no
        /// organization was recorded, the calling principal must belong to the recorded account.
        /// </para>
        ///  
        /// <para>
        /// To use this operation, you must have the <c>iam:TestRequestAuthorizationPolicies</c>
        /// permission.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestRequestAuthorizationPolicies service method.</param>
        /// <returns>The response from the TestRequestAuthorizationPolicies service method, as returned by IAMToolbox.</returns>
        /// <exception cref="Amazon.IAMToolbox.Model.AccessDeniedException">
        /// The caller does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.InternalServerException">
        /// An unexpected error occurred while processing the request. Try again.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.ResourceNotFoundException">
        /// The requested policy or authorization details do not exist in this region or have
        /// expired. Verify that the authorization ID from the access denied error message is
        /// correct and the call is made in the region where the denial occurred. Ensure that
        /// the calling principal belongs to the same account or organization as the original
        /// denied request. If you specified a policy URI, verify that it is from the <c>policies</c>
        /// list that <c>GetRequestAuthorizationDetails</c> returns for the same authorization
        /// ID.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.ValidationException">
        /// The request is malformed or is missing one or more required parameters. Check the
        /// request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/iam-toolbox-2018-05-10/TestRequestAuthorizationPolicies">REST API Reference for TestRequestAuthorizationPolicies Operation</seealso>
        TestRequestAuthorizationPoliciesResponse TestRequestAuthorizationPolicies(TestRequestAuthorizationPoliciesRequest request);
#endif

        /// <summary>
        /// Re-evaluates a copy of a captured authorization request after replacing one or more
        /// policies that were evaluated for the request. The operation uses the replacement documents
        /// that you provide and the captured versions of policies that you don't replace.
        /// 
        ///  
        /// <para>
        /// This operation doesn't update any policy, change the captured authorization data,
        /// or make the original AWS API request.
        /// </para>
        ///  
        /// <para>
        /// For each replacement, specify a policy URI returned by <c>GetRequestAuthorizationDetails</c>
        /// for the same authorization ID. For a managed policy, the URI is the policy ARN. For
        /// an inline policy, the URI is an identifier generated by AWS. Provide a complete replacement
        /// policy document as a JSON object. You can replace up to 10 policies in one request.
        /// </para>
        ///  
        /// <para>
        /// Returns the request context and the evaluations the service produces with the replacement
        /// documents and the captured versions of policies that you don't replace. The response
        /// doesn't include the policy list. Call <c>GetRequestAuthorizationDetails</c> to retrieve
        /// the original policy list.
        /// </para>
        ///  
        /// <para>
        /// To call <c>TestRequestAuthorizationPolicies</c>, the calling principal must belong
        /// to the organization recorded for the principal that made the denied request. If no
        /// organization was recorded, the calling principal must belong to the recorded account.
        /// </para>
        ///  
        /// <para>
        /// To use this operation, you must have the <c>iam:TestRequestAuthorizationPolicies</c>
        /// permission.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TestRequestAuthorizationPolicies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TestRequestAuthorizationPolicies service method, as returned by IAMToolbox.</returns>
        /// <exception cref="Amazon.IAMToolbox.Model.AccessDeniedException">
        /// The caller does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.InternalServerException">
        /// An unexpected error occurred while processing the request. Try again.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.ResourceNotFoundException">
        /// The requested policy or authorization details do not exist in this region or have
        /// expired. Verify that the authorization ID from the access denied error message is
        /// correct and the call is made in the region where the denial occurred. Ensure that
        /// the calling principal belongs to the same account or organization as the original
        /// denied request. If you specified a policy URI, verify that it is from the <c>policies</c>
        /// list that <c>GetRequestAuthorizationDetails</c> returns for the same authorization
        /// ID.
        /// </exception>
        /// <exception cref="Amazon.IAMToolbox.Model.ValidationException">
        /// The request is malformed or is missing one or more required parameters. Check the
        /// request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/iam-toolbox-2018-05-10/TestRequestAuthorizationPolicies">REST API Reference for TestRequestAuthorizationPolicies Operation</seealso>
        Task<TestRequestAuthorizationPoliciesResponse> TestRequestAuthorizationPoliciesAsync(TestRequestAuthorizationPoliciesRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonIAMToolboxConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonIAMToolboxConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonIAMToolboxConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonIAMToolboxConfig to create AmazonIAMToolboxClient");
            }

            return awsCredentials == null ?
                    new AmazonIAMToolboxClient(serviceClientConfig) :
                    new AmazonIAMToolboxClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
