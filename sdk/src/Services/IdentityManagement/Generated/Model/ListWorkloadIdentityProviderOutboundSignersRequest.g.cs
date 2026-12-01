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
    /// Container for the parameters to the ListWorkloadIdentityProviderOutboundSigners operation.
    /// Lists every outbound signer of a workload identity provider: X.509 and JWT, in every
    /// status, including retired (<c>INACTIVE</c>) entries. <para> For an organization-scoped
    /// provider, any account in the organization can call this operation. </para> <para>
    /// <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_GetWorkloadIdentityProvider.html">GetWorkloadIdentityProvider</a>
    /// also returns the provider's signers, but at most ten per credential format and without
    /// retired entries. Use this operation to see every entry, for example to find retired
    /// entries to delete. </para> <ul> <li> <para> <b>One flat list</b> – <c>SignerType</c>
    /// on each entry tells you its format and which member of <c>Configuration</c> is set.
    /// </para> </li> <li> <para> <b>Consistent order, not chronological</b> – Signers are
    /// returned in the same order on every call, but that order is not by signing time, so
    /// a signer recorded later can appear before one recorded earlier. Sort on <c>StartSigningTime</c>
    /// if you need time order. </para> </li> <li> <para> <b>Consistent paging</b> – Signers
    /// created or deleted between calls do not shift the page boundary, so each entry appears
    /// at most once. </para> </li> <li> <para> <b>Markers are tied to the request</b> – A
    /// marker only works with the same provider ARN, spelled exactly as in the request that
    /// returned it. </para> </li> </ul> <para> A provider with no signers returns an empty
    /// list with <c>IsTruncated</c> set to <c>false</c>. You can paginate the results using
    /// the <c>MaxItems</c> and <c>Marker</c> parameters. If <c>IsTruncated</c> is <c>true</c>,
    /// pass the returned <c>Marker</c> in the next request to retrieve the next page, and
    /// repeat until <c>IsTruncated</c> is <c>false</c>. </para>
    /// </summary>
    public partial class ListWorkloadIdentityProviderOutboundSignersRequest : AmazonIdentityManagementServiceRequest
    {
        /// <summary>
        /// Gets and sets the property Marker. 
        /// <para>
        /// Use this parameter only when paginating results and only after you receive a response
        /// indicating that the results are truncated. Set it to the value of the <c>Marker</c>
        /// element in the response that you received to indicate where the next call should start.
        /// </para>
        ///  
        /// <para>
        /// Pass the value unmodified. A marker only works with the same provider ARN, spelled
        /// exactly as in the request that returned it.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 320)]
        public string Marker { get; set; }

        /// <summary>
        /// Checks to see if the Marker property is set.
        /// </summary>
        internal bool IsSetMarker() => this.Marker != null;

        /// <summary>
        /// Gets and sets the property MaxItems. 
        /// <para>
        /// Use this only when paginating results to indicate the maximum number of items you
        /// want in the response. If additional items exist beyond the maximum you specify, the
        /// <c>IsTruncated</c> response element is <c>true</c>.
        /// </para>
        ///  
        /// <para>
        /// If you do not include this parameter, the number of items defaults to 100. Note that
        /// IAM might return fewer results, even when there are more results available. In that
        /// case, the <c>IsTruncated</c> response element returns <c>true</c>, and <c>Marker</c>
        /// contains a value to include in the subsequent call that tells the service where to
        /// continue from.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1000)]
        public int? MaxItems { get; set; }

        /// <summary>
        /// Checks to see if the MaxItems property is set.
        /// </summary>
        internal bool IsSetMaxItems() => this.MaxItems.HasValue;

        /// <summary>
        /// Gets and sets the property WorkloadIdentityProviderArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the workload identity provider.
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
