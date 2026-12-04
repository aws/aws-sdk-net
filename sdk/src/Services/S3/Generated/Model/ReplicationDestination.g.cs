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
    /// Specifies information about where to publish analysis or configuration results for
    /// an Amazon S3 bucket and S3 Replication Time Control (S3 RTC).
    /// </summary>
    public partial class ReplicationDestination
    {
        /// <summary>
        /// Gets and sets the property AccessControlTranslation. 
        /// <para>
        /// Specify this only in a cross-account scenario (where source and destination bucket
        /// owners are not the same), and you want to change replica ownership to the Amazon Web
        /// Services account that owns the destination bucket. If this is not specified in the
        /// replication configuration, the replicas are owned by same Amazon Web Services account
        /// that owns the source object.
        /// </para>
        /// </summary>
        public AccessControlTranslation AccessControlTranslation { get; set; }

        /// <summary>
        /// Checks to see if the AccessControlTranslation property is set.
        /// </summary>
        internal bool IsSetAccessControlTranslation() => this.AccessControlTranslation != null;

        /// <summary>
        /// Gets and sets the property AccountId. 
        /// <para>
        /// Destination bucket owner account ID. In a cross-account scenario, if you direct Amazon
        /// S3 to change replica ownership to the Amazon Web Services account that owns the destination
        /// bucket by specifying the <c>AccessControlTranslation</c> property, this is the account
        /// ID of the destination bucket owner. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/dev/replication-change-owner.html">Replication
        /// Additional Configuration: Changing the Replica Owner</a> in the <i>Amazon S3 User
        /// Guide</i>.
        /// </para>
        /// </summary>
        public string AccountId { get; set; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId() => this.AccountId != null;

        /// <summary>
        /// Gets and sets the property BucketArn. 
        /// <para>
        ///  The Amazon Resource Name (ARN) of the bucket where you want Amazon S3 to store the
        /// results.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string BucketArn { get; set; }

        /// <summary>
        /// Checks to see if the BucketArn property is set.
        /// </summary>
        internal bool IsSetBucketArn() => this.BucketArn != null;

        /// <summary>
        /// Gets and sets the property EncryptionConfiguration. 
        /// <para>
        /// A container that provides information about encryption. If <c>SourceSelectionCriteria</c>
        /// is specified, you must specify this element.
        /// </para>
        /// </summary>
        public EncryptionConfiguration EncryptionConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionConfiguration property is set.
        /// </summary>
        internal bool IsSetEncryptionConfiguration() => this.EncryptionConfiguration != null;

        /// <summary>
        /// Gets and sets the property Metrics. 
        /// <para>
        ///  A container specifying replication metrics-related settings enabling replication
        /// metrics and events. 
        /// </para>
        /// </summary>
        public Metrics Metrics { get; set; }

        /// <summary>
        /// Checks to see if the Metrics property is set.
        /// </summary>
        internal bool IsSetMetrics() => this.Metrics != null;

        /// <summary>
        /// Gets and sets the property ReplicationTime. 
        /// <para>
        ///  A container specifying S3 Replication Time Control (S3 RTC), including whether S3
        /// RTC is enabled and the time when all objects and operations on objects must be replicated.
        /// Must be specified together with a <c>Metrics</c> block. 
        /// </para>
        /// </summary>
        public ReplicationTime ReplicationTime { get; set; }

        /// <summary>
        /// Checks to see if the ReplicationTime property is set.
        /// </summary>
        internal bool IsSetReplicationTime() => this.ReplicationTime != null;

        /// <summary>
        /// Gets and sets the property StorageClass. 
        /// <para>
        ///  The storage class to use when replicating objects, such as S3 Standard or reduced
        /// redundancy. By default, Amazon S3 uses the storage class of the source object to create
        /// the object replica. 
        /// </para>
        ///  
        /// <para>
        /// For valid values, see the <c>StorageClass</c> element of the <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/RESTBucketPUTreplication.html">PUT
        /// Bucket replication</a> action in the <i>Amazon S3 API Reference</i>.
        /// </para>
        ///  
        /// <para>
        ///  <c>FSX_OPENZFS</c> is not an accepted value when replicating objects.
        /// </para>
        /// </summary>
        public S3StorageClass StorageClass { get; set; }

        /// <summary>
        /// Checks to see if the StorageClass property is set.
        /// </summary>
        internal bool IsSetStorageClass() => this.StorageClass != null;
    }
}
