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

namespace Amazon.CertificateManager.Model
{
    /// <summary>
    /// A time range that includes After and excludes Before. Set at least one of them.
    /// </summary>
    public partial class InventoryTimeRange
    {
        /// <summary>
        /// Gets and sets the property After. The start of the range, included.
        /// </summary>
        public DateTime? After { get; set; }

        /// <summary>
        /// Checks to see if the After property is set.
        /// </summary>
        internal bool IsSetAfter() => this.After.HasValue;

        /// <summary>
        /// Gets and sets the property Before. The end of the range, excluded. Must be later than
        /// After.
        /// </summary>
        public DateTime? Before { get; set; }

        /// <summary>
        /// Checks to see if the Before property is set.
        /// </summary>
        internal bool IsSetBefore() => this.Before.HasValue;
    }
}
