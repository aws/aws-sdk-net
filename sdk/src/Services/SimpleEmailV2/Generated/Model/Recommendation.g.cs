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
    /// A recommendation generated for your account.
    /// 
    ///  
    /// <para>
    ///  <c>RecommendationId</c>, <c>Title</c>, and <c>Vital</c> are optional fields.
    /// </para>
    /// </summary>
    public partial class Recommendation
    {
        /// <summary>
        /// Gets and sets the property CreatedTimestamp. 
        /// <para>
        /// The first time this issue was encountered and the recommendation was generated.
        /// </para>
        /// </summary>
        public DateTime? CreatedTimestamp { get; set; }

        /// <summary>
        /// Checks to see if the CreatedTimestamp property is set.
        /// </summary>
        internal bool IsSetCreatedTimestamp() => this.CreatedTimestamp.HasValue;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the problem or a code identifying the specific issue, such as <c>DKIM1</c>
        /// or <c>DKIM2</c>.
        /// </para>
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Impact. 
        /// <para>
        /// How much the recommendation affects your sending. Possible values are <c>NONE</c>,
        /// <c>LOW</c>, <c>MEDIUM</c>, <c>HIGH</c>, and <c>CRITICAL</c>.
        /// </para>
        /// </summary>
        public RecommendationImpact Impact { get; set; }

        /// <summary>
        /// Checks to see if the Impact property is set.
        /// </summary>
        internal bool IsSetImpact() => this.Impact != null;

        /// <summary>
        /// Gets and sets the property LastUpdatedTimestamp. 
        /// <para>
        /// The last time the recommendation was updated.
        /// </para>
        /// </summary>
        public DateTime? LastUpdatedTimestamp { get; set; }

        /// <summary>
        /// Checks to see if the LastUpdatedTimestamp property is set.
        /// </summary>
        internal bool IsSetLastUpdatedTimestamp() => this.LastUpdatedTimestamp.HasValue;

        /// <summary>
        /// Gets and sets the property RecommendationId. 
        /// <para>
        /// The ID of the recommendation, when available. Use an ID returned by Amazon SES to
        /// call <c>GetRecommendation</c>, <c>UpdateRecommendation</c>, and <c>ListRecommendationEvents</c>.
        /// <c>GetHealth</c> also returns IDs for recommendations associated with a health issue.
        /// The recommendation ID is the only identifier these operations accept.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string RecommendationId { get; set; }

        /// <summary>
        /// Checks to see if the RecommendationId property is set.
        /// </summary>
        internal bool IsSetRecommendationId() => this.RecommendationId != null;

        /// <summary>
        /// Gets and sets the property ResourceArn. 
        /// <para>
        /// The optional <c>ARN</c> of the resource affected by the recommendation, for example
        /// <c>arn:aws:ses:us-east-1:123456789012:identity/example.com</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public string ResourceArn { get; set; }

        /// <summary>
        /// Checks to see if the ResourceArn property is set.
        /// </summary>
        internal bool IsSetResourceArn() => this.ResourceArn != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the recommendation. See <c>RecommendationStatus</c> for possible values.
        /// </para>
        /// </summary>
        public RecommendationStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Title. 
        /// <para>
        /// A one-line summary of the recommendation.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Title { get; set; }

        /// <summary>
        /// Checks to see if the Title property is set.
        /// </summary>
        internal bool IsSetTitle() => this.Title != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The recommendation type, with values like <c>DKIM</c>, <c>SPF</c>, <c>DMARC</c>, <c>BIMI</c>,
        /// or <c>COMPLAINT</c>.
        /// </para>
        /// </summary>
        public RecommendationType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property Vital. 
        /// <para>
        /// The aspect of email deliverability that the recommendation concerns: <c>READINESS</c>,
        /// <c>DELIVERY</c>, or <c>ENGAGEMENT</c>.
        /// </para>
        /// </summary>
        public HealthVitalName Vital { get; set; }

        /// <summary>
        /// Checks to see if the Vital property is set.
        /// </summary>
        internal bool IsSetVital() => this.Vital != null;
    }
}
