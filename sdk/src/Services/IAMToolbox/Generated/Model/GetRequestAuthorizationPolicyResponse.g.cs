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

namespace Amazon.IAMToolbox.Model
{
    /// <summary>
    /// This is the response object from the GetRequestAuthorizationPolicy operation.
    /// </summary>
    public partial class GetRequestAuthorizationPolicyResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property PolicyDocument. 
        /// <para>
        /// The policy document evaluated for the denied request, returned as a JSON object.
        /// </para>
        ///  
        /// <para>
        /// For some AWS services and policy types, this document might be an optimized version
        /// of the policy. Statements that apply to services that aren't involved in the authorization
        /// might be missing, and the <c>Action</c> element of the remaining statements might
        /// list only the actions required by the service to authorize your request. If no statement
        /// is necessary to evaluate the request, IAM might replace the entire content of the
        /// policy with a single statement that has the <c>Sid</c> value <c>DummyImplicitDeny</c>.
        /// This statement allows nothing, and doesn't mean that your policy is empty. The optimization
        /// doesn't change the result of the evaluation.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Amazon.Runtime.Documents.Document PolicyDocument { get; set; }

        /// <summary>
        /// Checks to see if the PolicyDocument property is set.
        /// </summary>
        internal bool IsSetPolicyDocument() => !this.PolicyDocument.IsNull();
    }
}
