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
    /// This is the response object from the StartPartnerAvailabilitySearch operation.
    /// </summary>
    public partial class StartPartnerAvailabilitySearchResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CanonicalAddress. 
        /// <para>
        /// The standardized form of the requested <a>Address</a> that the search uses.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public Address CanonicalAddress { get; set; }

        /// <summary>
        /// Checks to see if the CanonicalAddress property is set.
        /// </summary>
        internal bool IsSetCanonicalAddress() => this.CanonicalAddress != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The identifier of the search.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 36, Max = 36)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;
    }
}
