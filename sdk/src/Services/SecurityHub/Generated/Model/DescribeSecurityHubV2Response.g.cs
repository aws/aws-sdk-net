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

namespace Amazon.SecurityHub.Model
{
    /// <summary>
    /// This is the response object from the DescribeSecurityHubV2 operation.
    /// </summary>
    public partial class DescribeSecurityHubV2Response : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Features. 
        /// <para>
        /// A map of opt-in features and their current status and metadata for the account in
        /// the current Region.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, FeatureDetail> Features { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, FeatureDetail>() : null;

        /// <summary>
        /// Checks to see if the Features property is set.
        /// </summary>
        internal bool IsSetFeatures() => this.Features != null && (this.Features.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property HubV2Arn. 
        /// <para>
        /// The ARN of the service resource.
        /// </para>
        /// </summary>
        public string HubV2Arn { get; set; }

        /// <summary>
        /// Checks to see if the HubV2Arn property is set.
        /// </summary>
        internal bool IsSetHubV2Arn() => this.HubV2Arn != null;

        /// <summary>
        /// Gets and sets the property SecurityHubPlan. 
        /// <para>
        /// The Security Hub plan for the account in the current Amazon Web Services Region. Valid
        /// values are the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>SECURITYHUB</c> - The standard Security Hub plan.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SECURITYHUB_ESSENTIALS</c> - The Security Hub Essentials plan, which includes
        /// opt-in capabilities you can use, such as network scanning (<c>NETWORK_SCANNING</c>),
        /// that aren't available with the <c>SECURITYHUB</c> plan.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// After a call to <c>UpdateSecurityHubV2</c>, this value can take a short time to show
        /// the new plan.
        /// </para>
        /// </summary>
        public SecurityHubPlan SecurityHubPlan { get; set; }

        /// <summary>
        /// Checks to see if the SecurityHubPlan property is set.
        /// </summary>
        internal bool IsSetSecurityHubPlan() => this.SecurityHubPlan != null;

        /// <summary>
        /// Gets and sets the property SubscribedAt. 
        /// <para>
        /// The date and time when the service was enabled in the account.
        /// </para>
        /// </summary>
        public string SubscribedAt { get; set; }

        /// <summary>
        /// Checks to see if the SubscribedAt property is set.
        /// </summary>
        internal bool IsSetSubscribedAt() => this.SubscribedAt != null;
    }
}
