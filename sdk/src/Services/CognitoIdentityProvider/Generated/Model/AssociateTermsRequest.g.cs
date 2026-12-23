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
    /// Container for the parameters to the AssociateTerms operation. Assigns a set of Amazon
    /// Cognito terms documents to an app client. The app client then displays links to those
    /// documents in the sign-up page of managed login. You can assign one set of terms documents
    /// to multiple app clients and reuse a single set across your user pool. <para> An app
    /// client displays one set of terms documents for each <c>TermsName</c>, for example
    /// one <c>terms-of-use</c> document and one <c>privacy-policy</c> document. When the
    /// app client is already assigned another set with the same <c>TermsName</c>, this operation
    /// moves it to the requested set in one step. The set that the app client left remains
    /// in your user pool, even when it has no other app clients. You can assign it to app
    /// clients again, or delete it. </para> <para> When the <c>TermsName</c> differs, the
    /// app client keeps its existing assignment and gains an additional one. </para> <para>
    /// When the app client is already assigned the requested terms documents, this operation
    /// changes nothing and returns the existing assignment. </para> <para> You can assign
    /// a set of terms documents to a maximum of 100 app clients. For more information about
    /// quotas, see <a href="https://docs.aws.amazon.com/cognito/latest/developerguide/quotas.html">Quotas
    /// in Amazon Cognito</a>. </para> <para> For more information, see <a href="https://docs.aws.amazon.com/cognito/latest/developerguide/cognito-user-pools-managed-login.html#managed-login-terms-documents">Terms
    /// documents</a>. </para> <note> <para> Amazon Cognito evaluates Identity and Access
    /// Management (IAM) policies in requests for this API operation. For this operation,
    /// you must use IAM credentials to authorize requests, and you must grant yourself the
    /// corresponding IAM permission in a policy. </para> <para> <b>Learn more</b> </para>
    /// <ul> <li> <para> <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_aws-signing.html">Signing
    /// Amazon Web Services API Requests</a> </para> </li> <li> <para> <a href="https://docs.aws.amazon.com/cognito/latest/developerguide/user-pools-API-operations.html">Using
    /// the Amazon Cognito user pools API and user pool endpoints</a> </para> </li> </ul>
    /// </note>
    /// </summary>
    public partial class AssociateTermsRequest : AmazonCognitoIdentityProviderRequest
    {
        /// <summary>
        /// Gets and sets the property ClientId. 
        /// <para>
        /// The ID of the app client that you want to display the requested terms documents. Must
        /// be an app client in the requested user pool.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 128)]
        public string ClientId { get; set; }

        /// <summary>
        /// Checks to see if the ClientId property is set.
        /// </summary>
        internal bool IsSetClientId() => this.ClientId != null;

        /// <summary>
        /// Gets and sets the property TermsId. 
        /// <para>
        /// The ID of the terms documents that you want the app client to display.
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
        /// The ID of the user pool that contains the terms documents and the app client.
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
