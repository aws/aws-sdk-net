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
    /// Specifies which Amazon S3 objects to replicate and where to store the replicas.
    /// </summary>
    public partial class ReplicationRule
    {
        /// <summary>
        /// Gets and sets the property DeleteMarkerReplication.
        /// </summary>
        public DeleteMarkerReplication DeleteMarkerReplication { get; set; }

        /// <summary>
        /// Checks to see if the DeleteMarkerReplication property is set.
        /// </summary>
        internal bool IsSetDeleteMarkerReplication() => this.DeleteMarkerReplication != null;

        /// <summary>
        /// Gets and sets the property Destination. 
        /// <para>
        /// A container for information about the replication destination and its configurations
        /// including enabling the S3 Replication Time Control (S3 RTC).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ReplicationDestination Destination { get; set; }

        /// <summary>
        /// Checks to see if the Destination property is set.
        /// </summary>
        internal bool IsSetDestination() => this.Destination != null;

        /// <summary>
        /// Gets and sets the property ExistingObjectReplication. 
        /// <para>
        /// Optional configuration to replicate existing source bucket objects. 
        /// </para>
        ///  <note> 
        /// <para>
        /// This parameter is no longer supported. To replicate existing objects, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-batch-replication-batch.html">Replicating
        /// existing objects with S3 Batch Replication</a> in the <i>Amazon S3 User Guide</i>.
        /// </para>
        ///  </note>
        /// </summary>
        public ExistingObjectReplication ExistingObjectReplication { get; set; }

        /// <summary>
        /// Checks to see if the ExistingObjectReplication property is set.
        /// </summary>
        internal bool IsSetExistingObjectReplication() => this.ExistingObjectReplication != null;

        /// <summary>
        /// Gets and sets the property Filter.
        /// </summary>
        public ReplicationRuleFilter Filter { get; set; }

        /// <summary>
        /// Checks to see if the Filter property is set.
        /// </summary>
        internal bool IsSetFilter() => this.Filter != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// A unique identifier for the rule. The maximum value is 255 characters.
        /// </para>
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Prefix. 
        /// <para>
        /// An object key name prefix that identifies the object or objects to which the rule
        /// applies. The maximum prefix length is 1,024 characters. To include all objects in
        /// a bucket, specify an empty string. 
        /// </para>
        ///  <important> 
        /// <para>
        /// Replacement must be made for object keys containing special characters (such as carriage
        /// returns) when using XML requests. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/object-keys.html#object-key-xml-related-constraints">
        /// XML related object key constraints</a>.
        /// </para>
        ///  </important>
        /// </summary>
        [Obsolete("This property is deprecated. Use Filter instead.")]
        public string Prefix { get; set; }

        /// <summary>
        /// Checks to see if the Prefix property is set.
        /// </summary>
        internal bool IsSetPrefix() => this.Prefix != null;

        /// <summary>
        /// Gets and sets the property Priority. 
        /// <para>
        /// The priority indicates which rule has precedence whenever two or more replication
        /// rules conflict. Amazon S3 will attempt to replicate objects according to all replication
        /// rules. However, if there are two or more rules with the same destination bucket, then
        /// objects will be replicated according to the rule with the highest priority. The higher
        /// the number, the higher the priority. 
        /// </para>
        ///  
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/dev/replication.html">Replication</a>
        /// in the <i>Amazon S3 User Guide</i>.
        /// </para>
        /// </summary>
        public int? Priority { get; set; }

        /// <summary>
        /// Checks to see if the Priority property is set.
        /// </summary>
        internal bool IsSetPriority() => this.Priority.HasValue;

        /// <summary>
        /// Gets and sets the property SourceSelectionCriteria. 
        /// <para>
        /// A container that describes additional filters for identifying the source objects that
        /// you want to replicate. You can choose to enable or disable the replication of these
        /// objects. Currently, Amazon S3 supports only the filter that you can specify for objects
        /// created with server-side encryption using a customer managed key stored in Amazon
        /// Web Services Key Management Service (SSE-KMS).
        /// </para>
        /// </summary>
        public SourceSelectionCriteria SourceSelectionCriteria { get; set; }

        /// <summary>
        /// Checks to see if the SourceSelectionCriteria property is set.
        /// </summary>
        internal bool IsSetSourceSelectionCriteria() => this.SourceSelectionCriteria != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Specifies whether the rule is enabled.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ReplicationRuleStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
