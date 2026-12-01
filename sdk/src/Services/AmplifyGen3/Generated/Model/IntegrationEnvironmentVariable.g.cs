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
    /// An environment variable provided by an integration.
    /// </summary>
    public partial class IntegrationEnvironmentVariable
    {
        /// <summary>
        /// Gets and sets the property Key. 
        /// <para>
        /// The key of the environment variable.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Key { get; set; }

        /// <summary>
        /// Checks to see if the Key property is set.
        /// </summary>
        internal bool IsSetKey() => this.Key != null;

        /// <summary>
        /// Gets and sets the property KeyOverride. 
        /// <para>
        /// An alternate key to expose the environment variable under in your environment.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string KeyOverride { get; set; }

        /// <summary>
        /// Checks to see if the KeyOverride property is set.
        /// </summary>
        internal bool IsSetKeyOverride() => this.KeyOverride != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of the environment variable.
        /// </para>
        /// </summary>
        public EnvironmentVariableType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property Value. 
        /// <para>
        /// The value of the environment variable. Omitted for secrets.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4096)]
        public string Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
