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
    /// This is the response object from the GetBackupVaultNotifications operation.
    /// </summary>
    public partial class GetBackupVaultNotificationsResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property BackupVaultArn. 
        /// <para>
        /// An Amazon Resource Name (ARN) that uniquely identifies a backup vault; for example,
        /// <c>arn:aws:backup:us-east-1:123456789012:backup-vault:aBackupVault</c>.
        /// </para>
        /// </summary>
        public string BackupVaultArn { get; set; }

        /// <summary>
        /// Checks to see if the BackupVaultArn property is set.
        /// </summary>
        internal bool IsSetBackupVaultArn() => this.BackupVaultArn != null;

        /// <summary>
        /// Gets and sets the property BackupVaultEvents. 
        /// <para>
        /// An array of events that indicate the status of jobs to back up resources to the backup
        /// vault.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> BackupVaultEvents { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the BackupVaultEvents property is set.
        /// </summary>
        internal bool IsSetBackupVaultEvents() => this.BackupVaultEvents != null && (this.BackupVaultEvents.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property BackupVaultName. 
        /// <para>
        /// The name of a logical container where backups are stored. Backup vaults are identified
        /// by names that are unique to the account used to create them and the Region where they
        /// are created.
        /// </para>
        /// </summary>
        public string BackupVaultName { get; set; }

        /// <summary>
        /// Checks to see if the BackupVaultName property is set.
        /// </summary>
        internal bool IsSetBackupVaultName() => this.BackupVaultName != null;

        /// <summary>
        /// Gets and sets the property ReportsInS3. 
        /// <para>
        /// The configuration that Backup uses to deliver file-level error reports for jobs in
        /// this local backup vault to an Amazon S3 bucket. This value is returned only for local
        /// backup vaults that have reports configured.
        /// </para>
        /// </summary>
        public ReportsInS3Configuration ReportsInS3 { get; set; }

        /// <summary>
        /// Checks to see if the ReportsInS3 property is set.
        /// </summary>
        internal bool IsSetReportsInS3() => this.ReportsInS3 != null;

        /// <summary>
        /// Gets and sets the property SNSTopicArn. 
        /// <para>
        /// An ARN that uniquely identifies an Amazon Simple Notification Service (Amazon SNS)
        /// topic; for example, <c>arn:aws:sns:us-west-2:111122223333:MyTopic</c>.
        /// </para>
        /// </summary>
        public string SNSTopicArn { get; set; }

        /// <summary>
        /// Checks to see if the SNSTopicArn property is set.
        /// </summary>
        internal bool IsSetSNSTopicArn() => this.SNSTopicArn != null;
    }
}
