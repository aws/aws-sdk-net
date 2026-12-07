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

namespace Amazon.Glue.Model
{
    /// <summary>
    /// Container for the parameters to the PutCatalogDiscovery operation. Turns business
    /// context and search on or off for the Glue Data Catalog in your account. Set <c>Mode</c>
    /// to <c>OPTED_IN</c> to turn it on, or to <c>OPTED_OUT</c> to turn it off. <para> A
    /// call with the mode that is already set has no effect, unless the last change failed.
    /// In that case the call runs the change again. If an earlier change is still in progress,
    /// the call fails with a <c>ConflictException</c>. </para>
    /// </summary>
    public partial class PutCatalogDiscoveryRequest : AmazonGlueRequest
    {
        /// <summary>
        /// Gets and sets the property Mode. 
        /// <para>
        /// The catalog discovery mode to set. Valid values are <c>OPTED_IN</c> and <c>OPTED_OUT</c>.
        /// This field is required.
        /// </para>
        /// </summary>
        public CatalogDiscoveryMode Mode { get; set; }

        /// <summary>
        /// Checks to see if the Mode property is set.
        /// </summary>
        internal bool IsSetMode() => this.Mode != null;
    }
}
