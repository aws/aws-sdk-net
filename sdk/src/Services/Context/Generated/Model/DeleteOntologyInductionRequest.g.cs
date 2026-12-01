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
    /// Container for the parameters to the DeleteOntologyInduction operation. Deletes an
    /// ontology induction. You can delete a <c>FAILED</c> or <c>CANCELLED</c> induction,
    /// or one whose ontology is <c>PUBLISHED</c> or was deleted after it was published. While
    /// the induction is <c>INDUCING</c>, or while its ontology is still a <c>DRAFT</c>, the
    /// request fails with <c>ConflictException</c>. To stop a running induction, call CancelOntologyInduction
    /// first. To delete a draft ontology and its induction together, call DeleteOntology.
    /// Deleting an induction doesn't change its published ontology.
    /// </summary>
    public partial class DeleteOntologyInductionRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property OntologyInductionId. 
        /// <para>
        /// The ID or Amazon Resource Name (ARN) of the ontology induction to delete.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string OntologyInductionId { get; set; }

        /// <summary>
        /// Checks to see if the OntologyInductionId property is set.
        /// </summary>
        internal bool IsSetOntologyInductionId() => this.OntologyInductionId != null;
    }
}
