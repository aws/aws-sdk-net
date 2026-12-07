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
    /// Container for the parameters to the CreateLocalBackupVault operation. Creates a local
    /// backup vault for a backup appliance. A local backup vault represents, in the Amazon
    /// Web Services Cloud, the backup storage on a backup appliance that runs in your own
    /// environment. Recovery points in a local backup vault are stored on the appliance.
    /// <para> Resources that you register with a backup appliance always back up to the appliance's
    /// local backup vault. To store those recovery points in the Amazon Web Services Cloud,
    /// copy them to a backup vault or a logically air-gapped backup vault. </para> <para>
    /// Each backup appliance can have one local backup vault. A local backup vault must be
    /// encrypted with a customer managed KMS key, and you can't change the key after you
    /// create the vault. </para> <note> <para> Do not include sensitive data, such as passport
    /// numbers, in the name of a backup vault. </para> </note>
    /// </summary>
    public partial class CreateLocalBackupVaultRequest : AmazonBackupRequest
    {
        /// <summary>
        /// Gets and sets the property ApplianceArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the backup appliance to associate with the local
        /// backup vault. The appliance must be activated and exist in the same account and Region.
        /// You cannot create a local backup vault for an appliance that is pending activation
        /// or being deleted.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string ApplianceArn { get; set; }

        /// <summary>
        /// Checks to see if the ApplianceArn property is set.
        /// </summary>
        internal bool IsSetApplianceArn() => this.ApplianceArn != null;

        /// <summary>
        /// Gets and sets the property BackupVaultName. 
        /// <para>
        /// The name of the local backup vault. The local backup vault represents, in the Amazon
        /// Web Services Cloud, the backup storage on the backup appliance. Recovery points in
        /// a local backup vault are stored on the appliance, not in the Amazon Web Services Cloud.
        /// Backup vault names are unique to the account used to create them and the Amazon Web
        /// Services Region where they are created. They consist of letters, numbers, and hyphens.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string BackupVaultName { get; set; }

        /// <summary>
        /// Checks to see if the BackupVaultName property is set.
        /// </summary>
        internal bool IsSetBackupVaultName() => this.BackupVaultName != null;

        /// <summary>
        /// Gets and sets the property BackupVaultTags. 
        /// <para>
        /// The tags to assign to the local backup vault.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public Dictionary<string, string> BackupVaultTags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the BackupVaultTags property is set.
        /// </summary>
        internal bool IsSetBackupVaultTags() => this.BackupVaultTags != null && (this.BackupVaultTags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CreatorRequestId. 
        /// <para>
        /// A unique string that identifies the request and allows failed requests to be retried
        /// without the risk of running the operation twice. This parameter is optional.
        /// </para>
        ///  
        /// <para>
        /// If used, this parameter must contain 1 to 50 alphanumeric or '-_.' characters.
        /// </para>
        /// </summary>
        public string CreatorRequestId { get; set; }

        /// <summary>
        /// Checks to see if the CreatorRequestId property is set.
        /// </summary>
        internal bool IsSetCreatorRequestId() => this.CreatorRequestId != null;

        /// <summary>
        /// Gets and sets the property EncryptionKeyArn. 
        /// <para>
        /// The ARN of the customer managed KMS key that is used to encrypt backups in the local
        /// backup vault; for example, <c>arn:aws:kms:us-west-2:111122223333:key/1234abcd-12ab-34cd-56ef-1234567890ab</c>.
        /// </para>
        ///  
        /// <para>
        /// A local backup vault can't use an Amazon Web Services owned key. You can't change
        /// the key after the vault is created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string EncryptionKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionKeyArn property is set.
        /// </summary>
        internal bool IsSetEncryptionKeyArn() => this.EncryptionKeyArn != null;
    }
}
