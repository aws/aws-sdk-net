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

namespace Amazon.ECRPublic.Model
{
    /// <summary>
    /// This is the response object from the DescribeImageScanFindings operation.
    /// </summary>
    public partial class DescribeImageScanFindingsResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ImageId. 
        /// <para>
        /// The image ID that's associated with the request.
        /// </para>
        /// </summary>
        public ImageIdentifier ImageId { get; set; }

        /// <summary>
        /// Checks to see if the ImageId property is set.
        /// </summary>
        internal bool IsSetImageId() => this.ImageId != null;

        /// <summary>
        /// Gets and sets the property ImageScanFindings. 
        /// <para>
        /// The information about the last completed image scan.
        /// </para>
        /// </summary>
        public ImageScanFindings ImageScanFindings { get; set; }

        /// <summary>
        /// Checks to see if the ImageScanFindings property is set.
        /// </summary>
        internal bool IsSetImageScanFindings() => this.ImageScanFindings != null;

        /// <summary>
        /// Gets and sets the property ImageScanStatus. 
        /// <para>
        /// The current state of the scan.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ImageScanStatus ImageScanStatus { get; set; }

        /// <summary>
        /// Checks to see if the ImageScanStatus property is set.
        /// </summary>
        internal bool IsSetImageScanStatus() => this.ImageScanStatus != null;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The <c>nextToken</c> value to include in a future <c>DescribeImageScanFindings</c>
        /// request. When the results of a <c>DescribeImageScanFindings</c> request exceed <c>maxResults</c>,
        /// you can use this value to retrieve the next page of results. If there are no more
        /// results to return, this value is <c>null</c>.
        /// </para>
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The registry ID that's associated with the request.
        /// </para>
        /// </summary>
        public string RegistryId { get; set; }

        /// <summary>
        /// Checks to see if the RegistryId property is set.
        /// </summary>
        internal bool IsSetRegistryId() => this.RegistryId != null;

        /// <summary>
        /// Gets and sets the property RepositoryName. 
        /// <para>
        /// The repository name that's associated with the request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 2, Max = 205)]
        public string RepositoryName { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryName property is set.
        /// </summary>
        internal bool IsSetRepositoryName() => this.RepositoryName != null;
    }
}
