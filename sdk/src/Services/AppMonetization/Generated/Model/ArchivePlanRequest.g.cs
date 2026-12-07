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
    /// Container for the parameters to the ArchivePlan operation. Archives a plan, removing
    /// it from the app's draft configuration so that it can no longer be subscribed to. The
    /// removal takes effect on the next call to PublishDraft. Existing subscriptions to the
    /// plan are unaffected, and the plan's display name is freed for reuse. The plan's included
    /// quotas are removed with it.
    /// </summary>
    public partial class ArchivePlanRequest : AmazonAppMonetizationRequest
    {
        /// <summary>
        /// Gets and sets the property AppId. The ID of the app.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AppId { get; set; }

        /// <summary>
        /// Checks to see if the AppId property is set.
        /// </summary>
        internal bool IsSetAppId() => this.AppId != null;

        /// <summary>
        /// Gets and sets the property PlanId. The identifier of the plan. We generate this value
        /// when you create the plan. It is unique within the app and is never reused. Treat it
        /// as opaque.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string PlanId { get; set; }

        /// <summary>
        /// Checks to see if the PlanId property is set.
        /// </summary>
        internal bool IsSetPlanId() => this.PlanId != null;
    }
}
