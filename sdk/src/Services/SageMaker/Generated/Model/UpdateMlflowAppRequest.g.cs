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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateMlflowApp operation. Updates an MLflow App.
    /// </summary>
    public partial class UpdateMlflowAppRequest : AmazonSageMakerRequest
    {
        /// <summary>
        /// Gets and sets the property AccessControlConfiguration. 
        /// <para>
        /// Specifies the fine-grained access control (FGAC) configuration for the MLflow App.
        /// Use this parameter to enable or disable FGAC, or to change the Platform Admin. Enable
        /// FGAC when you need to control which IAM principals can access specific MLflow resources
        /// in the app. If you disable FGAC, the app stops enforcing permissions. If you re-enable
        /// FGAC, the app enforces the permissions that you configured before you disabled it.
        /// </para>
        /// </summary>
        public AccessControlConfiguration AccessControlConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the AccessControlConfiguration property is set.
        /// </summary>
        internal bool IsSetAccessControlConfiguration() => this.AccessControlConfiguration != null;

        /// <summary>
        /// Gets and sets the property AccountDefaultStatus. 
        /// <para>
        /// Indicates whether this this MLflow App is the default for the account.
        /// </para>
        /// </summary>
        public AccountDefaultStatus AccountDefaultStatus { get; set; }

        /// <summary>
        /// Checks to see if the AccountDefaultStatus property is set.
        /// </summary>
        internal bool IsSetAccountDefaultStatus() => this.AccountDefaultStatus != null;

        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The ARN of the MLflow App to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property ArtifactStoreUri. 
        /// <para>
        /// The new S3 URI for the general purpose bucket to use as the artifact store for the
        /// MLflow App.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string ArtifactStoreUri { get; set; }

        /// <summary>
        /// Checks to see if the ArtifactStoreUri property is set.
        /// </summary>
        internal bool IsSetArtifactStoreUri() => this.ArtifactStoreUri != null;

        /// <summary>
        /// Gets and sets the property DefaultDomainIdList. 
        /// <para>
        /// List of SageMaker Domain IDs for which this MLflow App is the default.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> DefaultDomainIdList { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the DefaultDomainIdList property is set.
        /// </summary>
        internal bool IsSetDefaultDomainIdList() => this.DefaultDomainIdList != null && (this.DefaultDomainIdList.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ModelRegistrationMode. 
        /// <para>
        /// Whether to enable or disable automatic registration of new MLflow models to the SageMaker
        /// Model Registry. To enable automatic model registration, set this value to <c>AutoModelRegistrationEnabled</c>.
        /// To disable automatic model registration, set this value to <c>AutoModelRegistrationDisabled</c>.
        /// If not specified, <c>AutomaticModelRegistration</c> defaults to <c>AutoModelRegistrationEnabled</c>
        /// 
        /// </para>
        /// </summary>
        public ModelRegistrationMode ModelRegistrationMode { get; set; }

        /// <summary>
        /// Checks to see if the ModelRegistrationMode property is set.
        /// </summary>
        internal bool IsSetModelRegistrationMode() => this.ModelRegistrationMode != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the MLflow App to update.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property WeeklyMaintenanceWindowStart. 
        /// <para>
        /// The new weekly maintenance window start day and time to update. The maintenance window
        /// day and time should be in Coordinated Universal Time (UTC) 24-hour standard time.
        /// For example: TUE:03:30.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 9)]
        public string WeeklyMaintenanceWindowStart { get; set; }

        /// <summary>
        /// Checks to see if the WeeklyMaintenanceWindowStart property is set.
        /// </summary>
        internal bool IsSetWeeklyMaintenanceWindowStart() => this.WeeklyMaintenanceWindowStart != null;
    }
}
