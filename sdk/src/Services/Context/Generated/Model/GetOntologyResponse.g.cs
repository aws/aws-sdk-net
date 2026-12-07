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
    /// This is the response object from the GetOntology operation.
    /// </summary>
    public partial class GetOntologyResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The ARN of the ontology. It has no account for an AWS managed ontology, and includes
        /// the account for a customer-owned one. Use it to address the same ontology again.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// When this version was created. Absent when the stored version carries no creation
        /// time.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DerivationVersion. 
        /// <para>
        /// Identifies the derivation rules that produced this template. Node ID formulas don't
        /// change after a version is published.
        /// </para>
        /// </summary>
        public string DerivationVersion { get; set; }

        /// <summary>
        /// Checks to see if the DerivationVersion property is set.
        /// </summary>
        internal bool IsSetDerivationVersion() => this.DerivationVersion != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The ontology's description. The same for every version. Absent when the ontology has
        /// none.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The ID of the ontology, assigned by AWS Context.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The ontology's current display name. The same for every version. Absent for an AWS
        /// managed ontology, which has no name, and for a customer-owned ontology that was created
        /// without a name and hasn't been named since.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property OntologyInductionId. 
        /// <para>
        /// The induction that made the ontology. Absent for an ontology CreateOntology made.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 180)]
        public string OntologyInductionId { get; set; }

        /// <summary>
        /// Checks to see if the OntologyInductionId property is set.
        /// </summary>
        internal bool IsSetOntologyInductionId() => this.OntologyInductionId != null;

        /// <summary>
        /// Gets and sets the property PublishedAt. 
        /// <para>
        /// Publish time of the DEFAULT version. Absent for non-default versions, and while the
        /// ontology is DRAFT: a DRAFT ontology stays a draft until you publish it in the AWS
        /// Context console.
        /// </para>
        /// </summary>
        public DateTime? PublishedAt { get; set; }

        /// <summary>
        /// Checks to see if the PublishedAt property is set.
        /// </summary>
        internal bool IsSetPublishedAt() => this.PublishedAt.HasValue;

        /// <summary>
        /// Gets and sets the property RevisionId. 
        /// <para>
        /// The revision of the draft. Set only for a DRAFT ontology.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string RevisionId { get; set; }

        /// <summary>
        /// Checks to see if the RevisionId property is set.
        /// </summary>
        internal bool IsSetRevisionId() => this.RevisionId != null;

        /// <summary>
        /// Gets and sets the property Source. 
        /// <para>
        /// The source document of the returned version, or the draft of a <c>DRAFT</c> ontology,
        /// with or without <c>version</c>. Set only when the request set <c>sourceFormat</c>.
        /// Absent otherwise.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 2000000)]
        public string Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;

        /// <summary>
        /// Gets and sets the property SourceFormat. 
        /// <para>
        /// The format of the version's source document. On a <c>DRAFT</c>, <c>TURTLE</c>, the
        /// format of the draft. Set whether or not the request asked for <c>source</c>, and a
        /// <c>source</c> in the response is in this format. On an AWS managed ontology, it names
        /// the format that its template was derived from, but its source is never returned (see
        /// <c>sourceFormat</c> on the request).
        /// </para>
        /// </summary>
        public OntologySourceFormat SourceFormat { get; set; }

        /// <summary>
        /// Checks to see if the SourceFormat property is set.
        /// </summary>
        internal bool IsSetSourceFormat() => this.SourceFormat != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The ontology's status. PUBLISHED for every ontology CreateOntology made. Check it
        /// before using the template: a DRAFT ontology stays a draft until you publish it in
        /// the AWS Context console, and until then its template is the empty template of version
        /// 1.0.0 and GetOntology returns the draft.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public OntologyStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Template. 
        /// <para>
        /// The serialized template JSON for this version (see OntologyTemplate).
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 2000000)]
        public string Template { get; set; }

        /// <summary>
        /// Checks to see if the Template property is set.
        /// </summary>
        internal bool IsSetTemplate() => this.Template != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// When the ontology itself last changed. Equal to the ontology's creation time until
        /// the first update. The top-level <c>createdAt</c> (from the version fields) is the
        /// returned version's creation time, not the ontology's.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ValidationIssues. 
        /// <para>
        /// Non-fatal warnings raised while deriving the returned version. On a DRAFT, the warnings
        /// from deriving the draft.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<OntologyValidationIssue> ValidationIssues { get; set; } = AWSConfigs.InitializeCollections ? new List<OntologyValidationIssue>() : null;

        /// <summary>
        /// Checks to see if the ValidationIssues property is set.
        /// </summary>
        internal bool IsSetValidationIssues() => this.ValidationIssues != null && (this.ValidationIssues.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Version. 
        /// <para>
        /// The version of the ontology, in MAJOR.MINOR.PATCH form, for example <c>1.0.0</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version != null;
    }
}
