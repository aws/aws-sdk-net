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

namespace Amazon.CostExplorer.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateCostAllocationTagsStatus operation. Updates
    /// status for cost allocation tags in bulk, with maximum batch size of 20. If the tag
    /// status that's updated is the same as the existing tag status, the request doesn't
    /// fail. Instead, it doesn't change the tag status (for example, activating the active
    /// tag). If some tag keys in the request don't exist, the operation updates the other
    /// tag keys and returns an entry in <c>Errors</c> for each missing key. <para> If none
    /// of the tag keys exist, the request fails with a <c>ValidationException</c>. Check
    /// that the tag keys exist, then try again. If the update would take your account over
    /// its quota of active cost allocation tag keys, the request fails with a <c>ValidationException</c>.
    /// In that case, the request doesn't change the status of any tag key. You can't include
    /// the same tag key more than once in a request. </para>
    /// </summary>
    public partial class UpdateCostAllocationTagsStatusRequest : AmazonCostExplorerRequest
    {
        /// <summary>
        /// Gets and sets the property CostAllocationTagsStatus. 
        /// <para>
        /// The list of <c>CostAllocationTagStatusEntry</c> objects that are used to update cost
        /// allocation tags status for this request. 
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 20)]
        public List<CostAllocationTagStatusEntry> CostAllocationTagsStatus { get; set; } = AWSConfigs.InitializeCollections ? new List<CostAllocationTagStatusEntry>() : null;

        /// <summary>
        /// Checks to see if the CostAllocationTagsStatus property is set.
        /// </summary>
        internal bool IsSetCostAllocationTagsStatus() => this.CostAllocationTagsStatus != null && (this.CostAllocationTagsStatus.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
