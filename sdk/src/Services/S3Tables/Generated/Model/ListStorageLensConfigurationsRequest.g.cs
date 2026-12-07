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
    /// Container for the parameters to the ListStorageLensConfigurations operation. Lists
    /// the Amazon S3 Storage Lens for Tables configurations in your account whose home Region
    /// is the Region that you send the request to. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens.html">Gaining
    /// visibility into your S3 Tables storage activity and usage with Amazon S3 Storage Lens
    /// for Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>. <para> Results
    /// are paginated. To get the next page of results, pass the <c>nextToken</c> from a response
    /// in your next request. Continue until a response has no <c>nextToken</c>. </para> <dl>
    /// <dt>Permissions</dt> <dd> <para> You must have the <c>s3tables:ListStorageLensConfigurations</c>
    /// permission to use this operation. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-permissions.html">Setting
    /// Amazon S3 Storage Lens for Tables permissions</a> in the <i>Amazon Simple Storage
    /// Service User Guide</i>. </para> </dd> </dl>
    /// </summary>
    public partial class ListStorageLensConfigurationsRequest : AmazonS3TablesRequest
    {
        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The <c>nextToken</c> from a previous response, to get the next page of results.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;
    }
}
