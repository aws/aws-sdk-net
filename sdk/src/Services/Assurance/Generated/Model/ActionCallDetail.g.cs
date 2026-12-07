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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// Shows how many calls the agent made to one API action of one AWS service, and how
    /// many of those calls succeeded and failed.
    /// </summary>
    public partial class ActionCallDetail
    {
        /// <summary>
        /// Gets and sets the property Api. 
        /// <para>
        /// The name of the API action, such as <c>PutItem</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Api { get; set; }

        /// <summary>
        /// Checks to see if the Api property is set.
        /// </summary>
        internal bool IsSetApi() => this.Api != null;

        /// <summary>
        /// Gets and sets the property FailureCount. 
        /// <para>
        /// The number of calls to the API action that failed.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? FailureCount { get; set; }

        /// <summary>
        /// Checks to see if the FailureCount property is set.
        /// </summary>
        internal bool IsSetFailureCount() => this.FailureCount.HasValue;

        /// <summary>
        /// Gets and sets the property Service. 
        /// <para>
        /// The endpoint name of the AWS service, such as <c>dynamodb.amazonaws.com</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Service { get; set; }

        /// <summary>
        /// Checks to see if the Service property is set.
        /// </summary>
        internal bool IsSetService() => this.Service != null;

        /// <summary>
        /// Gets and sets the property SuccessCount. 
        /// <para>
        /// The number of calls to the API action that succeeded.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? SuccessCount { get; set; }

        /// <summary>
        /// Checks to see if the SuccessCount property is set.
        /// </summary>
        internal bool IsSetSuccessCount() => this.SuccessCount.HasValue;
    }
}
