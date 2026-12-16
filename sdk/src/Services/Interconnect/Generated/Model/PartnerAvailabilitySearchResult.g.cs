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

namespace Amazon.Interconnect.Model
{
    /// <summary>
    /// The connectivity that one partner offers at the searched address.
    /// </summary>
    public partial class PartnerAvailabilitySearchResult
    {
        /// <summary>
        /// Gets and sets the property AvailableBandwidths. 
        /// <para>
        /// The bandwidths the partner offers at the address.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<string> AvailableBandwidths { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AvailableBandwidths property is set.
        /// </summary>
        internal bool IsSetAvailableBandwidths() => this.AvailableBandwidths != null && (this.AvailableBandwidths.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CanonicalAddress. 
        /// <para>
        /// The <a>Address</a> as standardized by the partner.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public Address CanonicalAddress { get; set; }

        /// <summary>
        /// Checks to see if the CanonicalAddress property is set.
        /// </summary>
        internal bool IsSetCanonicalAddress() => this.CanonicalAddress != null;

        /// <summary>
        /// Gets and sets the property EstimatedInstallationTime. 
        /// <para>
        /// The <a>EstimatedInstallationTime</a> for the partner to install connectivity at the
        /// address.
        /// </para>
        /// </summary>
        public EstimatedInstallationTime EstimatedInstallationTime { get; set; }

        /// <summary>
        /// Checks to see if the EstimatedInstallationTime property is set.
        /// </summary>
        internal bool IsSetEstimatedInstallationTime() => this.EstimatedInstallationTime != null;

        /// <summary>
        /// Gets and sets the property MoreInformationUri. 
        /// <para>
        /// A link to more information from the partner about connectivity at the address.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string MoreInformationUri { get; set; }

        /// <summary>
        /// Checks to see if the MoreInformationUri property is set.
        /// </summary>
        internal bool IsSetMoreInformationUri() => this.MoreInformationUri != null;

        /// <summary>
        /// Gets and sets the property PartnerId. 
        /// <para>
        /// The identifier of the partner.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string PartnerId { get; set; }

        /// <summary>
        /// Checks to see if the PartnerId property is set.
        /// </summary>
        internal bool IsSetPartnerId() => this.PartnerId != null;

        /// <summary>
        /// Gets and sets the property PartnerName. 
        /// <para>
        /// The name of the partner.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string PartnerName { get; set; }

        /// <summary>
        /// Checks to see if the PartnerName property is set.
        /// </summary>
        internal bool IsSetPartnerName() => this.PartnerName != null;

        /// <summary>
        /// Gets and sets the property PartnerPortal. 
        /// <para>
        /// A link to the partner's portal, where you can order connectivity at the address.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string PartnerPortal { get; set; }

        /// <summary>
        /// Checks to see if the PartnerPortal property is set.
        /// </summary>
        internal bool IsSetPartnerPortal() => this.PartnerPortal != null;

        /// <summary>
        /// Gets and sets the property PortTypes. 
        /// <para>
        /// The port types the partner offers at the address.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<string> PortTypes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the PortTypes property is set.
        /// </summary>
        internal bool IsSetPortTypes() => this.PortTypes != null && (this.PortTypes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Sla. 
        /// <para>
        /// The partner's service level agreement (SLA), as an availability percentage. For example,
        /// <c>99.95</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public double? Sla { get; set; }

        /// <summary>
        /// Checks to see if the Sla property is set.
        /// </summary>
        internal bool IsSetSla() => this.Sla.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The partner's coverage at the address. Possible values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ON_NET</c> – The address is on the partner's network.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NEAR_BY_FACILITY</c> – The partner has a facility near the address.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AVAILABLE</c> – The partner can provide connectivity at the address.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NOT_AVAILABLE</c> – The partner cannot provide connectivity at the address.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
