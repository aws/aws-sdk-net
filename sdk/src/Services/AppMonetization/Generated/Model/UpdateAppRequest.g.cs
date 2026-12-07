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
    /// Container for the parameters to the UpdateApp operation. Updates an existing app.
    /// This operation is idempotent.
    /// </summary>
    public partial class UpdateAppRequest : AmazonAppMonetizationRequest
    {
        /// <summary>
        /// Gets and sets the property AppId. The ID of the app to update. You can identify the
        /// app by either its ID or its Amazon Resource Name (ARN). If you provide both, they
        /// must refer to the same app.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AppId { get; set; }

        /// <summary>
        /// Checks to see if the AppId property is set.
        /// </summary>
        internal bool IsSetAppId() => this.AppId != null;

        /// <summary>
        /// Gets and sets the property CostTracking. Optional cost-tracking configuration: the
        /// IAM role AWS App Monetization uses to track this app's AWS costs. Passing a role also
        /// requires permission for iam:PassRole on it. You can send it with or without a new
        /// name or description.
        /// </summary>
        public CostTrackingConfiguration CostTracking { get; set; }

        /// <summary>
        /// Checks to see if the CostTracking property is set.
        /// </summary>
        internal bool IsSetCostTracking() => this.CostTracking != null;

        /// <summary>
        /// Gets and sets the property Description. The new description. An empty string clears
        /// it; omitting the member keeps the current one.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Identifier. The Amazon Resource Name (ARN) of the app.
        /// You can identify the app by either its ID or its ARN. If you provide both, they must
        /// refer to the same app. A sandbox ARN names the app's sandbox; if you also send scope,
        /// the two must name the same environment.
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property Name. A human-readable display name for the app.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Scope. The environment to act on: live or sandbox. Optional.
        /// You can name the environment with this member, with a sandbox resource ARN, or both;
        /// if you send both they must name the same environment, or the request is rejected.
        /// </summary>
        public RequestScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;
    }
}
