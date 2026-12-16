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
    /// Details about a recommendation, including its deliverability category, success condition,
    /// and proposed action.
    /// </summary>
    public partial class RecommendationDetails
    {
        /// <summary>
        /// Gets and sets the property Action. 
        /// <para>
        /// The optional change that Amazon SES proposes to fix the recommendation.
        /// </para>
        /// </summary>
        public RecommendationAction Action { get; set; }

        /// <summary>
        /// Checks to see if the Action property is set.
        /// </summary>
        internal bool IsSetAction() => this.Action != null;

        /// <summary>
        /// Gets and sets the property CreatedTimestamp. 
        /// <para>
        /// The time when Amazon SES first found the problem.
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
        /// A description of the problem and how to address it.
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
        /// How much the problem affects your sending: <c>NONE</c>, <c>LOW</c>, <c>MEDIUM</c>,
        /// <c>HIGH</c>, or <c>CRITICAL</c>.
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
        /// The time when the recommendation last changed.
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
        /// The ID of the recommendation.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string RecommendationId { get; set; }

        /// <summary>
        /// Checks to see if the RecommendationId property is set.
        /// </summary>
        internal bool IsSetRecommendationId() => this.RecommendationId != null;

        /// <summary>
        /// Gets and sets the property ResourceArn. 
        /// <para>
        /// The optional <c>ARN</c> of the resource affected by the recommendation.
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
        /// The status of the recommendation.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RecommendationStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property SuccessCondition. 
        /// <para>
        /// The condition that must be met for Amazon SES to mark the recommendation <c>FIXED</c>.
        /// </para>
        /// </summary>
        public string SuccessCondition { get; set; }

        /// <summary>
        /// Checks to see if the SuccessCondition property is set.
        /// </summary>
        internal bool IsSetSuccessCondition() => this.SuccessCondition != null;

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
        /// The recommendation type.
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
