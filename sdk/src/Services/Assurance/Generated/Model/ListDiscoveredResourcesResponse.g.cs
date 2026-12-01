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
    /// This is the response object from the ListDiscoveredResources operation.
    /// </summary>
    public partial class ListDiscoveredResourcesResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Coverage. 
        /// <para>
        /// Specifies whether the environment's resource inventory has finished loading. When
        /// the value is absent, treat it as <c>COMPLETE</c>. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>COMPLETE</c> – The inventory has finished loading.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PARTIAL</c> – The inventory is still loading after the environment was created,
        /// so the list can be missing resources that a later call returns.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public CoverageStatus Coverage { get; set; }

        /// <summary>
        /// Checks to see if the Coverage property is set.
        /// </summary>
        internal bool IsSetCoverage() => this.Coverage != null;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The pagination token returned by a previous request. Use it to retrieve the next page
        /// of results. If the value is null, there are no more results to return.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property ResourceIdentifiers. 
        /// <para>
        /// The resources for this page of results.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 1000)]
        public List<DiscoveredResource> ResourceIdentifiers { get; set; } = AWSConfigs.InitializeCollections ? new List<DiscoveredResource>() : null;

        /// <summary>
        /// Checks to see if the ResourceIdentifiers property is set.
        /// </summary>
        internal bool IsSetResourceIdentifiers() => this.ResourceIdentifiers != null && (this.ResourceIdentifiers.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
