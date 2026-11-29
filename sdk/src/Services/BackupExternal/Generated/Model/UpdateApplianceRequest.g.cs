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
    /// Container for the parameters to the UpdateAppliance operation. Updates the name, configuration,
    /// or operation mode of the specified appliance.
    /// </summary>
    public partial class UpdateApplianceRequest : AmazonBackupExternalRequest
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
        /// Gets and sets the property ApplianceIamRoleArn. The Amazon Resource Name (ARN) of
        /// the AWS Identity and Access Management (IAM) role used by the appliance.
        /// </summary>
        [AWSProperty(Max = 256)]
        public string ApplianceIamRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the ApplianceIamRoleArn property is set.
        /// </summary>
        internal bool IsSetApplianceIamRoleArn() => this.ApplianceIamRoleArn != null;

        /// <summary>
        /// Gets and sets the property ApplianceName. The name of the appliance.
        /// </summary>
        public string ApplianceName { get; set; }

        /// <summary>
        /// Checks to see if the ApplianceName property is set.
        /// </summary>
        internal bool IsSetApplianceName() => this.ApplianceName != null;

        /// <summary>
        /// Gets and sets the property ApplianceOperationMode. The operation mode of the appliance.
        /// </summary>
        public ApplianceOperationModeForUpdate ApplianceOperationMode { get; set; }

        /// <summary>
        /// Checks to see if the ApplianceOperationMode property is set.
        /// </summary>
        internal bool IsSetApplianceOperationMode() => this.ApplianceOperationMode != null;

        /// <summary>
        /// Gets and sets the property NetworkConfiguration. The network configuration of the
        /// appliance.
        /// </summary>
        public ApplianceNetworkConfigurationForUpdate NetworkConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the NetworkConfiguration property is set.
        /// </summary>
        internal bool IsSetNetworkConfiguration() => this.NetworkConfiguration != null;

        /// <summary>
        /// Gets and sets the property NodeFaultTolerance. The number of node failures that the
        /// appliance can tolerate.
        /// </summary>
        public int? NodeFaultTolerance { get; set; }

        /// <summary>
        /// Checks to see if the NodeFaultTolerance property is set.
        /// </summary>
        internal bool IsSetNodeFaultTolerance() => this.NodeFaultTolerance.HasValue;
    }
}
