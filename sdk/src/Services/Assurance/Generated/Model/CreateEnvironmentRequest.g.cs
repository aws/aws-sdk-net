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
    /// Container for the parameters to the CreateEnvironment operation. Creates a new governance
    /// environment with the specified name and service role. If you provide <c>identityStore</c>,
    /// AWS Assurance creates an IAM Identity Center managed application for the environment.
    /// </summary>
    public partial class CreateEnvironmentRequest : AmazonAssuranceRequest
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
        /// Gets and sets the property DomainPrefix. 
        /// <para>
        /// The optional custom domain prefix for the environment portal URL. The prefix must
        /// be unique within the AWS Region. If you don't specify a prefix, AWS Assurance uses
        /// the environment ID. You can't change the prefix after you create the environment.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 64)]
        public string DomainPrefix { get; set; }

        /// <summary>
        /// Checks to see if the DomainPrefix property is set.
        /// </summary>
        internal bool IsSetDomainPrefix() => this.DomainPrefix != null;

        /// <summary>
        /// Gets and sets the property EnvironmentName. 
        /// <para>
        /// The name of the environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string EnvironmentName { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentName property is set.
        /// </summary>
        internal bool IsSetEnvironmentName() => this.EnvironmentName != null;

        /// <summary>
        /// Gets and sets the property EnvironmentScope. 
        /// <para>
        /// The set of AWS accounts that the new environment evaluates. If you omit the scope,
        /// AWS Assurance uses <c>SINGLE_ACCOUNT</c>. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ORGANIZATION</c> – Evaluates the member accounts in your organization in AWS Organizations.
        /// Call this operation from the management account or a delegated administrator account,
        /// with trusted access for AWS Assurance turned on.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SINGLE_ACCOUNT</c> – Evaluates only the account where you create the environment.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public EnvironmentScope EnvironmentScope { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentScope property is set.
        /// </summary>
        internal bool IsSetEnvironmentScope() => this.EnvironmentScope != null;

        /// <summary>
        /// Gets and sets the property IdentityStore. 
        /// <para>
        /// The identity store configuration.
        /// </para>
        /// </summary>
        public IdentityStoreConfig IdentityStore { get; set; }

        /// <summary>
        /// Checks to see if the IdentityStore property is set.
        /// </summary>
        internal bool IsSetIdentityStore() => this.IdentityStore != null;

        /// <summary>
        /// Gets and sets the property KmsKeyArn. 
        /// <para>
        /// The ARN of an optional AWS KMS key that encrypts evidence. The AWS Assurance service
        /// role must have <c>kms:Decrypt</c> and <c>kms:GenerateDataKey</c> permissions on this
        /// key.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string KmsKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyArn property is set.
        /// </summary>
        internal bool IsSetKmsKeyArn() => this.KmsKeyArn != null;

        /// <summary>
        /// Gets and sets the property OperatorRole. 
        /// <para>
        /// The AWS Identity and Access Management (IAM) role that AWS Assurance assumes to issue
        /// temporary credentials to operators who use your application. You must specify this
        /// role to support operator sessions. The role's trust policy must allow the AWS Assurance
        /// service principal to call <c>sts:AssumeRole</c>.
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
        /// The organizational units to scope the organization environment's evaluation to. Only
        /// valid when the environment scope is ORGANIZATION. When omitted, the entire organization
        /// is in scope. Must contain at least one OU when provided. Accounts in nested OUs under
        /// a listed OU are included.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 10)]
        public List<string> OrganizationalUnitIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the OrganizationalUnitIds property is set.
        /// </summary>
        internal bool IsSetOrganizationalUnitIds() => this.OrganizationalUnitIds != null && (this.OrganizationalUnitIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Regions. 
        /// <para>
        /// The AWS Regions to evaluate across. When empty or omitted, the environment evaluates
        /// all generally available Regions in the partition. Applies to all accounts in scope.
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

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags attached to the resource, as key-value pairs.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
