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
    /// How the metric reduces a <c>TO_MANY</c> related event source to a single value for
    /// each row of the primary event source.
    /// </summary>
    public partial class RelationshipCardinalityReduction
    {
        /// <summary>
        /// Gets and sets the property AggregateReduction. 
        /// <para>
        /// Reduce the related rows to a single row of named aggregate values.
        /// </para>
        /// </summary>
        public AggregateReduction AggregateReduction { get; set; }

        /// <summary>
        /// Checks to see if the AggregateReduction property is set.
        /// </summary>
        internal bool IsSetAggregateReduction() => this.AggregateReduction != null;

        /// <summary>
        /// Gets and sets the property SingleEventSelection. 
        /// <para>
        /// Keep a single related row, chosen by its position.
        /// </para>
        /// </summary>
        public SingleEventSelection SingleEventSelection { get; set; }

        /// <summary>
        /// Checks to see if the SingleEventSelection property is set.
        /// </summary>
        internal bool IsSetSingleEventSelection() => this.SingleEventSelection != null;
    }
}
