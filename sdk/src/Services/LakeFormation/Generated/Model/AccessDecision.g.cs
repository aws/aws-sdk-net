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

namespace Amazon.LakeFormation.Model
{
    /// <summary>
    /// A principal's effective access on a resource.
    /// </summary>
    public partial class AccessDecision
    {
        /// <summary>
        /// Gets and sets the property AuthorizedActions. 
        /// <para>
        /// The actions the principal is authorized to perform on the resource.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> AuthorizedActions { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AuthorizedActions property is set.
        /// </summary>
        internal bool IsSetAuthorizedActions() => this.AuthorizedActions != null && (this.AuthorizedActions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ContributingGrants. 
        /// <para>
        /// The permissions that contributed to the principal's access.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<AccessContribution> ContributingGrants { get; set; } = AWSConfigs.InitializeCollections ? new List<AccessContribution>() : null;

        /// <summary>
        /// Checks to see if the ContributingGrants property is set.
        /// </summary>
        internal bool IsSetContributingGrants() => this.ContributingGrants != null && (this.ContributingGrants.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ContributingRLSPolicies. 
        /// <para>
        /// The row-level security policies that filter the principal's rows.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<RLSContribution> ContributingRLSPolicies { get; set; } = AWSConfigs.InitializeCollections ? new List<RLSContribution>() : null;

        /// <summary>
        /// Checks to see if the ContributingRLSPolicies property is set.
        /// </summary>
        internal bool IsSetContributingRLSPolicies() => this.ContributingRLSPolicies != null && (this.ContributingRLSPolicies.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Principal. 
        /// <para>
        /// The principal.
        /// </para>
        /// </summary>
        public DataLakePrincipal Principal { get; set; }

        /// <summary>
        /// Checks to see if the Principal property is set.
        /// </summary>
        internal bool IsSetPrincipal() => this.Principal != null;

        /// <summary>
        /// Gets and sets the property SelectActionDetails. 
        /// <para>
        /// Details about the principal's <c>SELECT</c> access on the table.
        /// </para>
        /// </summary>
        public SelectActionDetails SelectActionDetails { get; set; }

        /// <summary>
        /// Checks to see if the SelectActionDetails property is set.
        /// </summary>
        internal bool IsSetSelectActionDetails() => this.SelectActionDetails != null;
    }
}
