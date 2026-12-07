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
    /// Container for the parameters to the StartOntologyInduction operation. Starts an ontology
    /// induction, which induces a draft ontology from the documents that you provide. The
    /// induction runs asynchronously. To get its status, call GetOntologyInduction. When
    /// the induction's status is <c>DRAFT</c>, AWS Context has created the ontology as a
    /// <c>DRAFT</c>: GetOntologyInduction returns the ontology's ID, and GetOntology returns
    /// the draft. To publish the draft, use the AWS Context console. Because AWS Context
    /// creates the ontology on your behalf, you need <c>context:CreateOntology</c> permission
    /// in addition to <c>context:StartOntologyInduction</c>. If you specify tags, you also
    /// need <c>context:TagResource</c> permission.
    /// </summary>
    public partial class StartOntologyInductionRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to make the request idempotent.
        /// A retry of the same request with the same token returns the induction that the first
        /// request created, and the same token used with a different request returns a <c>ValidationException</c>.
        /// If that induction, or the ontology it created, was deleted since, a retry with the
        /// token fails with <c>ConflictException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property InputConfig. 
        /// <para>
        /// The input to induce the ontology from. Set exactly one member.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public OntologyInductionInputConfig InputConfig { get; set; }

        /// <summary>
        /// Checks to see if the InputConfig property is set.
        /// </summary>
        internal bool IsSetInputConfig() => this.InputConfig != null;

        /// <summary>
        /// Gets and sets the property OntologyDescription. 
        /// <para>
        /// Optional. The new ontology's description. An empty string is the same as none.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string OntologyDescription { get; set; }

        /// <summary>
        /// Checks to see if the OntologyDescription property is set.
        /// </summary>
        internal bool IsSetOntologyDescription() => this.OntologyDescription != null;

        /// <summary>
        /// Gets and sets the property OntologyName. 
        /// <para>
        /// The new ontology's display name.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string OntologyName { get; set; }

        /// <summary>
        /// Checks to see if the OntologyName property is set.
        /// </summary>
        internal bool IsSetOntologyName() => this.OntologyName != null;

        /// <summary>
        /// Gets and sets the property OntologyTags. 
        /// <para>
        /// Tags to add to the ontology the induction creates at DRAFT, with the same limits and
        /// rules as <c>tags</c>. They are checked here, and supplying them also requires <c>context:TagResource</c>
        /// on the new ontology. These tags go on the ontology only. <c>tags</c> go on the induction.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 200)]
        public Dictionary<string, string> OntologyTags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the OntologyTags property is set.
        /// </summary>
        internal bool IsSetOntologyTags() => this.OntologyTags != null && (this.OntologyTags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Prompt. 
        /// <para>
        /// Optional. Instructions for the induction.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 8000)]
        public string Prompt { get; set; }

        /// <summary>
        /// Checks to see if the Prompt property is set.
        /// </summary>
        internal bool IsSetPrompt() => this.Prompt != null;

        /// <summary>
        /// Gets and sets the property SeedOntologyId. 
        /// <para>
        /// Optional. An existing ontology to start from, by ID or ARN. If you omit it, AWS Context
        /// induces the ontology from the documents alone. The seed must be an ontology that you
        /// own, it must be <c>PUBLISHED</c>, and its current version must be derived from a Turtle
        /// source document. You also need <c>context:GetOntology</c> permission on the seed.
        /// If the seed doesn't exist, the request fails with <c>ResourceNotFoundException</c>.
        /// If it can't be used, the request fails with <c>ValidationException</c>. If the seed's
        /// source document is deleted while the induction runs, is larger than 400,000 bytes,
        /// or doesn't parse, the induction fails with <c>SEED_INVALID</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 180)]
        public string SeedOntologyId { get; set; }

        /// <summary>
        /// Checks to see if the SeedOntologyId property is set.
        /// </summary>
        internal bool IsSetSeedOntologyId() => this.SeedOntologyId != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// Tags to add to the induction when you create it: up to 200 in the request, of which
        /// at most 50 can be user tags. Keys can't start with <c>aws:</c>. To add tags, you also
        /// need <c>context:TagResource</c> permission on the new induction. If you specify more
        /// than 50 user tags, the request fails with <c>ServiceQuotaExceededException</c>, as
        /// on TagResource. If an AWS Organizations tag policy refuses a tag, the request fails
        /// with <c>ValidationException</c>. These tags go on the induction only. <c>ontologyTags</c>
        /// go on the ontology.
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
