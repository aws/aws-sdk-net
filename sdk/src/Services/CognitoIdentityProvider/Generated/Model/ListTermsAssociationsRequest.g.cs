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
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

#pragma warning disable CS0612,CS0618,CS1570

namespace Amazon.CognitoIdentityProvider.Model
{
    /// <summary>
    /// Container for the parameters to the ListTermsAssociations operation. Returns the app
    /// clients that display a set of terms documents. Results are paginated. To retrieve
    /// additional results, present the pagination token from the response in a new request
    /// with the same parameters. <para> A pagination token is bound to the user pool and
    /// the terms documents that you requested it with. To list the app clients of another
    /// set of terms documents, start a new request without a pagination token. </para> <para>
    /// When the requested terms documents don't exist in the requested user pool, this operation
    /// returns a <c>ResourceNotFoundException</c> error. </para> <para> For more information,
    /// see <a href="https://docs.aws.amazon.com/cognito/latest/developerguide/cognito-user-pools-managed-login.html#managed-login-terms-documents">Terms
    /// documents</a>. </para> <note> <para> Amazon Cognito evaluates Identity and Access
    /// Management (IAM) policies in requests for this API operation. For this operation,
    /// you must use IAM credentials to authorize requests, and you must grant yourself the
    /// corresponding IAM permission in a policy. </para> <para> <b>Learn more</b> </para>
    /// <ul> <li> <para> <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_aws-signing.html">Signing
    /// Amazon Web Services API Requests</a> </para> </li> <li> <para> <a href="https://docs.aws.amazon.com/cognito/latest/developerguide/user-pools-API-operations.html">Using
    /// the Amazon Cognito user pools API and user pool endpoints</a> </para> </li> </ul>
    /// </note>
    /// </summary>
    public partial class ListTermsAssociationsRequest : AmazonCognitoIdentityProviderRequest
    {
        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of app clients that you want Amazon Cognito to return in the response.
        /// When you don't provide a value, Amazon Cognito returns up to 60 app clients.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 60)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// This API operation returns a limited number of results. The pagination token is an
        /// identifier that you can present in an additional API request with the same parameters.
        /// When you include the pagination token, Amazon Cognito returns the next set of items
        /// after the current list. Subsequent requests return a new pagination token. By use
        /// of this token, you can paginate through the full list of items.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 131072)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property TermsId. 
        /// <para>
        /// The ID of the terms documents whose app clients you want to list.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string TermsId { get; set; }

        /// <summary>
        /// Checks to see if the TermsId property is set.
        /// </summary>
        internal bool IsSetTermsId() => this.TermsId != null;

        /// <summary>
        /// Gets and sets the property UserPoolId. 
        /// <para>
        /// The ID of the user pool that contains the terms documents.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 55)]
        public string UserPoolId { get; set; }

        /// <summary>
        /// Checks to see if the UserPoolId property is set.
        /// </summary>
        internal bool IsSetUserPoolId() => this.UserPoolId != null;
    }
}
