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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// Container for the parameters to the SubmitFeedback operation. This operation is in
    /// preview release for Amazon CloudWatch Omni and is subject to change. Sends feedback
    /// about the CloudWatch Omni observability experience. Describe what was helpful, wrong,
    /// or missing in the `text` member. The feedback is recorded against the calling account,
    /// which is taken from the caller's identity rather than from the request.
    /// </summary>
    public partial class SubmitFeedbackRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property Text. The feedback to record, as free text — what was helpful,
        /// wrong, or missing. A request that omits it, or whose value is only whitespace, returns
        /// a ValidationException.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 8192)]
        public string Text { get; set; }

        /// <summary>
        /// Checks to see if the Text property is set.
        /// </summary>
        internal bool IsSetText() => this.Text != null;
    }
}
