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
    /// Container for the parameters to the CreateAppliance operation. Creates an appliance
    /// with the specified network configuration and returns its activation information.
    /// </summary>
    public partial class CreateApplianceRequest : AmazonBackupExternalRequest
    {
        /// <summary>
        /// Gets and sets the property ApplianceIamRoleArn. The Amazon Resource Name (ARN) of
        /// the AWS Identity and Access Management (IAM) role used by the appliance.
        /// </summary>
        [AWSProperty(Required = true, Max = 256)]
        public string ApplianceIamRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the ApplianceIamRoleArn property is set.
        /// </summary>
        internal bool IsSetApplianceIamRoleArn() => this.ApplianceIamRoleArn != null;

        /// <summary>
        /// Gets and sets the property ApplianceName. The name of the appliance.
        /// </summary>
        [AWSProperty(Required = true)]
        public string ApplianceName { get; set; }

        /// <summary>
        /// Checks to see if the ApplianceName property is set.
        /// </summary>
        internal bool IsSetApplianceName() => this.ApplianceName != null;

        /// <summary>
        /// Gets and sets the property ClientToken. A unique, case-sensitive identifier that you
        /// provide to ensure that the request is idempotent.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property EnvironmentType. The environment in which the appliance
        /// runs.
        /// </summary>
        [AWSProperty(Required = true)]
        public ApplianceEnvironmentType EnvironmentType { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentType property is set.
        /// </summary>
        internal bool IsSetEnvironmentType() => this.EnvironmentType != null;

        /// <summary>
        /// Gets and sets the property NetworkConfiguration. The network configuration of the
        /// appliance.
        /// </summary>
        [AWSProperty(Required = true)]
        public ApplianceNetworkConfigurationForCreate NetworkConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the NetworkConfiguration property is set.
        /// </summary>
        internal bool IsSetNetworkConfiguration() => this.NetworkConfiguration != null;

        /// <summary>
        /// Gets and sets the property NodeFaultTolerance. The number of node failures that the
        /// appliance can tolerate.
        /// </summary>
        [AWSProperty(Required = true)]
        public int? NodeFaultTolerance { get; set; }

        /// <summary>
        /// Checks to see if the NodeFaultTolerance property is set.
        /// </summary>
        internal bool IsSetNodeFaultTolerance() => this.NodeFaultTolerance.HasValue;

        /// <summary>
        /// Gets and sets the property Tags. The tags to associate with the appliance.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 200)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
