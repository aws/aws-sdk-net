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
    /// Container for the parameters to the UpdateAgreementAcceptance operation. Withdraws
    /// an agreement acceptance, accepts again after a withdrawal, or accepts the latest version
    /// of the agreement. You can't update an agreement acceptance while its status is REVOKED.
    /// </summary>
    public partial class UpdateAgreementAcceptanceRequest : AmazonEndUserMessagingRequest
    {
        /// <summary>
        /// Gets and sets the property AcceptanceId. 
        /// <para>
        /// The unique identifier of the agreement acceptance. You can specify one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The bare ID
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The full Amazon Resource Name (ARN)
        /// </para>
        ///  </li> </ul>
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
        /// The new status of the agreement acceptance: WITHDRAWN or ACCEPTED. You can't specify
        /// REVOKED, because only AWS revokes agreement acceptances. To change the status from
        /// WITHDRAWN to ACCEPTED, you must also specify acceptedAgreementVersion.
        /// </para>
        /// </summary>
        public AcceptanceStatus AcceptanceStatus { get; set; }

        /// <summary>
        /// Checks to see if the AcceptanceStatus property is set.
        /// </summary>
        internal bool IsSetAcceptanceStatus() => this.AcceptanceStatus != null;

        /// <summary>
        /// Gets and sets the property AcceptedAgreementVersion. 
        /// <para>
        /// The version of the agreement to accept. It must be the latest version of the agreement.
        /// Don't specify it together with an acceptanceStatus of WITHDRAWN.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 32)]
        public string AcceptedAgreementVersion { get; set; }

        /// <summary>
        /// Checks to see if the AcceptedAgreementVersion property is set.
        /// </summary>
        internal bool IsSetAcceptedAgreementVersion() => this.AcceptedAgreementVersion != null;
    }
}
