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

namespace Amazon.ObservabilityAdmin.Model
{
    /// <summary>
    /// Configuration parameters specific to VPC Flow Logs.
    /// </summary>
    public partial class VPCFlowLogParameters
    {
        /// <summary>
        /// Gets and sets the property LogFormat. 
        /// <para>
        ///  The format in which VPC Flow Log entries should be logged. 
        /// </para>
        /// </summary>
        public string LogFormat { get; set; }

        /// <summary>
        /// Checks to see if the LogFormat property is set.
        /// </summary>
        internal bool IsSetLogFormat() => this.LogFormat != null;

        /// <summary>
        /// Gets and sets the property MaxAggregationInterval. 
        /// <para>
        ///  The maximum interval in seconds between the capture of flow log records. 
        /// </para>
        /// </summary>
        public int? MaxAggregationInterval { get; set; }

        /// <summary>
        /// Checks to see if the MaxAggregationInterval property is set.
        /// </summary>
        internal bool IsSetMaxAggregationInterval() => this.MaxAggregationInterval.HasValue;

        /// <summary>
        /// Gets and sets the property TagFieldSpecifications. 
        /// <para>
        ///  The tag keys whose values are used to populate the Amazon EC2 tag fields in the flow
        /// log records. This parameter is required when <c>LogFormat</c> includes any of the
        /// following fields: <c>${interface-tag}</c>, <c>${interface-tag-2}</c>, <c>${instance-tag}</c>,
        /// <c>${instance-tag-2}</c>, <c>${asg-tag}</c>, or <c>${asg-tag-2}</c>. 
        /// </para>
        ///  
        /// <para>
        ///  Specify one entry for each resource type whose tag fields are used in <c>LogFormat</c>.
        /// Don't specify entries for resource types whose tag fields aren't used. 
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 3)]
        public List<VPCFlowLogTagFieldSpecification> TagFieldSpecifications { get; set; } = AWSConfigs.InitializeCollections ? new List<VPCFlowLogTagFieldSpecification>() : null;

        /// <summary>
        /// Checks to see if the TagFieldSpecifications property is set.
        /// </summary>
        internal bool IsSetTagFieldSpecifications() => this.TagFieldSpecifications != null && (this.TagFieldSpecifications.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TrafficType. 
        /// <para>
        ///  The type of traffic to log (ACCEPT, REJECT, or ALL). 
        /// </para>
        /// </summary>
        public string TrafficType { get; set; }

        /// <summary>
        /// Checks to see if the TrafficType property is set.
        /// </summary>
        internal bool IsSetTrafficType() => this.TrafficType != null;
    }
}
