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
    /// Container for the parameters to the ListWorkloadIdentityProviders operation. Lists
    /// the workload identity providers in one collection. If there are none, the operation
    /// returns an empty list. <para> <c>ResourceScope</c> selects the collection and defaults
    /// to <c>ACCOUNT</c>, matching the create default, so you list an organization's providers
    /// by passing <c>ORGANIZATION</c>. </para> <para> You can paginate the results using
    /// the <c>MaxItems</c> and <c>Marker</c> parameters. </para>
    /// </summary>
    public partial class ListWorkloadIdentityProvidersRequest : AmazonIdentityManagementServiceRequest
    {
        /// <summary>
        /// Gets and sets the property Marker. 
        /// <para>
        /// Use this parameter only when paginating results and only after you receive a response
        /// indicating that the results are truncated. Set it to the value of the <c>Marker</c>
        /// element in the response that you received to indicate where the next call should start.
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
        /// <c>IsTruncated</c> response element is <c>true</c>. Note that IAM might return fewer
        /// results, even when there are more results available. In that case, the <c>IsTruncated</c>
        /// response element returns <c>true</c>, and <c>Marker</c> contains a value to include
        /// in the subsequent call that tells the service where to continue from.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1000)]
        public int? MaxItems { get; set; }

        /// <summary>
        /// Checks to see if the MaxItems property is set.
        /// </summary>
        internal bool IsSetMaxItems() => this.MaxItems.HasValue;

        /// <summary>
        /// Gets and sets the property ResourceScope. 
        /// <para>
        /// The collection to list. <c>ACCOUNT</c> lists the providers in your account and <c>ORGANIZATION</c>
        /// lists the providers in your organization. If you do not include this parameter, it
        /// defaults to <c>ACCOUNT</c>.
        /// </para>
        /// </summary>
        public WorkloadIdentityProviderScopeType ResourceScope { get; set; }

        /// <summary>
        /// Checks to see if the ResourceScope property is set.
        /// </summary>
        internal bool IsSetResourceScope() => this.ResourceScope != null;
    }
}
