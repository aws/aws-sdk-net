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

namespace Amazon.EKS.Model
{
    /// <summary>
    /// The workload identity configuration for an EKS Pod Identity association.
    /// </summary>
    public partial class WorkloadIdentityConfigRequest
    {
        /// <summary>
        /// Gets and sets the property Enabled. 
        /// <para>
        /// Whether workload identity is enabled for the association. This value is required when
        /// you include <c>workloadIdentityConfig</c> in a create request. When you update an
        /// association, omit this value to keep the current value.
        /// </para>
        /// </summary>
        public bool? Enabled { get; set; }

        /// <summary>
        /// Checks to see if the Enabled property is set.
        /// </summary>
        internal bool IsSetEnabled() => this.Enabled.HasValue;

        /// <summary>
        /// Gets and sets the property ProviderArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the IAM Workload Identity Provider to use for the
        /// association. The provider is the authority that issues the workload's identity context.
        /// It can be in the same Amazon Web Services account as the cluster, or it can be an
        /// organization-level provider. Provide <c>providerArn</c> and <c>templateArn</c> together.
        /// </para>
        /// </summary>
        public string ProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the ProviderArn property is set.
        /// </summary>
        internal bool IsSetProviderArn() => this.ProviderArn != null;

        /// <summary>
        /// Gets and sets the property TemplateArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the IAM workload identity template to use for the
        /// association. The template defines how attested facts about the workload, such as its
        /// Kubernetes namespace, service account, and Pod, are rendered into the workload's SPIFFE
        /// ID. The template's policy defines the attestation that a Pod must satisfy to receive
        /// a workload identity.
        /// </para>
        ///  
        /// <para>
        /// The template must be in the same Amazon Web Services account as the cluster. Provide
        /// <c>templateArn</c> and <c>providerArn</c> together.
        /// </para>
        /// </summary>
        public string TemplateArn { get; set; }

        /// <summary>
        /// Checks to see if the TemplateArn property is set.
        /// </summary>
        internal bool IsSetTemplateArn() => this.TemplateArn != null;
    }
}
