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
    /// This is the response object from the DeleteProviderTenant operation.
    /// </summary>
    public partial class DeleteProviderTenantResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property TenantArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the provider tenant.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string TenantArn { get; set; }

        /// <summary>
        /// Checks to see if the TenantArn property is set.
        /// </summary>
        internal bool IsSetTenantArn() => this.TenantArn != null;

        /// <summary>
        /// Gets and sets the property TenantId. 
        /// <para>
        /// The unique identifier of the provider tenant.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string TenantId { get; set; }

        /// <summary>
        /// Checks to see if the TenantId property is set.
        /// </summary>
        internal bool IsSetTenantId() => this.TenantId != null;

        /// <summary>
        /// Gets and sets the property TenantStatus. 
        /// <para>
        /// The status of the tenant after the delete request. The value is <c>DELETED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TenantStatus TenantStatus { get; set; }

        /// <summary>
        /// Checks to see if the TenantStatus property is set.
        /// </summary>
        internal bool IsSetTenantStatus() => this.TenantStatus != null;

        /// <summary>
        /// Gets and sets the property TenantStatusReason. 
        /// <para>
        /// The cause of the current status, if one is available.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string TenantStatusReason { get; set; }

        /// <summary>
        /// Checks to see if the TenantStatusReason property is set.
        /// </summary>
        internal bool IsSetTenantStatusReason() => this.TenantStatusReason != null;
    }
}
