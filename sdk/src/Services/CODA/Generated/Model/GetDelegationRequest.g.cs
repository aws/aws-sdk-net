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

namespace Amazon.CODA.Model
{
    /// <summary>
    /// Container for the parameters to the GetDelegation operation. Returns the specified
    /// delegation, including the permissions that each capability provisions.
    /// </summary>
    public partial class GetDelegationRequest : AmazonCODARequest
    {
        /// <summary>
        /// Gets and sets the property DelegationArn. 
        /// <para>
        /// The ARN of the delegation to return.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string DelegationArn { get; set; }

        /// <summary>
        /// Checks to see if the DelegationArn property is set.
        /// </summary>
        internal bool IsSetDelegationArn() => this.DelegationArn != null;
    }
}
