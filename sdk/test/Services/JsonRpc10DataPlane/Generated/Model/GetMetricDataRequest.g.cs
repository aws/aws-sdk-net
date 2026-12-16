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

namespace Amazon.JsonRpc10DataPlane.Model
{
    /// <summary>
    /// Container for the parameters to the GetMetricData operation. As seen in Amazon CloudWatch
    /// </summary>
    public partial class GetMetricDataRequest : AmazonJsonRpc10DataPlaneRequest
    {
        /// <summary>
        /// Gets and sets the property EndTime.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// Checks to see if the EndTime property is set.
        /// </summary>
        internal bool IsSetEndTime() => this.EndTime.HasValue;

        /// <summary>
        /// Gets and sets the property LabelOptions.
        /// </summary>
        public LabelOptions LabelOptions { get; set; }

        /// <summary>
        /// Checks to see if the LabelOptions property is set.
        /// </summary>
        internal bool IsSetLabelOptions() => this.LabelOptions != null;

        /// <summary>
        /// Gets and sets the property MaxDatapoints.
        /// </summary>
        public int? MaxDatapoints { get; set; }

        /// <summary>
        /// Checks to see if the MaxDatapoints property is set.
        /// </summary>
        internal bool IsSetMaxDatapoints() => this.MaxDatapoints.HasValue;

        /// <summary>
        /// Gets and sets the property MetricDataQueries.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<MetricDataQuery> MetricDataQueries { get; set; } = AWSConfigs.InitializeCollections ? new List<MetricDataQuery>() : null;

        /// <summary>
        /// Checks to see if the MetricDataQueries property is set.
        /// </summary>
        internal bool IsSetMetricDataQueries() => this.MetricDataQueries != null && (this.MetricDataQueries.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property NextToken.
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property ScanBy.
        /// </summary>
        public ScanBy ScanBy { get; set; }

        /// <summary>
        /// Checks to see if the ScanBy property is set.
        /// </summary>
        internal bool IsSetScanBy() => this.ScanBy != null;

        /// <summary>
        /// Gets and sets the property StartTime.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// Checks to see if the StartTime property is set.
        /// </summary>
        internal bool IsSetStartTime() => this.StartTime.HasValue;
    }
}
