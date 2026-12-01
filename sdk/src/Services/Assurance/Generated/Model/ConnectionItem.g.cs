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
    /// An item that a connection can access, such as a folder or a file.
    /// </summary>
    public partial class ConnectionItem
    {
        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The identifier of the item. To list the contents of the item, pass this value as <c>parentId</c>.
        /// This doesn't apply to a <c>FILE</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 2048)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Kind. 
        /// <para>
        /// The type of item. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>FILE</c> – A document that you can link as evidence.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FOLDER</c> – A folder that contains other items.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>LIBRARY</c> – A SharePoint document library.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>REPOSITORY</c> – A GitHub repository.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SITE</c> – A SharePoint site.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ConnectionItemKind Kind { get; set; }

        /// <summary>
        /// Checks to see if the Kind property is set.
        /// </summary>
        internal bool IsSetKind() => this.Kind != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The display name of the item.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 400)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property SizeBytes. 
        /// <para>
        /// The size of the item in bytes. This field is present for a <c>FILE</c>.
        /// </para>
        /// </summary>
        public long? SizeBytes { get; set; }

        /// <summary>
        /// Checks to see if the SizeBytes property is set.
        /// </summary>
        internal bool IsSetSizeBytes() => this.SizeBytes.HasValue;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The time when the provider last recorded a change to the item. This field is present
        /// for a <c>FILE</c>.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Url. 
        /// <para>
        /// The URL of the item. This field is present for a <c>FILE</c>. To add the file as evidence,
        /// pass this value as <c>reference</c> to <c>PutEvidence</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 2048)]
        public string Url { get; set; }

        /// <summary>
        /// Checks to see if the Url property is set.
        /// </summary>
        internal bool IsSetUrl() => this.Url != null;
    }
}
