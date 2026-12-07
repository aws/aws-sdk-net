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
    /// Omni and is subject to change. One notification target stored on the Intelligence
    /// configuration, with its service-assigned identifier.
    /// </summary>
    public partial class IntelligenceNotificationTargetEntry
    {
        /// <summary>
        /// Gets and sets the property Filter. The routing filter that selects which notifications
        /// reach this target. Optional. The filter sent with an entry replaces the stored one,
        /// and an entry sent without filter has no filter, so to keep an existing entry's filter,
        /// send it back with the entry. Unlike target, the filter of an existing entry may change,
        /// and a change to it is a change to notificationTargets.
        /// </summary>
        public IntelligenceNotificationFilter Filter { get; set; }

        /// <summary>
        /// Checks to see if the Filter property is set.
        /// </summary>
        internal bool IsSetFilter() => this.Filter != null;

        /// <summary>
        /// Gets and sets the property Target. The destination.
        /// </summary>
        [AWSProperty(Required = true)]
        public IntelligenceNotificationTarget Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;

        /// <summary>
        /// Gets and sets the property TargetId. The identifier the service assigns to the entry
        /// when it is first saved. Omit it on a new entry. To keep an existing entry, echo its
        /// targetId and its target unchanged; its filter may change. An entry whose targetId
        /// is not stored on the configuration, or whose target differs from the stored target
        /// for that targetId, is rejected.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string TargetId { get; set; }

        /// <summary>
        /// Checks to see if the TargetId property is set.
        /// </summary>
        internal bool IsSetTargetId() => this.TargetId != null;
    }
}
