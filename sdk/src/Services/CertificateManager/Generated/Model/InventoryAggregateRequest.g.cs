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
    /// Selects one aggregate and carries its options. Only HighestFindingSeverity takes options.
    /// Each member returns the InventoryAggregateResult with the matching Aggregate: - ExpiryWindow:
    /// EXPIRY_WINDOW - IssuanceType: ISSUANCE_TYPE - Region: REGION - InUse: IN_USE - KeyAlgorithm:
    /// KEY_ALGORITHM - HighestFindingSeverity: HIGHEST_FINDING_SEVERITY
    /// </summary>
    public partial class InventoryAggregateRequest
    {
        /// <summary>
        /// Gets and sets the property ExpiryWindow. Requests expiry-window groups.
        /// </summary>
        public InventoryExpiryWindowOptions ExpiryWindow { get; set; }

        /// <summary>
        /// Checks to see if the ExpiryWindow property is set.
        /// </summary>
        internal bool IsSetExpiryWindow() => this.ExpiryWindow != null;

        /// <summary>
        /// Gets and sets the property HighestFindingSeverity. Requests groups by the highest
        /// severity among each certificate's open findings. Certificates whose findings have
        /// not been evaluated are counted in a NOT_EVALUATED group, so the groups sum to CertificateCount.
        /// </summary>
        public InventoryHighestFindingSeverityOptions HighestFindingSeverity { get; set; }

        /// <summary>
        /// Checks to see if the HighestFindingSeverity property is set.
        /// </summary>
        internal bool IsSetHighestFindingSeverity() => this.HighestFindingSeverity != null;

        /// <summary>
        /// Gets and sets the property InUse. Requests usage-presence groups.
        /// </summary>
        public InventoryInUseOptions InUse { get; set; }

        /// <summary>
        /// Checks to see if the InUse property is set.
        /// </summary>
        internal bool IsSetInUse() => this.InUse != null;

        /// <summary>
        /// Gets and sets the property IssuanceType. Requests issuance-type groups.
        /// </summary>
        public InventoryIssuanceTypeOptions IssuanceType { get; set; }

        /// <summary>
        /// Checks to see if the IssuanceType property is set.
        /// </summary>
        internal bool IsSetIssuanceType() => this.IssuanceType != null;

        /// <summary>
        /// Gets and sets the property KeyAlgorithm. Requests key-algorithm groups.
        /// </summary>
        public InventoryKeyAlgorithmOptions KeyAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the KeyAlgorithm property is set.
        /// </summary>
        internal bool IsSetKeyAlgorithm() => this.KeyAlgorithm != null;

        /// <summary>
        /// Gets and sets the property Region. Requests Region groups.
        /// </summary>
        public InventoryRegionOptions Region { get; set; }

        /// <summary>
        /// Checks to see if the Region property is set.
        /// </summary>
        internal bool IsSetRegion() => this.Region != null;
    }
}
