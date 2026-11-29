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

namespace Amazon.AppMonetization.Model
{
    /// <summary>
    /// Cost-tracking configuration sent on CreateApp or UpdateApp.
    /// </summary>
    public partial class CostTrackingConfiguration
    {
        /// <summary>
        /// Gets and sets the property RoleArn. The ARN of an IAM role that AWS App Monetization
        /// assumes in your account to create and manage the AWS Data Exports export for this
        /// app. The role must be in your account and partition, and its name (after any path)
        /// must start with AppMonetizationCostTracking. You need iam:PassRole on it. Its trust
        /// policy must allow appmonetization.amazonaws.com to assume it, with conditions that
        /// pin aws:SourceAccount to your account ID and aws:SourceArn to your account's apps
        /// (arn:aws:appmonetization:&lt;Region&gt;:&lt;account&gt;:apps/*). The setup runs in
        /// the background after the call returns, and cost data starts arriving within 24-48
        /// hours. Calling UpdateApp with a role again re-runs the setup. A CreateApp retry with
        /// the same clientToken must carry the same role: a different role, or a role added or
        /// dropped, fails with IdempotencyConflictException.
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string RoleArn { get; set; }

        /// <summary>
        /// Checks to see if the RoleArn property is set.
        /// </summary>
        internal bool IsSetRoleArn() => this.RoleArn != null;
    }
}
