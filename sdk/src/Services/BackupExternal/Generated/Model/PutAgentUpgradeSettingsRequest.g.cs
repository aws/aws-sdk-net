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
    /// Container for the parameters to the PutAgentUpgradeSettings operation. Configures
    /// per-appliance daily auto-upgrade settings. When `EnableAutoUpgrade` is true, `StartHourUtc`
    /// and `EndHourUtc` are required and define the daily UTC window during which the appliance
    /// may be upgraded automatically. The upgrade fires once daily at a random time within
    /// the configured window. Validation rules: - If EnableAutoUpgrade=true, StartHourUtc
    /// and EndHourUtc MUST both be provided. - If EnableAutoUpgrade=false, StartHourUtc and
    /// EndHourUtc are ignored. - Wrap-around is supported (e.g., StartHourUtc=22, EndHourUtc=4
    /// means 10pm-4am UTC). - Window must be ≥1 hour (StartHourUtc != EndHourUtc).
    /// </summary>
    public partial class PutAgentUpgradeSettingsRequest : AmazonBackupExternalRequest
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
        /// Gets and sets the property EnableAutoUpgrade. Specifies whether automatic agent upgrades
        /// are enabled for the appliance.
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? EnableAutoUpgrade { get; set; }

        /// <summary>
        /// Checks to see if the EnableAutoUpgrade property is set.
        /// </summary>
        internal bool IsSetEnableAutoUpgrade() => this.EnableAutoUpgrade.HasValue;

        /// <summary>
        /// Gets and sets the property EndHourUtc.
        /// </summary>
        [AWSProperty(Min = 0, Max = 23)]
        public int? EndHourUtc { get; set; }

        /// <summary>
        /// Checks to see if the EndHourUtc property is set.
        /// </summary>
        internal bool IsSetEndHourUtc() => this.EndHourUtc.HasValue;

        /// <summary>
        /// Gets and sets the property StartHourUtc.
        /// </summary>
        [AWSProperty(Min = 0, Max = 23)]
        public int? StartHourUtc { get; set; }

        /// <summary>
        /// Checks to see if the StartHourUtc property is set.
        /// </summary>
        internal bool IsSetStartHourUtc() => this.StartHourUtc.HasValue;
    }
}
