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
    /// This is the response object from the CreateWorkloadIdentityProvider operation.
    /// </summary>
    public partial class CreateWorkloadIdentityProviderResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The Amazon Resource Name (ARN) specifying the provider, for example <c>arn:aws:iam::111122223333:workload-identity-provider/PaymentsProd</c>.
        /// For more information about ARNs, see <a href="https://docs.aws.amazon.com/general/latest/gr/aws-arns-and-namespaces.html">Amazon
        /// Resource Names (ARNs)</a> in the <i>Amazon Web Services General Reference</i>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property CreateDate. 
        /// <para>
        /// The date and time, in ISO 8601 date-time format, when the provider was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreateDate { get; set; }

        /// <summary>
        /// Checks to see if the CreateDate property is set.
        /// </summary>
        internal bool IsSetCreateDate() => this.CreateDate.HasValue;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the provider. Present only when the provider carries one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 255)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property OutboundSigners. 
        /// <para>
        /// The provider's outbound signing material. On a create this carries the JWT signers
        /// only, one for each supported signing algorithm, plus the publishing endpoints. The
        /// <c>X509</c> list is empty, because you attach a certificate authority after the provider
        /// exists. Present only when the provider holds signing material.
        /// </para>
        /// </summary>
        public WorkloadIdentityOutboundSigners OutboundSigners { get; set; }

        /// <summary>
        /// Checks to see if the OutboundSigners property is set.
        /// </summary>
        internal bool IsSetOutboundSigners() => this.OutboundSigners != null;

        /// <summary>
        /// Gets and sets the property ProviderId. 
        /// <para>
        /// The unique identifier of the provider, which does not change for the life of the provider.
        /// IAM prefixes it with <c>AWPA</c> for an account-scoped provider and <c>AWPO</c> for
        /// an organization-scoped provider.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 16, Max = 128)]
        public string ProviderId { get; set; }

        /// <summary>
        /// Checks to see if the ProviderId property is set.
        /// </summary>
        internal bool IsSetProviderId() => this.ProviderId != null;

        /// <summary>
        /// Gets and sets the property ProviderName. 
        /// <para>
        /// The friendly name of the provider, as supplied on the request.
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
        /// The resolved scope of the provider, so <c>ACCOUNT</c> is reported when the request
        /// omitted it.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public WorkloadIdentityProviderScopeType ResourceScope { get; set; }

        /// <summary>
        /// Checks to see if the ResourceScope property is set.
        /// </summary>
        internal bool IsSetResourceScope() => this.ResourceScope != null;

        /// <summary>
        /// Gets and sets the property Scheme. 
        /// <para>
        /// The naming scheme of the provider. <c>SPIFFE</c> roots every identifier at the provider's
        /// domain, and <c>NONE</c> renders the path alone.
        /// </para>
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
        /// The tags attached to the provider. Present only when the provider carries tags. For
        /// more information about tagging, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_tags.html">Tagging
        /// IAM resources</a> in the <i>IAM User Guide</i>.
        /// </para>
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
        /// The domain that roots the identifiers minted under the provider. Present only when
        /// a domain is claimed.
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
