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
    /// Container for the parameters to the AssociateDisk operation. Associates a disk with
    /// the specified appliance node for data or metadata storage.
    /// </summary>
    public partial class AssociateDiskRequest : AmazonBackupExternalRequest
    {
        /// <summary>
        /// Gets and sets the property ApplianceArn. The Amazon Resource Name (ARN) of the appliance.
        /// </summary>
        [AWSProperty(Required = true, Max = 256)]
        public string ApplianceArn { get; set; }

        /// <summary>
        /// Checks to see if the ApplianceArn property is set.
        /// </summary>
        internal bool IsSetApplianceArn() => this.ApplianceArn != null;

        /// <summary>
        /// Gets and sets the property DiskIdentifier. The identifier of the disk attached to
        /// the appliance node.
        /// </summary>
        [AWSProperty(Required = true)]
        public string DiskIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DiskIdentifier property is set.
        /// </summary>
        internal bool IsSetDiskIdentifier() => this.DiskIdentifier != null;

        /// <summary>
        /// Gets and sets the property DiskType. The type of storage provided by the disk.
        /// </summary>
        [AWSProperty(Required = true)]
        public DiskType DiskType { get; set; }

        /// <summary>
        /// Checks to see if the DiskType property is set.
        /// </summary>
        internal bool IsSetDiskType() => this.DiskType != null;

        /// <summary>
        /// Gets and sets the property NodeArn. The Amazon Resource Name (ARN) of the appliance
        /// node.
        /// </summary>
        [AWSProperty(Required = true, Max = 256)]
        public string NodeArn { get; set; }

        /// <summary>
        /// Checks to see if the NodeArn property is set.
        /// </summary>
        internal bool IsSetNodeArn() => this.NodeArn != null;
    }
}
