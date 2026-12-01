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
    /// One value. Exactly one member is set, and the column's <c>type</c> determines which
    /// member.
    /// </summary>
    public partial class SqlValue
    {
        /// <summary>
        /// Gets and sets the property BlobValue. 
        /// <para>
        /// A VARBINARY column value, as binary data.
        /// </para>
        /// </summary>
        public MemoryStream BlobValue { get; set; }

        /// <summary>
        /// Checks to see if the BlobValue property is set.
        /// </summary>
        internal bool IsSetBlobValue() => this.BlobValue != null;

        /// <summary>
        /// Gets and sets the property BooleanValue. 
        /// <para>
        /// A BOOLEAN column value.
        /// </para>
        /// </summary>
        public bool? BooleanValue { get; set; }

        /// <summary>
        /// Checks to see if the BooleanValue property is set.
        /// </summary>
        internal bool IsSetBooleanValue() => this.BooleanValue.HasValue;

        /// <summary>
        /// Gets and sets the property DoubleValue. 
        /// <para>
        /// REAL and DOUBLE, except NaN and infinities, which are <c>stringValue</c> (<c>NaN</c>,
        /// <c>Infinity</c>, <c>-Infinity</c>).
        /// </para>
        /// </summary>
        public double? DoubleValue { get; set; }

        /// <summary>
        /// Checks to see if the DoubleValue property is set.
        /// </summary>
        internal bool IsSetDoubleValue() => this.DoubleValue.HasValue;

        /// <summary>
        /// Gets and sets the property JsonValue. 
        /// <para>
        /// An ARRAY, STRUCT, or MAP column value, as JSON text: an array, an object, and an array
        /// of <c>{"key": ..., "value": ...}</c> entries. Nested values follow the same rules,
        /// with NULL as <c>null</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string JsonValue { get; set; }

        /// <summary>
        /// Checks to see if the JsonValue property is set.
        /// </summary>
        internal bool IsSetJsonValue() => this.JsonValue != null;

        /// <summary>
        /// Gets and sets the property LongValue. 
        /// <para>
        /// A TINYINT, SMALLINT, INTEGER, or BIGINT column value.
        /// </para>
        /// </summary>
        public long? LongValue { get; set; }

        /// <summary>
        /// Checks to see if the LongValue property is set.
        /// </summary>
        internal bool IsSetLongValue() => this.LongValue.HasValue;

        /// <summary>
        /// Gets and sets the property NullValue. 
        /// <para>
        /// Specifies whether the value is a SQL NULL. Always <c>true</c> when present.
        /// </para>
        /// </summary>
        public bool? NullValue { get; set; }

        /// <summary>
        /// Checks to see if the NullValue property is set.
        /// </summary>
        internal bool IsSetNullValue() => this.NullValue.HasValue;

        /// <summary>
        /// Gets and sets the property StringValue. 
        /// <para>
        /// VARCHAR, and the types whose exact form is text: DECIMAL and unsigned 64-bit integers
        /// in plain notation, DATE (<c>yyyy-MM-dd</c>), TIME and TIMESTAMP (ISO-8601 at the column's
        /// precision; <c>Z</c> when <c>timeZone</c> is set), and INTERVAL (ISO-8601 duration).
        /// An UNKNOWN column's values are NULL. A non-null value of a type the service cannot
        /// return fails the request with ValidationException (cast the column to VARCHAR).
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string StringValue { get; set; }

        /// <summary>
        /// Checks to see if the StringValue property is set.
        /// </summary>
        internal bool IsSetStringValue() => this.StringValue != null;
    }
}
