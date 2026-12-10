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

namespace Amazon.DSQL.Model
{
    /// <summary>
    /// Specifies a point in time to nanosecond precision, as a number of whole seconds since
    /// the Unix epoch (1970-01-01T00:00:00Z) plus a number of nanoseconds within that second.
    /// Use it when you need finer precision than a timestamp.
    /// </summary>
    public partial class Timespec
    {
        /// <summary>
        /// Gets and sets the property Nanoseconds. 
        /// <para>
        /// The number of nanoseconds after <c>seconds</c>. The default is 0.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 999999999)]
        public int? Nanoseconds { get; set; }

        /// <summary>
        /// Checks to see if the Nanoseconds property is set.
        /// </summary>
        internal bool IsSetNanoseconds() => this.Nanoseconds.HasValue;

        /// <summary>
        /// Gets and sets the property Seconds. 
        /// <para>
        /// The number of whole seconds since the Unix epoch (1970-01-01T00:00:00Z). The maximum
        /// value is 9999-12-31T23:59:59Z.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 253402300799)]
        public long? Seconds { get; set; }

        /// <summary>
        /// Checks to see if the Seconds property is set.
        /// </summary>
        internal bool IsSetSeconds() => this.Seconds.HasValue;
    }
}
