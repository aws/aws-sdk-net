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

namespace Amazon.IdentityManagement.Model
{
    /// <summary>
    /// Container for the parameters to the PutWorkloadIdentityTemplateAttestationPolicy operation.
    /// Sets a workload identity template's attestation policy. The operation is an upsert,
    /// so any previous policy is superseded.
    /// </summary>
    public partial class PutWorkloadIdentityTemplateAttestationPolicyRequest : AmazonIdentityManagementServiceRequest
    {
        /// <summary>
        /// Gets and sets the property AttestationPolicy. 
        /// <para>
        /// The attestation policy to set on the template.
        /// </para>
        ///  
        /// <para>
        /// The policy's conditions must fit the template's stored <c>PathPattern</c>. A policy
        /// that does not returns <c>InvalidInputException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 131072)]
        public string AttestationPolicy { get; set; }

        /// <summary>
        /// Checks to see if the AttestationPolicy property is set.
        /// </summary>
        internal bool IsSetAttestationPolicy() => this.AttestationPolicy != null;

        /// <summary>
        /// Gets and sets the property WorkloadIdentityTemplateArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the template whose policy is set.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string WorkloadIdentityTemplateArn { get; set; }

        /// <summary>
        /// Checks to see if the WorkloadIdentityTemplateArn property is set.
        /// </summary>
        internal bool IsSetWorkloadIdentityTemplateArn() => this.WorkloadIdentityTemplateArn != null;
    }
}
