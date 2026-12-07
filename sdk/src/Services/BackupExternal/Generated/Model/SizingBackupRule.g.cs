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
    /// Describes a backup rule used to calculate appliance sizing recommendations.
    /// </summary>
    public partial class SizingBackupRule
    {
        /// <summary>
        /// Gets and sets the property DeleteAfterDays. The backup retention period used in the
        /// sizing calculation, in days.
        /// </summary>
        [AWSProperty(Min = 1, Max = 36500)]
        public long? DeleteAfterDays { get; set; }

        /// <summary>
        /// Checks to see if the DeleteAfterDays property is set.
        /// </summary>
        internal bool IsSetDeleteAfterDays() => this.DeleteAfterDays.HasValue;

        /// <summary>
        /// Gets and sets the property EnableContinuousBackup. Specifies whether continuous backup
        /// is included in the sizing calculation.
        /// </summary>
        public bool? EnableContinuousBackup { get; set; }

        /// <summary>
        /// Checks to see if the EnableContinuousBackup property is set.
        /// </summary>
        internal bool IsSetEnableContinuousBackup() => this.EnableContinuousBackup.HasValue;

        /// <summary>
        /// Gets and sets the property Frequency. The interval between backups, in the units specified
        /// by `FrequencyUnit`. Specify `Frequency` and `FrequencyUnit` together.
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? Frequency { get; set; }

        /// <summary>
        /// Checks to see if the Frequency property is set.
        /// </summary>
        internal bool IsSetFrequency() => this.Frequency.HasValue;

        /// <summary>
        /// Gets and sets the property FrequencyUnit. The unit of the backup frequency specified
        /// by `Frequency`.
        /// </summary>
        public SizingIntervalUnit FrequencyUnit { get; set; }

        /// <summary>
        /// Checks to see if the FrequencyUnit property is set.
        /// </summary>
        internal bool IsSetFrequencyUnit() => this.FrequencyUnit != null;

        /// <summary>
        /// Gets and sets the property LogBackupFrequencyInMinutes. The interval between log backups
        /// used in the sizing calculation, in minutes.
        /// </summary>
        [AWSProperty(Min = 15, Max = 1440)]
        public int? LogBackupFrequencyInMinutes { get; set; }

        /// <summary>
        /// Checks to see if the LogBackupFrequencyInMinutes property is set.
        /// </summary>
        internal bool IsSetLogBackupFrequencyInMinutes() => this.LogBackupFrequencyInMinutes.HasValue;
    }
}
