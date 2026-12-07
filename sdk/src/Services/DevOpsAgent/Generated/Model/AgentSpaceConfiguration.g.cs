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

namespace Amazon.DevOpsAgent.Model
{
    /// <summary>
    /// Configuration for linking this AgentSpace to another AgentSpace. Specify the target
    /// AgentSpace and the type of relationship to establish.
    /// </summary>
    public partial class AgentSpaceConfiguration
    {
        /// <summary>
        /// Gets and sets the property RelationshipType. The type of relationship to establish
        /// with the target AgentSpace.
        /// </summary>
        [AWSProperty(Required = true)]
        public AgentSpaceRelationshipType RelationshipType { get; set; }

        /// <summary>
        /// Checks to see if the RelationshipType property is set.
        /// </summary>
        internal bool IsSetRelationshipType() => this.RelationshipType != null;

        /// <summary>
        /// Gets and sets the property TargetAgentSpaceArn. The Amazon Resource Name (ARN) of
        /// the target AgentSpace resource to associate.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string TargetAgentSpaceArn { get; set; }

        /// <summary>
        /// Checks to see if the TargetAgentSpaceArn property is set.
        /// </summary>
        internal bool IsSetTargetAgentSpaceArn() => this.TargetAgentSpaceArn != null;

        /// <summary>
        /// Gets and sets the property TargetAgentSpaceDescription. The description of the target
        /// AgentSpace resource.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 1000)]
        public string TargetAgentSpaceDescription { get; set; }

        /// <summary>
        /// Checks to see if the TargetAgentSpaceDescription property is set.
        /// </summary>
        internal bool IsSetTargetAgentSpaceDescription() => this.TargetAgentSpaceDescription != null;

        /// <summary>
        /// Gets and sets the property TargetAgentSpaceName. The name of the target AgentSpace
        /// resource.
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string TargetAgentSpaceName { get; set; }

        /// <summary>
        /// Checks to see if the TargetAgentSpaceName property is set.
        /// </summary>
        internal bool IsSetTargetAgentSpaceName() => this.TargetAgentSpaceName != null;
    }
}
