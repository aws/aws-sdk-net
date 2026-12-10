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
    /// Specifies a point in a source cluster's history, either as a timestamp to millisecond
    /// precision or as a <c>Timespec</c> to nanosecond precision. Specify exactly one.
    /// </summary>
    public partial class PointInTimeTarget
    {
        /// <summary>
        /// Gets and sets the property Timespec. 
        /// <para>
        /// The point in time, to nanosecond precision.
        /// </para>
        /// </summary>
        public Timespec Timespec { get; set; }

        /// <summary>
        /// Checks to see if the Timespec property is set.
        /// </summary>
        internal bool IsSetTimespec() => this.Timespec != null;

        /// <summary>
        /// Gets and sets the property Timestamp. 
        /// <para>
        /// The point in time, to millisecond precision.
        /// </para>
        /// </summary>
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Checks to see if the Timestamp property is set.
        /// </summary>
        internal bool IsSetTimestamp() => this.Timestamp.HasValue;
    }
}
