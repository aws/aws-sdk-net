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

namespace Amazon.EC2.Model
{
    /// <summary>
    /// Container for the parameters to the CreateSecondaryNetworkAclEntries operation. Creates
    /// one or more entries in a secondary network ACL. <para> Each secondary network ACL
    /// has a set of numbered ingress entries and a separate set of numbered egress entries.
    /// When determining whether a packet is allowed in or out of a secondary subnet that
    /// is associated with the secondary network ACL, we process the entries in ascending
    /// order by rule number. Each entry must have a unique combination of direction and rule
    /// number in the secondary network ACL. </para>
    /// </summary>
    public partial class CreateSecondaryNetworkAclEntriesRequest : AmazonEC2Request
    {
        /// <summary>
        /// Gets and sets the property DryRun. 
        /// <para>
        /// Checks whether you have the required permissions for the action, without actually
        /// making the request, and provides an error response. If you have the required permissions,
        /// the error response is <c>DryRunOperation</c>. Otherwise, it is <c>UnauthorizedOperation</c>.
        /// </para>
        /// </summary>
        public bool? DryRun { get; set; }

        /// <summary>
        /// Checks to see if the DryRun property is set.
        /// </summary>
        internal bool IsSetDryRun() => this.DryRun.HasValue;

        /// <summary>
        /// Gets and sets the property Entries. 
        /// <para>
        /// The entries to create.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<SecondaryNetworkAclEntryRequest> Entries { get; set; } = AWSConfigs.InitializeCollections ? new List<SecondaryNetworkAclEntryRequest>() : null;

        /// <summary>
        /// Checks to see if the Entries property is set.
        /// </summary>
        internal bool IsSetEntries() => this.Entries != null && (this.Entries.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SecondaryNetworkAclId. 
        /// <para>
        /// The ID of the secondary network ACL.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string SecondaryNetworkAclId { get; set; }

        /// <summary>
        /// Checks to see if the SecondaryNetworkAclId property is set.
        /// </summary>
        internal bool IsSetSecondaryNetworkAclId() => this.SecondaryNetworkAclId != null;
    }
}
