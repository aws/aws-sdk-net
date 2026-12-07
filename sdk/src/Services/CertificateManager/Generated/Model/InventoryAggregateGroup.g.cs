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
    /// A group in an aggregate result. For EXPIRY_WINDOW, Value is absent, and MinDays and
    /// MaxDays bound the window. The expired group has MaxDays -1 and no MinDays. The 91
    /// or more group has MinDays 91 and no MaxDays. For ranked aggregates, MinDays and MaxDays
    /// are absent.
    /// </summary>
    public partial class InventoryAggregateGroup
    {
        /// <summary>
        /// Gets and sets the property Count. The number of certificates in the group.
        /// </summary>
        [AWSProperty(Required = true)]
        public long? Count { get; set; }

        /// <summary>
        /// Checks to see if the Count property is set.
        /// </summary>
        internal bool IsSetCount() => this.Count.HasValue;

        /// <summary>
        /// Gets and sets the property MaxDays. Inclusive upper bound, in whole days remaining.
        /// On the expired EXPIRY_WINDOW group, it is -1. This means the certificate had already
        /// expired: its NotAfter is before the result's UpdatedAt. That group has no MinDays.
        /// -1 is the only negative value. Absent on the 91 or more group.
        /// </summary>
        public int? MaxDays { get; set; }

        /// <summary>
        /// Checks to see if the MaxDays property is set.
        /// </summary>
        internal bool IsSetMaxDays() => this.MaxDays.HasValue;

        /// <summary>
        /// Gets and sets the property MinDays. Inclusive lower bound, in whole days remaining.
        /// Absent on the expired EXPIRY_WINDOW group, which has MaxDays -1.
        /// </summary>
        public int? MinDays { get; set; }

        /// <summary>
        /// Checks to see if the MinDays property is set.
        /// </summary>
        internal bool IsSetMinDays() => this.MinDays.HasValue;

        /// <summary>
        /// Gets and sets the property Value. The group key for a ranked aggregate: - ISSUANCE_TYPE:
        /// the IssuanceType value. - REGION: the Region code. - IN_USE: "true" or "false". -
        /// KEY_ALGORITHM: the InventoryKeyAlgorithm value. - HIGHEST_FINDING_SEVERITY: the CertificateHealthSeverity
        /// value. Absent for EXPIRY_WINDOW. Clients must accept values they do not know. 1 to
        /// 256 characters.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
