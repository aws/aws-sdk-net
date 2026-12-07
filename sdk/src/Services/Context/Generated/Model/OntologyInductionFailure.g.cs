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
    /// Details of why an ontology induction is <c>FAILED</c>. Use <c>code</c> to decide how
    /// to respond. <c>message</c> is a human-readable description that you shouldn't parse.
    /// Both members are always present together.
    /// </summary>
    public partial class OntologyInductionFailure
    {
        /// <summary>
        /// Gets and sets the property Code. 
        /// <para>
        /// A code that identifies why the induction failed. Codes include the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>INPUT_UNREADABLE</c> - AWS Context couldn't read an uploaded document.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TOO_MANY_DOCUMENTS</c> - The request has more documents than one induction accepts.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SEED_INVALID</c> - The seed ontology's source document was deleted, is larger
        /// than 400,000 bytes, or doesn't parse.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FRAGMENT_EMPTY</c> - The induction found nothing to induce in the documents, and
        /// there is no seed to start from.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FRAGMENT_FAILED</c> - Inducing from a document failed after retries.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DOCUMENT_FILTERED</c> - The model that drafts the ontology refused to process
        /// a document.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MERGE_FAILED</c> - Merging the results from the documents failed after retries.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INDUCED_TOO_LARGE</c> - The draft is larger than the maximum size of an ontology.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DRAFT_WRITE_FAILED</c> - AWS Context couldn't save the draft.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TIMED_OUT</c> - The induction didn't finish within its time limit.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>RUN_STOPPED</c> - The run stopped before it finished.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// If AWS Context rejects the induced draft, <c>code</c> is the code that CreateOntology
        /// reports for the same problem (see <c>OntologyIssueCode</c>), for example <c>RDF_PARSE_ERROR</c>
        /// or <c>NO_CLASSES</c>.
        /// </para>
        ///  
        /// <para>
        /// For <c>INPUT_UNREADABLE</c>, <c>TOO_MANY_DOCUMENTS</c>, <c>SEED_INVALID</c>, <c>FRAGMENT_EMPTY</c>,
        /// <c>DOCUMENT_FILTERED</c>, and <c>INDUCED_TOO_LARGE</c>, fix the input, and then start
        /// a new induction. For the other codes, start a new induction with the same input. New
        /// codes can be added, so handle a code that you don't recognize. Use <c>code</c>, not
        /// <c>message</c>, to decide how to respond.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Code { get; set; }

        /// <summary>
        /// Checks to see if the Code property is set.
        /// </summary>
        internal bool IsSetCode() => this.Code != null;

        /// <summary>
        /// Gets and sets the property Message. 
        /// <para>
        /// A human-readable description of why the induction failed. Use <c>code</c>, not <c>message</c>,
        /// to decide how to respond.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 1024)]
        public string Message { get; set; }

        /// <summary>
        /// Checks to see if the Message property is set.
        /// </summary>
        internal bool IsSetMessage() => this.Message != null;
    }
}
