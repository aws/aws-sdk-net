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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// Identity Center specific configuration.
    /// </summary>
    public partial class IdentityCenterConfiguration
    {
        /// <summary>
        /// Gets and sets the property CrossRegionConfiguration. Cross-Region Identity Center
        /// access for Spaces in this domain.
        /// </summary>
        public IdentityCenterCrossRegionConfiguration CrossRegionConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the CrossRegionConfiguration property is set.
        /// </summary>
        internal bool IsSetCrossRegionConfiguration() => this.CrossRegionConfiguration != null;

        /// <summary>
        /// Gets and sets the property IdentityCenterInstanceArn. Identity Center instance ARN
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string IdentityCenterInstanceArn { get; set; }

        /// <summary>
        /// Checks to see if the IdentityCenterInstanceArn property is set.
        /// </summary>
        internal bool IsSetIdentityCenterInstanceArn() => this.IdentityCenterInstanceArn != null;
    }
}
