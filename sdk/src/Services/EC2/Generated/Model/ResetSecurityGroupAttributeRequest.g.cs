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
    /// Container for the parameters to the ResetSecurityGroupAttribute operation. Resets
    /// an attribute of the specified security group to its default value. To reset <c>MaxRules</c>
    /// and use your account-level quota for inbound or outbound rules per security group,
    /// specify <c>maxRules</c> for <c>Attribute</c>. <para> The reset is asynchronous. To
    /// check the result, use <a>DescribeSecurityGroups</a>. The reset fails if the security
    /// group has more rules than that quota, or if a network interface that uses the security
    /// group would exceed one of its security group quotas. If another update is in progress,
    /// the request fails with an <c>IncorrectState</c> error. </para> <para> For more information
    /// about <c>MaxRules</c> and security group quotas, see <a href="https://docs.aws.amazon.com/vpc/latest/userguide/amazon-vpc-limits.html#vpc-limits-security-groups">Amazon
    /// VPC quotas</a> in the <i>Amazon VPC User Guide</i>. </para>
    /// </summary>
    public partial class ResetSecurityGroupAttributeRequest : AmazonEC2Request
    {
        /// <summary>
        /// Gets and sets the property Attribute. 
        /// <para>
        /// The name of the attribute to reset. Specify <c>maxRules</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SecurityGroupAttributeName Attribute { get; set; }

        /// <summary>
        /// Checks to see if the Attribute property is set.
        /// </summary>
        internal bool IsSetAttribute() => this.Attribute != null;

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
        /// Gets and sets the property GroupId. 
        /// <para>
        /// The ID of the security group.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string GroupId { get; set; }

        /// <summary>
        /// Checks to see if the GroupId property is set.
        /// </summary>
        internal bool IsSetGroupId() => this.GroupId != null;
    }
}
