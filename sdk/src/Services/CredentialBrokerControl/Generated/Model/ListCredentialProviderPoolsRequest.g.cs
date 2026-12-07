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

namespace Amazon.CredentialBrokerControl.Model
{
    /// <summary>
    /// Container for the parameters to the ListCredentialProviderPools operation. Lists the
    /// CredentialProviderPools in your account, optionally filtered by name substring. Each
    /// entry is a summary that omits the pool's encryption and IAM Identity Center configuration;
    /// call <c>GetCredentialProviderPool</c> for a single pool's full detail.
    /// </summary>
    public partial class ListCredentialProviderPoolsRequest : AmazonCredentialBrokerControlRequest
    {
        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of pools to return in one page. The service might return fewer
        /// than the number you request even when more results are available, so check <c>nextToken</c>
        /// on every response rather than inferring from the number of items returned.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 20)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NameContains. 
        /// <para>
        /// Return only pools whose name contains this substring. Matching is case-sensitive.
        /// Omit to return pools of any name.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string NameContains { get; set; }

        /// <summary>
        /// Checks to see if the NameContains property is set.
        /// </summary>
        internal bool IsSetNameContains() => this.NameContains != null;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// Continues a previous <c>ListCredentialProviderPools</c> call. Set it to the <c>nextToken</c>
        /// the previous response returned, passed back unchanged. Valid only when you received
        /// a <c>nextToken</c>; there is no dedicated error for a token that is invalid or no
        /// longer current, so one is rejected as <c>ValidationException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;
    }
}
