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

namespace Amazon.AppMonetization.Model
{
    /// <summary>
    /// Container for the parameters to the DeleteApp operation. Deletes an app. If the app's
    /// published offering still has plans or metrics, the request fails with a `ConflictException`.
    /// Deleting an app that no longer exists returns a `ResourceNotFoundException`.
    /// </summary>
    public partial class DeleteAppRequest : AmazonAppMonetizationRequest
    {
        /// <summary>
        /// Gets and sets the property AppId. The ID of the app to delete. You can identify the
        /// app by either its ID or its Amazon Resource Name (ARN). If you provide both, they
        /// must refer to the same app.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AppId { get; set; }

        /// <summary>
        /// Checks to see if the AppId property is set.
        /// </summary>
        internal bool IsSetAppId() => this.AppId != null;

        /// <summary>
        /// Gets and sets the property Identifier. The Amazon Resource Name (ARN) of the app.
        /// You can identify the app by either its ID or its ARN. If you provide both, they must
        /// refer to the same app. A sandbox ARN names the app's sandbox; if you also send scope,
        /// the two must name the same environment.
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property Scope. The environment to act on: live or sandbox. Optional.
        /// You can name the environment with this member, with a sandbox resource ARN, or both;
        /// if you send both they must name the same environment, or the request is rejected.
        /// </summary>
        public RequestScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;
    }
}
