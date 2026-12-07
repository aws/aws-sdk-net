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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateEnvironment operation. Updates a governance
    /// environment.
    /// </summary>
    public partial class UpdateEnvironmentRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the environment.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 512)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property EnvironmentArn. 
        /// <para>
        /// The ARN of this governance environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 2048)]
        public string EnvironmentArn { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentArn property is set.
        /// </summary>
        internal bool IsSetEnvironmentArn() => this.EnvironmentArn != null;

        /// <summary>
        /// Gets and sets the property EnvironmentScope. 
        /// <para>
        /// The set of AWS accounts this environment evaluates.
        /// </para>
        ///  
        /// <para>
        /// ORGANIZATION: convert the environment into an organization environment. Only valid
        /// when the environment is owned by the organization's management account and AWS Organizations
        /// trusted access for AWS Assurance is enabled; you must be in that organization. Idempotent
        /// when the scope is already ORGANIZATION.
        /// </para>
        ///  
        /// <para>
        /// SINGLE_ACCOUNT: revert the environment to evaluating only its own account. This operation
        /// is idempotent when the scope is already SINGLE_ACCOUNT. After this change, the environment
        /// no longer evaluates organization member accounts.
        /// </para>
        ///  
        /// <para>
        /// null or omitted: leaves the environment's scope unchanged.
        /// </para>
        /// </summary>
        public EnvironmentScope EnvironmentScope { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentScope property is set.
        /// </summary>
        internal bool IsSetEnvironmentScope() => this.EnvironmentScope != null;

        /// <summary>
        /// Gets and sets the property IdentityStore. 
        /// <para>
        /// The update to the identity store configuration. You can provide a new configuration
        /// or disable the identity store.
        /// </para>
        /// </summary>
        public IdentityStoreUpdate IdentityStore { get; set; }

        /// <summary>
        /// Checks to see if the IdentityStore property is set.
        /// </summary>
        internal bool IsSetIdentityStore() => this.IdentityStore != null;

        /// <summary>
        /// Gets and sets the property KmsKeyArn. 
        /// <para>
        /// The ARN of the AWS KMS key that encrypts evidence. To change the key, specify a new
        /// ARN. To remove the key, specify an empty string.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 2048)]
        public string KmsKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyArn property is set.
        /// </summary>
        internal bool IsSetKmsKeyArn() => this.KmsKeyArn != null;

        /// <summary>
        /// Gets and sets the property OperatorRole. 
        /// <para>
        /// The IAM role that AWS Assurance assumes to issue temporary credentials to operators
        /// who use your application. The role's trust policy must allow the AWS Assurance service
        /// principal to call <c>sts:AssumeRole</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string OperatorRole { get; set; }

        /// <summary>
        /// Checks to see if the OperatorRole property is set.
        /// </summary>
        internal bool IsSetOperatorRole() => this.OperatorRole != null;

        /// <summary>
        /// Gets and sets the property OrganizationalUnitIds. 
        /// <para>
        /// The replacement organizational unit scope for the environment. Provide a replacement
        /// list of organizational units, or set cleared to evaluate the entire organization.
        /// Only valid on an organization environment, or together with a scope change to ORGANIZATION.
        /// Null or omitted leaves organizational unit scoping unchanged.
        /// </para>
        /// </summary>
        public OrganizationalUnitIdsUpdate OrganizationalUnitIds { get; set; }

        /// <summary>
        /// Checks to see if the OrganizationalUnitIds property is set.
        /// </summary>
        internal bool IsSetOrganizationalUnitIds() => this.OrganizationalUnitIds != null;

        /// <summary>
        /// Gets and sets the property Regions. 
        /// <para>
        /// The AWS Regions to evaluate across. Replaces existing list. Send empty list to revert
        /// to all generally available Regions in the partition.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public List<string> Regions { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Regions property is set.
        /// </summary>
        internal bool IsSetRegions() => this.Regions != null && (this.Regions.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
