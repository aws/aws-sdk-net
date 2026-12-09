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

namespace Amazon.IoTSiteWise.Model
{
    /// <summary>
    /// Configures how long artifacts from failed pipeline executions are retained.
    /// </summary>
    public partial class ArtifactsPersistenceConfiguration
    {
        /// <summary>
        /// Gets and sets the property FailedExecutionRetentionInHours. 
        /// <para>
        /// The number of hours to retain artifacts from a failed pipeline execution. Specify
        /// 0 to delete artifacts when the execution fails.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 168)]
        public int? FailedExecutionRetentionInHours { get; set; }

        /// <summary>
        /// Checks to see if the FailedExecutionRetentionInHours property is set.
        /// </summary>
        internal bool IsSetFailedExecutionRetentionInHours() => this.FailedExecutionRetentionInHours.HasValue;
    }
}
