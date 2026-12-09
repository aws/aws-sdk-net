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

namespace Amazon.EC2.Model
{
    /// <summary>
    /// Container for the parameters to the EnableAwsOrganizationsManagement operation. Enables
    /// the Amazon EC2 integration with Amazon Web Services Organizations for your organization
    /// in the specified Amazon Web Services Region. Call this operation from the management
    /// account, after you enable trusted access for the service principal <c>organizations.ec2.amazonaws.com</c>
    /// in Amazon Web Services Organizations. <para> This operation creates the service-linked
    /// role <c>AWSServiceRoleForEC2Organizations</c> in the management account if it doesn't
    /// exist yet. No feature is enabled by default. To enable image organization path stamping
    /// in the same call, pass <c>image-organization-path-stamping</c> in the <c>Features</c>
    /// parameter. </para> <para> For more information, see <a href="https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/ec2-organizations-enable.html">Set
    /// up the Amazon EC2 integration with Amazon Web Services Organizations</a> in the <i>Amazon
    /// EC2 User Guide</i>. </para>
    /// </summary>
    public partial class EnableAwsOrganizationsManagementRequest : AmazonEC2Request
    {
        /// <summary>
        /// Gets and sets the property DryRun. 
        /// <para>
        /// Checks whether you have the required permissions for the action, without actually
        /// making the request, and provides an error response. If you have the required permissions,
        /// the error response is <c>DryRunOperation</c>. Otherwise, it is <c>UnauthorizedOperation</c>.
        /// </para>
        /// </summary>
        public bool? DryRun { get; set; }

        /// <summary>
        /// Checks to see if the DryRun property is set.
        /// </summary>
        internal bool IsSetDryRun() => this.DryRun.HasValue;

        /// <summary>
        /// Gets and sets the property Features. 
        /// <para>
        /// The features to enable in the specified Amazon Web Services Region when you turn on
        /// the integration. Features that you pass here need no further enablement in that Region.
        /// To enable a feature later in the same Region, use <a href="https://docs.aws.amazon.com/AWSEC2/latest/APIReference/API_EnableAwsOrganizationsFeature.html">EnableAwsOrganizationsFeature</a>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> Features { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Features property is set.
        /// </summary>
        internal bool IsSetFeatures() => this.Features != null && (this.Features.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
