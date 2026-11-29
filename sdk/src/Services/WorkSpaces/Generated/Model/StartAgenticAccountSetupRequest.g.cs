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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Container for the parameters to the StartAgenticAccountSetup operation. Starts setting
    /// up Agentic WorkSpaces for your account in the current Region. Setup is asynchronous.
    /// To track its progress, call <c>GetAgenticAccountSetup</c>. If setup fails, this operation
    /// doesn't return an error. Instead, <c>GetAgenticAccountSetup</c> returns the <c>SETUP_FAILED</c>
    /// status.
    /// </summary>
    public partial class StartAgenticAccountSetupRequest : AmazonWorkSpacesRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to make the request idempotent.
        /// A new token starts setup only when the status is <c>NOT_SET_UP</c> or <c>SETUP_FAILED</c>;
        /// otherwise the current setup is returned.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;
    }
}
