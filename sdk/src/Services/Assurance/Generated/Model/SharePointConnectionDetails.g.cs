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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// The Microsoft Entra tenant and SharePoint Online sites that a connection reads.
    /// </summary>
    public partial class SharePointConnectionDetails
    {
        /// <summary>
        /// Gets and sets the property SiteUrl. 
        /// <para>
        /// A site URL that the connection resolved. This field is empty if the connection didn't
        /// resolve a site URL.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string SiteUrl { get; set; }

        /// <summary>
        /// Checks to see if the SiteUrl property is set.
        /// </summary>
        internal bool IsSetSiteUrl() => this.SiteUrl != null;

        /// <summary>
        /// Gets and sets the property Sites. 
        /// <para>
        /// The URLs of the SharePoint sites that the connection can read.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public List<string> Sites { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Sites property is set.
        /// </summary>
        internal bool IsSetSites() => this.Sites != null && (this.Sites.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TenantId. 
        /// <para>
        /// The ID of the Microsoft Entra tenant that the administrator approved access in.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 36, Max = 36)]
        public string TenantId { get; set; }

        /// <summary>
        /// Checks to see if the TenantId property is set.
        /// </summary>
        internal bool IsSetTenantId() => this.TenantId != null;
    }
}
