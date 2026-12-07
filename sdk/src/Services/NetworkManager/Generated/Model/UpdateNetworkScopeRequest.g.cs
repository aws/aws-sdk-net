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

namespace Amazon.NetworkManager.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateNetworkScope operation. Updates the name
    /// or the Regions of a network scope. You must specify at least one of <c>Name</c> or
    /// <c>NetworkScopeRegions</c>. The network scope must be in the <c>AVAILABLE</c> state.
    /// You can't change the access mode of a network scope. <para> A change to the Regions
    /// takes effect asynchronously, and the network scope is in the <c>UPDATING</c> state
    /// until the change is complete. A change to the name only takes effect immediately.
    /// </para>
    /// </summary>
    public partial class UpdateNetworkScopeRequest : AmazonNetworkManagerRequest
    {
        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The new name of the network scope. The name can be up to 128 characters long and can
        /// contain letters, numbers, and spaces, as well as the following characters: . _ : /
        /// + = @ -. If you omit this parameter, the name is unchanged.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property NetworkScopeId. 
        /// <para>
        /// The ID of the network scope to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public string NetworkScopeId { get; set; }

        /// <summary>
        /// Checks to see if the NetworkScopeId property is set.
        /// </summary>
        internal bool IsSetNetworkScopeId() => this.NetworkScopeId != null;

        /// <summary>
        /// Gets and sets the property NetworkScopeRegions. 
        /// <para>
        /// The complete set of AWS Regions for the network scope. The Regions that you specify
        /// replace the existing Regions of the network scope. Each Region must be one where AWS
        /// Ops Agent for networking is available. If you omit this parameter, the Regions are
        /// unchanged.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public List<string> NetworkScopeRegions { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the NetworkScopeRegions property is set.
        /// </summary>
        internal bool IsSetNetworkScopeRegions() => this.NetworkScopeRegions != null && (this.NetworkScopeRegions.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
