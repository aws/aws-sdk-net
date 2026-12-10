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
    /// Container for the parameters to the GetPartnerAvailabilitySearch operation. Retrieves
    /// the status and results of a partner availability search started with <a>StartPartnerAvailabilitySearch</a>.
    /// <para> Partners add results as they respond. While the search is still running, the
    /// response contains the results received so far. </para> <para> The search and its results
    /// remain available for 24 hours after the search starts. </para>
    /// </summary>
    public partial class GetPartnerAvailabilitySearchRequest : AmazonInterconnectRequest
    {
        /// <summary>
        /// Gets and sets the property SearchIdentifier. 
        /// <para>
        /// The identifier of the search, as returned by <a>StartPartnerAvailabilitySearch</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 36, Max = 36)]
        public string SearchIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the SearchIdentifier property is set.
        /// </summary>
        internal bool IsSetSearchIdentifier() => this.SearchIdentifier != null;
    }
}
