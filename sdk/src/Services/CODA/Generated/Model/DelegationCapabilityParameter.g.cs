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
    /// Per-capability inputs for one capability in a delegation: parameter values and an
    /// IAM role name. On AcceptDelegation, an entry must set a member other than <c>CapabilityArn</c>.
    /// On CreateDelegation, an entry that sets no other member has no effect.
    /// </summary>
    public partial class DelegationCapabilityParameter
    {
        /// <summary>
        /// Gets and sets the property CapabilityArn. 
        /// <para>
        /// The ARN of the capability that the entry applies to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string CapabilityArn { get; set; }

        /// <summary>
        /// Checks to see if the CapabilityArn property is set.
        /// </summary>
        internal bool IsSetCapabilityArn() => this.CapabilityArn != null;

        /// <summary>
        /// Gets and sets the property Parameters. 
        /// <para>
        /// Values for the capability's parameters, each naming one of its parameter definitions.
        /// You can set this member only on CreateDelegation, and the values cannot be changed
        /// after creation.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 5)]
        public List<ParameterValue> Parameters { get; set; } = AWSConfigs.InitializeCollections ? new List<ParameterValue>() : null;

        /// <summary>
        /// Checks to see if the Parameters property is set.
        /// </summary>
        internal bool IsSetParameters() => this.Parameters != null && (this.Parameters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RoleName. 
        /// <para>
        /// The name of the IAM role to provision in linked accounts for the capability. On CreateDelegation,
        /// the name replaces the capability's <c>DefaultRoleName</c>. On AcceptDelegation, it
        /// replaces the name set on CreateDelegation.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string RoleName { get; set; }

        /// <summary>
        /// Checks to see if the RoleName property is set.
        /// </summary>
        internal bool IsSetRoleName() => this.RoleName != null;
    }
}
