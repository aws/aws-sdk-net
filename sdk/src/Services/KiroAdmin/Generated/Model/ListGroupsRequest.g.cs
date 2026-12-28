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

namespace Amazon.KiroAdmin.Model
{
    /// <summary>
    /// Container for the parameters to the ListGroups operation. Lists the groups in the
    /// external identity provider connected to your Kiro profile. Pass the ARN of your credit
    /// pool instead of the profile ARN to list only the groups in the credit pool. For profiles
    /// that use IAM Identity Center, use the Identity Store ListGroups operation instead.
    /// </summary>
    public partial class ListGroupsRequest : AmazonKiroAdminRequest
    {
        /// <summary>
        /// Gets and sets the property MaxResults. The maximum number of results to return in
        /// one response. The response can contain fewer results even when more are available;
        /// use `nextToken` to get them.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. The token for the next page of results, from
        /// the `nextToken` of a previous response.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property ProfileArn. The Amazon Resource Name (ARN) of your Kiro
        /// profile, or of its credit pool.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 950)]
        public string ProfileArn { get; set; }

        /// <summary>
        /// Checks to see if the ProfileArn property is set.
        /// </summary>
        internal bool IsSetProfileArn() => this.ProfileArn != null;
    }
}
