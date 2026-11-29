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
    /// Container for the parameters to the CreateOneTimeCheckoutSession operation. Creates
    /// a checkout session for a one-time purchase of usage packs or add-ons against the user's
    /// current subscription, or against the app when the user has no subscription. A one-time
    /// purchase always requires payment, so the response returns a checkout URL and a checkout
    /// session identifier. To subscribe a user to a plan or change the user's plan, use CreateSubscriptionCheckoutSession.
    /// </summary>
    public partial class CreateOneTimeCheckoutSessionRequest : AmazonAppMonetizationRequest
    {
        /// <summary>
        /// Gets and sets the property AppId. The ID of the app the purchase is for.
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
        /// Gets and sets the property Items. The purchasables to buy. Each line is a usage pack
        /// or add-on and the number of units to buy.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 10)]
        public List<CheckoutItem> Items { get; set; } = AWSConfigs.InitializeCollections ? new List<CheckoutItem>() : null;

        /// <summary>
        /// Checks to see if the Items property is set.
        /// </summary>
        internal bool IsSetItems() => this.Items != null && (this.Items.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ReturnUrl. The URL the buyer's browser is sent to after
        /// they complete payment at checkout (the checkout page's success-redirect target). A
        /// one-time purchase always requires payment, so there is no cancel-redirect field on
        /// this operation.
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
        /// Gets and sets the property UserId. The ID of the end user making the purchase. Do
        /// not include personally identifiable or otherwise sensitive data in this value.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string UserId { get; set; }

        /// <summary>
        /// Checks to see if the UserId property is set.
        /// </summary>
        internal bool IsSetUserId() => this.UserId != null;
    }
}
