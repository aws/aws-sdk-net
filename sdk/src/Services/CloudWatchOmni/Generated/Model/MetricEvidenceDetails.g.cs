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
    /// Omni and is subject to change. Fields specific to a metric anomaly's evidence window.
    /// At most one member is present, matching the family of detector that raised the occurrence;
    /// a plain deviation carries none of them and relies on `measurement` alone.
    /// </summary>
    public partial class MetricEvidenceDetails
    {
        /// <summary>
        /// Gets and sets the property CountDrop. Present when the metric's event volume fell
        /// away.
        /// </summary>
        public MetricCountDrop CountDrop { get; set; }

        /// <summary>
        /// Checks to see if the CountDrop property is set.
        /// </summary>
        internal bool IsSetCountDrop() => this.CountDrop != null;

        /// <summary>
        /// Gets and sets the property SignalLoss. Present when the metric stopped reporting.
        /// </summary>
        public MetricSignalLoss SignalLoss { get; set; }

        /// <summary>
        /// Checks to see if the SignalLoss property is set.
        /// </summary>
        internal bool IsSetSignalLoss() => this.SignalLoss != null;

        /// <summary>
        /// Gets and sets the property SignalOnset. Present when the metric resumed reporting
        /// after an absence.
        /// </summary>
        public MetricSignalOnset SignalOnset { get; set; }

        /// <summary>
        /// Checks to see if the SignalOnset property is set.
        /// </summary>
        internal bool IsSetSignalOnset() => this.SignalOnset != null;
    }
}
