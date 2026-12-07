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
    /// Describes the type of an argument or result of a guardrail check or method.
    /// </summary>
    public partial class PolicyInformationProviderParameterType
    {
        /// <summary>
        /// Gets and sets the property Fields. 
        /// <para>
        /// The fields and their types, keyed by field name, when <c>parameterType</c> is <c>record</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 35)]
        public Dictionary<string, PolicyInformationProviderParameterType> Fields { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, PolicyInformationProviderParameterType>() : null;

        /// <summary>
        /// Checks to see if the Fields property is set.
        /// </summary>
        internal bool IsSetFields() => this.Fields != null && (this.Fields.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Items. 
        /// <para>
        /// The type of the elements, when <c>parameterType</c> is <c>set</c>.
        /// </para>
        /// </summary>
        public PolicyInformationProviderParameterType Items { get; set; }

        /// <summary>
        /// Checks to see if the Items property is set.
        /// </summary>
        internal bool IsSetItems() => this.Items != null;

        /// <summary>
        /// Gets and sets the property ParameterType. 
        /// <para>
        /// The kind of value. Valid values:
        /// </para>
        ///  <dl> <dt>string</dt> <dd> 
        /// <para>
        /// A string.
        /// </para>
        ///  </dd> <dt>integer</dt> <dd> 
        /// <para>
        /// An integer.
        /// </para>
        ///  </dd> <dt>long</dt> <dd> 
        /// <para>
        /// A long integer.
        /// </para>
        ///  </dd> <dt>bool</dt> <dd> 
        /// <para>
        /// A Boolean value.
        /// </para>
        ///  </dd> <dt>decimal</dt> <dd> 
        /// <para>
        /// A decimal number.
        /// </para>
        ///  </dd> <dt>set</dt> <dd> 
        /// <para>
        /// A set of values of the type in <c>items</c>.
        /// </para>
        ///  </dd> <dt>record</dt> <dd> 
        /// <para>
        /// A record with the fields in <c>fields</c>.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        [AWSProperty(Required = true)]
        public PolicyInformationProviderParameterTypeName ParameterType { get; set; }

        /// <summary>
        /// Checks to see if the ParameterType property is set.
        /// </summary>
        internal bool IsSetParameterType() => this.ParameterType != null;

        /// <summary>
        /// Gets and sets the property Required. 
        /// <para>
        /// The names of the fields that are always present, when <c>parameterType</c> is <c>record</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 35)]
        public List<string> Required { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Required property is set.
        /// </summary>
        internal bool IsSetRequired() => this.Required != null && (this.Required.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
