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
    /// Container for the parameters to the CreateOntology operation. Creates an ontology
    /// from an OWL ontology document. An ontology defines the types of nodes and edges in
    /// an agent context. Returns the new ontology's ID and ARN.
    /// </summary>
    public partial class CreateOntologyRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// Client idempotency token. A reused token with an identical request returns the existing
        /// ontology with no second write. A reused token with a different request (any member
        /// differs, for example <c>name</c>, <c>description</c>, <c>sourceFormat</c>, or <c>source</c>)
        /// is a ValidationException naming <c>clientToken</c>, never a ConflictException. The
        /// AWS SDKs generate the token automatically. A request that arrives without a token
        /// is a ValidationException.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// Optional description of the ontology. Part of the idempotency comparison on a replay.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// Friendly display name for the ontology (for example, "Sales Org"). AWS Context assigns
        /// the ontology its opaque ID. This name is a non-unique label. You can rename the ontology
        /// in the AWS Context console.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Source. 
        /// <para>
        /// An OWL ontology to derive the template from, in <c>sourceFormat</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Max = 2000000)]
        public string Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;

        /// <summary>
        /// Gets and sets the property SourceFormat. 
        /// <para>
        /// The format of <c>source</c>. The only supported value is <c>TURTLE</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public OntologySourceFormat SourceFormat { get; set; }

        /// <summary>
        /// Checks to see if the SourceFormat property is set.
        /// </summary>
        internal bool IsSetSourceFormat() => this.SourceFormat != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// Tags to add to the ontology when you create it: up to 200 in the request, of which
        /// at most 50 can be user tags. Keys can't start with <c>aws:</c>. To add tags, you also
        /// need <c>context:TagResource</c> permission on the new ontology. If you specify more
        /// than 50 user tags, the request fails with <c>ServiceQuotaExceededException</c>, as
        /// on TagResource. If an AWS Organizations tag policy refuses a tag, the request fails
        /// with <c>ValidationException</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 200)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
