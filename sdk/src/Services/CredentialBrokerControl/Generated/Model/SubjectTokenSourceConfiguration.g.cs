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

namespace Amazon.CredentialBrokerControl.Model
{
    /// <summary>
    /// Where an on-behalf-of token exchange gets the subject token. The token identifying
    /// the user the exchanged token will represent. Set exactly one member.
    /// </summary>
    public partial class SubjectTokenSourceConfiguration
    {
        /// <summary>
        /// Gets and sets the property CredentialProvider. 
        /// <para>
        /// Use an end-user token stored by the credential provider named here as the subject.
        /// </para>
        /// </summary>
        public string CredentialProvider { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProvider property is set.
        /// </summary>
        internal bool IsSetCredentialProvider() => this.CredentialProvider != null;

        /// <summary>
        /// Gets and sets the property CredentialProviderSelf. 
        /// <para>
        /// Use this provider's own stored end-user token as the subject, so that the same provider
        /// both obtains the user's token and exchanges it. Requires the provider to allow the
        /// <c>AUTHORIZATION_CODE</c> grant.
        /// </para>
        /// </summary>
        public CredentialBrokerSelfSubjectTokenSource CredentialProviderSelf { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderSelf property is set.
        /// </summary>
        internal bool IsSetCredentialProviderSelf() => this.CredentialProviderSelf != null;

        /// <summary>
        /// Gets and sets the property IamIdentityCenter. 
        /// <para>
        /// Use the identity in the caller's IAM Identity Center session as the subject.
        /// </para>
        /// </summary>
        public Unit IamIdentityCenter { get; set; }

        /// <summary>
        /// Checks to see if the IamIdentityCenter property is set.
        /// </summary>
        internal bool IsSetIamIdentityCenter() => this.IamIdentityCenter != null;
    }
}
