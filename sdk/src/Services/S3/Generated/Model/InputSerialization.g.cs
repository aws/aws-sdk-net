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
    /// Describes the serialization format of the object.
    /// </summary>
    public partial class InputSerialization
    {
        /// <summary>
        /// Gets and sets the property CSV. 
        /// <para>
        /// Describes the serialization of a CSV-encoded object.
        /// </para>
        /// </summary>
        public CSVInput CSV { get; set; }

        /// <summary>
        /// Checks to see if the CSV property is set.
        /// </summary>
        internal bool IsSetCSV() => this.CSV != null;

        private CompressionType _compressionType = CompressionType.None;

        /// <summary>
        /// Gets and sets the property CompressionType. 
        /// <para>
        /// Specifies object's compression format. Valid values: NONE, GZIP, BZIP2. Default Value:
        /// NONE.
        /// </para>
        /// </summary>
        public CompressionType CompressionType { get => this._compressionType; set => this._compressionType = value; }

        /// <summary>
        /// Checks to see if the CompressionType property is set.
        /// </summary>
        internal bool IsSetCompressionType() => this._compressionType != null;

        /// <summary>
        /// Gets and sets the property JSON. 
        /// <para>
        /// Specifies JSON as object's input serialization format.
        /// </para>
        /// </summary>
        public JSONInput JSON { get; set; }

        /// <summary>
        /// Checks to see if the JSON property is set.
        /// </summary>
        internal bool IsSetJSON() => this.JSON != null;

        /// <summary>
        /// Gets and sets the property Parquet. 
        /// <para>
        /// Specifies Parquet as object's input serialization format.
        /// </para>
        /// </summary>
        public ParquetInput Parquet { get; set; }

        /// <summary>
        /// Checks to see if the Parquet property is set.
        /// </summary>
        internal bool IsSetParquet() => this.Parquet != null;
    }
}
