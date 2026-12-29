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

namespace Amazon.Connect.Model
{
    /// <summary>
    /// A named aggregate computed over the rows of a related event source.
    /// </summary>
    public partial class EventAggregate
    {
        /// <summary>
        /// Gets and sets the property Alias. 
        /// <para>
        /// The alias for the aggregated value, which must be unique within this related event
        /// source. The aggregated value is exposed as a named attribute qualified by the related
        /// event source's <c>Alias</c>, for example <c>&lt;SourceAlias&gt;.&lt;Alias&gt;</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Alias { get; set; }

        /// <summary>
        /// Checks to see if the Alias property is set.
        /// </summary>
        internal bool IsSetAlias() => this.Alias != null;

        /// <summary>
        /// Gets and sets the property MetricName. 
        /// <para>
        /// The name of the AWS-managed metric on the related event source to aggregate, specified
        /// without an <c>Alias</c> prefix. <c>Stat</c> must be one of the metric's <c>SupportedStats</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string MetricName { get; set; }

        /// <summary>
        /// Checks to see if the MetricName property is set.
        /// </summary>
        internal bool IsSetMetricName() => this.MetricName != null;

        /// <summary>
        /// Gets and sets the property Stat. 
        /// <para>
        /// The aggregate statistic to apply. Valid values: <c>SUM</c> | <c>AVG</c> | <c>MIN</c>
        /// | <c>MAX</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public string Stat { get; set; }

        /// <summary>
        /// Checks to see if the Stat property is set.
        /// </summary>
        internal bool IsSetStat() => this.Stat != null;
    }
}
