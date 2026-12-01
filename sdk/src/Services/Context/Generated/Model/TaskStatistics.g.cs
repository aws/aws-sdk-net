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

namespace Amazon.Context.Model
{
    /// <summary>
    /// Counts for the task. The counts are final once the task reaches a terminal status.
    /// </summary>
    public partial class TaskStatistics
    {
        /// <summary>
        /// Gets and sets the property NumberOfChangeSetsAutoApproved. 
        /// <para>
        /// The number of change sets that the agent context's curation policies published without
        /// review.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? NumberOfChangeSetsAutoApproved { get; set; }

        /// <summary>
        /// Checks to see if the NumberOfChangeSetsAutoApproved property is set.
        /// </summary>
        internal bool IsSetNumberOfChangeSetsAutoApproved() => this.NumberOfChangeSetsAutoApproved.HasValue;

        /// <summary>
        /// Gets and sets the property NumberOfChangeSetsCreated. 
        /// <para>
        /// The number of change sets that the task has created.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? NumberOfChangeSetsCreated { get; set; }

        /// <summary>
        /// Checks to see if the NumberOfChangeSetsCreated property is set.
        /// </summary>
        internal bool IsSetNumberOfChangeSetsCreated() => this.NumberOfChangeSetsCreated.HasValue;

        /// <summary>
        /// Gets and sets the property NumberOfDocumentsAnalyzed. 
        /// <para>
        /// The number of input documents that the task has analyzed.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? NumberOfDocumentsAnalyzed { get; set; }

        /// <summary>
        /// Checks to see if the NumberOfDocumentsAnalyzed property is set.
        /// </summary>
        internal bool IsSetNumberOfDocumentsAnalyzed() => this.NumberOfDocumentsAnalyzed.HasValue;
    }
}
