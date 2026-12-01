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
    /// Identity store information returned in responses, includes the service-created application
    /// ARN.
    /// </summary>
    public partial class IdentityStoreInfo
    {
        /// <summary>
        /// Gets and sets the property ApplicationArn. 
        /// <para>
        /// The IAM Identity Center application ARN—created and managed by AWS Assurance.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string ApplicationArn { get; set; }

        /// <summary>
        /// Checks to see if the ApplicationArn property is set.
        /// </summary>
        internal bool IsSetApplicationArn() => this.ApplicationArn != null;

        /// <summary>
        /// Gets and sets the property IdentityCenterRole. 
        /// <para>
        /// The IAM role assumed through Trusted Identity Propagation to issue temporary credentials
        /// for IAM Identity Center users.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string IdentityCenterRole { get; set; }

        /// <summary>
        /// Checks to see if the IdentityCenterRole property is set.
        /// </summary>
        internal bool IsSetIdentityCenterRole() => this.IdentityCenterRole != null;

        /// <summary>
        /// Gets and sets the property InstanceArn. 
        /// <para>
        /// The ARN of your IAM Identity Center instance, as provided at create or update time.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string InstanceArn { get; set; }

        /// <summary>
        /// Checks to see if the InstanceArn property is set.
        /// </summary>
        internal bool IsSetInstanceArn() => this.InstanceArn != null;

        /// <summary>
        /// Gets and sets the property Region. 
        /// <para>
        /// The AWS Region of the IAM Identity Center instance.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Region { get; set; }

        /// <summary>
        /// Checks to see if the Region property is set.
        /// </summary>
        internal bool IsSetRegion() => this.Region != null;
    }
}
