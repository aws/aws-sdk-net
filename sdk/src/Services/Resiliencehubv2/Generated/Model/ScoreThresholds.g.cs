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
    /// Contains the score thresholds that map a resilience score to a band.
    /// </summary>
    public partial class ScoreThresholds
    {
        /// <summary>
        /// Gets and sets the property Fair. 
        /// <para>
        /// The lowest score, from 0 to 100, in the FAIR band.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public int? Fair { get; set; }

        /// <summary>
        /// Checks to see if the Fair property is set.
        /// </summary>
        internal bool IsSetFair() => this.Fair.HasValue;

        /// <summary>
        /// Gets and sets the property Good. 
        /// <para>
        /// The lowest score, from 0 to 100, in the GOOD band.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public int? Good { get; set; }

        /// <summary>
        /// Checks to see if the Good property is set.
        /// </summary>
        internal bool IsSetGood() => this.Good.HasValue;
    }
}
