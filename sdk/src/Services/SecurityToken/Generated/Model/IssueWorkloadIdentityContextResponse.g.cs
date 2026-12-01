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

namespace Amazon.SecurityToken.Model
{
    /// <summary>
    /// This is the response object from the IssueWorkloadIdentityContext operation.
    /// </summary>
    public partial class IssueWorkloadIdentityContextResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Audience. 
        /// <para>
        /// The Amazon Web Services service principal that can pass the context to <c>AssumeRole</c>.
        /// This is the service principal of the caller. Present only if the request specified
        /// <c>TargetRoleArn</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string Audience { get; set; }

        /// <summary>
        /// Checks to see if the Audience property is set.
        /// </summary>
        internal bool IsSetAudience() => this.Audience != null;

        /// <summary>
        /// Gets and sets the property Expiration. 
        /// <para>
        /// The date and time, in UTC, after which <c>AssumeRole</c> no longer accepts the context.
        /// Present only if the request specified <c>TargetRoleArn</c>.
        /// </para>
        /// </summary>
        public DateTime? Expiration { get; set; }

        /// <summary>
        /// Checks to see if the Expiration property is set.
        /// </summary>
        internal bool IsSetExpiration() => this.Expiration.HasValue;

        /// <summary>
        /// Gets and sets the property ProvidedContext. 
        /// <para>
        /// The context to pass to <a>AssumeRole</a> in <c>ProvidedContexts</c>. <c>ProviderArn</c>
        /// is the ARN of the workload identity provider that issued the context. <c>ContextAssertion</c>
        /// is the signed and encrypted context. It is present only if the request specified <c>TargetRoleArn</c>.
        /// </para>
        ///  
        /// <para>
        /// Pass the context as the only entry in <c>ProvidedContexts</c>. Treat the context assertion
        /// like a credential until it expires.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ProvidedContext ProvidedContext { get; set; }

        /// <summary>
        /// Checks to see if the ProvidedContext property is set.
        /// </summary>
        internal bool IsSetProvidedContext() => this.ProvidedContext != null;

        /// <summary>
        /// Gets and sets the property SessionExpiration. 
        /// <para>
        /// The latest date and time, in UTC, at which a role session from this context can end.
        /// Present only if the request specified both <c>TargetRoleArn</c> and <c>SessionDurationSeconds</c>.
        /// </para>
        /// </summary>
        public DateTime? SessionExpiration { get; set; }

        /// <summary>
        /// Checks to see if the SessionExpiration property is set.
        /// </summary>
        internal bool IsSetSessionExpiration() => this.SessionExpiration.HasValue;

        /// <summary>
        /// Gets and sets the property Subject. 
        /// <para>
        /// The identifier of the workload, up to 256 characters. For a workload identity provider
        /// that uses the SPIFFE naming scheme, this is the SPIFFE ID of the workload, for example
        /// <c>spiffe://example.org/payments/checkout</c>. A role session from this context carries
        /// this value as the identity of the workload.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Subject { get; set; }

        /// <summary>
        /// Checks to see if the Subject property is set.
        /// </summary>
        internal bool IsSetSubject() => this.Subject != null;
    }
}
