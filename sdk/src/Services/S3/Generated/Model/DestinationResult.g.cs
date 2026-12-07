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
    /// The destination information for the S3 Metadata configuration.
    /// </summary>
    public partial class DestinationResult
    {
        /// <summary>
        /// Gets and sets the property TableBucketArn. 
        /// <para>
        ///  The Amazon Resource Name (ARN) of the table bucket where the metadata configuration
        /// is stored. 
        /// </para>
        /// </summary>
        public string TableBucketArn { get; set; }

        /// <summary>
        /// Checks to see if the TableBucketArn property is set.
        /// </summary>
        internal bool IsSetTableBucketArn() => this.TableBucketArn != null;

        /// <summary>
        /// Gets and sets the property TableBucketType. 
        /// <para>
        ///  The type of the table bucket where the metadata configuration is stored. The <c>aws</c>
        /// value indicates an Amazon Web Services managed table bucket, and the <c>customer</c>
        /// value indicates a customer-managed table bucket. V2 metadata configurations are stored
        /// in Amazon Web Services managed table buckets, and V1 metadata configurations are stored
        /// in customer-managed table buckets. 
        /// </para>
        /// </summary>
        public S3TablesBucketType TableBucketType { get; set; }

        /// <summary>
        /// Checks to see if the TableBucketType property is set.
        /// </summary>
        internal bool IsSetTableBucketType() => this.TableBucketType != null;

        /// <summary>
        /// Gets and sets the property TableNamespace. 
        /// <para>
        ///  The namespace in the table bucket where the metadata tables for a metadata configuration
        /// are stored. 
        /// </para>
        /// </summary>
        public string TableNamespace { get; set; }

        /// <summary>
        /// Checks to see if the TableNamespace property is set.
        /// </summary>
        internal bool IsSetTableNamespace() => this.TableNamespace != null;
    }
}
