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

namespace Amazon.Context.Model
{
    /// <summary>
    /// Contains the settings for workforce sign-in. Your employees can sign in to an agent
    /// context's Model Context Protocol (MCP) server through your own identity provider.
    /// While ENABLED, the resource's <c>mcpServerUrl</c> carries <c>signInUrl</c> as its
    /// <c>login_hint</c>, so an MCP client that connects without credentials is sent to that
    /// identity provider to sign in.
    /// 
    ///  
    /// <para>
    /// On <c>UpdateAgentContext</c>, AWS Context merges the members that you send into the
    /// stored settings. Setting <c>status</c> to DISABLED clears them.
    /// </para>
    /// </summary>
    public partial class WorkforceSignInConfig
    {
        /// <summary>
        /// Gets and sets the property SignInUrl. 
        /// <para>
        /// The URL that starts a sign-in to your AWS application at the identity provider. For
        /// example, an Okta application link, a Microsoft Entra My Apps link, or an IAM Identity
        /// Center access portal URL. HTTPS only, a single line with no whitespace, 9 to 2048
        /// characters. Sent alone, it replaces the stored URL and turns sign-in ENABLED. It cannot
        /// be sent together with <c>status</c> DISABLED in the same request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 9, Max = 2048)]
        public string SignInUrl { get; set; }

        /// <summary>
        /// Checks to see if the SignInUrl property is set.
        /// </summary>
        internal bool IsSetSignInUrl() => this.SignInUrl != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Whether workforce sign-in is on. Reads ENABLED while a <c>signInUrl</c> is stored,
        /// DISABLED otherwise. On Create, a config with a <c>signInUrl</c> defaults to ENABLED.
        /// On Update, DISABLED removes the stored <c>signInUrl</c>. ENABLED requires a <c>signInUrl</c>,
        /// supplied in the same request or already stored on the resource.
        /// </para>
        /// </summary>
        public WorkforceSignInStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
