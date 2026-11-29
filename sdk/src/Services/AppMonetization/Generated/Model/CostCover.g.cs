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
    /// The price that covers cost to serve at one margin.
    /// </summary>
    public partial class CostCover
    {
        /// <summary>
        /// Gets and sets the property Margin. The target margin this price covers.
        /// </summary>
        [AWSProperty(Required = true, Min = 0)]
        public double? Margin { get; set; }

        /// <summary>
        /// Checks to see if the Margin property is set.
        /// </summary>
        internal bool IsSetMargin() => this.Margin.HasValue;

        /// <summary>
        /// Gets and sets the property Price. Up to 4 decimal places.
        /// </summary>
        [AWSProperty(Required = true)]
        public Price Price { get; set; }

        /// <summary>
        /// Checks to see if the Price property is set.
        /// </summary>
        internal bool IsSetPrice() => this.Price != null;
    }
}
