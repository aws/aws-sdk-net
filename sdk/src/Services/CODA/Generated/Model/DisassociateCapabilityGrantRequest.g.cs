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
    /// Container for the parameters to the DisassociateCapabilityGrant operation. Disassociates
    /// a capability grant from an access group. If the capability grant is not associated
    /// with the access group, the operation fails with <c>ResourceNotFoundException</c>.
    /// </summary>
    public partial class DisassociateCapabilityGrantRequest : AmazonCODARequest
    {
        /// <summary>
        /// Gets and sets the property AccessGroupArn. 
        /// <para>
        /// The ARN of the access group to disassociate the capability grant from.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string AccessGroupArn { get; set; }

        /// <summary>
        /// Checks to see if the AccessGroupArn property is set.
        /// </summary>
        internal bool IsSetAccessGroupArn() => this.AccessGroupArn != null;

        /// <summary>
        /// Gets and sets the property CapabilityGrantArn. 
        /// <para>
        /// The ARN of the capability grant to disassociate.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string CapabilityGrantArn { get; set; }

        /// <summary>
        /// Checks to see if the CapabilityGrantArn property is set.
        /// </summary>
        internal bool IsSetCapabilityGrantArn() => this.CapabilityGrantArn != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;
    }
}
