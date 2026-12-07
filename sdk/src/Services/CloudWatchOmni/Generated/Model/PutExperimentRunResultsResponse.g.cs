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
    /// This is the response object from the PutExperimentRunResults operation.
    /// </summary>
    public partial class PutExperimentRunResultsResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CaseWrites. One entry for each reported case, with the
        /// status the service derived from its scores and the run's rule.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 25)]
        public List<CaseWriteResult> CaseWrites { get; set; } = AWSConfigs.InitializeCollections ? new List<CaseWriteResult>() : null;

        /// <summary>
        /// Checks to see if the CaseWrites property is set.
        /// </summary>
        internal bool IsSetCaseWrites() => this.CaseWrites != null && (this.CaseWrites.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ExperimentId. The ID of the experiment the run belongs
        /// to.
        /// </summary>
        [AWSProperty(Required = true, Min = 30, Max = 30)]
        public string ExperimentId { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentId property is set.
        /// </summary>
        internal bool IsSetExperimentId() => this.ExperimentId != null;

        /// <summary>
        /// Gets and sets the property RunCreated. Whether this call created the run.
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? RunCreated { get; set; }

        /// <summary>
        /// Checks to see if the RunCreated property is set.
        /// </summary>
        internal bool IsSetRunCreated() => this.RunCreated.HasValue;

        /// <summary>
        /// Gets and sets the property RunId. The ID of the run the cases were reported for.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string RunId { get; set; }

        /// <summary>
        /// Checks to see if the RunId property is set.
        /// </summary>
        internal bool IsSetRunId() => this.RunId != null;
    }
}
