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
    /// Container for the parameters to the CreateWorkloadIdentityTemplate operation. Creates
    /// a workload identity template under a workload identity provider. <para> The operation
    /// accepts two mutually exclusive modes, and the member you supply decides which one
    /// you are in. <c>TemplateDefinition</c> puts the request in template definition mode,
    /// and <c>PathPattern</c> puts it in direct authoring mode. </para> <para> Use template
    /// definition mode when a service-owned definition already covers the workload you are
    /// onboarding. IAM then renders the pattern and the attestation policy for you, so there
    /// is less to get wrong. Use direct authoring mode when no definition covers your case,
    /// or when you need a pattern or an attestation policy that the available definitions
    /// do not offer. </para> <ul> <li> <para> <b>Template definition mode</b> – You name
    /// a service-owned definition through <c>TemplateDefinition</c> and supply only the values
    /// that definition leaves open. <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_WorkloadIdentityTemplateDefinitionType.html">WorkloadIdentityTemplateDefinitionType</a>
    /// carries which values a given definition leaves open and the name it gives each one.
    /// IAM renders <c>PathPattern</c> and <c>AttestationPolicy</c> from the definition, so
    /// you author neither. In this mode, <c>Tags</c> is the only other request parameter
    /// you can supply. </para> </li> <li> <para> <b>Direct authoring mode</b> – You must
    /// supply <c>Name</c>, <c>WorkloadIdentityProviderArn</c> and <c>PathPattern</c> yourself,
    /// and you can supply <c>Description</c>, <c>PathPrefix</c>, <c>AttestationPolicy</c>
    /// and <c>Tags</c>. </para> </li> </ul> <para> Because the two modes make different members
    /// mandatory, no member of this request is unconditionally required, and every parameter
    /// below therefore reads <c>Required: No</c>. The per-mode rules are what govern. <c>TemplateDefinition</c>
    /// is required in template definition mode and forbidden in direct authoring mode. <c>Name</c>,
    /// <c>WorkloadIdentityProviderArn</c> and <c>PathPattern</c> are required in direct authoring
    /// mode and forbidden in template definition mode, where IAM renders all three from the
    /// definition. </para> <para> <c>AttestationPolicy</c> is optional on this operation.
    /// A policy supplied here is equivalent to one supplied later by <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_PutWorkloadIdentityTemplateAttestationPolicy.html">PutWorkloadIdentityTemplateAttestationPolicy</a>,
    /// and a template created without one admits nothing until a policy is set. </para>
    /// </summary>
    public partial class CreateWorkloadIdentityTemplateRequest : AmazonIdentityManagementServiceRequest
    {
        /// <summary>
        /// Gets and sets the property AttestationPolicy. 
        /// <para>
        /// The attestation policy that decides which workloads can be attested through the template.
        /// A policy supplied here is equivalent to one supplied later by <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_PutWorkloadIdentityTemplateAttestationPolicy.html">PutWorkloadIdentityTemplateAttestationPolicy</a>.
        /// </para>
        ///  
        /// <para>
        /// Forbidden in template definition mode, where the service renders the policy from the
        /// definition.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 131072)]
        public string AttestationPolicy { get; set; }

        /// <summary>
        /// Checks to see if the AttestationPolicy property is set.
        /// </summary>
        internal bool IsSetAttestationPolicy() => this.AttestationPolicy != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the template. If you omit it, the template carries no description
        /// and responses omit the <c>Description</c> element.
        /// </para>
        ///  
        /// <para>
        /// Forbidden in template definition mode.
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
        /// The name of the template. It is the leaf of the template's own resource ARN and it
        /// does not appear in any rendered identifier.
        /// </para>
        ///  
        /// <para>
        /// Required in direct authoring mode, and forbidden in template definition mode.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property PathPattern. 
        /// <para>
        /// The pattern that workload identifiers are rendered from. For the pattern grammar,
        /// and for the checks the regular expression cannot express, see <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_WorkloadIdentityTemplatePathPatternType.html">WorkloadIdentityTemplatePathPatternType</a>.
        /// </para>
        ///  
        /// <para>
        /// Required in direct authoring mode, and forbidden in template definition mode, where
        /// the service renders it from the definition.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 16384)]
        public string PathPattern { get; set; }

        /// <summary>
        /// Checks to see if the PathPattern property is set.
        /// </summary>
        internal bool IsSetPathPattern() => this.PathPattern != null;

        /// <summary>
        /// Gets and sets the property PathPrefix. 
        /// <para>
        /// The namespace between the provider's naming root and the rendered pattern. Segments
        /// only, with no leading slash, no trailing slash and no empty segment.
        /// </para>
        ///  
        /// <para>
        /// Forbidden in template definition mode.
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
        /// The scope the template is created at. An <c>ORGANIZATION</c>-scoped template belongs
        /// to your organization. If you do not include this parameter, it defaults to <c>ACCOUNT</c>.
        /// </para>
        ///  
        /// <para>
        /// An <c>ORGANIZATION</c>-scoped template must reference an organization-scoped provider.
        /// An <c>ACCOUNT</c>-scoped template can reference an account-scoped provider in your
        /// account or an organization-scoped provider in your organization.
        /// </para>
        ///  
        /// <para>
        /// Forbidden in template definition mode.
        /// </para>
        /// </summary>
        public WorkloadIdentityResourceScopeType ResourceScope { get; set; }

        /// <summary>
        /// Checks to see if the ResourceScope property is set.
        /// </summary>
        internal bool IsSetResourceScope() => this.ResourceScope != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// A list of tags that you want to attach to the new template. Each tag consists of a
        /// key name and an associated value. Tag keys are case sensitive, and two tag keys that
        /// differ only in case are rejected with <c>InvalidInputException</c>. For more information
        /// about tagging, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_tags.html">Tagging
        /// IAM resources</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <c>Tags</c> is accepted in both modes. A template definition never carries tags of
        /// its own.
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
        /// Gets and sets the property TemplateDefinition. 
        /// <para>
        /// The service-owned definition to render the template from, carrying only the values
        /// that definition leaves open. For the values a definition leaves open and the name
        /// of each, see <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_WorkloadIdentityTemplateDefinitionType.html">WorkloadIdentityTemplateDefinitionType</a>.
        /// </para>
        ///  
        /// <para>
        /// Supplying this parameter selects template definition mode. It is forbidden in direct
        /// authoring mode.
        /// </para>
        /// </summary>
        public WorkloadIdentityTemplateDefinitionType TemplateDefinition { get; set; }

        /// <summary>
        /// Checks to see if the TemplateDefinition property is set.
        /// </summary>
        internal bool IsSetTemplateDefinition() => this.TemplateDefinition != null;

        /// <summary>
        /// Gets and sets the property WorkloadIdentityProviderArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the workload identity provider to create the template
        /// under.
        /// </para>
        ///  
        /// <para>
        /// Required in direct authoring mode, and forbidden in template definition mode, where
        /// the service renders it from the definition.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string WorkloadIdentityProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the WorkloadIdentityProviderArn property is set.
        /// </summary>
        internal bool IsSetWorkloadIdentityProviderArn() => this.WorkloadIdentityProviderArn != null;
    }
}
