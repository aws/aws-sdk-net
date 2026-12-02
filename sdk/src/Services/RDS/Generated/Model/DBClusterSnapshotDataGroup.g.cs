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
    /// Describes a data group in a DB cluster snapshot.
    /// 
    ///  
    /// <para>
    /// This data type is used as a response element in the <c>DescribeDBClusterSnapshotDataGroups</c>
    /// action.
    /// </para>
    /// </summary>
    public partial class DBClusterSnapshotDataGroup
    {
        /// <summary>
        /// Gets and sets the property AdditionalEncryptionContext. 
        /// <para>
        /// The encryption context for the data group.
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
        /// The identifier of the DB cluster that the snapshot was created from.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DBClusterIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterIdentifier() => this.DBClusterIdentifier != null;

        /// <summary>
        /// Gets and sets the property DBClusterSnapshotCreateTime. 
        /// <para>
        /// The time when the DB cluster snapshot was created, in Universal Coordinated Time (UTC).
        /// </para>
        /// </summary>
        public DateTime? DBClusterSnapshotCreateTime { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterSnapshotCreateTime property is set.
        /// </summary>
        internal bool IsSetDBClusterSnapshotCreateTime() => this.DBClusterSnapshotCreateTime.HasValue;

        /// <summary>
        /// Gets and sets the property DBClusterSnapshotIdentifier. 
        /// <para>
        /// The identifier of the DB cluster snapshot.
        /// </para>
        /// </summary>
        public string DBClusterSnapshotIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterSnapshotIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterSnapshotIdentifier() => this.DBClusterSnapshotIdentifier != null;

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
        /// Gets and sets the property KmsKeyId. 
        /// <para>
        /// The Amazon Web Services KMS key ARN for the key used to encrypt the data group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string KmsKeyId { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyId property is set.
        /// </summary>
        internal bool IsSetKmsKeyId() => this.KmsKeyId != null;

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
    }
}
