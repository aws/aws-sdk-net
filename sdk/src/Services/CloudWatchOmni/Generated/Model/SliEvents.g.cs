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
    /// A request-based SLI. Provide total and exactly one of bad or good. When good is provided,
    /// bad is derived as total minus good. Each query must aggregate to a single series and
    /// count events over whatever range it is given, because the service chooses the range
    /// it substitutes for the interval placeholder.
    /// </summary>
    public partial class SliEvents
    {
        /// <summary>
        /// Gets and sets the property Bad. Query counting bad events over the given range.
        /// </summary>
        public AlertRuleQuery Bad { get; set; }

        /// <summary>
        /// Checks to see if the Bad property is set.
        /// </summary>
        internal bool IsSetBad() => this.Bad != null;

        /// <summary>
        /// Gets and sets the property Good. Query counting good events over the given range.
        /// </summary>
        public AlertRuleQuery Good { get; set; }

        /// <summary>
        /// Checks to see if the Good property is set.
        /// </summary>
        internal bool IsSetGood() => this.Good != null;

        /// <summary>
        /// Gets and sets the property Total. Query counting all events over the given range.
        /// </summary>
        [AWSProperty(Required = true)]
        public AlertRuleQuery Total { get; set; }

        /// <summary>
        /// Checks to see if the Total property is set.
        /// </summary>
        internal bool IsSetTotal() => this.Total != null;
    }
}
