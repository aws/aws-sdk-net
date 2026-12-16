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
    /// Container for the parameters to the DeleteAgreementAcceptance operation. Deletes an
    /// agreement acceptance. A later CreateAgreementAcceptance returns a new ID. You can't
    /// delete an agreement acceptance while its status is REVOKED. To withdraw your acceptance
    /// but keep the record visible, use UpdateAgreementAcceptance with an acceptanceStatus
    /// of WITHDRAWN.
    /// </summary>
    public partial class DeleteAgreementAcceptanceRequest : AmazonEndUserMessagingRequest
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
    }
}
