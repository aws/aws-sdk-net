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
    /// Container for the parameters to the PutStorageLensConfiguration operation. Creates
    /// a new Amazon S3 Storage Lens for Tables configuration, or replaces an existing configuration
    /// that has the same ID. A configuration reports daily metrics about how the data in
    /// your table buckets is stored, accessed, and maintained. For more information, see
    /// <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens.html">Gaining
    /// visibility into your S3 Tables storage activity and usage with Amazon S3 Storage Lens
    /// for Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>. For a complete
    /// list of S3 Storage Lens for Tables metrics, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-metrics-glossary.html">Amazon
    /// S3 Storage Lens for Tables metrics glossary</a> in the <i>Amazon Simple Storage Service
    /// User Guide</i>. <para> The Amazon Web Services Region that you send the request to
    /// becomes the configuration's home Region, and you can't change it later. You can create
    /// a configuration only in a supported home Region. </para> <dl> <dt>Permissions</dt>
    /// <dd> <para> To use this operation, you must have the following permissions: </para>
    /// <ul> <li> <para> <c>s3tables:PutStorageLensConfiguration</c> </para> </li> <li> <para>
    /// <c>s3tables:TagResource</c> – Required if you specify <c>tags</c>. </para> </li> <li>
    /// <para> <c>s3tables:UntagResource</c> – Required if the request removes tags from an
    /// existing configuration. </para> </li> <li> <para> <c>s3tables:CreateTableBucket</c>
    /// and <c>s3tables:PutTableBucketPolicy</c> – Required if you enable <c>storageLensTableDestination</c>.
    /// S3 Storage Lens uses them to create the Amazon Web Services managed table bucket <c>aws-s3</c>
    /// in your account. </para> </li> <li> <para> <c>organizations:DescribeOrganization</c>
    /// and <c>organizations:ListAWSServiceAccessForOrganization</c> – Required if you specify
    /// <c>awsOrg</c>. </para> </li> <li> <para> <c>organizations:ListDelegatedAdministrators</c>
    /// – Required if you specify <c>awsOrg</c> in a delegated administrator account. </para>
    /// </li> <li> <para> <c>iam:CreateServiceLinkedRole</c> – Required if you specify <c>awsOrg</c>
    /// and the service-linked role <c>AWSServiceRoleForS3StorageLens</c> doesn't exist in
    /// your account. </para> </li> </ul> <para> For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-permissions.html">Setting
    /// Amazon S3 Storage Lens for Tables permissions</a> in the <i>Amazon Simple Storage
    /// Service User Guide</i>. </para> </dd> </dl>
    /// </summary>
    public partial class PutStorageLensConfigurationRequest : AmazonS3TablesRequest
    {
        /// <summary>
        /// Gets and sets the property StorageLensConfiguration. 
        /// <para>
        /// The S3 Storage Lens configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public StorageLensConfiguration StorageLensConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the StorageLensConfiguration property is set.
        /// </summary>
        internal bool IsSetStorageLensConfiguration() => this.StorageLensConfiguration != null;

        /// <summary>
        /// Gets and sets the property StorageLensId. 
        /// <para>
        /// The ID of the S3 Storage Lens configuration. It must match the <c>id</c> in <c>storageLensConfiguration</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string StorageLensId { get; set; }

        /// <summary>
        /// Checks to see if the StorageLensId property is set.
        /// </summary>
        internal bool IsSetStorageLensId() => this.StorageLensId != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// A map of user-defined tags that you would like to apply to the S3 Storage Lens configuration.
        /// A tag is a key-value pair that you apply to your resources. Tags can help you organize,
        /// track costs for, and control access to resources. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/tagging.html">Tagging
        /// for cost allocation or attribute-based access control (ABAC)</a>.
        /// </para>
        ///  
        /// <para>
        /// If you specify <c>tags</c> for an existing configuration, they replace all of its
        /// tags. To remove all of its tags, specify an empty map. If you don't specify <c>tags</c>,
        /// the existing tags don't change. A configuration can have up to 50 tags.
        /// </para>
        ///  <note> 
        /// <para>
        /// You must have the <c>s3tables:TagResource</c> permission in addition to the <c>s3tables:PutStorageLensConfiguration</c>
        /// permission to apply tags. To remove tags from an existing configuration, you must
        /// also have the <c>s3tables:UntagResource</c> permission.
        /// </para>
        ///  </note>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
