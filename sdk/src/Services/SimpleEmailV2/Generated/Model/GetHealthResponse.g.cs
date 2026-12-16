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

namespace Amazon.SimpleEmailV2.Model
{
    /// <summary>
    /// This is the response object from the GetHealth operation.
    /// </summary>
    public partial class GetHealthResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property LastUpdatedTimestamp. 
        /// <para>
        /// The time when Amazon SES last updated the health of the account.
        /// </para>
        /// </summary>
        public DateTime? LastUpdatedTimestamp { get; set; }

        /// <summary>
        /// Checks to see if the LastUpdatedTimestamp property is set.
        /// </summary>
        internal bool IsSetLastUpdatedTimestamp() => this.LastUpdatedTimestamp.HasValue;

        /// <summary>
        /// Gets and sets the property Score. 
        /// <para>
        /// The health score, out of 100. It is the sum of the vitals' scores, and the vitals'
        /// <c>MaxScore</c> values add up to 100 when fully scored. Absent when Amazon SES has
        /// no account health score to report.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public int? Score { get; set; }

        /// <summary>
        /// Checks to see if the Score property is set.
        /// </summary>
        internal bool IsSetScore() => this.Score.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The account health status. Amazon SES returns <c>HEALTHY</c>, <c>INFO</c>, <c>WARNING</c>,
        /// or <c>INSUFFICIENT_DATA</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public HealthStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Vitals. 
        /// <para>
        /// The deliverability categories that make up your account health score.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 3)]
        public List<HealthVital> Vitals { get; set; } = AWSConfigs.InitializeCollections ? new List<HealthVital>() : null;

        /// <summary>
        /// Checks to see if the Vitals property is set.
        /// </summary>
        internal bool IsSetVitals() => this.Vitals != null && (this.Vitals.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
