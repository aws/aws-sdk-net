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
    /// Describes a workload used to calculate appliance sizing recommendations.
    /// </summary>
    public partial class SizingWorkload
    {
        /// <summary>
        /// Gets and sets the property AnnualGrowthRatePercent. The annual growth rate of the
        /// workload, as a percentage.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 500)]
        public double? AnnualGrowthRatePercent { get; set; }

        /// <summary>
        /// Checks to see if the AnnualGrowthRatePercent property is set.
        /// </summary>
        internal bool IsSetAnnualGrowthRatePercent() => this.AnnualGrowthRatePercent.HasValue;

        /// <summary>
        /// Gets and sets the property BackupConfiguration. The backup configuration for the workload
        /// used in the sizing calculation.
        /// </summary>
        [AWSProperty(Required = true)]
        public SizingBackupConfiguration BackupConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the BackupConfiguration property is set.
        /// </summary>
        internal bool IsSetBackupConfiguration() => this.BackupConfiguration != null;

        /// <summary>
        /// Gets and sets the property ChangeRatePercent. The percentage of the workload's data
        /// that changes each day.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 100)]
        public double? ChangeRatePercent { get; set; }

        /// <summary>
        /// Checks to see if the ChangeRatePercent property is set.
        /// </summary>
        internal bool IsSetChangeRatePercent() => this.ChangeRatePercent.HasValue;

        /// <summary>
        /// Gets and sets the property CompletionWindowMinutes. The backup completion window for
        /// the workload, in minutes.
        /// </summary>
        [AWSProperty(Min = 120, Max = 52560000)]
        public int? CompletionWindowMinutes { get; set; }

        /// <summary>
        /// Checks to see if the CompletionWindowMinutes property is set.
        /// </summary>
        internal bool IsSetCompletionWindowMinutes() => this.CompletionWindowMinutes.HasValue;

        /// <summary>
        /// Gets and sets the property EnableCopyToCloud. Specifies whether copying backups to
        /// the cloud is included in the sizing calculation.
        /// </summary>
        public bool? EnableCopyToCloud { get; set; }

        /// <summary>
        /// Checks to see if the EnableCopyToCloud property is set.
        /// </summary>
        internal bool IsSetEnableCopyToCloud() => this.EnableCopyToCloud.HasValue;

        /// <summary>
        /// Gets and sets the property InitialSizeTiB. The initial size of the workload, in tebibytes
        /// (TiB).
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 100000)]
        public double? InitialSizeTiB { get; set; }

        /// <summary>
        /// Checks to see if the InitialSizeTiB property is set.
        /// </summary>
        internal bool IsSetInitialSizeTiB() => this.InitialSizeTiB.HasValue;
    }
}
