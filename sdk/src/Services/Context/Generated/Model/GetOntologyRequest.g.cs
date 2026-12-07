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
    /// Container for the parameters to the GetOntology operation. Returns an ontology's status
    /// and one of its versions.
    /// </summary>
    public partial class GetOntologyRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property OntologyId. 
        /// <para>
        /// The ontology to return, by its ID or ARN (see <c>OntologyIdentifier</c>).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string OntologyId { get; set; }

        /// <summary>
        /// Checks to see if the OntologyId property is set.
        /// </summary>
        internal bool IsSetOntologyId() => this.OntologyId != null;

        /// <summary>
        /// Gets and sets the property SourceFormat. 
        /// <para>
        /// Return the version's source document in <c>source</c>, in this format, in place of
        /// the template. The response then has no <c>template</c>. The format must be the version's
        /// <c>sourceFormat</c>. On a <c>DRAFT</c> ontology, GetOntology returns the draft, with
        /// or without <c>version</c> (its only version is 1.0.0). If the ontology is AWS managed,
        /// whose source is never returned, or the version has no source document, the request
        /// fails with <c>ValidationException</c>. If you omit it, the response has the template
        /// and no source.
        /// </para>
        /// </summary>
        public OntologySourceFormat SourceFormat { get; set; }

        /// <summary>
        /// Checks to see if the SourceFormat property is set.
        /// </summary>
        internal bool IsSetSourceFormat() => this.SourceFormat != null;

        /// <summary>
        /// Gets and sets the property Version. 
        /// <para>
        /// The version to return, in MAJOR.MINOR.PATCH form, for example <c>1.0.0</c>. If you
        /// omit it, GetOntology returns the current default version.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version != null;
    }
}
