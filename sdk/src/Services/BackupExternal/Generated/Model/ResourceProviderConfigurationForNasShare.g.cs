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
    /// The configuration for a network-attached storage (NAS) share.
    /// </summary>
    public partial class ResourceProviderConfigurationForNasShare
    {
        /// <summary>
        /// Gets and sets the property Protocol. The network protocol used to access the network-attached
        /// storage (NAS) share.
        /// </summary>
        [AWSProperty(Required = true)]
        public NasProtocol Protocol { get; set; }

        /// <summary>
        /// Checks to see if the Protocol property is set.
        /// </summary>
        internal bool IsSetProtocol() => this.Protocol != null;

        /// <summary>
        /// Gets and sets the property SharePath. NAS share path (e.g., "10.0.0.1:/nfs_share"
        /// or "//10.0.0.1/smb_share").
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string SharePath { get; set; }

        /// <summary>
        /// Checks to see if the SharePath property is set.
        /// </summary>
        internal bool IsSetSharePath() => this.SharePath != null;
    }
}
