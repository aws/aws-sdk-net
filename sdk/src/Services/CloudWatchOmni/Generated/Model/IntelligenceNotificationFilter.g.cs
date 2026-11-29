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
    /// Omni and is subject to change. The routing filter of a notification target, a list
    /// of services and a minimum severity. An observation reaches the target only when the
    /// service list is empty or absent or the observation names a listed service, and the
    /// minimum is absent or the observation's severity is at or above it. An absent filter,
    /// or a filter with neither member set, places no restriction on the target. Any other
    /// member is rejected.
    /// </summary>
    public partial class IntelligenceNotificationFilter
    {
        /// <summary>
        /// Gets and sets the property MinimumSeverity. The lowest severity that reaches this
        /// target. The observation reaches the target when its severity, ranked LOW below MEDIUM
        /// below HIGH, is at or above this value. Absent means all severities. LOW has the same
        /// effect as absent.
        /// </summary>
        public ObservationSeverity MinimumSeverity { get; set; }

        /// <summary>
        /// Checks to see if the MinimumSeverity property is set.
        /// </summary>
        internal bool IsSetMinimumSeverity() => this.MinimumSeverity != null;

        /// <summary>
        /// Gets and sets the property Services. The services whose observations reach this target.
        /// The observation reaches the target when any of its affected service names equals a
        /// listed name, ignoring case. An observation can name several services, and one match
        /// is enough. An observation with no affected services matches no list. Empty or absent
        /// means all services. Each name is 1 to 256 characters with no leading or trailing whitespace,
        /// and two names that differ only in case are rejected as duplicates. Names are stored
        /// as given and are not checked against the account's services.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public List<string> Services { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Services property is set.
        /// </summary>
        internal bool IsSetServices() => this.Services != null && (this.Services.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
