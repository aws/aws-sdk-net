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
    /// A capability grant as returned by ListCapabilityGrants. For full detail, call GetCapabilityGrant.
    /// </summary>
    public partial class CapabilityGrantSummary
    {
        /// <summary>
        /// Gets and sets the property CapabilityArn. 
        /// <para>
        /// The ARN of the capability that the grant was issued against.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string CapabilityArn { get; set; }

        /// <summary>
        /// Checks to see if the CapabilityArn property is set.
        /// </summary>
        internal bool IsSetCapabilityArn() => this.CapabilityArn != null;

        /// <summary>
        /// Gets and sets the property CapabilityGrantArn. 
        /// <para>
        /// The ARN of the grant.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string CapabilityGrantArn { get; set; }

        /// <summary>
        /// Checks to see if the CapabilityGrantArn property is set.
        /// </summary>
        internal bool IsSetCapabilityGrantArn() => this.CapabilityGrantArn != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the grant was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DelegationArn. 
        /// <para>
        /// The ARN of the delegation that the grant belongs to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string DelegationArn { get; set; }

        /// <summary>
        /// Checks to see if the DelegationArn property is set.
        /// </summary>
        internal bool IsSetDelegationArn() => this.DelegationArn != null;

        /// <summary>
        /// Gets and sets the property ExpiresAt. 
        /// <para>
        /// The delegation's expiration date and time when the grant was created. A renewal does
        /// not update this value; for the current expiration, see the delegation's <c>ExpiresAt</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property LinkedAccountArn. 
        /// <para>
        /// The ARN of the linked account that the grant is for. For a <c>DELEGATION_AND_ACCESS</c>
        /// grant, the grant's IAM role is in this account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string LinkedAccountArn { get; set; }

        /// <summary>
        /// Checks to see if the LinkedAccountArn property is set.
        /// </summary>
        internal bool IsSetLinkedAccountArn() => this.LinkedAccountArn != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the grant.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public GrantStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of the grant.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public GrantType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time when the grant was last updated.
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
