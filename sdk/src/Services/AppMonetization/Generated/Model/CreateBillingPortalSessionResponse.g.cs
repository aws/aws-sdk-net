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
    /// This is the response object from the CreateBillingPortalSession operation.
    /// </summary>
    public partial class CreateBillingPortalSessionResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property BillingPortalUrl. The URL of the billing portal page to
        /// redirect the end user's browser to. The URL carries a short-lived session token or
        /// a single-use link in its fragment. The link works once, until expiresAt or the end
        /// of the session if sooner.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 8192)]
        public string BillingPortalUrl { get; set; }

        /// <summary>
        /// Checks to see if the BillingPortalUrl property is set.
        /// </summary>
        internal bool IsSetBillingPortalUrl() => this.BillingPortalUrl != null;

        /// <summary>
        /// Gets and sets the property ExpiresAt. The time when the single-use link in `billingPortalUrl`
        /// expires, 10 minutes after it was created. After this time the URL no longer works
        /// and you must create a new session.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property ManageToken. A short-lived token that authorizes updates
        /// to the buyer profile from the billing portal. Returned only with sessionToken.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4096)]
        public string ManageToken { get; set; }

        /// <summary>
        /// Checks to see if the ManageToken property is set.
        /// </summary>
        internal bool IsSetManageToken() => this.ManageToken != null;

        /// <summary>
        /// Gets and sets the property SessionToken. The billing portal session token carried
        /// in the fragment of billingPortalUrl. Absent when billingPortalUrl carries a single-use
        /// link instead.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4096)]
        public string SessionToken { get; set; }

        /// <summary>
        /// Checks to see if the SessionToken property is set.
        /// </summary>
        internal bool IsSetSessionToken() => this.SessionToken != null;
    }
}
