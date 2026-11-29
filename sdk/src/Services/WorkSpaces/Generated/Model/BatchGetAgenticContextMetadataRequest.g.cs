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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Container for the parameters to the BatchGetAgenticContextMetadata operation. Describes
    /// the specified agentic contexts, without their bodies. To get the body of a context,
    /// call <c>GetAgenticContext</c>. If you don't have permission to describe any one of
    /// the specified contexts, the operation returns <c>AccessDeniedException</c> and no
    /// results.
    /// </summary>
    public partial class BatchGetAgenticContextMetadataRequest : AmazonWorkSpacesRequest
    {
        /// <summary>
        /// Gets and sets the property AgenticContextIds. 
        /// <para>
        /// The identifiers of the contexts to describe. If you specify an identifier more than
        /// once, the response includes it only once.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 100)]
        public List<string> AgenticContextIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AgenticContextIds property is set.
        /// </summary>
        internal bool IsSetAgenticContextIds() => this.AgenticContextIds != null && (this.AgenticContextIds.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
