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
    /// One turn of a case: an input sent to the target and the target's response. Turns are
    /// ordered by their position in the list.
    /// </summary>
    public partial class CaseTurn
    {
        /// <summary>
        /// Gets and sets the property Input. The input sent to the target for the turn. Truncated
        /// above 16 KB (UTF-8) in the case record, and then listed in truncated.
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 262144)]
        public string Input { get; set; }

        /// <summary>
        /// Checks to see if the Input property is set.
        /// </summary>
        internal bool IsSetInput() => this.Input != null;

        /// <summary>
        /// Gets and sets the property Output. The target's response to the turn. Truncated above
        /// 16 KB (UTF-8) in the case record.
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 262144)]
        public string Output { get; set; }

        /// <summary>
        /// Checks to see if the Output property is set.
        /// </summary>
        internal bool IsSetOutput() => this.Output != null;

        /// <summary>
        /// Gets and sets the property TraceId. The trace ID of the turn. Required on every turn
        /// of a COMPLETED case. A case that didn't complete may end in turns without a trace
        /// ID, such as turns that weren't run; every turn before them must have one.
        /// </summary>
        public string TraceId { get; set; }

        /// <summary>
        /// Checks to see if the TraceId property is set.
        /// </summary>
        internal bool IsSetTraceId() => this.TraceId != null;

        /// <summary>
        /// Gets and sets the property Truncated. The fields that were truncated. List the fields
        /// shortened before sending; the service adds the fields it truncates.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 2)]
        public List<string> Truncated { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Truncated property is set.
        /// </summary>
        internal bool IsSetTruncated() => this.Truncated != null && (this.Truncated.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
