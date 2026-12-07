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
    /// The window an SLO's objective is measured over. Exactly one member is set.
    /// </summary>
    public partial class SloTimeWindow
    {
        /// <summary>
        /// Gets and sets the property Calendar. A calendar week or month. The totals restart
        /// at each boundary.
        /// </summary>
        public SloCalendarWindow Calendar { get; set; }

        /// <summary>
        /// Checks to see if the Calendar property is set.
        /// </summary>
        internal bool IsSetCalendar() => this.Calendar != null;

        /// <summary>
        /// Gets and sets the property Rolling. A window covering the most recent days, moving
        /// with every evaluation.
        /// </summary>
        public SloRollingWindow Rolling { get; set; }

        /// <summary>
        /// Checks to see if the Rolling property is set.
        /// </summary>
        internal bool IsSetRolling() => this.Rolling != null;
    }
}
