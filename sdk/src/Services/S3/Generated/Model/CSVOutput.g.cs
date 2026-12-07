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

namespace Amazon.S3.Model
{
    /// <summary>
    /// Describes how uncompressed comma-separated values (CSV)-formatted results are formatted.
    /// </summary>
    public partial class CSVOutput
    {
        /// <summary>
        /// Gets and sets the property FieldDelimiter. 
        /// <para>
        /// The value used to separate individual fields in a record. You can specify an arbitrary
        /// delimiter.
        /// </para>
        /// </summary>
        public string FieldDelimiter { get; set; }

        /// <summary>
        /// Checks to see if the FieldDelimiter property is set.
        /// </summary>
        internal bool IsSetFieldDelimiter() => this.FieldDelimiter != null;

        /// <summary>
        /// Gets and sets the property QuoteCharacter. 
        /// <para>
        /// A single character used for escaping when the field delimiter is part of the value.
        /// For example, if the value is <c>a, b</c>, Amazon S3 wraps this field value in quotation
        /// marks, as follows: <c>" a , b "</c>.
        /// </para>
        /// </summary>
        public string QuoteCharacter { get; set; }

        /// <summary>
        /// Checks to see if the QuoteCharacter property is set.
        /// </summary>
        internal bool IsSetQuoteCharacter() => this.QuoteCharacter != null;

        /// <summary>
        /// Gets and sets the property QuoteEscapeCharacter. 
        /// <para>
        /// The single character used for escaping the quote character inside an already escaped
        /// value.
        /// </para>
        /// </summary>
        public string QuoteEscapeCharacter { get; set; }

        /// <summary>
        /// Checks to see if the QuoteEscapeCharacter property is set.
        /// </summary>
        internal bool IsSetQuoteEscapeCharacter() => this.QuoteEscapeCharacter != null;

        /// <summary>
        /// Gets and sets the property QuoteFields. 
        /// <para>
        /// Indicates whether to use quotation marks around output fields. 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ALWAYS</c>: Always use quotation marks for output fields.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ASNEEDED</c>: Use quotation marks for output fields when needed.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public QuoteFields QuoteFields { get; set; }

        /// <summary>
        /// Checks to see if the QuoteFields property is set.
        /// </summary>
        internal bool IsSetQuoteFields() => this.QuoteFields != null;

        /// <summary>
        /// Gets and sets the property RecordDelimiter. 
        /// <para>
        /// A single character used to separate individual records in the output. Instead of the
        /// default value, you can specify an arbitrary delimiter.
        /// </para>
        /// </summary>
        public string RecordDelimiter { get; set; }

        /// <summary>
        /// Checks to see if the RecordDelimiter property is set.
        /// </summary>
        internal bool IsSetRecordDelimiter() => this.RecordDelimiter != null;
    }
}
