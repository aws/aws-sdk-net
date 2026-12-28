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

namespace Amazon.Connect.Model
{
    /// <summary>
    /// Information about how after contact work (ACW) is handled for a contact.
    /// </summary>
    public partial class AgentContactHandlingConfig
    {
        /// <summary>
        /// Gets and sets the property AfterContactWorkHandling. 
        /// <para>
        /// Specifies whether after contact work (ACW) is enabled for this contact.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ENABLED</c> – The agent enters ACW when the contact ends.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DISABLED</c> – The agent does not enter ACW when the contact ends. The agent becomes
        /// available for the next contact.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// This value applies only when the ACW mode of the agent is <c>ON_DEMAND</c> for the
        /// channel of the contact. If the mode is <c>ON_DEMAND</c> and this value is not set,
        /// the agent does not enter ACW.
        /// </para>
        ///  
        /// <para>
        /// The <c>AfterContactWorkTimeLimit</c> value of the agent applies to ACW that is enabled
        /// for this contact.
        /// </para>
        /// </summary>
        public AfterContactWorkHandling AfterContactWorkHandling { get; set; }

        /// <summary>
        /// Checks to see if the AfterContactWorkHandling property is set.
        /// </summary>
        internal bool IsSetAfterContactWorkHandling() => this.AfterContactWorkHandling != null;
    }
}
