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
    /// Container for the parameters to the DeleteGitConnection operation. Deletes a Git connection,
    /// so that the service can no longer access repositories through it. This operation doesn't
    /// remove the app installation or authorization from your Git provider account. To remove
    /// them, use your Git provider's settings. If the connection doesn't exist, the operation
    /// succeeds and does nothing.
    /// </summary>
    public partial class DeleteGitConnectionRequest : AmazonAmplifyGen3Request
    {
        /// <summary>
        /// Gets and sets the property Owner. 
        /// <para>
        /// The account that the Git connection is for. The value depends on the provider:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// For GitHub, specify the user or organization name.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For GitLab, specify the user name.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// To get this value, call ListGitConnections.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string Owner { get; set; }

        /// <summary>
        /// Checks to see if the Owner property is set.
        /// </summary>
        internal bool IsSetOwner() => this.Owner != null;

        /// <summary>
        /// Gets and sets the property Provider. 
        /// <para>
        /// The Git provider.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public GitProvider Provider { get; set; }

        /// <summary>
        /// Checks to see if the Provider property is set.
        /// </summary>
        internal bool IsSetProvider() => this.Provider != null;
    }
}
