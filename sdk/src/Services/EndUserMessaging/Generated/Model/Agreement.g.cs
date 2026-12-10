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
    /// Describes an agreement, such as the terms for a feature.
    /// </summary>
    public partial class Agreement
    {
        /// <summary>
        /// Gets and sets the property AgreementName. 
        /// <para>
        /// The name of the agreement.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string AgreementName { get; set; }

        /// <summary>
        /// Checks to see if the AgreementName property is set.
        /// </summary>
        internal bool IsSetAgreementName() => this.AgreementName != null;

        /// <summary>
        /// Gets and sets the property AgreementStatus. 
        /// <para>
        /// The status of the agreement: ACTIVE, INACTIVE, or ARCHIVED.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgreementStatus AgreementStatus { get; set; }

        /// <summary>
        /// Checks to see if the AgreementStatus property is set.
        /// </summary>
        internal bool IsSetAgreementStatus() => this.AgreementStatus != null;

        /// <summary>
        /// Gets and sets the property AgreementUrl. 
        /// <para>
        /// A presigned URL for the agreement document. The URL expires after 1 hour. The response
        /// includes it only when you request the document, for example with GetAgreement.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4096)]
        public string AgreementUrl { get; set; }

        /// <summary>
        /// Checks to see if the AgreementUrl property is set.
        /// </summary>
        internal bool IsSetAgreementUrl() => this.AgreementUrl != null;

        /// <summary>
        /// Gets and sets the property AgreementVersion. 
        /// <para>
        /// The version of the agreement.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 32)]
        public string AgreementVersion { get; set; }

        /// <summary>
        /// Checks to see if the AgreementVersion property is set.
        /// </summary>
        internal bool IsSetAgreementVersion() => this.AgreementVersion != null;

        /// <summary>
        /// Gets and sets the property ArchivedAt. 
        /// <para>
        /// The date and time that the agreement was archived.
        /// </para>
        /// </summary>
        public DateTime? ArchivedAt { get; set; }

        /// <summary>
        /// Checks to see if the ArchivedAt property is set.
        /// </summary>
        internal bool IsSetArchivedAt() => this.ArchivedAt.HasValue;

        /// <summary>
        /// Gets and sets the property EffectiveAt. 
        /// <para>
        /// The date and time that the agreement takes effect.
        /// </para>
        /// </summary>
        public DateTime? EffectiveAt { get; set; }

        /// <summary>
        /// Checks to see if the EffectiveAt property is set.
        /// </summary>
        internal bool IsSetEffectiveAt() => this.EffectiveAt.HasValue;

        /// <summary>
        /// Gets and sets the property ExpiresAt. 
        /// <para>
        /// The date and time that the agreement expires.
        /// </para>
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;
    }
}
