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
    /// This is the response object from the GetOntologyInduction operation.
    /// </summary>
    public partial class GetOntologyInductionResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the ontology induction.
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
        /// The date and time when the ontology induction was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Failure. 
        /// <para>
        /// Why the induction is FAILED. Absent in every other status.
        /// </para>
        /// </summary>
        public OntologyInductionFailure Failure { get; set; }

        /// <summary>
        /// Checks to see if the Failure property is set.
        /// </summary>
        internal bool IsSetFailure() => this.Failure != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The ID of the induction, assigned by AWS Context.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property InputConfig. 
        /// <para>
        /// What the induction was started from, without the document content.
        /// </para>
        /// </summary>
        public OntologyInductionInputConfigSummary InputConfig { get; set; }

        /// <summary>
        /// Checks to see if the InputConfig property is set.
        /// </summary>
        internal bool IsSetInputConfig() => this.InputConfig != null;

        /// <summary>
        /// Gets and sets the property OntologyArn. 
        /// <para>
        /// The ARN of <c>ontologyId</c>. Present when it is.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1011)]
        public string OntologyArn { get; set; }

        /// <summary>
        /// Checks to see if the OntologyArn property is set.
        /// </summary>
        internal bool IsSetOntologyArn() => this.OntologyArn != null;

        /// <summary>
        /// Gets and sets the property OntologyDescription. 
        /// <para>
        /// The description the induction's ontology gets (<c>ontologyDescription</c>). Absent
        /// when there is none.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string OntologyDescription { get; set; }

        /// <summary>
        /// Checks to see if the OntologyDescription property is set.
        /// </summary>
        internal bool IsSetOntologyDescription() => this.OntologyDescription != null;

        /// <summary>
        /// Gets and sets the property OntologyId. 
        /// <para>
        /// The ontology the induction created. Present exactly when the status is DRAFT: the
        /// ontology is created as DRAFT, in the same step that makes the induction DRAFT. Absent
        /// while INDUCING, and on a FAILED or CANCELLED induction, which never has an ontology.
        /// Returned even after the ontology is deleted.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 180)]
        public string OntologyId { get; set; }

        /// <summary>
        /// Checks to see if the OntologyId property is set.
        /// </summary>
        internal bool IsSetOntologyId() => this.OntologyId != null;

        /// <summary>
        /// Gets and sets the property OntologyName. 
        /// <para>
        /// The name the induction's ontology gets, as StartOntologyInduction took it (<c>ontologyName</c>).
        /// Once the ontology exists, its current name is GetOntology's.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string OntologyName { get; set; }

        /// <summary>
        /// Checks to see if the OntologyName property is set.
        /// </summary>
        internal bool IsSetOntologyName() => this.OntologyName != null;

        /// <summary>
        /// Gets and sets the property Prompt. 
        /// <para>
        /// The prompt that the induction was started with. Absent if the induction was started
        /// without a prompt.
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
        /// The seed ontology the induction started from. Absent when started without a seed.
        /// Returned in every status.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 180)]
        public string SeedOntologyId { get; set; }

        /// <summary>
        /// Checks to see if the SeedOntologyId property is set.
        /// </summary>
        internal bool IsSetSeedOntologyId() => this.SeedOntologyId != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the ontology induction: <c>INDUCING</c> while it runs, then <c>DRAFT</c>
        /// once it has created a draft ontology, or <c>FAILED</c>. An induction that CancelOntologyInduction
        /// stops is <c>CANCELLED</c>. <c>DRAFT</c>, <c>FAILED</c>, and <c>CANCELLED</c> are final.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public OntologyInductionStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time when the ontology induction was last updated. Set when the induction
        /// is created, and updated on every change, such as a change of status.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
