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

namespace Amazon.Lambda.Model
{
    /// <summary>
    /// Container for the parameters to the ListTags operation. Returns the <a href="https://docs.aws.amazon.com/lambda/latest/dg/tagging.html">tags</a>
    /// of a function, event source mapping, code signing configuration, capacity provider,
    /// network connector, customer-managed runtime, or layer. You can also view function
    /// tags with <a>GetFunction</a>.
    /// </summary>
    public partial class ListTagsRequest : AmazonLambdaRequest
    {
        /// <summary>
        /// Gets and sets the property Resource. 
        /// <para>
        /// The resource's Amazon Resource Name (ARN). Note: Lambda does not support tags on versions
        /// or aliases, for example function versions or function aliases.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 10000)]
        public string Resource { get; set; }

        /// <summary>
        /// Checks to see if the Resource property is set.
        /// </summary>
        internal bool IsSetResource() => this.Resource != null;
    }
}
