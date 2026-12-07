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

namespace Amazon.SecurityToken.Model
{
    /// <summary>
    /// Container for the parameters to the IssueWorkloadIdentityContext operation. Issues
    /// a workload identity context for a workload that an Amazon Web Services service runs
    /// for you. The service passes the context to <a>AssumeRole</a> in <c>ProvidedContexts</c>
    /// to get temporary security credentials for the workload. The resulting role session
    /// has the workload identity. If the workload identity provider uses the SPIFFE naming
    /// scheme, your workload can then call <a>GetCertificate</a>, or <a>GetWebIdentityToken</a>
    /// with a <c>TokenType</c> of <c>JWT_SVID</c>. <para> Amazon Web Services services that
    /// run workloads call this operation with their own service credentials. You don't call
    /// it yourself. The service describes the workload in an attestation document, and names
    /// a workload identity template in <c>WorkloadIdentityTemplateArn</c>. Amazon Web Services
    /// STS builds the identity of the workload from the template and the attested values.
    /// </para> <para> The service must also name the account and the resource that it acts
    /// for, which Amazon Web Services STS makes available as the <c>aws:SourceAccount</c>
    /// and <c>aws:SourceArn</c> condition keys. For a template that an account owns, the
    /// source account must be that account. For one that an organization owns, the source
    /// account must be a member of that organization. </para> <para> Amazon Web Services
    /// STS issues the context only if the template has an attestation policy, and that policy
    /// allows the calling service to issue it for the attested values. The attestation policy
    /// sees each attested value as a condition key whose name begins with <c>aws:WorkloadAttestation/aws/</c>.
    /// If the policy doesn't allow the request, or the template doesn't exist, the request
    /// fails with <c>AccessDenied</c>. </para> <para> A context can be redeemed only by the
    /// service that requested it, with the same source account and source ARN, only for the
    /// role in <c>TargetRoleArn</c>, and only until <c>Expiration</c>. The role session that
    /// <c>AssumeRole</c> returns ends no later than <c>SessionExpiration</c>. The trust policy
    /// of the role must allow the <c>sts:AssumeRole</c> action for the calling service. </para>
    /// <note> <para> The <c>IssueWorkloadIdentityContext</c> API is not available on the
    /// STS global endpoint or in every partition. Send requests to an STS endpoint in an
    /// Amazon Web Services Region where the API is available. </para> </note>
    /// </summary>
    public partial class IssueWorkloadIdentityContextRequest : AmazonSecurityTokenServiceRequest
    {
        /// <summary>
        /// Gets and sets the property AttestationDocument. 
        /// <para>
        /// The facts that the calling service attests about the workload, as a JSON object. The
        /// keys and value types that the document can contain are set for each calling service.
        /// The document must be a single JSON object of up to 2,048 characters, with at least
        /// one key. Each value is a non-empty string of printable characters.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services STS records the attestation document in the CloudTrail event for
        /// the request, so don't put secrets in it. If the document isn't valid, the request
        /// fails with <c>InvalidAttestationDocumentException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string AttestationDocument { get; set; }

        /// <summary>
        /// Checks to see if the AttestationDocument property is set.
        /// </summary>
        internal bool IsSetAttestationDocument() => this.AttestationDocument != null;

        /// <summary>
        /// Gets and sets the property DurationSeconds. 
        /// <para>
        /// The time, in seconds, during which the calling service can pass the context to <c>AssumeRole</c>.
        /// The value can range from 60 seconds (1 minute) to 300 seconds (5 minutes). If you
        /// don't specify a value, the value is 60 seconds.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 60, Max = 300)]
        public int? DurationSeconds { get; set; }

        /// <summary>
        /// Checks to see if the DurationSeconds property is set.
        /// </summary>
        internal bool IsSetDurationSeconds() => this.DurationSeconds.HasValue;

        /// <summary>
        /// Gets and sets the property SessionDurationSeconds. 
        /// <para>
        /// The longest time, in seconds, that a role session from this context can last, counted
        /// from when Amazon Web Services STS issues the context. The value can range from 900
        /// seconds (15 minutes) to 43,200 seconds (12 hours). The role session that <c>AssumeRole</c>
        /// returns ends at the earlier of this time and the session duration that the <c>AssumeRole</c>
        /// request sets.
        /// </para>
        ///  
        /// <para>
        /// If you don't specify a value, the context doesn't limit the session duration.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 900, Max = 43200)]
        public int? SessionDurationSeconds { get; set; }

        /// <summary>
        /// Checks to see if the SessionDurationSeconds property is set.
        /// </summary>
        internal bool IsSetSessionDurationSeconds() => this.SessionDurationSeconds.HasValue;

        /// <summary>
        /// Gets and sets the property TargetRoleArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the role that the calling service assumes with the
        /// context. The role must be in the account that owns the template. For a template that
        /// an organization owns, the role must be in the source account. If the role doesn't
        /// exist or is in another account, the request fails with <c>AccessDenied</c>.
        /// </para>
        ///  
        /// <para>
        /// If you don't specify a role, the response contains only the <c>Subject</c> and the
        /// <c>ProviderArn</c>, with no context assertion to pass to <c>AssumeRole</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string TargetRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the TargetRoleArn property is set.
        /// </summary>
        internal bool IsSetTargetRoleArn() => this.TargetRoleArn != null;

        /// <summary>
        /// Gets and sets the property WorkloadIdentityTemplateArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the workload identity template that Amazon Web Services
        /// STS uses to build the identity of the workload from the attested values. The ARN of
        /// a template that an organization owns contains the organization ID in place of the
        /// account ID.
        /// </para>
        ///  
        /// <para>
        /// If you don't specify a template, the request fails with a validation error.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string WorkloadIdentityTemplateArn { get; set; }

        /// <summary>
        /// Checks to see if the WorkloadIdentityTemplateArn property is set.
        /// </summary>
        internal bool IsSetWorkloadIdentityTemplateArn() => this.WorkloadIdentityTemplateArn != null;
    }
}
