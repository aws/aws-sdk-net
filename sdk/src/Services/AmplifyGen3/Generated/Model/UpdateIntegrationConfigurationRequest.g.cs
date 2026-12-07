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
    /// Container for the parameters to the UpdateIntegrationConfiguration operation. Updates
    /// an integration configuration.
    /// </summary>
    public partial class UpdateIntegrationConfigurationRequest : AmazonAmplifyGen3Request
    {
        /// <summary>
        /// Gets and sets the property EnvironmentVariables. 
        /// <para>
        /// The environment variables.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public List<IntegrationEnvironmentVariableInput> EnvironmentVariables { get; set; } = AWSConfigs.InitializeCollections ? new List<IntegrationEnvironmentVariableInput>() : null;

        /// <summary>
        /// Checks to see if the EnvironmentVariables property is set.
        /// </summary>
        internal bool IsSetEnvironmentVariables() => this.EnvironmentVariables != null && (this.EnvironmentVariables.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IntegrationName. 
        /// <para>
        /// The name of the integration.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 140)]
        public string IntegrationName { get; set; }

        /// <summary>
        /// Checks to see if the IntegrationName property is set.
        /// </summary>
        internal bool IsSetIntegrationName() => this.IntegrationName != null;

        /// <summary>
        /// Gets and sets the property IntegrationTypeId. 
        /// <para>
        /// The ID of the integration type.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string IntegrationTypeId { get; set; }

        /// <summary>
        /// Checks to see if the IntegrationTypeId property is set.
        /// </summary>
        internal bool IsSetIntegrationTypeId() => this.IntegrationTypeId != null;

        /// <summary>
        /// Gets and sets the property RemoveEnvironmentVariableKeys. 
        /// <para>
        /// The keys of the environment variables to remove.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public List<string> RemoveEnvironmentVariableKeys { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the RemoveEnvironmentVariableKeys property is set.
        /// </summary>
        internal bool IsSetRemoveEnvironmentVariableKeys() => this.RemoveEnvironmentVariableKeys != null && (this.RemoveEnvironmentVariableKeys.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ResourceConfiguration. 
        /// <para>
        /// The resource configuration for the integration.
        /// </para>
        /// </summary>
        public ResourceConfiguration ResourceConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ResourceConfiguration property is set.
        /// </summary>
        internal bool IsSetResourceConfiguration() => this.ResourceConfiguration != null;
    }
}
