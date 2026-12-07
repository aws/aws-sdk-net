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
    /// Container for the parameters to the DeleteOntology operation. Deletes an ontology
    /// that you own and all of its versions. You can't delete an AWS managed ontology. While
    /// an agent context maps the ontology, the request fails with <c>ConflictException</c>.
    /// Remove the ontology from the agent context's connection mappings with UpdateAgentContext
    /// first. If an agent context mapped the ontology in the last 5 minutes, the request
    /// also fails with <c>ConflictException</c>, and you can retry later. A <c>DRAFT</c>
    /// ontology that an induction created is deleted together with its induction. Deleting
    /// an ontology that is already deleted succeeds. AWS Context never reuses the ID of a
    /// deleted ontology.
    /// </summary>
    public partial class DeleteOntologyRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property OntologyId. 
        /// <para>
        /// The ontology to delete, by its ID or ARN. ListOntologies and GetOntology return its
        /// ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string OntologyId { get; set; }

        /// <summary>
        /// Checks to see if the OntologyId property is set.
        /// </summary>
        internal bool IsSetOntologyId() => this.OntologyId != null;
    }
}
