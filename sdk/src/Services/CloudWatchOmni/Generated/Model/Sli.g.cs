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
    /// What an SLO measures. Exactly one member is set.
    /// </summary>
    public partial class Sli
    {
        /// <summary>
        /// Gets and sets the property Events. Request-based: the share of events that were good,
        /// out of all events.
        /// </summary>
        public SliEvents Events { get; set; }

        /// <summary>
        /// Checks to see if the Events property is set.
        /// </summary>
        internal bool IsSetEvents() => this.Events != null;

        /// <summary>
        /// Gets and sets the property Periods. Time-slice: the share of periods that were good.
        /// </summary>
        public SliPeriods Periods { get; set; }

        /// <summary>
        /// Checks to see if the Periods property is set.
        /// </summary>
        internal bool IsSetPeriods() => this.Periods != null;
    }
}
