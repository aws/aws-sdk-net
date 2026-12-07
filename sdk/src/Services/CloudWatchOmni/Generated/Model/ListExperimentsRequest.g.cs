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
    /// Container for the parameters to the ListExperiments operation. Lists the experiments
    /// in the caller's account. Returns a summary for each experiment, newest first. Results
    /// can be filtered by experiment type, target service name, and creation time. An experiment
    /// is returned only when it matches every specified filter. Use GetExperiment to retrieve
    /// a single experiment's full detail. To find experiments by tag, use the Resource Groups
    /// Tagging API.
    /// </summary>
    public partial class ListExperimentsRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property CreatedAfter. Returns only experiments created after this
        /// time.
        /// </summary>
        public DateTime? CreatedAfter { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAfter property is set.
        /// </summary>
        internal bool IsSetCreatedAfter() => this.CreatedAfter.HasValue;

        /// <summary>
        /// Gets and sets the property CreatedBefore. Returns only experiments created before
        /// this time.
        /// </summary>
        public DateTime? CreatedBefore { get; set; }

        /// <summary>
        /// Checks to see if the CreatedBefore property is set.
        /// </summary>
        internal bool IsSetCreatedBefore() => this.CreatedBefore.HasValue;

        /// <summary>
        /// Gets and sets the property ExperimentType. Filter by experiment type.
        /// </summary>
        public ExperimentType ExperimentType { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentType property is set.
        /// </summary>
        internal bool IsSetExperimentType() => this.ExperimentType != null;

        /// <summary>
        /// Gets and sets the property MaxResults. The maximum number of experiments to return
        /// in one page, from 1 to 100. Defaults to 50.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. A token to retrieve the next page of results.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property TargetServiceName. Filter by target service name.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string TargetServiceName { get; set; }

        /// <summary>
        /// Checks to see if the TargetServiceName property is set.
        /// </summary>
        internal bool IsSetTargetServiceName() => this.TargetServiceName != null;
    }
}
