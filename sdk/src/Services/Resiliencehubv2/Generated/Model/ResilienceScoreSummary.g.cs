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

namespace Amazon.Resiliencehubv2.Model
{
    /// <summary>
    /// Contains the resilience score of a service, without its signals.
    /// </summary>
    public partial class ResilienceScoreSummary
    {
        /// <summary>
        /// Gets and sets the property Band. 
        /// <para>
        /// The band that the resilience score falls into.
        /// </para>
        /// </summary>
        public ScoreBand Band { get; set; }

        /// <summary>
        /// Checks to see if the Band property is set.
        /// </summary>
        internal bool IsSetBand() => this.Band != null;

        /// <summary>
        /// Gets and sets the property Score. 
        /// <para>
        /// The resilience score of the service, from 0 to 100.
        /// </para>
        /// </summary>
        public double? Score { get; set; }

        /// <summary>
        /// Checks to see if the Score property is set.
        /// </summary>
        internal bool IsSetScore() => this.Score.HasValue;
    }
}
