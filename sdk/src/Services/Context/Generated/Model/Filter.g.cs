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
    /// A filter that selects documents in a connection mapping. All members are optional,
    /// and a document must match every condition in the filter. When a mapping has more than
    /// one filter, a document that matches any of them is selected. <c>updatedAfter</c>,
    /// <c>includeTags</c>, and <c>excludeTags</c> apply to all connection types. <c>createdAfter</c>
    /// applies only to <c>BEDROCK_KNOWLEDGE_BASE</c> connections; for other connection types
    /// it doesn't exclude any document. <c>fileType</c> and <c>maxDocumentSizeBytes</c> apply
    /// only to <c>BEDROCK_KNOWLEDGE_BASE</c> connections, and specifying either for another
    /// connection type fails with <c>ValidationException</c>. You can't specify both <c>includeTags</c>
    /// and <c>excludeTags</c> in one filter.
    /// </summary>
    public partial class Filter
    {
        /// <summary>
        /// Gets and sets the property CreatedAfter. 
        /// <para>
        /// Documents created after this time match. Applies only to <c>BEDROCK_KNOWLEDGE_BASE</c>
        /// connections. For other connection types, it doesn't exclude any document.
        /// </para>
        /// </summary>
        public DateTime? CreatedAfter { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAfter property is set.
        /// </summary>
        internal bool IsSetCreatedAfter() => this.CreatedAfter.HasValue;

        /// <summary>
        /// Gets and sets the property ExcludeTags. 
        /// <para>
        /// The tags to exclude: 1–25 strings, each 1–256 characters. Applies to all connection
        /// types. You can't specify both <c>excludeTags</c> and <c>includeTags</c> in one filter.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 25)]
        public List<string> ExcludeTags { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ExcludeTags property is set.
        /// </summary>
        internal bool IsSetExcludeTags() => this.ExcludeTags != null && (this.ExcludeTags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property FileType. 
        /// <para>
        /// The file type to match, for example PDF or DOCX. Applies only to BEDROCK_KNOWLEDGE_BASE
        /// connections.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string FileType { get; set; }

        /// <summary>
        /// Checks to see if the FileType property is set.
        /// </summary>
        internal bool IsSetFileType() => this.FileType != null;

        /// <summary>
        /// Gets and sets the property IncludeTags. 
        /// <para>
        /// The tags to include: 1–25 strings, each 1–256 characters. Applies to all connection
        /// types. You can't specify both <c>includeTags</c> and <c>excludeTags</c> in one filter.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 25)]
        public List<string> IncludeTags { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the IncludeTags property is set.
        /// </summary>
        internal bool IsSetIncludeTags() => this.IncludeTags != null && (this.IncludeTags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MaxDocumentSizeBytes. 
        /// <para>
        /// The maximum document size, in bytes. Applies only to BEDROCK_KNOWLEDGE_BASE connections.
        /// Documents larger than this are filtered out. If you omit it, there is no size limit.
        /// Range: 1 to 52,428,800 bytes (50 MiB).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 52428800)]
        public long? MaxDocumentSizeBytes { get; set; }

        /// <summary>
        /// Checks to see if the MaxDocumentSizeBytes property is set.
        /// </summary>
        internal bool IsSetMaxDocumentSizeBytes() => this.MaxDocumentSizeBytes.HasValue;

        /// <summary>
        /// Gets and sets the property UpdatedAfter. 
        /// <para>
        /// Documents updated after this time match. Applies to all connection types.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAfter { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAfter property is set.
        /// </summary>
        internal bool IsSetUpdatedAfter() => this.UpdatedAfter.HasValue;
    }
}
