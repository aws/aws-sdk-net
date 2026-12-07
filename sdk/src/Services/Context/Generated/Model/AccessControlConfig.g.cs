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
    /// Who can see information a caller writes into AWS Context: an access control list whose
    /// entries each allow or deny one end user or group, or every reader (<c>*</c>). Deny
    /// wins: a reader matched by a <c>DENY</c> entry, by ID, through a group or by <c>*</c>,
    /// is denied even when an <c>ALLOW</c> entry also matches. Otherwise a reader matched
    /// by an <c>ALLOW</c> entry is allowed. Every other reader is denied. What an absent
    /// <c>AccessControlConfig</c>, or an absent or empty list, means is stated by the operation
    /// member that takes it.
    /// </summary>
    public partial class AccessControlConfig
    {
        /// <summary>
        /// Gets and sets the property AccessControlList. 
        /// <para>
        /// Entries, each allowing or denying one principal.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<AccessControlEntry> AccessControlList { get; set; } = AWSConfigs.InitializeCollections ? new List<AccessControlEntry>() : null;

        /// <summary>
        /// Checks to see if the AccessControlList property is set.
        /// </summary>
        internal bool IsSetAccessControlList() => this.AccessControlList != null && (this.AccessControlList.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
