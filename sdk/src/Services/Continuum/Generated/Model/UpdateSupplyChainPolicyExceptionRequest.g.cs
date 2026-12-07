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
    /// Container for the parameters to the UpdateSupplyChainPolicyException operation. Replaces
    /// the mutable fields of an active policy exception: the rules it suppresses, the package
    /// it applies to, the justification, and the expiry time. The name and the referenced
    /// policy can't be changed, and an expired exception can't be updated. The exception's
    /// ID, ARN, and tags don't change.
    /// </summary>
    public partial class UpdateSupplyChainPolicyExceptionRequest : AmazonContinuumRequest
    {
        /// <summary>
        /// Gets and sets the property Exception. 
        /// <para>
        /// The updated policy exception. The name and policyArn must match the existing exception.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SupplyChainPolicyException Exception { get; set; }

        /// <summary>
        /// Checks to see if the Exception property is set.
        /// </summary>
        internal bool IsSetException() => this.Exception != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The ID of the policy exception to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;
    }
}
