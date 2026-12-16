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
    /// Container for the parameters to the UpdateRecommendation operation. Records your decision
    /// on a recommendation in your Amazon SES account in the current Amazon Web Services
    /// Region. <c>ACCEPTED</c> lets Amazon SES make the change that the recommendation's
    /// action describes. <c>REJECTED</c> declines the change. <para> A successful response
    /// confirms that your decision is recorded. Action execution is asynchronous. Use <c>GetRecommendation</c>
    /// to check progress. An action status of <c>SUCCESS</c> means the action completed.
    /// A recommendation status of <c>FIXED</c> means the success condition has been met.
    /// </para> <para> Retry a failed request with the same decision. Repeating a recorded
    /// decision preserves it. Retrying <c>ACCEPTED</c> can resume action execution. </para>
    /// <para> <c>ConflictException</c> indicates that the decision conflicts with the recommendation's
    /// current state. <c>BadRequestException</c> indicates a request with no decision to
    /// record, because it omits the optional <c>Status</c>. <c>NotFoundException</c> indicates
    /// that the recommendation or action is unavailable. </para>
    /// </summary>
    public partial class UpdateRecommendationRequest : AmazonSimpleEmailServiceV2Request
    {
        /// <summary>
        /// Gets and sets the property RecommendationId. 
        /// <para>
        /// The ID of the recommendation that you decide on.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string RecommendationId { get; set; }

        /// <summary>
        /// Checks to see if the RecommendationId property is set.
        /// </summary>
        internal bool IsSetRecommendationId() => this.RecommendationId != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Your decision. Specify <c>ACCEPTED</c> or <c>REJECTED</c>. Omitting <c>Status</c>
        /// returns <c>BadRequestException</c>.
        /// </para>
        ///  
        /// <para>
        ///  <c>REVERTED</c> is reserved. Sending it for an existing action returns <c>ConflictException</c>.
        /// </para>
        /// </summary>
        public RecommendationDecision Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
