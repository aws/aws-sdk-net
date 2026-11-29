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

namespace Amazon.BackupExternal.Model
{
    /// <summary>
    /// Container for the parameters to the ListResourceProviders operation. Returns a list
    /// of resource providers, optionally filtered by appliance or provider type. Use the
    /// pagination token to retrieve additional results.
    /// </summary>
    public partial class ListResourceProvidersRequest : AmazonBackupExternalRequest
    {
        /// <summary>
        /// Gets and sets the property ApplianceArn. The Amazon Resource Name (ARN) of the appliance
        /// by which to filter the results.
        /// </summary>
        [AWSProperty(Max = 256)]
        public string ApplianceArn { get; set; }

        /// <summary>
        /// Checks to see if the ApplianceArn property is set.
        /// </summary>
        internal bool IsSetApplianceArn() => this.ApplianceArn != null;

        /// <summary>
        /// Gets and sets the property MaxResults. The maximum number of results to return in
        /// a single response.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. The token returned by a previous call to retrieve
        /// the next page of results.
        /// </summary>
        [AWSProperty(Min = 1, Max = 5000)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property ResourceProviderType. The resource provider type by which
        /// to filter the results.
        /// </summary>
        public ResourceProviderType ResourceProviderType { get; set; }

        /// <summary>
        /// Checks to see if the ResourceProviderType property is set.
        /// </summary>
        internal bool IsSetResourceProviderType() => this.ResourceProviderType != null;
    }
}
