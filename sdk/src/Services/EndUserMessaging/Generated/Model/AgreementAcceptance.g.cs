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

namespace Amazon.EndUserMessaging.Model
{
    /// <summary>
    /// Describes an agreement that your account accepted, and the version that you accepted.
    /// </summary>
    public partial class AgreementAcceptance
    {
        /// <summary>
        /// Gets and sets the property AcceptanceArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the agreement acceptance.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 256)]
        public string AcceptanceArn { get; set; }

        /// <summary>
        /// Checks to see if the AcceptanceArn property is set.
        /// </summary>
        internal bool IsSetAcceptanceArn() => this.AcceptanceArn != null;

        /// <summary>
        /// Gets and sets the property AcceptanceId. 
        /// <para>
        /// The unique identifier of the agreement acceptance.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string AcceptanceId { get; set; }

        /// <summary>
        /// Checks to see if the AcceptanceId property is set.
        /// </summary>
        internal bool IsSetAcceptanceId() => this.AcceptanceId != null;

        /// <summary>
        /// Gets and sets the property AcceptanceStatus. 
        /// <para>
        /// The status of the agreement acceptance: ACCEPTED, WITHDRAWN, or REVOKED. Only AWS
        /// sets the REVOKED status.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AcceptanceStatus AcceptanceStatus { get; set; }

        /// <summary>
        /// Checks to see if the AcceptanceStatus property is set.
        /// </summary>
        internal bool IsSetAcceptanceStatus() => this.AcceptanceStatus != null;

        /// <summary>
        /// Gets and sets the property AcceptedAgreementVersion. 
        /// <para>
        /// The version of the agreement that was accepted.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 32)]
        public string AcceptedAgreementVersion { get; set; }

        /// <summary>
        /// Checks to see if the AcceptedAgreementVersion property is set.
        /// </summary>
        internal bool IsSetAcceptedAgreementVersion() => this.AcceptedAgreementVersion != null;

        /// <summary>
        /// Gets and sets the property AccountId. 
        /// <para>
        /// The ID of the AWS account that accepted the agreement.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 12)]
        public string AccountId { get; set; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId() => this.AccountId != null;

        /// <summary>
        /// Gets and sets the property Agreement. 
        /// <para>
        /// The agreement that was accepted. The response includes it only when you request it.
        /// </para>
        /// </summary>
        public Agreement Agreement { get; set; }

        /// <summary>
        /// Checks to see if the Agreement property is set.
        /// </summary>
        internal bool IsSetAgreement() => this.Agreement != null;

        /// <summary>
        /// Gets and sets the property AgreementName. 
        /// <para>
        /// The name of the agreement that was accepted.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string AgreementName { get; set; }

        /// <summary>
        /// Checks to see if the AgreementName property is set.
        /// </summary>
        internal bool IsSetAgreementName() => this.AgreementName != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time that the agreement acceptance was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property HomeRegion. 
        /// <para>
        /// The AWS Region where you created the agreement acceptance. Call GetAgreementAcceptance,
        /// UpdateAgreementAcceptance, and DeleteAgreementAcceptance for it in this Region.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 32)]
        public string HomeRegion { get; set; }

        /// <summary>
        /// Checks to see if the HomeRegion property is set.
        /// </summary>
        internal bool IsSetHomeRegion() => this.HomeRegion != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// An array of key and value pair tags that you associate with the agreement acceptance.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time that the agreement acceptance was last updated.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
