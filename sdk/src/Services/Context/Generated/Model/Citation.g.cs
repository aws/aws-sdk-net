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

namespace Amazon.Context.Model
{
    /// <summary>
    /// Maps a span of the answer to the entities that support it. The span is answer[startIndex:endIndex].
    /// </summary>
    public partial class Citation
    {
        /// <summary>
        /// Gets and sets the property EndIndex. 
        /// <para>
        /// The character offset in <c>answer</c> where the cited span ends (exclusive).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? EndIndex { get; set; }

        /// <summary>
        /// Checks to see if the EndIndex property is set.
        /// </summary>
        internal bool IsSetEndIndex() => this.EndIndex.HasValue;

        /// <summary>
        /// Gets and sets the property References. 
        /// <para>
        /// The entities in retrievedContext that support the span, referenced by identity.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 100)]
        public List<Reference> References { get; set; } = AWSConfigs.InitializeCollections ? new List<Reference>() : null;

        /// <summary>
        /// Checks to see if the References property is set.
        /// </summary>
        internal bool IsSetReferences() => this.References != null && (this.References.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property StartIndex. 
        /// <para>
        /// The character offset in <c>answer</c> where the cited span begins.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? StartIndex { get; set; }

        /// <summary>
        /// Checks to see if the StartIndex property is set.
        /// </summary>
        internal bool IsSetStartIndex() => this.StartIndex.HasValue;
    }
}
