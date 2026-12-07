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
    /// This data type is part of Observations, which is in preview release for Amazon CloudWatch
    /// Omni and is subject to change. A change that an observation cites as related.
    /// </summary>
    public partial class RelatedChange
    {
        /// <summary>
        /// Gets and sets the property ChangeId. The identifier of the change.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string ChangeId { get; set; }

        /// <summary>
        /// Checks to see if the ChangeId property is set.
        /// </summary>
        internal bool IsSetChangeId() => this.ChangeId != null;

        /// <summary>
        /// Gets and sets the property ChangedAt. When the change happened at its source.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ChangedAt { get; set; }

        /// <summary>
        /// Checks to see if the ChangedAt property is set.
        /// </summary>
        internal bool IsSetChangedAt() => this.ChangedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Node. The node where the change happened, in the same shape
        /// as an affected node.
        /// </summary>
        [AWSProperty(Required = true)]
        public ObservationNode Node { get; set; }

        /// <summary>
        /// Checks to see if the Node property is set.
        /// </summary>
        internal bool IsSetNode() => this.Node != null;

        /// <summary>
        /// Gets and sets the property Source. The system that reported the change.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;

        /// <summary>
        /// Gets and sets the property Summary. One line on what the change did.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public string Summary { get; set; }

        /// <summary>
        /// Checks to see if the Summary property is set.
        /// </summary>
        internal bool IsSetSummary() => this.Summary != null;

        /// <summary>
        /// Gets and sets the property Type. The kind of change.
        /// </summary>
        [AWSProperty(Required = true)]
        public RelatedChangeType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
