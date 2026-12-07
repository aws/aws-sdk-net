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
    /// This data type is part of Observations, which is in preview release for Amazon CloudWatch
    /// Omni and is subject to change. Fields specific to the signal type an evidence window
    /// was recorded for.
    /// </summary>
    public partial class EvidenceDetails
    {
        /// <summary>
        /// Gets and sets the property Log.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public LogEvidenceDetails Log { get; set; }

        /// <summary>
        /// Checks to see if the Log property is set.
        /// </summary>
        internal bool IsSetLog() => this.Log != null;

        /// <summary>
        /// Gets and sets the property Metric.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public MetricEvidenceDetails Metric { get; set; }

        /// <summary>
        /// Checks to see if the Metric property is set.
        /// </summary>
        internal bool IsSetMetric() => this.Metric != null;

        /// <summary>
        /// Gets and sets the property Trace.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public TraceEvidenceDetails Trace { get; set; }

        /// <summary>
        /// Checks to see if the Trace property is set.
        /// </summary>
        internal bool IsSetTrace() => this.Trace != null;
    }
}
