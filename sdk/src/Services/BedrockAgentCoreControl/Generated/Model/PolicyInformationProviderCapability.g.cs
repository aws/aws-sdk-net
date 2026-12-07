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
    /// Describes a check that a guardrail provider offers: the arguments that it takes, the
    /// type of its result, and the methods that you can call on the result.
    /// </summary>
    public partial class PolicyInformationProviderCapability
    {
        /// <summary>
        /// Gets and sets the property ArgumentTypes. 
        /// <para>
        /// The types of the arguments that the check takes, in order. For example, <c>CheckPoint::Custom</c>
        /// takes a profile name as a string, followed by the content to assess as a set.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 20)]
        public List<PolicyInformationProviderParameterType> ArgumentTypes { get; set; } = AWSConfigs.InitializeCollections ? new List<PolicyInformationProviderParameterType>() : null;

        /// <summary>
        /// Checks to see if the ArgumentTypes property is set.
        /// </summary>
        internal bool IsSetArgumentTypes() => this.ArgumentTypes != null && (this.ArgumentTypes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property AvailableMethods. 
        /// <para>
        /// The methods that you can call on the result of the check, keyed by method name. For
        /// example, <c>CheckPoint::Custom</c> offers <c>allowed</c>, and checks with categories
        /// offer aggregations such as <c>maxConfidenceScore</c> and <c>count</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public Dictionary<string, PolicyInformationProviderMethod> AvailableMethods { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, PolicyInformationProviderMethod>() : null;

        /// <summary>
        /// Checks to see if the AvailableMethods property is set.
        /// </summary>
        internal bool IsSetAvailableMethods() => this.AvailableMethods != null && (this.AvailableMethods.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property OutputType. 
        /// <para>
        /// The type of the result that the check returns.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PolicyInformationProviderParameterType OutputType { get; set; }

        /// <summary>
        /// Checks to see if the OutputType property is set.
        /// </summary>
        internal bool IsSetOutputType() => this.OutputType != null;
    }
}
