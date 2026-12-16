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

namespace Amazon.SecurityIR.Model
{
    /// <summary>
    /// Container for the parameters to the SendFeedback operation. Submits feedback about
    /// an investigation action or result. This operation allows users to provide usefulness
    /// ratings and comments to help improve the quality of investigation recommendations
    /// and actions.
    /// </summary>
    public partial class SendFeedbackRequest : AmazonSecurityIRRequest
    {
        /// <summary>
        /// Gets and sets the property CaseId. 
        /// <para>
        /// Required element that specifies the unique identifier of the case for which to submit
        /// feedback.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 10, Max = 32)]
        public string CaseId { get; set; }

        /// <summary>
        /// Checks to see if the CaseId property is set.
        /// </summary>
        internal bool IsSetCaseId() => this.CaseId != null;

        /// <summary>
        /// Gets and sets the property Comment. 
        /// <para>
        /// Optional text feedback providing additional context or details about the usefulness
        /// rating. This can include specific suggestions for improvement or explanations of the
        /// rating.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1000)]
        public string Comment { get; set; }

        /// <summary>
        /// Checks to see if the Comment property is set.
        /// </summary>
        internal bool IsSetComment() => this.Comment != null;

        /// <summary>
        /// Gets and sets the property ResultId. 
        /// <para>
        /// The unique identifier of the investigation result or action for which feedback is
        /// being provided.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string ResultId { get; set; }

        /// <summary>
        /// Checks to see if the ResultId property is set.
        /// </summary>
        internal bool IsSetResultId() => this.ResultId != null;

        /// <summary>
        /// Gets and sets the property Usefulness. 
        /// <para>
        /// A rating indicating how useful the investigation result or action was. This helps
        /// improve future recommendations and investigation quality.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public UsefulnessRating Usefulness { get; set; }

        /// <summary>
        /// Checks to see if the Usefulness property is set.
        /// </summary>
        internal bool IsSetUsefulness() => this.Usefulness != null;
    }
}
