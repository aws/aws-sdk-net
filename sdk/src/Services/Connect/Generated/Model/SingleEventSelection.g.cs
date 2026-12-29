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
    /// A cardinality reduction that keeps a single related row, chosen by its position.
    /// </summary>
    public partial class SingleEventSelection
    {
        /// <summary>
        /// Gets and sets the property PositionAttribute. 
        /// <para>
        /// The attribute that orders the rows of the related event source. Omit this field, or
        /// specify the related event source's default timestamp attribute. If you omit it, the
        /// rows are ordered by that default timestamp.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string PositionAttribute { get; set; }

        /// <summary>
        /// Checks to see if the PositionAttribute property is set.
        /// </summary>
        internal bool IsSetPositionAttribute() => this.PositionAttribute != null;

        /// <summary>
        /// Gets and sets the property SelectedPosition. 
        /// <para>
        /// The position of the related row to keep, in ascending order of <c>PositionAttribute</c>.
        /// Valid values: <c>FIRST</c> | <c>LAST</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public EventPosition SelectedPosition { get; set; }

        /// <summary>
        /// Checks to see if the SelectedPosition property is set.
        /// </summary>
        internal bool IsSetSelectedPosition() => this.SelectedPosition != null;
    }
}
