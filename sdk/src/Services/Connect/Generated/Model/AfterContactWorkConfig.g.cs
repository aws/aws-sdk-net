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
    /// Configuration settings for after contact work (ACW). These settings specify whether
    /// ACW begins when a contact ends, and how long it lasts.
    /// </summary>
    public partial class AfterContactWorkConfig
    {
        /// <summary>
        /// Gets and sets the property AfterContactWorkMode. 
        /// <para>
        /// Specifies how after contact work (ACW) begins when a contact ends.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ON</c> – ACW starts automatically when the contact ends. ACW ends when the agent
        /// closes the contact. If <c>AfterContactWorkTimeLimit</c> is greater than 0, ACW also
        /// ends when that limit elapses.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>OFF</c> – ACW does not start. The agent becomes available for the next contact
        /// when the contact ends, and <c>AfterContactWorkTimeLimit</c> is not applied.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ON_DEMAND</c> – ACW does not start automatically. The agent becomes available
        /// for the next contact, but can request ACW for the contact that ended. <c>AfterContactWorkTimeLimit</c>
        /// applies to ACW that the agent requests.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// If you don't specify a mode, the default is <c>ON</c>.
        /// </para>
        /// </summary>
        public AfterContactWorkMode AfterContactWorkMode { get; set; }

        /// <summary>
        /// Checks to see if the AfterContactWorkMode property is set.
        /// </summary>
        internal bool IsSetAfterContactWorkMode() => this.AfterContactWorkMode != null;

        /// <summary>
        /// Gets and sets the property AfterContactWorkTimeLimit. 
        /// <para>
        /// The after contact work (ACW) timeout duration in seconds. Minimum: 1 second. Maximum:
        /// 2,000,000 seconds (24 days). For the CHAT channel, the maximum for a specific duration
        /// is 5,400 seconds (90 minutes); higher values end ACW after 90 minutes. For all channels,
        /// including chat, you can enter 0 for an indefinite amount of time, meaning agents must
        /// manually choose to end ACW.
        /// </para>
        ///  
        /// <para>
        /// This value applies when <c>AfterContactWorkMode</c> is <c>ON</c>, and to ACW that
        /// the agent requests when the mode is <c>ON_DEMAND</c>. It is not applied when the mode
        /// is <c>OFF</c>.
        /// </para>
        ///  
        /// <para>
        /// This parameter is optional. If you omit it in an <c>UpdateUserConfig</c> request,
        /// the stored value is unchanged. If you omit it in a <c>CreateUser</c> request, it is
        /// set to 0.
        /// </para>
        ///  <note> 
        /// <para>
        /// Newer Amazon Web Services SDK for Go v2, Rust, and Kotlin versions model this parameter
        /// as optional. Upgrading to one of these versions can cause compile errors in existing
        /// code.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Amazon Web Services SDK for Go v2 – The field type changes from <c>int32</c> to <c>*int32</c>.
        /// Set it with <c>aws.Int32(n)</c> and read it with <c>aws.ToInt32</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Amazon Web Services SDK for Rust – The accessor returns <c>Option&lt;i32&gt;</c> instead
        /// of <c>i32</c>. Builder calls are unchanged. Handle the returned value, for example
        /// with <c>unwrap_or(0)</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Amazon Web Services SDK for Kotlin – The property type changes from <c>Int</c> to
        /// <c>Int?</c>. Assignments are unchanged. Handle the returned value, for example with
        /// <c>?: 0</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The Amazon Web Services SDKs for Java, Python, JavaScript, and .NET, and the Amazon
        /// Web Services CLI, are not affected.
        /// </para>
        ///  </note> 
        /// <para>
        /// We recommend that you set <c>AfterContactWorkTimeLimit</c> explicitly when you want
        /// a specific value, including 0 for indefinite ACW time. Treat a missing value in a
        /// response as not set.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? AfterContactWorkTimeLimit { get; set; }

        /// <summary>
        /// Checks to see if the AfterContactWorkTimeLimit property is set.
        /// </summary>
        internal bool IsSetAfterContactWorkTimeLimit() => this.AfterContactWorkTimeLimit.HasValue;
    }
}
