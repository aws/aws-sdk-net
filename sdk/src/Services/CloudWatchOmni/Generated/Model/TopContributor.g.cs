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
    /// Omni and is subject to change. One contributor to the anomalous excess in an evidence
    /// window, and the share of that excess it accounts for.
    /// </summary>
    public partial class TopContributor
    {
        /// <summary>
        /// Gets and sets the property Dimension. The dimension this contributor is a value of.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Dimension { get; set; }

        /// <summary>
        /// Checks to see if the Dimension property is set.
        /// </summary>
        internal bool IsSetDimension() => this.Dimension != null;

        /// <summary>
        /// Gets and sets the property Name. The contributor's name.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 256)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Share. Share attributed to this contributor, from 0.0 to
        /// 1.0. The basis differs by dimension: a tool share is a share of the anomalous excess,
        /// while an error-class or status-code share is a share of the total. The total is not
        /// on the response, so the bases cannot be reconciled — compare shares within a dimension,
        /// and do not sum across dimensions.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public double? Share { get; set; }

        /// <summary>
        /// Checks to see if the Share property is set.
        /// </summary>
        internal bool IsSetShare() => this.Share.HasValue;
    }
}
