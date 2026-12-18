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

namespace Amazon.CODA.Model
{
    /// <summary>
    /// Container for the parameters to the CreateCapability operation. Creates a capability:
    /// a permission template that you can bundle in a package and delegate. If the request
    /// would exceed your quota for capabilities, the operation fails with <c>ServiceQuotaExceededException</c>.
    /// </summary>
    public partial class CreateCapabilityRequest : AmazonCODARequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property DefaultRoleName. 
        /// <para>
        /// The default name for the IAM role provisioned in linked accounts.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string DefaultRoleName { get; set; }

        /// <summary>
        /// Checks to see if the DefaultRoleName property is set.
        /// </summary>
        internal bool IsSetDefaultRoleName() => this.DefaultRoleName != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the capability. In a delegation that includes the capability, it
        /// is returned only to the service provider that created the delegation.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property ManagedPolicyArns. 
        /// <para>
        /// The ARNs of the Amazon Web Services managed policies to attach to the role. Each ARN
        /// must identify an existing Amazon Web Services managed policy.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public List<string> ManagedPolicyArns { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ManagedPolicyArns property is set.
        /// </summary>
        internal bool IsSetManagedPolicyArns() => this.ManagedPolicyArns != null && (this.ManagedPolicyArns.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the capability. Names do not have to be unique.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property ParameterDefinitions. 
        /// <para>
        /// The parameters that the capability accepts.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 5)]
        public List<CapabilityParameterDefinition> ParameterDefinitions { get; set; } = AWSConfigs.InitializeCollections ? new List<CapabilityParameterDefinition>() : null;

        /// <summary>
        /// Checks to see if the ParameterDefinitions property is set.
        /// </summary>
        internal bool IsSetParameterDefinitions() => this.ParameterDefinitions != null && (this.ParameterDefinitions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PolicyDocument. 
        /// <para>
        /// The inline IAM policy template of the capability. String values can use <c>{{AccountId}}</c>,
        /// which resolves to the account that each role is created in, and <c>{{params.&lt;name&gt;}}</c>,
        /// where <c>&lt;name&gt;</c> is a parameter declared in <c>ParameterDefinitions</c>.
        /// If the template contains any other <c>{{...}}</c> text, the request fails. With its
        /// variables resolved, the document must be a valid IAM identity-based policy of at most
        /// 10,240 characters, not counting white space.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 20480)]
        public string PolicyDocument { get; set; }

        /// <summary>
        /// Checks to see if the PolicyDocument property is set.
        /// </summary>
        internal bool IsSetPolicyDocument() => this.PolicyDocument != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to attach to the capability.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of the capability. A <c>DELEGATION_AND_ACCESS</c> capability must specify
        /// <c>ManagedPolicyArns</c>, <c>PolicyDocument</c>, or both. A <c>DELEGATION_ONLY</c>
        /// capability cannot specify <c>DefaultRoleName</c>, <c>ManagedPolicyArns</c>, or <c>PolicyDocument</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public CapabilityType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
