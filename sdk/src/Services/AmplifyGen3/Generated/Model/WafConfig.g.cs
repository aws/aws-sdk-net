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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// The AWS WAF web ACL association settings for a Gen 3 app.
    /// </summary>
    public partial class WafConfig
    {
        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// A human-readable explanation of the status. Present when WafStatus is ASSOCIATION_FAILED
        /// or DISASSOCIATION_FAILED.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property StatusReasonCode. 
        /// <para>
        /// A code that identifies the reason for the status. Present when WafStatus is ASSOCIATION_FAILED
        /// or DISASSOCIATION_FAILED.
        /// </para>
        /// </summary>
        public WafStatusReasonCode StatusReasonCode { get; set; }

        /// <summary>
        /// Checks to see if the StatusReasonCode property is set.
        /// </summary>
        internal bool IsSetStatusReasonCode() => this.StatusReasonCode != null;

        /// <summary>
        /// Gets and sets the property WafStatus. 
        /// <para>
        /// The status of the AWS WAF web ACL association.
        /// </para>
        /// </summary>
        public WafStatus WafStatus { get; set; }

        /// <summary>
        /// Checks to see if the WafStatus property is set.
        /// </summary>
        internal bool IsSetWafStatus() => this.WafStatus != null;

        /// <summary>
        /// Gets and sets the property WebAclArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the AWS WAF web ACL.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string WebAclArn { get; set; }

        /// <summary>
        /// Checks to see if the WebAclArn property is set.
        /// </summary>
        internal bool IsSetWebAclArn() => this.WebAclArn != null;
    }
}
