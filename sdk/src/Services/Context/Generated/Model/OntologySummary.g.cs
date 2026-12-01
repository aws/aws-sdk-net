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
    /// Identity, status, DEFAULT-version summary and type counts for one ontology, ordered
    /// by ontology ID. Doesn't include the template, which can be up to 2,000,000 characters.
    /// Call GetOntology for one ontology's detail.
    /// </summary>
    public partial class OntologySummary
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The ARN of the ontology. Always present: every listed ontology is customer-owned,
        /// so its ARN includes the account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property DefaultVersion. 
        /// <para>
        /// The current DEFAULT version. While an induced ontology is DRAFT, its version 1.0.0,
        /// which has an empty template and no source until you publish the ontology in the AWS
        /// Context console.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string DefaultVersion { get; set; }

        /// <summary>
        /// Checks to see if the DefaultVersion property is set.
        /// </summary>
        internal bool IsSetDefaultVersion() => this.DefaultVersion != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description. Absent when the ontology has none.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property EdgeTypeCount. 
        /// <para>
        /// Number of edge types in the DEFAULT version's template. Absent for an ontology created
        /// before counts were stored.
        /// </para>
        /// </summary>
        public long? EdgeTypeCount { get; set; }

        /// <summary>
        /// Checks to see if the EdgeTypeCount property is set.
        /// </summary>
        internal bool IsSetEdgeTypeCount() => this.EdgeTypeCount.HasValue;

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
        /// The ontology's current display name. Present on every summary: only customer-owned
        /// ontologies are listed, and each has a name.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property NodeTypeCount. 
        /// <para>
        /// Number of node types in the DEFAULT version's template. Absent for an ontology created
        /// before counts were stored.
        /// </para>
        /// </summary>
        public long? NodeTypeCount { get; set; }

        /// <summary>
        /// Checks to see if the NodeTypeCount property is set.
        /// </summary>
        internal bool IsSetNodeTypeCount() => this.NodeTypeCount.HasValue;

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
        /// When that version was published as the DEFAULT. Absent while the ontology is DRAFT:
        /// a DRAFT ontology stays a draft until you publish it in the AWS Context console.
        /// </para>
        /// </summary>
        public DateTime? PublishedAt { get; set; }

        /// <summary>
        /// Checks to see if the PublishedAt property is set.
        /// </summary>
        internal bool IsSetPublishedAt() => this.PublishedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The ontology's status. PUBLISHED for every ontology CreateOntology made.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public OntologyStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// When the ontology last changed. Equal to its creation time until the first update.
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
