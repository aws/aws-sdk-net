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

namespace Amazon.Resiliencehubv2.Model
{
    /// <summary>
    /// A resource that a dependency's DNS queries are attributed to.
    /// </summary>
    public partial class AttributedResource
    {
        /// <summary>
        /// Gets and sets the property AwsRegion. 
        /// <para>
        /// The AWS Region of the resource.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 6)]
        public string AwsRegion { get; set; }

        /// <summary>
        /// Checks to see if the AwsRegion property is set.
        /// </summary>
        internal bool IsSetAwsRegion() => this.AwsRegion != null;

        /// <summary>
        /// Gets and sets the property Identifier. 
        /// <para>
        /// The identifier of the resource, such as its ARN. For a VPC, this is the VPC ID.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the resource. The response includes this member only for the following
        /// resource types:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// For an <c>AWS::AutoScaling::AutoScalingGroup</c> resource, this member contains the
        /// name of the Auto Scaling group.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For an <c>AWS::EC2::Instance</c> resource, this member contains the ID of the Amazon
        /// EC2 instance.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For an <c>AWS::EC2::VPC</c> resource, this member contains the ID of the VPC.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For an <c>AWS::Lambda::Function</c> resource, this member contains the name of the
        /// AWS Lambda function.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property QueryCount. 
        /// <para>
        /// The number of DNS queries for the dependency that are attributed to the resource over
        /// the query range.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public long? QueryCount { get; set; }

        /// <summary>
        /// Checks to see if the QueryCount property is set.
        /// </summary>
        internal bool IsSetQueryCount() => this.QueryCount.HasValue;

        /// <summary>
        /// Gets and sets the property ResourceType. 
        /// <para>
        /// The CloudFormation resource type of the resource, such as <c>AWS::Lambda::Function</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string ResourceType { get; set; }

        /// <summary>
        /// Checks to see if the ResourceType property is set.
        /// </summary>
        internal bool IsSetResourceType() => this.ResourceType != null;
    }
}
