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
    /// Container for the parameters to the ListCredentialProviders operation. Lists the CredentialProviders
    /// in a pool, optionally filtered by name substring and provider type. Each entry is
    /// a summary that omits the provider's type-specific configuration; call <c>GetCredentialProvider</c>
    /// for a single provider's full detail. <para> Results are returned in no particular
    /// order, and the order may change between calls. Do not rely on it. </para>
    /// </summary>
    public partial class ListCredentialProvidersRequest : AmazonCredentialBrokerControlRequest
    {
        /// <summary>
        /// Gets and sets the property CredentialProviderPoolIdentifier. 
        /// <para>
        /// Parent pool identifier. Accepts an ARN or service-generated ID.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string CredentialProviderPoolIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderPoolIdentifier property is set.
        /// </summary>
        internal bool IsSetCredentialProviderPoolIdentifier() => this.CredentialProviderPoolIdentifier != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of providers to return in one page. The service might return fewer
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
        /// Return only providers whose name contains this substring. Matching is case-sensitive.
        /// Omit to return providers of any name.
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
        /// Continues a previous <c>ListCredentialProviders</c> call. Set it to the <c>nextToken</c>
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

        /// <summary>
        /// Gets and sets the property ProviderTypes. 
        /// <para>
        /// Provider types to include. When omitted, all provider types are returned.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 10)]
        public List<string> ProviderTypes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ProviderTypes property is set.
        /// </summary>
        internal bool IsSetProviderTypes() => this.ProviderTypes != null && (this.ProviderTypes.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
