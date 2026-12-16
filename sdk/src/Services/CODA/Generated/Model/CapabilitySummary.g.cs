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
    /// A capability as returned by ListCapabilities. For full detail, call GetCapability.
    /// </summary>
    public partial class CapabilitySummary
    {
        /// <summary>
        /// Gets and sets the property CapabilityArn. 
        /// <para>
        /// The ARN of the capability.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string CapabilityArn { get; set; }

        /// <summary>
        /// Checks to see if the CapabilityArn property is set.
        /// </summary>
        internal bool IsSetCapabilityArn() => this.CapabilityArn != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the capability was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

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
        /// A description of the capability.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the capability.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property OwnerType. 
        /// <para>
        /// The type of owner of the capability.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public OwnerType OwnerType { get; set; }

        /// <summary>
        /// Checks to see if the OwnerType property is set.
        /// </summary>
        internal bool IsSetOwnerType() => this.OwnerType != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of the capability.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public CapabilityType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time when the capability was last updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
