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

namespace Amazon.RDS.Model
{
    /// <summary>
    /// Container for the parameters to the ModifyDataGroup operation. Modifies the settings
    /// of a data group. You can enable the data group endpoint, rename it, or disable it.
    /// <para> You can modify a data group only when its status is <c>active</c>. To move
    /// a data group to another DB cluster, use <c>MoveDataGroup</c>. </para>
    /// </summary>
    public partial class ModifyDataGroupRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property DataGroupEndpointName. 
        /// <para>
        /// The name of the data group endpoint. The name must be unique in your Amazon Web Services
        /// account in the current Amazon Web Services Region.
        /// </para>
        ///  
        /// <para>
        /// To rename an existing endpoint, specify the new name without <c>EnableEndpoint</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string DataGroupEndpointName { get; set; }

        /// <summary>
        /// Checks to see if the DataGroupEndpointName property is set.
        /// </summary>
        internal bool IsSetDataGroupEndpointName() => this.DataGroupEndpointName != null;

        /// <summary>
        /// Gets and sets the property DataGroupIdentifier. 
        /// <para>
        /// The data group to modify. You can specify:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The data group identifier.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The data group ARN.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string DataGroupIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DataGroupIdentifier property is set.
        /// </summary>
        internal bool IsSetDataGroupIdentifier() => this.DataGroupIdentifier != null;

        /// <summary>
        /// Gets and sets the property EnableEndpoint. 
        /// <para>
        /// Specifies whether to enable the data group endpoint. To enable the endpoint, specify
        /// <c>true</c> and <c>DataGroupEndpointName</c>. To disable it, specify <c>false</c>.
        /// </para>
        /// </summary>
        public bool? EnableEndpoint { get; set; }

        /// <summary>
        /// Checks to see if the EnableEndpoint property is set.
        /// </summary>
        internal bool IsSetEnableEndpoint() => this.EnableEndpoint.HasValue;
    }
}
