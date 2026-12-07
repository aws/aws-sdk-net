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
    /// An ontology to import into the agent context, and optionally the version of it to
    /// import.
    /// </summary>
    public partial class OntologyReference
    {
        /// <summary>
        /// Gets and sets the property OntologyId. 
        /// <para>
        /// An ontology ID or ARN, in the account that owns the agent context.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string OntologyId { get; set; }

        /// <summary>
        /// Checks to see if the OntologyId property is set.
        /// </summary>
        internal bool IsSetOntologyId() => this.OntologyId != null;

        /// <summary>
        /// Gets and sets the property OntologyVersion. 
        /// <para>
        /// The ontology version to import. If you omit it, the task imports the ontology's default
        /// version at the time the import runs.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string OntologyVersion { get; set; }

        /// <summary>
        /// Checks to see if the OntologyVersion property is set.
        /// </summary>
        internal bool IsSetOntologyVersion() => this.OntologyVersion != null;
    }
}
