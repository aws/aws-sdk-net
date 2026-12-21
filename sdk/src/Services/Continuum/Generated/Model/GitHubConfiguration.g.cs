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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// Configuration for a GitHub.com integration. Authorize it with either an OAuth authorization
    /// code or an organization owner's access token.
    /// </summary>
    public partial class GitHubConfiguration
    {
        /// <summary>
        /// Gets and sets the property AccessToken. 
        /// <para>
        /// A GitHub access token used to establish the integration in place of <c>authorization</c>.
        /// Set exactly one of <c>authorization</c> and <c>accessToken</c>. Requires <c>organizationName</c>.
        /// Write-only; not stored or returned after creation.
        /// </para>
        ///  
        /// <para>
        /// Use a fine-grained personal access token that an owner of the GitHub organization
        /// created, with read access to Organization Administration. The Continuum GitHub App
        /// must be installed on the organization.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4096)]
        public string AccessToken { get; set; }

        /// <summary>
        /// Checks to see if the AccessToken property is set.
        /// </summary>
        internal bool IsSetAccessToken() => this.AccessToken != null;

        /// <summary>
        /// Gets and sets the property Authorization. 
        /// <para>
        /// OAuth authorization used to establish the integration. Optional when <c>accessToken</c>
        /// is set. Set exactly one of <c>authorization</c> and <c>accessToken</c>. Not returned
        /// on read operations.
        /// </para>
        /// </summary>
        public GitHubAuthorizationConfiguration Authorization { get; set; }

        /// <summary>
        /// Checks to see if the Authorization property is set.
        /// </summary>
        internal bool IsSetAuthorization() => this.Authorization != null;

        /// <summary>
        /// Gets and sets the property OrganizationName. 
        /// <para>
        /// Optional name of the GitHub organization to associate with the integration. If omitted,
        /// the integration is associated with the authenticated user's personal account.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 39)]
        public string OrganizationName { get; set; }

        /// <summary>
        /// Checks to see if the OrganizationName property is set.
        /// </summary>
        internal bool IsSetOrganizationName() => this.OrganizationName != null;
    }
}
