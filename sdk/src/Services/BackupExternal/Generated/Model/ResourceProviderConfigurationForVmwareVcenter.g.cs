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
    /// The configuration for a VMware vCenter Server.
    /// </summary>
    public partial class ResourceProviderConfigurationForVmwareVcenter
    {
        /// <summary>
        /// Gets and sets the property Endpoint.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 253)]
        public string Endpoint { get; set; }

        /// <summary>
        /// Checks to see if the Endpoint property is set.
        /// </summary>
        internal bool IsSetEndpoint() => this.Endpoint != null;

        /// <summary>
        /// Gets and sets the property MaxConcurrentStreamsPerDatastore. Maximum number of concurrent
        /// backup streams per datastore.
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? MaxConcurrentStreamsPerDatastore { get; set; }

        /// <summary>
        /// Checks to see if the MaxConcurrentStreamsPerDatastore property is set.
        /// </summary>
        internal bool IsSetMaxConcurrentStreamsPerDatastore() => this.MaxConcurrentStreamsPerDatastore.HasValue;

        /// <summary>
        /// Gets and sets the property MaxConcurrentVmBackups. Maximum number of VMs that can
        /// be backed up concurrently from a vCenter.
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? MaxConcurrentVmBackups { get; set; }

        /// <summary>
        /// Checks to see if the MaxConcurrentVmBackups property is set.
        /// </summary>
        internal bool IsSetMaxConcurrentVmBackups() => this.MaxConcurrentVmBackups.HasValue;

        /// <summary>
        /// Gets and sets the property MinFreeDatastoreSpaceForBackupGB. Minimum GB of free datastore
        /// space required for a backup to proceed. Only one of percentage or GB may be passed.
        /// </summary>
        [AWSProperty(Min = 0)]
        public double? MinFreeDatastoreSpaceForBackupGB { get; set; }

        /// <summary>
        /// Checks to see if the MinFreeDatastoreSpaceForBackupGB property is set.
        /// </summary>
        internal bool IsSetMinFreeDatastoreSpaceForBackupGB() => this.MinFreeDatastoreSpaceForBackupGB.HasValue;

        /// <summary>
        /// Gets and sets the property MinFreeDatastoreSpaceForBackupPercentage. Minimum percentage
        /// of free datastore space required for a backup to proceed. Only one of percentage or
        /// GB may be passed.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public double? MinFreeDatastoreSpaceForBackupPercentage { get; set; }

        /// <summary>
        /// Checks to see if the MinFreeDatastoreSpaceForBackupPercentage property is set.
        /// </summary>
        internal bool IsSetMinFreeDatastoreSpaceForBackupPercentage() => this.MinFreeDatastoreSpaceForBackupPercentage.HasValue;
    }
}
