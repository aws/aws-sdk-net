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

namespace Amazon.S3Tables.Model
{
    /// <summary>
    /// Container for the parameters to the GetStorageLensConfiguration operation. Gets an
    /// Amazon S3 Storage Lens for Tables configuration. Send the request to the configuration's
    /// home Region. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens.html">Gaining
    /// visibility into your S3 Tables storage activity and usage with Amazon S3 Storage Lens
    /// for Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>. For a complete
    /// list of S3 Storage Lens for Tables metrics, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-metrics-glossary.html">Amazon
    /// S3 Storage Lens for Tables metrics glossary</a> in the <i>Amazon Simple Storage Service
    /// User Guide</i>. <dl> <dt>Permissions</dt> <dd> <para> You must have the <c>s3tables:GetStorageLensConfiguration</c>
    /// permission to use this operation. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-permissions.html">Setting
    /// Amazon S3 Storage Lens for Tables permissions</a> in the <i>Amazon Simple Storage
    /// Service User Guide</i>. </para> </dd> </dl>
    /// </summary>
    public partial class GetStorageLensConfigurationRequest : AmazonS3TablesRequest
    {
        /// <summary>
        /// Gets and sets the property StorageLensId. 
        /// <para>
        /// The ID of the S3 Storage Lens configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string StorageLensId { get; set; }

        /// <summary>
        /// Checks to see if the StorageLensId property is set.
        /// </summary>
        internal bool IsSetStorageLensId() => this.StorageLensId != null;
    }
}
