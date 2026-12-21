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
    /// Container for the parameters to the PutProviderParameters operation. Reports the status
    /// of a provisioning request to Security Hub, and sends the provider parameters. Security
    /// Hub sends a provisioning request to the provider for a provider tenant or a provider
    /// deployment. Call this operation to respond to it. <para> Only the provider of an Extended
    /// plan product can call this operation, from its registered Amazon Web Services account.
    /// </para>
    /// </summary>
    public partial class PutProviderParametersRequest : AmazonSecurityHubRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to make sure that the operation
        /// completes no more than one time. If this token matches a previous request, Security
        /// Hub returns the result of the first request and doesn't perform the operation again.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property CustomerAccountId. 
        /// <para>
        /// The Amazon Web Services account ID of the customer that the provisioning request is
        /// for. The value must match the account in the provisioning request.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 12)]
        public string CustomerAccountId { get; set; }

        /// <summary>
        /// Checks to see if the CustomerAccountId property is set.
        /// </summary>
        internal bool IsSetCustomerAccountId() => this.CustomerAccountId != null;

        /// <summary>
        /// Gets and sets the property FailedReason. 
        /// <para>
        /// The reason that the provisioning failed. Specify this parameter only if <c>ProvisioningStatus</c>
        /// is <c>FAILED</c>. Your customer can see this value. The value can be up to 1,024 characters.
        /// It can't contain control characters, for example, tabs or line breaks.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string FailedReason { get; set; }

        /// <summary>
        /// Checks to see if the FailedReason property is set.
        /// </summary>
        internal bool IsSetFailedReason() => this.FailedReason != null;

        /// <summary>
        /// Gets and sets the property MessageId. 
        /// <para>
        /// The identifier of the provisioning request that Security Hub sent to the provider.
        /// Use the value from the provisioning request.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 36, Max = 36)]
        public string MessageId { get; set; }

        /// <summary>
        /// Checks to see if the MessageId property is set.
        /// </summary>
        internal bool IsSetMessageId() => this.MessageId != null;

        /// <summary>
        /// Gets and sets the property ProviderParameters. 
        /// <para>
        /// The values of the provider parameters that the capability template declares, as key-value
        /// pairs. You can specify up to 100 parameters. Security Hub doesn't store a key that
        /// the template doesn't declare. If you specify such a key, the response includes <c>Error</c>,
        /// which names the key.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public List<ProviderParameter> ProviderParameters { get; set; } = AWSConfigs.InitializeCollections ? new List<ProviderParameter>() : null;

        /// <summary>
        /// Checks to see if the ProviderParameters property is set.
        /// </summary>
        internal bool IsSetProviderParameters() => this.ProviderParameters != null && (this.ProviderParameters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ProvisioningStatus. 
        /// <para>
        /// The status of the provisioning.
        /// </para>
        ///  
        /// <para>
        /// Send <c>ACKNOWLEDGED</c> first, then <c>IN_PROGRESS</c> zero or more times, and then
        /// <c>COMPLETED</c> or <c>FAILED</c>. <c>COMPLETED</c> and <c>FAILED</c> are final, and
        /// you can't change one to the other. If you send any other status that doesn't follow
        /// the current status, Security Hub ignores the request and returns a successful response.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ProvisioningStatus ProvisioningStatus { get; set; }

        /// <summary>
        /// Checks to see if the ProvisioningStatus property is set.
        /// </summary>
        internal bool IsSetProvisioningStatus() => this.ProvisioningStatus != null;
    }
}
