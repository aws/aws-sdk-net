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

namespace Amazon.BackupExternal.Model
{
    /// <summary>
    /// The configuration for an Oracle database cluster.
    /// </summary>
    public partial class ResourceProviderConfigurationForOracledbCluster
    {
        /// <summary>
        /// Gets and sets the property AlternativeEndpoint. Alternative endpoint used if the SCAN
        /// endpoint is not directly reachable.
        /// </summary>
        [AWSProperty(Min = 1, Max = 253)]
        public string AlternativeEndpoint { get; set; }

        /// <summary>
        /// Checks to see if the AlternativeEndpoint property is set.
        /// </summary>
        internal bool IsSetAlternativeEndpoint() => this.AlternativeEndpoint != null;

        /// <summary>
        /// Gets and sets the property Endpoint. SCAN endpoint used to connect to the cluster.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 253)]
        public string Endpoint { get; set; }

        /// <summary>
        /// Checks to see if the Endpoint property is set.
        /// </summary>
        internal bool IsSetEndpoint() => this.Endpoint != null;
    }
}
