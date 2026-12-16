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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// The state of a delivered pull or merge request, as Continuum last read it from GitHub
    /// or GitLab. Continuum reads it again each time a scan of the environment is queued.
    /// </summary>
    public partial class DeliveredChangeRequest
    {
        /// <summary>
        /// Gets and sets the property CheckedAt. 
        /// <para>
        /// When Continuum last read it from the provider.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CheckedAt { get; set; }

        /// <summary>
        /// Checks to see if the CheckedAt property is set.
        /// </summary>
        internal bool IsSetCheckedAt() => this.CheckedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ClosedAt. 
        /// <para>
        /// When it was closed, merged or not. Absent while it is open.
        /// </para>
        /// </summary>
        public DateTime? ClosedAt { get; set; }

        /// <summary>
        /// Checks to see if the ClosedAt property is set.
        /// </summary>
        internal bool IsSetClosedAt() => this.ClosedAt.HasValue;

        /// <summary>
        /// Gets and sets the property MergedAt. 
        /// <para>
        /// When it was merged. Present only when <c>state</c> is MERGED and the provider reported
        /// the time.
        /// </para>
        /// </summary>
        public DateTime? MergedAt { get; set; }

        /// <summary>
        /// Checks to see if the MergedAt property is set.
        /// </summary>
        internal bool IsSetMergedAt() => this.MergedAt.HasValue;

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// Whether the pull or merge request is still open, was merged, or was closed without
        /// being merged.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DeliveredChangeRequestState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;
    }
}
