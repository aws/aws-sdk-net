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

namespace Amazon.Backup.Model
{
    /// <summary>
    /// Contains information about where Backup delivers file-level error reports for jobs
    /// in a local backup vault, and which resource types the reports cover.
    /// </summary>
    public partial class ReportsInS3Configuration
    {
        /// <summary>
        /// Gets and sets the property BucketName. 
        /// <para>
        /// The name of the Amazon S3 bucket that receives the reports.
        /// </para>
        ///  
        /// <para>
        /// The name must be between 3 and 63 characters and can contain only lowercase letters,
        /// numbers, periods (.), and hyphens (-).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 63)]
        public string BucketName { get; set; }

        /// <summary>
        /// Checks to see if the BucketName property is set.
        /// </summary>
        internal bool IsSetBucketName() => this.BucketName != null;

        /// <summary>
        /// Gets and sets the property ExpectedBucketOwner. 
        /// <para>
        /// The 12-digit account ID of the owner of the Amazon S3 bucket. The account must be
        /// your own account or an account in the same organization in Amazon Web Services Organizations.
        /// If the bucket is owned by a different account, Backup doesn't deliver the report.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string ExpectedBucketOwner { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedBucketOwner property is set.
        /// </summary>
        internal bool IsSetExpectedBucketOwner() => this.ExpectedBucketOwner != null;

        /// <summary>
        /// Gets and sets the property KeyPrefix. 
        /// <para>
        /// The prefix that Backup adds to the object key of each report. If not specified, there
        /// is no prefix.
        /// </para>
        ///  
        /// <para>
        /// The prefix can be up to 200 characters and can contain letters, numbers, and the characters
        /// ! - _ . * ' ( ) /.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 200)]
        public string KeyPrefix { get; set; }

        /// <summary>
        /// Checks to see if the KeyPrefix property is set.
        /// </summary>
        internal bool IsSetKeyPrefix() => this.KeyPrefix != null;

        /// <summary>
        /// Gets and sets the property ResourceTypes. 
        /// <para>
        /// The resource types to deliver file-level error reports for. Specify at least one resource
        /// type, and specify each resource type only once. Each resource type must support file-level
        /// error reports.
        /// </para>
        ///  
        /// <para>
        /// To get the resource types available in your account, use the <c>GetSupportedResourceTypes</c>
        /// API.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<string> ResourceTypes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ResourceTypes property is set.
        /// </summary>
        internal bool IsSetResourceTypes() => this.ResourceTypes != null && (this.ResourceTypes.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
