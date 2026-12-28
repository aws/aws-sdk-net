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

namespace Amazon.KiroAdmin.Model
{
    /// <summary>
    /// An IAM Identity Center instance to use as a profile's identity source.
    /// </summary>
    public partial class SSOIdentitySource
    {
        /// <summary>
        /// Gets and sets the property InstanceArn. The Amazon Resource Name (ARN) of the IAM
        /// Identity Center instance.
        /// </summary>
        [AWSProperty(Required = true, Min = 10, Max = 1224)]
        public string InstanceArn { get; set; }

        /// <summary>
        /// Checks to see if the InstanceArn property is set.
        /// </summary>
        internal bool IsSetInstanceArn() => this.InstanceArn != null;

        /// <summary>
        /// Gets and sets the property SsoRegion. The AWS Region of the IAM Identity Center instance.
        /// Required when you create a profile.
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string SsoRegion { get; set; }

        /// <summary>
        /// Checks to see if the SsoRegion property is set.
        /// </summary>
        internal bool IsSetSsoRegion() => this.SsoRegion != null;
    }
}
