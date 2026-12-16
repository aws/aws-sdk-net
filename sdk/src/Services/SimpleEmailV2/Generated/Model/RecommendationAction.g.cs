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
    /// The change that Amazon SES proposes to fix a recommendation.
    /// </summary>
    public partial class RecommendationAction
    {
        /// <summary>
        /// Gets and sets the property ActionType. 
        /// <para>
        /// Amazon SES returns <c>SES_MANAGED</c> for changes it can make. <c>CUSTOMER_MANAGED</c>
        /// is reserved.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RecommendationActionType ActionType { get; set; }

        /// <summary>
        /// Checks to see if the ActionType property is set.
        /// </summary>
        internal bool IsSetActionType() => this.ActionType != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the proposed change.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Reversibility. 
        /// <para>
        /// Whether the change itself is reversible. Undo through <c>UpdateRecommendation</c>
        /// is unavailable, including for actions marked <c>REVERSIBLE</c>.
        /// </para>
        /// </summary>
        public RecommendationActionReversibility Reversibility { get; set; }

        /// <summary>
        /// Checks to see if the Reversibility property is set.
        /// </summary>
        internal bool IsSetReversibility() => this.Reversibility != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The execution status of the action. Amazon SES returns <c>PENDING</c>, <c>IN_PROGRESS</c>,
        /// or <c>SUCCESS</c>. <c>FAILED</c> is reserved. <c>SUCCESS</c> means the action completed.
        /// The recommendation becomes <c>FIXED</c> when its success condition is met. The recommendation's
        /// status reflects its lifecycle, including any decision you record.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RecommendationActionStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
