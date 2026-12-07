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
    /// The resource configuration for an integration.
    /// </summary>
    public partial class ResourceConfiguration
    {
        /// <summary>
        /// Gets and sets the property Bedrock. 
        /// <para>
        /// The Amazon Bedrock integration resource configuration.
        /// </para>
        /// </summary>
        public BedrockConfiguration Bedrock { get; set; }

        /// <summary>
        /// Checks to see if the Bedrock property is set.
        /// </summary>
        internal bool IsSetBedrock() => this.Bedrock != null;

        /// <summary>
        /// Gets and sets the property Custom. 
        /// <para>
        /// The custom integration resource configuration.
        /// </para>
        /// </summary>
        public CustomConfiguration Custom { get; set; }

        /// <summary>
        /// Checks to see if the Custom property is set.
        /// </summary>
        internal bool IsSetCustom() => this.Custom != null;

        /// <summary>
        /// Gets and sets the property Dsql. 
        /// <para>
        /// The Amazon Aurora DSQL integration resource configuration.
        /// </para>
        /// </summary>
        public DsqlConfiguration Dsql { get; set; }

        /// <summary>
        /// Checks to see if the Dsql property is set.
        /// </summary>
        internal bool IsSetDsql() => this.Dsql != null;

        /// <summary>
        /// Gets and sets the property S3. 
        /// <para>
        /// The Amazon S3 integration resource configuration.
        /// </para>
        /// </summary>
        public S3Configuration S3 { get; set; }

        /// <summary>
        /// Checks to see if the S3 property is set.
        /// </summary>
        internal bool IsSetS3() => this.S3 != null;
    }
}
