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
    /// The network-attached storage (NAS) backup configuration used to calculate appliance
    /// sizing recommendations.
    /// </summary>
    public partial class SizingNasBackupConfiguration
    {
        /// <summary>
        /// Gets and sets the property BackupRules. The backup rules used in the sizing calculation.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 5)]
        public List<SizingBackupRule> BackupRules { get; set; } = AWSConfigs.InitializeCollections ? new List<SizingBackupRule>() : null;

        /// <summary>
        /// Checks to see if the BackupRules property is set.
        /// </summary>
        internal bool IsSetBackupRules() => this.BackupRules != null && (this.BackupRules.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DataProfile. The data profile of the network-attached storage
        /// (NAS) workload used in the sizing calculation.
        /// </summary>
        [AWSProperty(Required = true)]
        public SizingNasDataProfile DataProfile { get; set; }

        /// <summary>
        /// Checks to see if the DataProfile property is set.
        /// </summary>
        internal bool IsSetDataProfile() => this.DataProfile != null;

        /// <summary>
        /// Gets and sets the property InitialFileCountInMillions. The initial number of files
        /// in the network-attached storage (NAS) workload, in millions.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 100000)]
        public double? InitialFileCountInMillions { get; set; }

        /// <summary>
        /// Checks to see if the InitialFileCountInMillions property is set.
        /// </summary>
        internal bool IsSetInitialFileCountInMillions() => this.InitialFileCountInMillions.HasValue;
    }
}
