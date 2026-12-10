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
    /// Container for the parameters to the StartPartnerAvailabilitySearch operation. Starts
    /// a search for Last Mile partners that can provide connectivity at the specified address.
    /// <para> The search runs in the background. Use <a>GetPartnerAvailabilitySearch</a>
    /// with the returned identifier to get the results. </para> <important> <para> By calling
    /// <c>StartPartnerAvailabilitySearch</c>, you authorize Amazon Web Services to share
    /// the address, Amazon Web Services Region, and bandwidth in your request with the partners
    /// that Amazon Web Services queries for availability. You certify that you have the authority
    /// to share this information. Providing the partner with your information might involve
    /// transferring it to another country or region. </para> </important>
    /// </summary>
    public partial class StartPartnerAvailabilitySearchRequest : AmazonInterconnectRequest
    {
        /// <summary>
        /// Gets and sets the property Address. 
        /// <para>
        /// The <a>Address</a> to search for partner connectivity.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public Address Address { get; set; }

        /// <summary>
        /// Checks to see if the Address property is set.
        /// </summary>
        internal bool IsSetAddress() => this.Address != null;

        /// <summary>
        /// Gets and sets the property Bandwidth. 
        /// <para>
        /// Limit results to partners that offer this bandwidth, for example <c>1Gbps</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 8)]
        public string Bandwidth { get; set; }

        /// <summary>
        /// Checks to see if the Bandwidth property is set.
        /// </summary>
        internal bool IsSetBandwidth() => this.Bandwidth != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier to ensure that the operation completes no more
        /// than one time. If this token matches a previous request, the service returns the result
        /// of the original request and does not start a new search.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;
    }
}
