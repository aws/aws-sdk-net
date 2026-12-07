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
    /// How much worse than the control a metric may be, or how much better it must be.
    /// </summary>
    public partial class ControlBound
    {
        /// <summary>
        /// Gets and sets the property MinDelta. The least acceptable change, where positive is
        /// always better. For example, -0.02 allows at most 0.02 worse, 0 requires no worse,
        /// and 0.01 requires at least 0.01 better.
        /// </summary>
        [AWSProperty(Required = true)]
        public double? MinDelta { get; set; }

        /// <summary>
        /// Checks to see if the MinDelta property is set.
        /// </summary>
        internal bool IsSetMinDelta() => this.MinDelta.HasValue;

        /// <summary>
        /// Gets and sets the property Mode. Whether minDelta is an absolute change or a change
        /// relative to the control's value.
        /// </summary>
        [AWSProperty(Required = true)]
        public DeltaMode Mode { get; set; }

        /// <summary>
        /// Checks to see if the Mode property is set.
        /// </summary>
        internal bool IsSetMode() => this.Mode != null;
    }
}
