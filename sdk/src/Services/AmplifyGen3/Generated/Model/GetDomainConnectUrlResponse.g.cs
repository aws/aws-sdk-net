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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// This is the response object from the GetDomainConnectUrl operation.
    /// </summary>
    public partial class GetDomainConnectUrlResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ProviderDisplayName. 
        /// <para>
        /// The display name of the domain's registrar.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ProviderDisplayName { get; set; }

        /// <summary>
        /// Checks to see if the ProviderDisplayName property is set.
        /// </summary>
        internal bool IsSetProviderDisplayName() => this.ProviderDisplayName != null;

        /// <summary>
        /// Gets and sets the property ProviderId. 
        /// <para>
        /// The identifier of the domain's registrar.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ProviderId { get; set; }

        /// <summary>
        /// Checks to see if the ProviderId property is set.
        /// </summary>
        internal bool IsSetProviderId() => this.ProviderId != null;

        /// <summary>
        /// Gets and sets the property SignedRedirectUrl. 
        /// <para>
        /// The signed URL that starts the registrar setup. Present only when one-click setup
        /// is available.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string SignedRedirectUrl { get; set; }

        /// <summary>
        /// Checks to see if the SignedRedirectUrl property is set.
        /// </summary>
        internal bool IsSetSignedRedirectUrl() => this.SignedRedirectUrl != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Whether one-click setup is available for the domain's registrar.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DomainConnectStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
