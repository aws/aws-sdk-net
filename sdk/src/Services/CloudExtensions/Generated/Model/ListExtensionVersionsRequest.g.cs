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
    /// Container for the parameters to the ListExtensionVersions operation. Lists the released
    /// versions of an extension, newest first, optionally filtered by a version selector.
    /// </summary>
    public partial class ListExtensionVersionsRequest : AmazonCloudExtensionsRequest
    {
        /// <summary>
        /// Gets and sets the property Identifier. The id of the extension whose versions to list.
        /// </summary>
        [AWSProperty(Required = true, Min = 6, Max = 49)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property MaxResults. The maximum number of versions to return in
        /// one page.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. The token returned by a previous call, to retrieve
        /// the next page of results.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property VersionSelector. Optional selector that limits the results
        /// to matching versions, such as `1.x.x`.
        /// </summary>
        public string VersionSelector { get; set; }

        /// <summary>
        /// Checks to see if the VersionSelector property is set.
        /// </summary>
        internal bool IsSetVersionSelector() => this.VersionSelector != null;
    }
}
