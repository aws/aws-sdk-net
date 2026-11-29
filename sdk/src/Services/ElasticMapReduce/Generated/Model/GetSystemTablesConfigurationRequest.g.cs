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

namespace Amazon.ElasticMapReduce.Model
{
    /// <summary>
    /// Container for the parameters to the GetSystemTablesConfiguration operation. Returns
    /// the system tables configuration of your account in the current Region. For each Amazon
    /// EMR platform, the response shows which system tables are enabled, how they are encrypted,
    /// and the status of each table. You can request a single platform.
    /// </summary>
    public partial class GetSystemTablesConfigurationRequest : AmazonElasticMapReduceRequest
    {
        /// <summary>
        /// Gets and sets the property Platform. 
        /// <para>
        /// The platform to return. If you omit it, the response includes every platform.
        /// </para>
        /// </summary>
        public SystemTablesPlatform Platform { get; set; }

        /// <summary>
        /// Checks to see if the Platform property is set.
        /// </summary>
        internal bool IsSetPlatform() => this.Platform != null;
    }
}
