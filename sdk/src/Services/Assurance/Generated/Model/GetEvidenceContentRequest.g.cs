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
    /// Container for the parameters to the GetEvidenceContent operation. Returns the content
    /// of an evidence item.
    /// </summary>
    public partial class GetEvidenceContentRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property EnvironmentArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of this governance environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 2048)]
        public string EnvironmentArn { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentArn property is set.
        /// </summary>
        internal bool IsSetEnvironmentArn() => this.EnvironmentArn != null;

        /// <summary>
        /// Gets and sets the property EvidenceId. 
        /// <para>
        /// The unique identifier of the evidence item.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string EvidenceId { get; set; }

        /// <summary>
        /// Checks to see if the EvidenceId property is set.
        /// </summary>
        internal bool IsSetEvidenceId() => this.EvidenceId != null;

        /// <summary>
        /// Gets and sets the property EvidenceVersion. 
        /// <para>
        /// The version of the evidence to get. To get the latest version, omit this parameter.
        /// </para>
        /// </summary>
        public int? EvidenceVersion { get; set; }

        /// <summary>
        /// Checks to see if the EvidenceVersion property is set.
        /// </summary>
        internal bool IsSetEvidenceVersion() => this.EvidenceVersion.HasValue;

        /// <summary>
        /// Gets and sets the property Project. 
        /// <para>
        /// The name of the project.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Project { get; set; }

        /// <summary>
        /// Checks to see if the Project property is set.
        /// </summary>
        internal bool IsSetProject() => this.Project != null;
    }
}
