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
    /// Container for the parameters to the GetEntitlementDecision operation. Returns an entitlement
    /// decision for a user action, indicating whether the action is allowed and why. It takes
    /// the pending event's quantity and properties so the check sizes the decision per metric
    /// the way PutEvent counts the event: it applies each metric's filter to the properties,
    /// counts 1 for a COUNT metric, and reads the summed or maxed field value for a SUM or
    /// MAX metric. The decision is DENY when usage already reached the limit, or when folding
    /// this event in would push it past (a SUM or COUNT metric adds the increment to current
    /// usage, a MAX metric takes the larger of the two). Send the same eventType, quantity
    /// and properties you will send on the event: the check applies the rules PutEvent applies
    /// to that event. A SUM or MAX metric that reads a property rejects the check with a
    /// ValidationException when the property is missing or not a plain decimal, including
    /// when properties are omitted or sent as {}; a metric filter matches only properties
    /// that are present, so a filtered metric is skipped for an event with no properties,
    /// as PutEvent skips it. It is idempotent, and it may create the user's default-plan
    /// subscription on first use.
    /// </summary>
    public partial class GetEntitlementDecisionRequest : AmazonAppMonetizationRequest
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
        /// Gets and sets the property EventType. The type of action the user is attempting, used
        /// to determine the applicable plan capability and quota. Use the same event type you
        /// will send on the event.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string EventType { get; set; }

        /// <summary>
        /// Checks to see if the EventType property is set.
        /// </summary>
        internal bool IsSetEventType() => this.EventType != null;

        /// <summary>
        /// Gets and sets the property Properties. The same event properties you will send on
        /// the event. Each metric's filter is applied to them, and a summed or maxed field value
        /// is read from them. Omit them or send {} when the event has none; a metric that sums
        /// or maxes a property then rejects the check, as PutEvent rejects the event. Do not
        /// include personally identifiable or otherwise sensitive data in these values.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public Dictionary<string, string> Properties { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Properties property is set.
        /// </summary>
        internal bool IsSetProperties() => this.Properties != null && (this.Properties.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Quantity. The number of units the pending action will consume,
        /// as a non-negative decimal string (the same Quantity shape PutEvent uses). Send the
        /// real amount if known, otherwise your best upper estimate (for example a request's
        /// max tokens). Used when a metric counts events or sums or maxes the event quantity
        /// itself. The decision is DENY when usage already reached the limit, or when folding
        /// this event in would push it past (SUM and COUNT add the increment; MAX takes the larger
        /// of current usage and the increment).
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 22)]
        public string Quantity { get; set; }

        /// <summary>
        /// Checks to see if the Quantity property is set.
        /// </summary>
        internal bool IsSetQuantity() => this.Quantity != null;

        /// <summary>
        /// Gets and sets the property Scope. The environment of the app that this operation applies
        /// to. Specify live to use the live app, or sandbox to use the app's isolated test environment.
        /// </summary>
        [AWSProperty(Required = true)]
        public RequestScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property UserId. An opaque identifier that you assign to an end
        /// user. Do not include personally identifiable or otherwise sensitive data in this value.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string UserId { get; set; }

        /// <summary>
        /// Checks to see if the UserId property is set.
        /// </summary>
        internal bool IsSetUserId() => this.UserId != null;
    }
}
