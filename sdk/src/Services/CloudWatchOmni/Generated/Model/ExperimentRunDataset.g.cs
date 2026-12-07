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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// The dataset a run tested. Runs of one experiment can test different datasets.
    /// </summary>
    public partial class ExperimentRunDataset
    {
        /// <summary>
        /// Gets and sets the property CaseCount. The number of cases the run will report. Cases
        /// that are never reported count as not run. Output only for hosted runs.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100000)]
        public int? CaseCount { get; set; }

        /// <summary>
        /// Checks to see if the CaseCount property is set.
        /// </summary>
        internal bool IsSetCaseCount() => this.CaseCount.HasValue;

        /// <summary>
        /// Gets and sets the property ContentHash. A SHA-256 hash of the dataset's content, in
        /// the form sha256:&lt;64 hex digits>. Output only for hosted runs.
        /// </summary>
        public string ContentHash { get; set; }

        /// <summary>
        /// Checks to see if the ContentHash property is set.
        /// </summary>
        internal bool IsSetContentHash() => this.ContentHash != null;

        /// <summary>
        /// Gets and sets the property Id. The ID of the dataset, from 1 to 256 characters. Required
        /// for AGENTCORE datasets. FILE and OTHER datasets require an id or a name (DATASET_ID_REQUIRED).
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Name. The name of the dataset, from 1 to 256 characters.
        /// FILE and OTHER datasets require an id or a name.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Source. Where the dataset comes from.
        /// </summary>
        [AWSProperty(Required = true)]
        public DatasetSourceType Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;

        /// <summary>
        /// Gets and sets the property Version. The version of the dataset. For AGENTCORE datasets,
        /// a published version number. Required for hosted runs (FIELD_REQUIRED without it),
        /// and DRAFT is rejected. Optional and informational for reported runs.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version != null;
    }
}
