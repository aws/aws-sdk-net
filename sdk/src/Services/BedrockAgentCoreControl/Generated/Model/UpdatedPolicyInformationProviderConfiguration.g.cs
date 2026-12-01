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

namespace Amazon.BedrockAgentCoreControl.Model
{
    /// <summary>
    /// An update to one third-party guardrail provider on a policy engine. To register the
    /// provider or change its configuration, set the <c>providerConfiguration</c> field of
    /// this object. To remove the provider from the policy engine, send an empty object.
    /// </summary>
    public partial class UpdatedPolicyInformationProviderConfiguration
    {
        /// <summary>
        /// Gets and sets the property ProviderConfiguration. 
        /// <para>
        /// The configuration fields to set for the provider. Omit this field to remove the provider
        /// from the policy engine.
        /// </para>
        /// </summary>
        public UpdatePolicyInformationProviderConfiguration ProviderConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ProviderConfiguration property is set.
        /// </summary>
        internal bool IsSetProviderConfiguration() => this.ProviderConfiguration != null;
    }
}
