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

namespace Amazon.EC2.Model
{
    /// <summary>
    /// Describes the status and requested value of an update to the maximum number of inbound
    /// or outbound rules (<c>MaxRules</c>) for a security group.
    /// </summary>
    public partial class MaxRulesUpdate
    {
        /// <summary>
        /// Gets and sets the property Message. 
        /// <para>
        /// The reason that the update failed. This value is present only if the status is <c>modify-failed</c>.
        /// </para>
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Checks to see if the Message property is set.
        /// </summary>
        internal bool IsSetMessage() => this.Message != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the update can be one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>modify-in-progress</c>: The update is in progress.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>modify-complete</c>: The update succeeded.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>modify-failed</c>: The update failed. For the reason, see <c>message</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public MaxRulesUpdateStatusCode Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Value. 
        /// <para>
        /// The requested <c>MaxRules</c> value. This value isn't present if the update removes
        /// <c>MaxRules</c> from the security group, or if you set <c>MaxRules</c> when you created
        /// the security group.
        /// </para>
        /// </summary>
        public int? Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value.HasValue;
    }
}
