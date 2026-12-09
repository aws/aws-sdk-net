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
    /// Container for the parameters to the DisableAwsOrganizationsManagement operation. Disables
    /// the Amazon EC2 integration with Amazon Web Services Organizations for your organization
    /// in the specified Amazon Web Services Region. Call this operation from the management
    /// account. You must first disable every feature of the integration with <a href="https://docs.aws.amazon.com/AWSEC2/latest/APIReference/API_DisableAwsOrganizationsFeature.html">DisableAwsOrganizationsFeature</a>.
    /// While any feature is enabled, this operation returns <c>OperationNotPermitted</c>.
    /// <para> After you turn off the integration, Amazon EC2 no longer reads your organization's
    /// structure in that Region. AMIs that already have an organization path keep it. </para>
    /// <para> For more information, see <a href="https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/ec2-organizations-enable.html#ec2-organizations-disable">Turn
    /// off the integration</a> in the <i>Amazon EC2 User Guide</i>. </para>
    /// </summary>
    public partial class DisableAwsOrganizationsManagementRequest : AmazonEC2Request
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
    }
}
