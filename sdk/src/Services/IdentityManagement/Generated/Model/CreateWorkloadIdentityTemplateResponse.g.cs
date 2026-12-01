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
    /// This is the response object from the CreateWorkloadIdentityTemplate operation.
    /// </summary>
    public partial class CreateWorkloadIdentityTemplateResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The template's own Amazon Resource Name (ARN). <c>Name</c> is its leaf. For more information
        /// about ARNs, see <a href="https://docs.aws.amazon.com/general/latest/gr/aws-arns-and-namespaces.html">Amazon
        /// Resource Names (ARNs)</a> in the <i>Amazon Web Services General Reference</i>.
        /// </para>
        ///  
        /// <para>
        /// For an <c>ORGANIZATION</c>-scoped template, the account segment of the ARN is the
        /// organization ID, for example <c>arn:aws:iam::o-abc123def4:workload-identity-template/PaymentsFleet</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property AttestationPolicy. 
        /// <para>
        /// The attestation policy set by this call. Echoed when a policy was set by this call,
        /// and omitted otherwise.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 131072)]
        public string AttestationPolicy { get; set; }

        /// <summary>
        /// Checks to see if the AttestationPolicy property is set.
        /// </summary>
        internal bool IsSetAttestationPolicy() => this.AttestationPolicy != null;

        /// <summary>
        /// Gets and sets the property CreateDate. 
        /// <para>
        /// The date and time, in ISO 8601 date-time format, when the template was created.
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
        /// The description of the template. Omitted when none was supplied.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1000)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the template. In template definition mode, the service renders it from
        /// the definition.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property PathPattern. 
        /// <para>
        /// The pattern that workload identifiers are rendered from.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 16384)]
        public string PathPattern { get; set; }

        /// <summary>
        /// Checks to see if the PathPattern property is set.
        /// </summary>
        internal bool IsSetPathPattern() => this.PathPattern != null;

        /// <summary>
        /// Gets and sets the property PathPrefix. 
        /// <para>
        /// The namespace the pattern sits under. Omitted when none was supplied.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string PathPrefix { get; set; }

        /// <summary>
        /// Checks to see if the PathPrefix property is set.
        /// </summary>
        internal bool IsSetPathPrefix() => this.PathPrefix != null;

        /// <summary>
        /// Gets and sets the property ResourceScope. 
        /// <para>
        /// The resolved scope, so you learn which scope applied even when you omitted the parameter.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public WorkloadIdentityResourceScopeType ResourceScope { get; set; }

        /// <summary>
        /// Checks to see if the ResourceScope property is set.
        /// </summary>
        internal bool IsSetResourceScope() => this.ResourceScope != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags attached to the template. Omitted when no tags were supplied. For more information
        /// about tagging, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_tags.html">Tagging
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
        /// Gets and sets the property TemplateId. 
        /// <para>
        /// The template's immutable identifier, which is distinct from its ARN. IAM prefixes
        /// it with <c>AWTA</c> for an account-scoped template and <c>AWTO</c> for an organization-scoped
        /// template. A template that is deleted and recreated under the same name keeps the ARN
        /// but gets a new identifier.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 16, Max = 128)]
        public string TemplateId { get; set; }

        /// <summary>
        /// Checks to see if the TemplateId property is set.
        /// </summary>
        internal bool IsSetTemplateId() => this.TemplateId != null;

        /// <summary>
        /// Gets and sets the property WorkloadIdentityProviderArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the provider the template was created under. In
        /// template definition mode, the service renders it from the definition.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string WorkloadIdentityProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the WorkloadIdentityProviderArn property is set.
        /// </summary>
        internal bool IsSetWorkloadIdentityProviderArn() => this.WorkloadIdentityProviderArn != null;
    }
}
