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

namespace Amazon.ConnectContactLens.Model
{
    /// <summary>
    /// Information about the automated interaction summary. This summary describes the self-service
    /// part of the contact, such as the customer's interaction with an interactive voice
    /// response (IVR) system, before the contact reaches an agent.
    /// </summary>
    public partial class AutomatedInteractionSummary
    {
        /// <summary>
        /// Gets and sets the property Content. 
        /// <para>
        /// The content of the summary.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1762)]
        public string Content { get; set; }

        /// <summary>
        /// Checks to see if the Content property is set.
        /// </summary>
        internal bool IsSetContent() => this.Content != null;

        /// <summary>
        /// Gets and sets the property FailureCode. 
        /// <para>
        /// If the summary failed to be generated, one of the following failure codes occurs:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>QUOTA_EXCEEDED</c>: The number of concurrent analytics jobs reached your service
        /// quota.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INSUFFICIENT_CONVERSATION_CONTENT</c>: The automated interaction did not have
        /// enough content to generate a summary.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED_SAFETY_GUIDELINES</c>: The generated summary cannot be provided because
        /// it failed to meet system safety guidelines.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INVALID_ANALYSIS_CONFIGURATION</c>: This code occurs when, for example, you're
        /// using a <a href="https://docs.aws.amazon.com/connect/latest/adminguide/supported-languages.html#supported-languages-contact-lens">language</a>
        /// that isn't supported by generative AI-powered summaries. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INTERNAL_ERROR</c>: Internal system error.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CRIS_ONLY_FEATURE</c>: The summary requires cross-Region inference, which is not
        /// enabled for your instance.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public AutomatedInteractionSummaryFailureCode FailureCode { get; set; }

        /// <summary>
        /// Checks to see if the FailureCode property is set.
        /// </summary>
        internal bool IsSetFailureCode() => this.FailureCode != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Whether the summary was successfully COMPLETED or FAILED to be generated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AutomatedInteractionSummaryStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
