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

namespace Amazon.SimpleEmailV2.Model
{
    /// <summary>
    /// An object that defines the email address validation options for a contact list import
    /// job.
    /// 
    ///  
    /// <para>
    /// When validation is enabled, Amazon SES doesn't import a contact whose email address
    /// is on the account-level suppression list, or whose email address validation confidence
    /// is below <c>ConfidenceVerdictThreshold</c>. Each contact that isn't imported is counted
    /// in <c>FailedRecordsCount</c> and listed, with the reason, in the failed records file
    /// of the import job.
    /// </para>
    ///  
    /// <para>
    /// To create an import job with validation enabled, you need permission for <c>ses:GetEmailAddressInsights</c>
    /// and <c>ses:GetSuppressedDestination</c>, in addition to <c>ses:CreateImportJob</c>.
    /// </para>
    /// </summary>
    public partial class EmailAddressValidation
    {
        /// <summary>
        /// Gets and sets the property ConfidenceVerdictThreshold. 
        /// <para>
        /// The lowest email address validation confidence for which Amazon SES imports a contact.
        /// If you don't specify a value, Amazon SES uses <c>MANAGED</c>.
        /// </para>
        /// </summary>
        public EmailAddressValidationConfidenceVerdictThreshold ConfidenceVerdictThreshold { get; set; }

        /// <summary>
        /// Checks to see if the ConfidenceVerdictThreshold property is set.
        /// </summary>
        internal bool IsSetConfidenceVerdictThreshold() => this.ConfidenceVerdictThreshold != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Specifies whether Amazon SES validates the email addresses of the import job. If the
        /// value is <c>ENABLED</c>, Amazon SES validates each email address before it imports
        /// the contact. If the value is <c>DISABLED</c>, Amazon SES imports the contacts without
        /// validation and ignores <c>ConfidenceVerdictThreshold</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public FeatureStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
