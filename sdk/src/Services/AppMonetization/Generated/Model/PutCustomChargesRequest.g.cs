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
    /// Container for the parameters to the PutCustomCharges operation. Adds charges that
    /// you compute to the end user's next subscription invoice. The charges go to the billing
    /// period of the user's current subscription that contains the current time. You don't
    /// specify a period. Each charge has a `chargeId` that you choose. If you submit a `chargeId`
    /// again in the same billing period, the existing charge is replaced instead of added
    /// again. A `chargeId` belongs to the first billing period that accepts it, so use a
    /// value that is unique for this user across all billing periods, such as a UUID or your
    /// own invoice line ID. The request succeeds or fails as a whole: either every charge
    /// is accepted or none is. A successful response means that every charge was accepted.
    /// If you submit a `chargeId` after its billing period has ended, the request fails with
    /// a `ConflictException`. The charge is already recorded. Don't submit it again under
    /// a new `chargeId`, because that bills it twice. A billing period holds at most 100
    /// `chargeId` values for each user. If a request would exceed 100, it fails with a `ServiceQuotaExceededException`.
    /// Submitting a `chargeId` that is already in the period doesn't count toward the limit.
    /// </summary>
    public partial class PutCustomChargesRequest : AmazonAppMonetizationRequest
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
        /// Gets and sets the property Charges. The custom charges to add to this user's next
        /// invoice. Stored at the submitted grain; the service never splits a charge. Accepted
        /// all-or-nothing.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 49)]
        public List<CustomCharge> Charges { get; set; } = AWSConfigs.InitializeCollections ? new List<CustomCharge>() : null;

        /// <summary>
        /// Checks to see if the Charges property is set.
        /// </summary>
        internal bool IsSetCharges() => this.Charges != null && (this.Charges.Count > 0 || !AWSConfigs.InitializeCollections);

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
        /// Gets and sets the property UserId. The end user these charges bill.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string UserId { get; set; }

        /// <summary>
        /// Checks to see if the UserId property is set.
        /// </summary>
        internal bool IsSetUserId() => this.UserId != null;
    }
}
