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

namespace Amazon.CloudExtensions.Model
{
    /// <summary>
    /// Options for an HTTP interface of an extension.
    /// </summary>
    public partial class HttpInterfaceOptions
    {
        /// <summary>
        /// Gets and sets the property Authentication. How clients authenticate when calling this
        /// interface. Overrides the authentication in the profile's interfaceDefaults.
        /// </summary>
        public Authentication Authentication { get; set; }

        /// <summary>
        /// Checks to see if the Authentication property is set.
        /// </summary>
        internal bool IsSetAuthentication() => this.Authentication != null;

        /// <summary>
        /// Gets and sets the property BasePath. The path prefix under which this interface is
        /// served. Set by the service; a request that sets it is rejected.
        /// </summary>
        [AWSProperty(Min = 2, Max = 256)]
        public string BasePath { get; set; }

        /// <summary>
        /// Checks to see if the BasePath property is set.
        /// </summary>
        internal bool IsSetBasePath() => this.BasePath != null;
    }
}
