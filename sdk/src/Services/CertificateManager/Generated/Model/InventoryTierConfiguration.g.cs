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

namespace Amazon.CertificateManager.Model
{
    /// <summary>
    /// The organization's ACM plan, whether it is in effect yet, and any scheduled change
    /// to it.
    /// </summary>
    public partial class InventoryTierConfiguration
    {
        /// <summary>
        /// Gets and sets the property ScheduledChange. A change that is scheduled but not yet
        /// in effect: a move to a lower plan, or the end of the plan. Absent when no change is
        /// scheduled.
        /// </summary>
        public InventoryTierScheduledChange ScheduledChange { get; set; }

        /// <summary>
        /// Checks to see if the ScheduledChange property is set.
        /// </summary>
        internal bool IsSetScheduledChange() => this.ScheduledChange != null;

        /// <summary>
        /// Gets and sets the property Status. PENDING while a requested plan is not yet in effect,
        /// usually for a few seconds after PutInventoryConfiguration. ACTIVE after the plan takes
        /// effect. A scheduled downgrade or end of the plan shows as ACTIVE with a ScheduledChange.
        /// </summary>
        [AWSProperty(Required = true)]
        public InventoryTierStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Tier. The plan in effect, or, while Status is PENDING,
        /// the plan being applied.
        /// </summary>
        [AWSProperty(Required = true)]
        public InventoryTier Tier { get; set; }

        /// <summary>
        /// Checks to see if the Tier property is set.
        /// </summary>
        internal bool IsSetTier() => this.Tier != null;
    }
}
