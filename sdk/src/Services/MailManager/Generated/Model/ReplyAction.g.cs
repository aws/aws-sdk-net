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

namespace Amazon.MailManager.Model
{
    /// <summary>
    /// The action to reply to the sender of the email. When executed, this action sends the
    /// email to the engine that you specify. The engine generates the reply, or tells the
    /// action not to send a reply. The action sends the reply with Amazon SES.
    /// 
    ///  
    /// <para>
    /// The action does not send a reply if the sender of the email is not authenticated,
    /// or if the email is an automatic message, such as a bulk or auto-submitted email.
    /// </para>
    ///  
    /// <para>
    /// A rule can have one Reply action. A rule set can have up to 10 Reply actions.
    /// </para>
    /// </summary>
    public partial class ReplyAction
    {
        /// <summary>
        /// Gets and sets the property ActionFailurePolicy. 
        /// <para>
        /// A policy that states what to do in the case of failure. The action will fail if there
        /// are configuration errors. For example, the engine no longer exists.
        /// </para>
        /// </summary>
        public ActionFailurePolicy ActionFailurePolicy { get; set; }

        /// <summary>
        /// Checks to see if the ActionFailurePolicy property is set.
        /// </summary>
        internal bool IsSetActionFailurePolicy() => this.ActionFailurePolicy != null;

        /// <summary>
        /// Gets and sets the property ConfigurationSetName. 
        /// <para>
        /// The name of the Amazon SES configuration set to use when sending the reply.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ConfigurationSetName { get; set; }

        /// <summary>
        /// Checks to see if the ConfigurationSetName property is set.
        /// </summary>
        internal bool IsSetConfigurationSetName() => this.ConfigurationSetName != null;

        /// <summary>
        /// Gets and sets the property Engine. 
        /// <para>
        /// The engine that generates the reply.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ReplyEngine Engine { get; set; }

        /// <summary>
        /// Checks to see if the Engine property is set.
        /// </summary>
        internal bool IsSetEngine() => this.Engine != null;

        /// <summary>
        /// Gets and sets the property FromEmailAddress. 
        /// <para>
        /// The email address that the reply is sent from. You can include a display name. For
        /// example, <c>Example Support &lt;support@example.com&gt;</c>. The value can have a
        /// maximum of 998 characters and cannot contain carriage returns or line feeds.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 998)]
        public string FromEmailAddress { get; set; }

        /// <summary>
        /// Checks to see if the FromEmailAddress property is set.
        /// </summary>
        internal bool IsSetFromEmailAddress() => this.FromEmailAddress != null;

        /// <summary>
        /// Gets and sets the property RetryTimeMinutes. 
        /// <para>
        /// The maximum time in minutes that the email processing can be retried if the reply
        /// fails. The maximum value is 2160 minutes (36 hours).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 2160)]
        public int? RetryTimeMinutes { get; set; }

        /// <summary>
        /// Checks to see if the RetryTimeMinutes property is set.
        /// </summary>
        internal bool IsSetRetryTimeMinutes() => this.RetryTimeMinutes.HasValue;

        /// <summary>
        /// Gets and sets the property RoleArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the IAM role to use to invoke the engine and to
        /// send the reply.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string RoleArn { get; set; }

        /// <summary>
        /// Checks to see if the RoleArn property is set.
        /// </summary>
        internal bool IsSetRoleArn() => this.RoleArn != null;
    }
}
