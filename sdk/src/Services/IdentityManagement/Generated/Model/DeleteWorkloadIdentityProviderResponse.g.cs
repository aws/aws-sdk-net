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
    /// This is the response object from the DeleteWorkloadIdentityProvider operation.
    /// </summary>
    public partial class DeleteWorkloadIdentityProviderResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property DeletionTaskId. 
        /// <para>
        /// The identifier of the deletion. Pass it to <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_GetWorkloadIdentityProviderDeletionStatus.html">GetWorkloadIdentityProviderDeletionStatus</a>
        /// to read the deletion's status.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1000)]
        public string DeletionTaskId { get; set; }

        /// <summary>
        /// Checks to see if the DeletionTaskId property is set.
        /// </summary>
        internal bool IsSetDeletionTaskId() => this.DeletionTaskId != null;
    }
}
