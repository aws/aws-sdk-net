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
    /// Container for the parameters to the CreateDataGroup operation. Creates a data group
    /// in an Aurora DB cluster. A data group is a container for one or more databases in
    /// an Aurora DB cluster that you manage as a single unit. <para> Creating a data group
    /// is asynchronous. The data group has the status <c>creating</c> until it becomes <c>active</c>.
    /// </para>
    /// </summary>
    public partial class CreateDataGroupRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property AdditionalEncryptionContext. 
        /// <para>
        /// An optional set of non-secret key-value pairs that contains additional contextual
        /// information about the data. For more information, see <a href="https://docs.aws.amazon.com/kms/latest/developerguide/concepts.html#encrypt_context">Encryption
        /// context</a> in the <i>Amazon Web Services Key Management Service Developer Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can only include this parameter if you specify the <c>KmsKeyId</c> parameter.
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
        /// The identifier of the DB cluster to create the data group in.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string DBClusterIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterIdentifier() => this.DBClusterIdentifier != null;

        /// <summary>
        /// Gets and sets the property DataGroupEndpointName. 
        /// <para>
        /// The name of the data group endpoint. The name must be unique in your Amazon Web Services
        /// account in the current Amazon Web Services Region.
        /// </para>
        ///  
        /// <para>
        /// Specify this parameter only when <c>EnableEndpoint</c> is <c>true</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string DataGroupEndpointName { get; set; }

        /// <summary>
        /// Checks to see if the DataGroupEndpointName property is set.
        /// </summary>
        internal bool IsSetDataGroupEndpointName() => this.DataGroupEndpointName != null;

        /// <summary>
        /// Gets and sets the property DataGroupName. 
        /// <para>
        /// The name of the data group. The name must be unique within the DB cluster.
        /// </para>
        ///  
        /// <para>
        /// Constraints:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// For Aurora PostgreSQL, must contain from 1 to 36 letters or numbers.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// First character must be a letter.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The name isn't case-sensitive. Amazon RDS stores it in lowercase.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 63)]
        public string DataGroupName { get; set; }

        /// <summary>
        /// Checks to see if the DataGroupName property is set.
        /// </summary>
        internal bool IsSetDataGroupName() => this.DataGroupName != null;

        /// <summary>
        /// Gets and sets the property EnableEndpoint. 
        /// <para>
        /// Specifies whether to create an endpoint for the data group. The data group endpoint
        /// stays the same when the data group moves to another DB cluster.
        /// </para>
        ///  
        /// <para>
        /// If you enable the endpoint, you must also specify <c>DataGroupEndpointName</c>.
        /// </para>
        /// </summary>
        public bool? EnableEndpoint { get; set; }

        /// <summary>
        /// Checks to see if the EnableEndpoint property is set.
        /// </summary>
        internal bool IsSetEnableEndpoint() => this.EnableEndpoint.HasValue;

        /// <summary>
        /// Gets and sets the property KmsKeyId. 
        /// <para>
        /// The Amazon Web Services KMS key identifier for the key to use to encrypt the data
        /// group. The Amazon Web Services KMS key identifier is the key ARN, key ID, alias ARN,
        /// or alias name for the KMS key.
        /// </para>
        ///  
        /// <para>
        /// If you don't specify a KMS key, the data group uses the same encryption as the DB
        /// cluster.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string KmsKeyId { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyId property is set.
        /// </summary>
        internal bool IsSetKmsKeyId() => this.KmsKeyId != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// Tags to assign to the data group.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
