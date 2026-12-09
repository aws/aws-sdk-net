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
    /// Container for the parameters to the EnableAwsOrganizationsFeature operation. Enables
    /// the specified feature of the Amazon EC2 integration with Amazon Web Services Organizations
    /// for your organization in the specified Amazon Web Services Region. Feature enablement
    /// is per Region, so enable the feature in each Region where you want it to apply. Call
    /// this operation from the management account or the delegated administrator for Amazon
    /// EC2. You must first turn on the integration with <a href="https://docs.aws.amazon.com/AWSEC2/latest/APIReference/API_EnableAwsOrganizationsManagement.html">EnableAwsOrganizationsManagement</a>.
    /// <para> After you enable image organization path stamping, you can see the organization
    /// path of the owning account on AMIs that accounts in your organization create in that
    /// Region. </para> <para> For more information, see <a href="https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/ec2-organizations-enable.html#ec2-organizations-manage-features">Manage
    /// image organization path stamping</a> in the <i>Amazon EC2 User Guide</i>. </para>
    /// </summary>
    public partial class EnableAwsOrganizationsFeatureRequest : AmazonEC2Request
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
        /// Gets and sets the property Feature. 
        /// <para>
        /// The feature to enable, for example <c>image-organization-path-stamping</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AwsOrganizationsFeature Feature { get; set; }

        /// <summary>
        /// Checks to see if the Feature property is set.
        /// </summary>
        internal bool IsSetFeature() => this.Feature != null;
    }
}
