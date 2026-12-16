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

namespace Amazon.Billing.Model
{
    /// <summary>
    /// Container for the parameters to the ListBillingViewSegments operation. Lists the segments
    /// of a billing view over a given time period. Each segment identifies the billing domain
    /// (<c>PRO_FORMA</c> or <c>BILLABLE</c>) and the account relationships that apply during
    /// its time range. <para> If you don't provide an <c>arn</c>, the response includes segments
    /// for the caller's <c>PRIMARY</c> billing view. </para> <para> If a mid-period change
    /// occurs, the response includes multiple segments, each with its own time range. The
    /// response omits hidden segments, so the segments it returns might not cover the entire
    /// requested time period. </para>
    /// </summary>
    public partial class ListBillingViewSegmentsRequest : AmazonBillingRequest
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the billing view to query. If you don't provide
        /// an ARN, the request uses your <c>PRIMARY</c> billing view. The billing view must be
        /// one of the following valid types:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>PRIMARY</c> - The billing view that contains all cost management data associated
        /// with an account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BILLING_GROUP</c> - The billing view for an Billing Conductor billing group.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BILLING_TRANSFER</c> - The billing view for the billing data that a bill transfer
        /// account is financially responsible for.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BILLING_TRANSFER_SHOWBACK</c> - The billing view for billing data configured for
        /// showback or chargeback purposes.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        ///  <c>CUSTOM</c> billing views aren't supported.
        /// </para>
        ///  
        /// <para>
        /// In a billing transfer, the bill transfer account pays the bill of another organization,
        /// the bill source. The bill transfer account reads the bill source's segments from its
        /// own <c>BILLING_TRANSFER</c> and <c>BILLING_TRANSFER_SHOWBACK</c> views. It can't read
        /// the bill source's <c>PRIMARY</c> view.
        /// </para>
        /// </summary>
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        ///  The number of entries a paginated response contains. Valid values range from 1 to
        /// 100. The default is 100. 
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        ///  The pagination token that is used on subsequent calls to list billing view segments.
        /// 
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 4095)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property TimeRange. 
        /// <para>
        ///  The billing period to query. If you don't provide a time range, the current billing
        /// period, which is the calendar month in UTC, is used. 
        /// </para>
        /// </summary>
        public BillingViewSegmentTimeRange TimeRange { get; set; }

        /// <summary>
        /// Checks to see if the TimeRange property is set.
        /// </summary>
        internal bool IsSetTimeRange() => this.TimeRange != null;
    }
}
