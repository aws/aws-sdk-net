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
    /// This is the response object from the PutProviderParameters operation.
    /// </summary>
    public partial class PutProviderParametersResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Error. 
        /// <para>
        /// A message that names the keys in <c>ProviderParameters</c> that the capability template
        /// doesn't declare. Security Hub doesn't store these keys, and stores the other provider
        /// parameters. The response includes this parameter only if the request contains a key
        /// that the template doesn't declare. If Security Hub ignores the request, or if the
        /// request repeats the <c>ClientToken</c> of a previous request, the response doesn't
        /// include this parameter.
        /// </para>
        /// </summary>
        public string Error { get; set; }

        /// <summary>
        /// Checks to see if the Error property is set.
        /// </summary>
        internal bool IsSetError() => this.Error != null;

        /// <summary>
        /// Gets and sets the property MessageId. 
        /// <para>
        /// The identifier of the provisioning request.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 36, Max = 36)]
        public string MessageId { get; set; }

        /// <summary>
        /// Checks to see if the MessageId property is set.
        /// </summary>
        internal bool IsSetMessageId() => this.MessageId != null;
    }
}
