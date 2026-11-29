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
    /// The current measurements of one SLO. The figures are absent when the SLO is in the
    /// NODATA state, when nothing was counted in its window, or when its figures are not
    /// fresh; the state and measuredAt are always present.
    /// </summary>
    public partial class SloReport
    {
        /// <summary>
        /// Gets and sets the property Attainment. The percentage of good events or good periods
        /// over the SLO's own window, from 0 to 100.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public double? Attainment { get; set; }

        /// <summary>
        /// Checks to see if the Attainment property is set.
        /// </summary>
        internal bool IsSetAttainment() => this.Attainment.HasValue;

        /// <summary>
        /// Gets and sets the property BurnRate. The burn rate over the requested window.
        /// </summary>
        public SloReportBurnRate BurnRate { get; set; }

        /// <summary>
        /// Checks to see if the BurnRate property is set.
        /// </summary>
        internal bool IsSetBurnRate() => this.BurnRate != null;

        /// <summary>
        /// Gets and sets the property ErrorBudgetConsumedRatio. The share of the error budget
        /// consumed over the window: 0 means untouched, 1 means used up, and above 1 means overspent.
        /// </summary>
        public double? ErrorBudgetConsumedRatio { get; set; }

        /// <summary>
        /// Checks to see if the ErrorBudgetConsumedRatio property is set.
        /// </summary>
        internal bool IsSetErrorBudgetConsumedRatio() => this.ErrorBudgetConsumedRatio.HasValue;

        /// <summary>
        /// Gets and sets the property MeasuredAt. The time the report was computed. The same
        /// for every report in a response. The figures reflect readings published shortly before
        /// this time; a reading too old to use leaves the figures absent rather than reporting
        /// a stale value.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? MeasuredAt { get; set; }

        /// <summary>
        /// Checks to see if the MeasuredAt property is set.
        /// </summary>
        internal bool IsSetMeasuredAt() => this.MeasuredAt.HasValue;

        /// <summary>
        /// Gets and sets the property SloId. The identifier of the SLO, as requested.
        /// </summary>
        [AWSProperty(Required = true, Min = 32, Max = 32)]
        public string SloId { get; set; }

        /// <summary>
        /// Checks to see if the SloId property is set.
        /// </summary>
        internal bool IsSetSloId() => this.SloId != null;

        /// <summary>
        /// Gets and sets the property State. The current state of the SLO.
        /// </summary>
        [AWSProperty(Required = true)]
        public SloReportState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;
    }
}
