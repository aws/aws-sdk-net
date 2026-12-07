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
    /// Container for the parameters to the CreateBillingPortalSession operation. Opens the
    /// AWS App Monetization hosted customer billing portal for a user. This operation returns
    /// the billing portal URL that your application redirects the user's browser to. No state
    /// is persisted.
    /// </summary>
    public partial class CreateBillingPortalSessionRequest : AmazonAppMonetizationRequest
    {
        /// <summary>
        /// Gets and sets the property AppId. The ID of the app the portal is for.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AppId { get; set; }

        /// <summary>
        /// Checks to see if the AppId property is set.
        /// </summary>
        internal bool IsSetAppId() => this.AppId != null;

        /// <summary>
        /// Gets and sets the property ClientToken. A unique, case-sensitive identifier to ensure
        /// that the operation completes no more than one time. If this token matches a previous
        /// request, the service ignores the request but does not return an error.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property RefreshUrl. A URL in your app. A plan checkout started
        /// from the portal doesn't redirect here: if the buyer cancels, they return to the portal's
        /// plans page. Bound into the session alongside returnUrl.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string RefreshUrl { get; set; }

        /// <summary>
        /// Checks to see if the RefreshUrl property is set.
        /// </summary>
        internal bool IsSetRefreshUrl() => this.RefreshUrl != null;

        /// <summary>
        /// Gets and sets the property ReturnUrl. A URL in your app. A plan checkout started from
        /// the portal doesn't redirect here: after payment, the buyer returns to the portal's
        /// My subscription page. Bound into the session and reused for every checkout the buyer
        /// launches from the portal.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// Checks to see if the ReturnUrl property is set.
        /// </summary>
        internal bool IsSetReturnUrl() => this.ReturnUrl != null;

        /// <summary>
        /// Gets and sets the property Scope. Required. The environment: live or sandbox.
        /// </summary>
        [AWSProperty(Required = true)]
        public RequestScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property SessionDurationSeconds. The lifetime of the hosted session,
        /// in seconds, counted from this call. Omit to use the service default. It does not set
        /// how long billingPortalUrl works; see expiresAt.
        /// </summary>
        [AWSProperty(Min = 1, Max = 86400)]
        public int? SessionDurationSeconds { get; set; }

        /// <summary>
        /// Checks to see if the SessionDurationSeconds property is set.
        /// </summary>
        internal bool IsSetSessionDurationSeconds() => this.SessionDurationSeconds.HasValue;

        /// <summary>
        /// Gets and sets the property UserId. The ID of the end user the portal is for. Do not
        /// include personally identifiable or otherwise sensitive data in this value.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string UserId { get; set; }

        /// <summary>
        /// Checks to see if the UserId property is set.
        /// </summary>
        internal bool IsSetUserId() => this.UserId != null;
    }
}
