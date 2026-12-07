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
    /// Evidence that the service-managed malicious-package baseline matched the package.
    /// </summary>
    public partial class MandatoryBaselineEvidence
    {
        /// <summary>
        /// Gets and sets the property BaselineArn. 
        /// <para>
        /// The ARN of the service-managed policy that matched.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string BaselineArn { get; set; }

        /// <summary>
        /// Checks to see if the BaselineArn property is set.
        /// </summary>
        internal bool IsSetBaselineArn() => this.BaselineArn != null;

        /// <summary>
        /// Gets and sets the property VulnerabilityIds. 
        /// <para>
        /// The vulnerability IDs that Amazon Inspector associated with the package at evaluation
        /// time, returned unchanged. The list doesn't say which ID caused the malicious verdict.
        /// Pass any of them to GetVulnerability.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public List<string> VulnerabilityIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the VulnerabilityIds property is set.
        /// </summary>
        internal bool IsSetVulnerabilityIds() => this.VulnerabilityIds != null && (this.VulnerabilityIds.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
