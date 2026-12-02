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

namespace Amazon.RDS.Model
{
    /// <summary>
    /// Describes a data group. A data group is a container for one or more databases in an
    /// Aurora DB cluster that you manage as a single unit.
    /// 
    ///  
    /// <para>
    /// This data type is used as a response element in the <c>CreateDataGroup</c>, <c>DeleteDataGroup</c>,
    /// <c>DescribeDataGroups</c>, <c>ModifyDataGroup</c>, and <c>MoveDataGroup</c> actions.
    /// </para>
    /// </summary>
    public partial class DataGroup
    {
        /// <summary>
        /// Gets and sets the property AdditionalEncryptionContext. 
        /// <para>
        /// The encryption context for the data group. For more information, see <a href="https://docs.aws.amazon.com/kms/latest/developerguide/concepts.html#encrypt_context">Encryption
        /// context</a> in the <i>Amazon Web Services Key Management Service Developer Guide</i>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, string> AdditionalEncryptionContext { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the AdditionalEncryptionContext property is set.
        /// </summary>
        internal bool IsSetAdditionalEncryptionContext() => this.AdditionalEncryptionContext != null && (this.AdditionalEncryptionContext.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DBClusterIdentifier. 
        /// <para>
        /// The identifier of the DB cluster that contains the data group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DBClusterIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterIdentifier() => this.DBClusterIdentifier != null;

        /// <summary>
        /// Gets and sets the property DataGroupArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) for the data group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DataGroupArn { get; set; }

        /// <summary>
        /// Checks to see if the DataGroupArn property is set.
        /// </summary>
        internal bool IsSetDataGroupArn() => this.DataGroupArn != null;

        /// <summary>
        /// Gets and sets the property DataGroupCreateTime. 
        /// <para>
        /// The time when the data group was created, in Universal Coordinated Time (UTC).
        /// </para>
        /// </summary>
        public DateTime? DataGroupCreateTime { get; set; }

        /// <summary>
        /// Checks to see if the DataGroupCreateTime property is set.
        /// </summary>
        internal bool IsSetDataGroupCreateTime() => this.DataGroupCreateTime.HasValue;

        /// <summary>
        /// Gets and sets the property DataGroupIdentifier. 
        /// <para>
        /// The identifier of the data group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DataGroupIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DataGroupIdentifier property is set.
        /// </summary>
        internal bool IsSetDataGroupIdentifier() => this.DataGroupIdentifier != null;

        /// <summary>
        /// Gets and sets the property DataGroupName. 
        /// <para>
        /// The name of the data group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string DataGroupName { get; set; }

        /// <summary>
        /// Checks to see if the DataGroupName property is set.
        /// </summary>
        internal bool IsSetDataGroupName() => this.DataGroupName != null;

        /// <summary>
        /// Gets and sets the property Endpoint. 
        /// <para>
        /// The writer endpoint of the data group. This value is returned only when the data group
        /// endpoint is enabled.
        /// </para>
        /// </summary>
        public string Endpoint { get; set; }

        /// <summary>
        /// Checks to see if the Endpoint property is set.
        /// </summary>
        internal bool IsSetEndpoint() => this.Endpoint != null;

        /// <summary>
        /// Gets and sets the property HostedZoneId. 
        /// <para>
        /// The ID of the Amazon Route 53 hosted zone of the data group endpoint.
        /// </para>
        /// </summary>
        public string HostedZoneId { get; set; }

        /// <summary>
        /// Checks to see if the HostedZoneId property is set.
        /// </summary>
        internal bool IsSetHostedZoneId() => this.HostedZoneId != null;

        /// <summary>
        /// Gets and sets the property KmsKeyId. 
        /// <para>
        /// The Amazon Web Services KMS key identifier for the key used to encrypt the data group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string KmsKeyId { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyId property is set.
        /// </summary>
        internal bool IsSetKmsKeyId() => this.KmsKeyId != null;

        /// <summary>
        /// Gets and sets the property ReaderEndpoint. 
        /// <para>
        /// The reader endpoint of the data group. This value is returned only when the data group
        /// endpoint is enabled.
        /// </para>
        /// </summary>
        public string ReaderEndpoint { get; set; }

        /// <summary>
        /// Checks to see if the ReaderEndpoint property is set.
        /// </summary>
        internal bool IsSetReaderEndpoint() => this.ReaderEndpoint != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the data group.
        /// </para>
        ///  
        /// <para>
        /// Valid Values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>creating</c> – Amazon RDS is creating the data group.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>create-failed</c> – Amazon RDS couldn't create the data group. This status is
        /// final. Delete the data group and create it again.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>active</c> – The data group is ready to use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>modifying</c> – Amazon RDS is modifying the data group.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>preparing-for-move</c> – Amazon RDS is preparing to move the data group to the
        /// target DB cluster. Schema changes (DDL) are refused until the move ends or is canceled.
        /// You can run <c>cancel-move</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ready-to-move</c> – The data group is ready to move. You can run <c>execute-move</c>
        /// or <c>cancel-move</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>move-in-progress</c> – Amazon RDS is moving the data group to the target DB cluster.
        /// Writes to the data group are refused. You can't cancel the move.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>cancelling-move</c> – Amazon RDS is canceling the move.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>restoring</c> – Amazon RDS is restoring the data group in a restored DB cluster.
        /// The data group becomes <c>active</c> after the DB cluster has an available writer
        /// DB instance.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>inaccessible-encryption-credentials</c> – Amazon RDS can't access the KMS key
        /// for the data group. This status is final. Enabling the KMS key again doesn't recover
        /// the data group. You can delete the data group, or restore the DB cluster from a backup.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>deleting</c> – Amazon RDS is deleting the data group.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DataGroupStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StorageEncryptionType. 
        /// <para>
        /// The type of encryption used to protect data at rest in the data group. Possible values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>none</c> – The data group isn't encrypted.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>sse-rds</c> – The data group is encrypted using an Amazon Web Services owned KMS
        /// key.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>sse-kms</c> – The data group is encrypted using a customer managed KMS key or
        /// Amazon Web Services managed KMS key.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public StorageEncryptionType StorageEncryptionType { get; set; }

        /// <summary>
        /// Checks to see if the StorageEncryptionType property is set.
        /// </summary>
        internal bool IsSetStorageEncryptionType() => this.StorageEncryptionType != null;

        /// <summary>
        /// Gets and sets the property TagList. 
        /// <para>
        /// The tags assigned to the data group.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Tag> TagList { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the TagList property is set.
        /// </summary>
        internal bool IsSetTagList() => this.TagList != null && (this.TagList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TargetDBClusterIdentifier. 
        /// <para>
        /// The identifier of the DB cluster that the data group is moving to. This value is returned
        /// only while a move is pending.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string TargetDBClusterIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the TargetDBClusterIdentifier property is set.
        /// </summary>
        internal bool IsSetTargetDBClusterIdentifier() => this.TargetDBClusterIdentifier != null;
    }
}
