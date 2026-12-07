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
    /// One input document, uploaded in the request. The documents are the material that the
    /// ontology is induced from, not an ontology, so they don't use OntologySourceFormat.
    /// Only the seed and the induced result are Turtle.
    /// </summary>
    public partial class OntologyInductionDocument
    {
        /// <summary>
        /// Gets and sets the property Content. 
        /// <para>
        /// The content of the document, of the type that <c>contentType</c> specifies. Each document
        /// can be up to 10,485,760 bytes (10 MiB), and all the documents in the request together
        /// up to 10 MiB.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 10485760)]
        public MemoryStream Content { get; set; }

        /// <summary>
        /// Checks to see if the Content property is set.
        /// </summary>
        internal bool IsSetContent() => this.Content != null;

        /// <summary>
        /// Gets and sets the property ContentType. 
        /// <para>
        /// The document's type. Its bytes must be a real document of this type. Otherwise the
        /// request fails with ValidationException.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public OntologyInductionDocumentContentType ContentType { get; set; }

        /// <summary>
        /// Checks to see if the ContentType property is set.
        /// </summary>
        internal bool IsSetContentType() => this.ContentType != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the document. Each document in the request needs its own name, and the
        /// name only labels the document, whose type <c>contentType</c> sets.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 255)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;
    }
}
