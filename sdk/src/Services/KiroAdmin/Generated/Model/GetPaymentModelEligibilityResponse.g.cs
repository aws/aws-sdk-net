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

namespace Amazon.KiroAdmin.Model
{
    /// <summary>
    /// This is the response object from the GetPaymentModelEligibility operation.
    /// </summary>
    public partial class GetPaymentModelEligibilityResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property IsIndividualSubscriptionAllowed. Indicates whether your
        /// account can add individual Kiro subscriptions, outside the credit pool, with CreateAssignment.
        /// CreateAssignment applies the same rule. When `false`, give users access through the
        /// credit pool. If the field is absent, treat individual subscriptions as not allowed.
        /// </summary>
        public bool? IsIndividualSubscriptionAllowed { get; set; }

        /// <summary>
        /// Checks to see if the IsIndividualSubscriptionAllowed property is set.
        /// </summary>
        internal bool IsSetIsIndividualSubscriptionAllowed() => this.IsIndividualSubscriptionAllowed.HasValue;

        /// <summary>
        /// Gets and sets the property IsMemberAccount. Indicates whether another account pays
        /// for this account. `true` for a member account in consolidated billing, or an account
        /// whose billing was transferred to another account. `false` for an account that pays
        /// for itself. Always returned on a successful response.
        /// </summary>
        public bool? IsMemberAccount { get; set; }

        /// <summary>
        /// Checks to see if the IsMemberAccount property is set.
        /// </summary>
        internal bool IsSetIsMemberAccount() => this.IsMemberAccount.HasValue;

        /// <summary>
        /// Gets and sets the property IsSorSupported. Indicates whether credit pooling is available
        /// for your account's seller of record, the AWS entity that bills you.
        /// </summary>
        public bool? IsSorSupported { get; set; }

        /// <summary>
        /// Checks to see if the IsSorSupported property is set.
        /// </summary>
        internal bool IsSetIsSorSupported() => this.IsSorSupported.HasValue;

        /// <summary>
        /// Gets and sets the property PaymentModel. How your account pays, or would pay, for
        /// its credit pool.
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentModel PaymentModel { get; set; }

        /// <summary>
        /// Checks to see if the PaymentModel property is set.
        /// </summary>
        internal bool IsSetPaymentModel() => this.PaymentModel != null;
    }
}
