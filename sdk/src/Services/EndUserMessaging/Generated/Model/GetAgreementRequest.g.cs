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
    /// Container for the parameters to the GetAgreement operation. Retrieves an agreement,
    /// including a presigned URL for its document. If the agreement name or version doesn't
    /// exist, the operation returns a ValidationException. The operation also returns agreements
    /// that aren't active, so that you can preview upcoming features.
    /// </summary>
    public partial class GetAgreementRequest : AmazonEndUserMessagingRequest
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
        /// Gets and sets the property AgreementVersion. 
        /// <para>
        /// The version of the agreement. The default is the latest version.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 32)]
        public string AgreementVersion { get; set; }

        /// <summary>
        /// Checks to see if the AgreementVersion property is set.
        /// </summary>
        internal bool IsSetAgreementVersion() => this.AgreementVersion != null;
    }
}
