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
    /// One reason an uploaded ontology was rejected, or a non-fatal warning about a construct
    /// that could not be fully represented in the derived template, also in the draft of
    /// an induced ontology.
    /// </summary>
    public partial class OntologyValidationIssue
    {
        /// <summary>
        /// Gets and sets the property Code. 
        /// <para>
        /// A code that identifies the issue, such as <c>RDF_PARSE_ERROR</c> or <c>UNMAPPABLE_CLASS</c>.
        /// New codes can be added, so handle a code that you don't recognize.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Code { get; set; }

        /// <summary>
        /// Checks to see if the Code property is set.
        /// </summary>
        internal bool IsSetCode() => this.Code != null;

        /// <summary>
        /// Gets and sets the property Line. 
        /// <para>
        /// 1-based line in the uploaded source, when the failure is attributable to a specific
        /// triple.
        /// </para>
        /// </summary>
        public int? Line { get; set; }

        /// <summary>
        /// Checks to see if the Line property is set.
        /// </summary>
        internal bool IsSetLine() => this.Line.HasValue;

        /// <summary>
        /// Gets and sets the property Message. 
        /// <para>
        /// A human-readable description of the issue.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public string Message { get; set; }

        /// <summary>
        /// Checks to see if the Message property is set.
        /// </summary>
        internal bool IsSetMessage() => this.Message != null;

        /// <summary>
        /// Gets and sets the property Subject. 
        /// <para>
        /// What the issue is about, when attributable. From an ontology operation, such as GetOntology:
        /// the offending subject/predicate IRI. In the draft of an induced ontology, the IRI
        /// of a term.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string Subject { get; set; }

        /// <summary>
        /// Checks to see if the Subject property is set.
        /// </summary>
        internal bool IsSetSubject() => this.Subject != null;
    }
}
