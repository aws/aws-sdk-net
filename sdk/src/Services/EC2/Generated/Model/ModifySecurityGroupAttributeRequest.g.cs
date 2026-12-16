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
    /// Container for the parameters to the ModifySecurityGroupAttribute operation. Modifies
    /// an attribute of the specified security group. To modify the maximum number of inbound
    /// or outbound rules, specify <c>MaxRules</c>. If you don't specify an attribute, the
    /// request fails. Use <c>MaxRules</c> to set a limit for one security group that differs
    /// from your quota for inbound or outbound rules per security group. The value applies
    /// separately to IPv4 inbound, IPv4 outbound, IPv6 inbound, and IPv6 outbound rules.
    /// <para> The update is asynchronous. The operation returns <c>maxRulesUpdate</c> with
    /// a status of <c>modify-in-progress</c>. To check the result, use <a>DescribeSecurityGroups</a>.
    /// The update fails if the security group has more rules than the new value, or if a
    /// network interface that uses the security group would exceed its quota for security
    /// group rules per network interface. If another update is in progress, the request fails
    /// with an <c>IncorrectState</c> error. To remove <c>MaxRules</c>, use <a>ResetSecurityGroupAttribute</a>.
    /// </para> <para> For more information about <c>MaxRules</c> and security group quotas,
    /// see <a href="https://docs.aws.amazon.com/vpc/latest/userguide/amazon-vpc-limits.html#vpc-limits-security-groups">Amazon
    /// VPC quotas</a> in the <i>Amazon VPC User Guide</i>. </para>
    /// </summary>
    public partial class ModifySecurityGroupAttributeRequest : AmazonEC2Request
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

        /// <summary>
        /// Gets and sets the property MaxRules. 
        /// <para>
        /// The maximum number of inbound or outbound rules for the security group. The value
        /// must be at least 1 and can't exceed your quota for security group rules per network
        /// interface. If the security group has a <c>MaxRules</c> value, the new value must differ
        /// from it.
        /// </para>
        /// </summary>
        public int? MaxRules { get; set; }

        /// <summary>
        /// Checks to see if the MaxRules property is set.
        /// </summary>
        internal bool IsSetMaxRules() => this.MaxRules.HasValue;
    }
}
