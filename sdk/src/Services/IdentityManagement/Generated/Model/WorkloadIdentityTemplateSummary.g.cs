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
    /// Contains information about one workload identity template, as the template appears
    /// on a <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_ListWorkloadIdentityTemplates.html">ListWorkloadIdentityTemplates</a>
    /// page.
    /// 
    ///  
    /// <para>
    /// The summary does not carry the attestation policy or the tags. Both are read through
    /// their own operations, <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_GetWorkloadIdentityTemplateAttestationPolicy.html">GetWorkloadIdentityTemplateAttestationPolicy</a>
    /// and <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_ListWorkloadIdentityTemplateTags.html">ListWorkloadIdentityTemplateTags</a>.
    /// </para>
    /// </summary>
    public partial class WorkloadIdentityTemplateSummary
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The template's own Amazon Resource Name (ARN). For more information about ARNs, see
        /// <a href="https://docs.aws.amazon.com/general/latest/gr/aws-arns-and-namespaces.html">Amazon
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
        /// The description of the template.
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
        /// The name of the template, and the leaf of its own resource ARN.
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
        /// The namespace the pattern sits under.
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
        /// The scope the template is stored at.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public WorkloadIdentityResourceScopeType ResourceScope { get; set; }

        /// <summary>
        /// Checks to see if the ResourceScope property is set.
        /// </summary>
        internal bool IsSetResourceScope() => this.ResourceScope != null;

        /// <summary>
        /// Gets and sets the property WorkloadIdentityProviderArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the provider the template was created under.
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
