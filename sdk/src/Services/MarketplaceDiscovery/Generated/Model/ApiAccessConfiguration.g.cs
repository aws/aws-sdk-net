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

namespace Amazon.MarketplaceDiscovery.Model
{
    /// <summary>
    /// Describes one way that you can access the endpoints of an API fulfillment option:
    /// by registering with the seller, or by paying per request.
    /// </summary>
    public partial class ApiAccessConfiguration
    {
        /// <summary>
        /// Gets and sets the property AgenticCommerce. 
        /// <para>
        /// Your agent pays for each request through a supported payment protocol. You don't register
        /// with the seller or use credentials that the seller issues.
        /// </para>
        /// </summary>
        public ApiAgenticCommerceConfiguration AgenticCommerce { get; set; }

        /// <summary>
        /// Checks to see if the AgenticCommerce property is set.
        /// </summary>
        internal bool IsSetAgenticCommerce() => this.AgenticCommerce != null;

        /// <summary>
        /// Gets and sets the property RegistrationWithSeller. 
        /// <para>
        /// You register with the seller and call the endpoints with credentials that the seller
        /// issues.
        /// </para>
        /// </summary>
        public ApiRegistrationWithSellerConfiguration RegistrationWithSeller { get; set; }

        /// <summary>
        /// Checks to see if the RegistrationWithSeller property is set.
        /// </summary>
        internal bool IsSetRegistrationWithSeller() => this.RegistrationWithSeller != null;
    }
}
