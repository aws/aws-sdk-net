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

namespace Amazon.Startups.Model
{
    /// <summary>
    /// This is the response object from the GetSpendSummary operation.
    /// </summary>
    public partial class GetSpendSummaryResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AsOfDate. The UTC date all relative periods in this summary
        /// are calculated from. Month-relative values refer to the calendar month containing
        /// this date, while day-relative values cover the days before this date.
        /// </summary>
        [AWSProperty(Required = true, Min = 10, Max = 10)]
        public string AsOfDate { get; set; }

        /// <summary>
        /// Checks to see if the AsOfDate property is set.
        /// </summary>
        internal bool IsSetAsOfDate() => this.AsOfDate != null;

        /// <summary>
        /// Gets and sets the property Cost. Summary of costs incurred for your account
        /// </summary>
        [AWSProperty(Required = true)]
        public SpendSummaryCost Cost { get; set; }

        /// <summary>
        /// Checks to see if the Cost property is set.
        /// </summary>
        internal bool IsSetCost() => this.Cost != null;

        /// <summary>
        /// Gets and sets the property Credits. Summary of credits for your account
        /// </summary>
        [AWSProperty(Required = true)]
        public SpendSummaryCredits Credits { get; set; }

        /// <summary>
        /// Checks to see if the Credits property is set.
        /// </summary>
        internal bool IsSetCredits() => this.Credits != null;

        /// <summary>
        /// Gets and sets the property CurrencyUnit. The unit that all currency values are expressed
        /// in
        /// </summary>
        [AWSProperty(Required = true)]
        public CurrencyUnit CurrencyUnit { get; set; }

        /// <summary>
        /// Checks to see if the CurrencyUnit property is set.
        /// </summary>
        internal bool IsSetCurrencyUnit() => this.CurrencyUnit != null;

        /// <summary>
        /// Gets and sets the property Forecast. Summary of forecasted costs for your account
        /// </summary>
        [AWSProperty(Required = true)]
        public SpendSummaryForecast Forecast { get; set; }

        /// <summary>
        /// Checks to see if the Forecast property is set.
        /// </summary>
        internal bool IsSetForecast() => this.Forecast != null;
    }
}
