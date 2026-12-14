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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// This is the response object from the GetCodeIssueArtifact operation.
    /// </summary>
    public partial class GetCodeIssueArtifactResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ArtifactId. 
        /// <para>
        /// The identifier of the artifact.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string ArtifactId { get; set; }

        /// <summary>
        /// Checks to see if the ArtifactId property is set.
        /// </summary>
        internal bool IsSetArtifactId() => this.ArtifactId != null;

        /// <summary>
        /// Gets and sets the property ArtifactType. 
        /// <para>
        /// The artifact Type.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public IssueArtifactType ArtifactType { get; set; }

        /// <summary>
        /// Checks to see if the ArtifactType property is set.
        /// </summary>
        internal bool IsSetArtifactType() => this.ArtifactType != null;

        /// <summary>
        /// Gets and sets the property Body. 
        /// <para>
        /// The projected body of an artifact. The active member is selected by the artifact's
        /// artifactType, and for a type that carries more than one payload kind by the stored
        /// content's own discriminator; <c>raw</c> carries content for types with no defined
        /// shape yet and for content that did not match its shape.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public IssueArtifactBody Body { get; set; }

        /// <summary>
        /// Checks to see if the Body property is set.
        /// </summary>
        internal bool IsSetBody() => this.Body != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The timestamp when the resource was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property MediaType. 
        /// <para>
        /// The media Type.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 255)]
        public string MediaType { get; set; }

        /// <summary>
        /// Checks to see if the MediaType property is set.
        /// </summary>
        internal bool IsSetMediaType() => this.MediaType != null;

        /// <summary>
        /// Gets and sets the property Metadata. 
        /// <para>
        /// The metadata.
        /// </para>
        /// </summary>
        public Amazon.Runtime.Documents.Document Metadata { get; set; }

        /// <summary>
        /// Checks to see if the Metadata property is set.
        /// </summary>
        internal bool IsSetMetadata() => !this.Metadata.IsNull();

        /// <summary>
        /// Gets and sets the property Producer. 
        /// <para>
        /// The producer.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public IssueArtifactProducerSummary Producer { get; set; }

        /// <summary>
        /// Checks to see if the Producer property is set.
        /// </summary>
        internal bool IsSetProducer() => this.Producer != null;
    }
}
