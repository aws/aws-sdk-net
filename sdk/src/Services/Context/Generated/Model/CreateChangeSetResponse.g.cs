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
    /// This is the response object from the CreateChangeSet operation.
    /// </summary>
    public partial class CreateChangeSetResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AccessControl. 
        /// <para>
        /// See <c>AccessControl</c>. The service returns it on every response.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ACL_RESTRICTED</c> - Only an allowed end user can read the content (its operations),
        /// and the change set can't be edited. Every caller can read its metadata, and its proposal's
        /// <c>title</c> names no nodes or edges.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NO_ACL</c> - Every caller can read the content.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public AccessControl AccessControl { get; set; }

        /// <summary>
        /// Checks to see if the AccessControl property is set.
        /// </summary>
        internal bool IsSetAccessControl() => this.AccessControl != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The ID of the change set, which AWS Context assigns. The create is idempotent on <c>clientToken</c>:
        /// a retry with the same token returns the same change set. Treat this ID as opaque,
        /// and don't assume any relationship to <c>clientToken</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// PENDING (held for curator review) or PUBLISHED (applied). A replay reports the change
        /// set's current one.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ChangeSetStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
