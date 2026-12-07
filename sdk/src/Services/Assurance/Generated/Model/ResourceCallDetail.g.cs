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
    /// Shows how many calls the agent made to one AWS resource, the kind of access, and how
    /// many of those calls succeeded and failed.
    /// </summary>
    public partial class ResourceCallDetail
    {
        /// <summary>
        /// Gets and sets the property AccessType. 
        /// <para>
        /// The kind of access that the agent had to the resource. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>READ</c> – The agent only read the resource.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>WRITE</c> – The agent made at least one call that changed the resource.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ResourceAccessType AccessType { get; set; }

        /// <summary>
        /// Checks to see if the AccessType property is set.
        /// </summary>
        internal bool IsSetAccessType() => this.AccessType != null;

        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The ARN of the resource.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Max = 512)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property FailureCount. 
        /// <para>
        /// The number of calls to the resource that failed.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? FailureCount { get; set; }

        /// <summary>
        /// Checks to see if the FailureCount property is set.
        /// </summary>
        internal bool IsSetFailureCount() => this.FailureCount.HasValue;

        /// <summary>
        /// Gets and sets the property ResourceType. 
        /// <para>
        /// The AWS CloudFormation resource type of the resource, such as <c>AWS::DynamoDB::Table</c>.
        /// The response omits this field when the type isn't known.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ResourceType { get; set; }

        /// <summary>
        /// Checks to see if the ResourceType property is set.
        /// </summary>
        internal bool IsSetResourceType() => this.ResourceType != null;

        /// <summary>
        /// Gets and sets the property SuccessCount. 
        /// <para>
        /// The number of calls to the resource that succeeded.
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
