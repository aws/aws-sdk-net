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

namespace Amazon.GameLift.Model
{
    /// <summary>
    /// Container for the parameters to the DescribeCompute operation. <b>This API works with
    /// the following fleet types:</b> EC2, Anywhere, Container <para> Retrieves properties
    /// for a specific compute resource in an Amazon GameLift Servers fleet. You can list
    /// all computes in a fleet by calling <a href="https://docs.aws.amazon.com/gamelift/latest/apireference/API_ListCompute.html">ListCompute</a>.
    /// </para> <para> <b>Request options</b> </para> <para> Provide the fleet ID and compute
    /// name. The compute name varies depending on the type of fleet. </para> <ul> <li> <para>
    /// For a compute in a managed EC2 fleet, provide an instance ID. Each instance in the
    /// fleet is a compute. </para> </li> <li> <para> For a compute in a managed container
    /// fleet, provide a compute name. In a container fleet, each game server container group
    /// on a fleet instance is assigned a compute name. </para> </li> <li> <para> For a compute
    /// in an Anywhere fleet, provide a registered compute name. Anywhere fleet computes are
    /// created when you register a hosting resource with the fleet. </para> </li> </ul> <para>
    /// <b>Results</b> </para> <para> If successful, this operation returns details for the
    /// requested compute resource. Depending on the fleet's compute type, the result includes
    /// the following information: </para> <ul> <li> <para> For a managed EC2 fleet, this
    /// operation returns information about the EC2 instance. </para> </li> <li> <para> For
    /// a managed container fleet, this operation returns information about the container
    /// group and the instance it's running on. </para> </li> <li> <para> For an Anywhere
    /// fleet, this operation returns information about the registered compute. </para> </li>
    /// </ul>
    /// </summary>
    public partial class DescribeComputeRequest : AmazonGameLiftRequest
    {
        /// <summary>
        /// Gets and sets the property ComputeName. 
        /// <para>
        /// The unique identifier of the compute resource to retrieve properties for. For a managed
        /// container fleet or Anywhere fleet, use a compute name. For an EC2 fleet, use an instance
        /// ID. To retrieve a fleet's compute identifiers, call <a href="https://docs.aws.amazon.com/gamelift/latest/apireference/API_ListCompute.html">ListCompute</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 1024)]
        public string ComputeName { get; set; }

        /// <summary>
        /// Checks to see if the ComputeName property is set.
        /// </summary>
        internal bool IsSetComputeName() => this.ComputeName != null;

        /// <summary>
        /// Gets and sets the property FleetId. 
        /// <para>
        /// A unique identifier for the fleet that the compute belongs to. You can use either
        /// the fleet ID or ARN value.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string FleetId { get; set; }

        /// <summary>
        /// Checks to see if the FleetId property is set.
        /// </summary>
        internal bool IsSetFleetId() => this.FleetId != null;
    }
}
