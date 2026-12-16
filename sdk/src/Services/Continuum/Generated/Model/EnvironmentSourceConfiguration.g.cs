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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// GA source configuration for code and customer-authored context.
    /// </summary>
    public partial class EnvironmentSourceConfiguration
    {
        /// <summary>
        /// Gets and sets the property RepositorySources. 
        /// <para>
        /// The repository Sources.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public List<EnvironmentRepositorySource> RepositorySources { get; set; } = AWSConfigs.InitializeCollections ? new List<EnvironmentRepositorySource>() : null;

        /// <summary>
        /// Checks to see if the RepositorySources property is set.
        /// </summary>
        internal bool IsSetRepositorySources() => this.RepositorySources != null && (this.RepositorySources.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property S3Sources. 
        /// <para>
        /// The s3 Sources.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1)]
        public List<EnvironmentS3IntegrationSource> S3Sources { get; set; } = AWSConfigs.InitializeCollections ? new List<EnvironmentS3IntegrationSource>() : null;

        /// <summary>
        /// Checks to see if the S3Sources property is set.
        /// </summary>
        internal bool IsSetS3Sources() => this.S3Sources != null && (this.S3Sources.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
