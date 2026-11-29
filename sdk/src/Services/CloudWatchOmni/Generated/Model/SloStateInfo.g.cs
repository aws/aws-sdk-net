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
    /// The current state of an SLO, with the measurement taken when the state last changed.
    /// </summary>
    public partial class SloStateInfo
    {
        /// <summary>
        /// Gets and sets the property NoDataReason. Why the SLO cannot be measured. Set only
        /// when the state is NODATA.
        /// </summary>
        public string NoDataReason { get; set; }

        /// <summary>
        /// Checks to see if the NoDataReason property is set.
        /// </summary>
        internal bool IsSetNoDataReason() => this.NoDataReason != null;

        /// <summary>
        /// Gets and sets the property StateTransitionMeasurement. The measurement at the time
        /// the state last changed. Not a live figure.
        /// </summary>
        public SloStateTransitionMeasurement StateTransitionMeasurement { get; set; }

        /// <summary>
        /// Checks to see if the StateTransitionMeasurement property is set.
        /// </summary>
        internal bool IsSetStateTransitionMeasurement() => this.StateTransitionMeasurement != null;

        /// <summary>
        /// Gets and sets the property TransitionedAt. When the state last changed.
        /// </summary>
        public DateTime? TransitionedAt { get; set; }

        /// <summary>
        /// Checks to see if the TransitionedAt property is set.
        /// </summary>
        internal bool IsSetTransitionedAt() => this.TransitionedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Value. The current state of the SLO.
        /// </summary>
        [AWSProperty(Required = true)]
        public SloState Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
