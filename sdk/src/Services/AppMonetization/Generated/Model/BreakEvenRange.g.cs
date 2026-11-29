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

namespace Amazon.AppMonetization.Model
{
    /// <summary>
    /// Cost to serve one payer at the expected number of payers, at one tenth and at ten
    /// times.
    /// </summary>
    public partial class BreakEvenRange
    {
        /// <summary>
        /// Gets and sets the property Expected. Cost to serve one payer at the expected number
        /// of payers.
        /// </summary>
        [AWSProperty(Required = true)]
        public BreakEvenPoint Expected { get; set; }

        /// <summary>
        /// Checks to see if the Expected property is set.
        /// </summary>
        internal bool IsSetExpected() => this.Expected != null;

        /// <summary>
        /// Gets and sets the property High. Cost to serve one payer at ten times the expected
        /// number of payers.
        /// </summary>
        [AWSProperty(Required = true)]
        public BreakEvenPoint High { get; set; }

        /// <summary>
        /// Checks to see if the High property is set.
        /// </summary>
        internal bool IsSetHigh() => this.High != null;

        /// <summary>
        /// Gets and sets the property Low. Cost to serve one payer at one tenth the expected
        /// number of payers.
        /// </summary>
        [AWSProperty(Required = true)]
        public BreakEvenPoint Low { get; set; }

        /// <summary>
        /// Checks to see if the Low property is set.
        /// </summary>
        internal bool IsSetLow() => this.Low != null;
    }
}
