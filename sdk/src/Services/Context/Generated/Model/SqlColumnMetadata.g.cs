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
    /// A result column.
    /// </summary>
    public partial class SqlColumnMetadata
    {
        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The column name or alias as the engine reports it. Not unique: <c>SELECT a.id, b.id</c>
        /// returns two <c>id</c> columns.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Max = 1024)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Nullable. 
        /// <para>
        /// Specifies whether the column can hold NULL.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? Nullable { get; set; }

        /// <summary>
        /// Checks to see if the Nullable property is set.
        /// </summary>
        internal bool IsSetNullable() => this.Nullable.HasValue;

        /// <summary>
        /// Gets and sets the property Precision. 
        /// <para>
        /// DECIMAL: total digits. TIME and TIMESTAMP: fractional-second digits.
        /// </para>
        /// </summary>
        public int? Precision { get; set; }

        /// <summary>
        /// Checks to see if the Precision property is set.
        /// </summary>
        internal bool IsSetPrecision() => this.Precision.HasValue;

        /// <summary>
        /// Gets and sets the property Scale. 
        /// <para>
        /// DECIMAL: digits after the decimal point.
        /// </para>
        /// </summary>
        public int? Scale { get; set; }

        /// <summary>
        /// Checks to see if the Scale property is set.
        /// </summary>
        internal bool IsSetScale() => this.Scale.HasValue;

        /// <summary>
        /// Gets and sets the property TimeZone. 
        /// <para>
        /// TIMESTAMP only: set when the engine stores an instant, for example <c>UTC</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 64)]
        public string TimeZone { get; set; }

        /// <summary>
        /// Checks to see if the TimeZone property is set.
        /// </summary>
        internal bool IsSetTimeZone() => this.TimeZone != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The column's portable SQL type. It fixes which <c>SqlValue</c> member the column's
        /// values use.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SqlType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property TypeName. 
        /// <para>
        /// The engine's own type, for example <c>Timestamp(MICROSECOND, UTC)</c> or <c>Decimal(12,
        /// 2, 128)</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Max = 1024)]
        public string TypeName { get; set; }

        /// <summary>
        /// Checks to see if the TypeName property is set.
        /// </summary>
        internal bool IsSetTypeName() => this.TypeName != null;
    }
}
