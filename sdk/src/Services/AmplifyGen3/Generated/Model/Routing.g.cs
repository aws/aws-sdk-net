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
    /// The routing configuration for a domain.
    /// </summary>
    public partial class Routing
    {
        /// <summary>
        /// Gets and sets the property Alias. 
        /// <para>
        /// Routes traffic for the domain to an alias.
        /// </para>
        /// </summary>
        public AliasRouting Alias { get; set; }

        /// <summary>
        /// Checks to see if the Alias property is set.
        /// </summary>
        internal bool IsSetAlias() => this.Alias != null;

        /// <summary>
        /// Gets and sets the property Redirect. 
        /// <para>
        /// Redirects traffic for the domain to another URL.
        /// </para>
        /// </summary>
        public RedirectRouting Redirect { get; set; }

        /// <summary>
        /// Checks to see if the Redirect property is set.
        /// </summary>
        internal bool IsSetRedirect() => this.Redirect != null;
    }
}
