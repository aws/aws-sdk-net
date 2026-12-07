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
    /// What a task does and what it reads: exactly one member, which sets the task's type.
    /// </summary>
    public partial class TaskInputConfiguration
    {
        /// <summary>
        /// Gets and sets the property ImportDataDictionary. 
        /// <para>
        /// Imports a data dictionary into the agent context from documents of type <c>CSV</c>,
        /// <c>JSON</c>, <c>YAML</c>, or <c>MARKDOWN</c>. The task's type is <c>IMPORT_DATA_DICTIONARY</c>.
        /// </para>
        /// </summary>
        public ImportDataDictionaryTaskConfiguration ImportDataDictionary { get; set; }

        /// <summary>
        /// Checks to see if the ImportDataDictionary property is set.
        /// </summary>
        internal bool IsSetImportDataDictionary() => this.ImportDataDictionary != null;

        /// <summary>
        /// Gets and sets the property ImportOntology. 
        /// <para>
        /// Imports one or more ontologies into the agent context. The task's type is <c>IMPORT_ONTOLOGY</c>.
        /// </para>
        /// </summary>
        public ImportOntologyTaskConfiguration ImportOntology { get; set; }

        /// <summary>
        /// Checks to see if the ImportOntology property is set.
        /// </summary>
        internal bool IsSetImportOntology() => this.ImportOntology != null;

        /// <summary>
        /// Gets and sets the property ImportVerifiedQueries. 
        /// <para>
        /// Imports verified queries into the agent context from documents of type <c>SQL</c>,
        /// <c>CSV</c>, <c>JSON</c>, or <c>TXT</c>. The task's type is <c>IMPORT_VERIFIED_QUERIES</c>.
        /// </para>
        /// </summary>
        public ImportVerifiedQueriesTaskConfiguration ImportVerifiedQueries { get; set; }

        /// <summary>
        /// Checks to see if the ImportVerifiedQueries property is set.
        /// </summary>
        internal bool IsSetImportVerifiedQueries() => this.ImportVerifiedQueries != null;
    }
}
