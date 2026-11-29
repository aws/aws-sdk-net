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
    /// Something customers do today without any product, such as doing the task by hand.
    /// Give `quality` or `features`: one of them is required.
    /// </summary>
    public partial class OutsideOption
    {
        /// <summary>
        /// Gets and sets the property Features. Its scores on the characteristics in `features`,
        /// instead of `quality`.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 6)]
        public Dictionary<string, double> Features { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, double>() : null;

        /// <summary>
        /// Checks to see if the Features property is set.
        /// </summary>
        internal bool IsSetFeatures() => this.Features != null && (this.Features.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MonthlyCost. What it costs a typical customer per month,
        /// in USD, for example the hours they spend on it times what an hour of their time is
        /// worth. Give the full cost: when an action's value is above 0, it is weighed at the
        /// value share (see `valueShare`), the same as the hours it stands for.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 0, Max = 1000000)]
        public double? MonthlyCost { get; set; }

        /// <summary>
        /// Checks to see if the MonthlyCost property is set.
        /// </summary>
        internal bool IsSetMonthlyCost() => this.MonthlyCost.HasValue;

        /// <summary>
        /// Gets and sets the property Name. Short name, for example `write it by hand`.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Quality. How good it is compared with this app, where this
        /// app is 1.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public double? Quality { get; set; }

        /// <summary>
        /// Checks to see if the Quality property is set.
        /// </summary>
        internal bool IsSetQuality() => this.Quality.HasValue;
    }
}
