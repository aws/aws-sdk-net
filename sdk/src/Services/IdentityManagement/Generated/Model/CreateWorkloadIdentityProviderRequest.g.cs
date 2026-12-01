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
    /// Container for the parameters to the CreateWorkloadIdentityProvider operation. Creates
    /// a workload identity provider in your account or in your organization, according to
    /// <c>ResourceScope</c>. A provider is the issuer and the trust boundary for every workload
    /// identifier minted under it. <para> The provider's name must be unique within the collection
    /// it is created in. A name conflict returns <c>EntityAlreadyExistsException</c>. </para>
    /// <para> IAM creates one JSON Web Token (JWT) outbound signer for each supported signing
    /// algorithm along with the provider. </para>
    /// </summary>
    public partial class CreateWorkloadIdentityProviderRequest : AmazonIdentityManagementServiceRequest
    {
        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the provider. If you omit it, the provider carries no description
        /// and responses omit the <c>Description</c> element.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 255)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property ProviderName. 
        /// <para>
        /// The friendly name of the provider to create. The name must be unique within the collection
        /// the provider is created in, and it becomes the resource name segment of the provider's
        /// ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string ProviderName { get; set; }

        /// <summary>
        /// Checks to see if the ProviderName property is set.
        /// </summary>
        internal bool IsSetProviderName() => this.ProviderName != null;

        /// <summary>
        /// Gets and sets the property ResourceScope. 
        /// <para>
        /// The scope the provider is created at, which is fixed at creation. <c>ACCOUNT</c> creates
        /// the provider in your account and <c>ORGANIZATION</c> creates it in your organization.
        /// If you do not include this parameter, it defaults to <c>ACCOUNT</c>.
        /// </para>
        /// </summary>
        public WorkloadIdentityProviderScopeType ResourceScope { get; set; }

        /// <summary>
        /// Checks to see if the ResourceScope property is set.
        /// </summary>
        internal bool IsSetResourceScope() => this.ResourceScope != null;

        /// <summary>
        /// Gets and sets the property Scheme. 
        /// <para>
        /// The naming scheme of the identifiers minted under the provider.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>SPIFFE</c> – Renders the identifier in the form defined by SPIFFE (Secure Production
        /// Identity Framework For Everyone), an open standard for workload identity, rooted at
        /// the provider's <c>WorkloadIdentityDomain</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NONE</c> – Renders the path alone, with neither the <c>spiffe://</c> prefix nor
        /// the domain.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public WorkloadIdentityProviderSchemeType Scheme { get; set; }

        /// <summary>
        /// Checks to see if the Scheme property is set.
        /// </summary>
        internal bool IsSetScheme() => this.Scheme != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// A list of tags that you want to attach to the new provider. Each tag consists of a
        /// key name and an associated value. Both members of a tag are required. Tag keys are
        /// case sensitive, and two tag keys that differ only in case are rejected with <c>InvalidInputException</c>.
        /// For more information about tagging, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_tags.html">Tagging
        /// IAM resources</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        /// If any one of the tags is invalid or if you exceed the allowed maximum number of tags,
        /// then the entire request fails and the resource is not created.
        /// </para>
        ///  </note>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property WorkloadIdentityDomain. 
        /// <para>
        /// The domain that roots the identifiers minted under the provider. Use lowercase characters
        /// only.
        /// </para>
        ///  
        /// <para>
        /// This parameter is required when <c>Scheme</c> is <c>SPIFFE</c>, because the domain
        /// is the naming root rendered into every identifier. Do not include it when <c>Scheme</c>
        /// is <c>NONE</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string WorkloadIdentityDomain { get; set; }

        /// <summary>
        /// Checks to see if the WorkloadIdentityDomain property is set.
        /// </summary>
        internal bool IsSetWorkloadIdentityDomain() => this.WorkloadIdentityDomain != null;
    }
}
