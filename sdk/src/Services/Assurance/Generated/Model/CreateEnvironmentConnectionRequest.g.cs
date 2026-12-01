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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// Container for the parameters to the CreateEnvironmentConnection operation. Creates
    /// a connection between a governance environment and an evidence source. Specify the
    /// source in <c>providerConfig</c>. <para> If you call this operation again for a source
    /// that is already connected, AWS Assurance returns the current status of the connection
    /// and doesn't create a second one. </para>
    /// </summary>
    public partial class CreateEnvironmentConnectionRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property EnvironmentArn. 
        /// <para>
        /// The ARN of this governance environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 2048)]
        public string EnvironmentArn { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentArn property is set.
        /// </summary>
        internal bool IsSetEnvironmentArn() => this.EnvironmentArn != null;

        /// <summary>
        /// Gets and sets the property ProviderConfig. 
        /// <para>
        /// The evidence source to connect. Set exactly one member.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ConnectionProviderConfig ProviderConfig { get; set; }

        /// <summary>
        /// Checks to see if the ProviderConfig property is set.
        /// </summary>
        internal bool IsSetProviderConfig() => this.ProviderConfig != null;
    }
}
