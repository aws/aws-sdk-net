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

namespace Amazon.NetworkFirewall.Model
{
    /// <summary>
    /// Contains the monitoring configuration for a single cluster in a container association.
    /// Specifies the cluster ARN and either optional attribute filters or optional attribute
    /// filter groups to narrow which containers are tracked.
    /// </summary>
    public partial class ContainerMonitoringConfiguration
    {
        /// <summary>
        /// Gets and sets the property AttributeFilterGroups. 
        /// <para>
        /// Specifies groups of key-value filters that select which containers Network Firewall
        /// tracks. Network Firewall tracks a container if it matches every filter in at least
        /// one group. You can specify up to 10 groups. You can specify either <c>AttributeFilters</c>
        /// or <c>AttributeFilterGroups</c>, but not both. For Amazon EKS, you can filter by namespace
        /// and Kubernetes labels. For Amazon ECS, you can filter by container instance attributes
        /// (EC2 launch type only).
        /// </para>
        ///  
        /// <para>
        /// Attribute values can contain wildcard patterns, for example <c>payments-*</c>. Attribute
        /// keys must match exactly.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<ContainerAttributeFilterGroup> AttributeFilterGroups { get; set; } = AWSConfigs.InitializeCollections ? new List<ContainerAttributeFilterGroup>() : null;

        /// <summary>
        /// Checks to see if the AttributeFilterGroups property is set.
        /// </summary>
        internal bool IsSetAttributeFilterGroups() => this.AttributeFilterGroups != null && (this.AttributeFilterGroups.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property AttributeFilters. 
        /// <para>
        /// Specifies key-value pairs that filter which containers Network Firewall tracks. Network
        /// Firewall tracks a container only if it matches every filter in the list. You can specify
        /// either <c>AttributeFilters</c> or <c>AttributeFilterGroups</c>, but not both. For
        /// Amazon EKS, you can filter by namespace and Kubernetes labels. For Amazon ECS, you
        /// can filter by container instance attributes (EC2 launch type only).
        /// </para>
        ///  
        /// <para>
        /// Attribute values can contain wildcard patterns, for example <c>payments-*</c>. Attribute
        /// keys must match exactly.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<ContainerAttribute> AttributeFilters { get; set; } = AWSConfigs.InitializeCollections ? new List<ContainerAttribute>() : null;

        /// <summary>
        /// Checks to see if the AttributeFilters property is set.
        /// </summary>
        internal bool IsSetAttributeFilters() => this.AttributeFilters != null && (this.AttributeFilters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ClusterArn. 
        /// <para>
        /// The ARN of the Amazon ECS or Amazon EKS cluster to monitor. The cluster must be in
        /// the same Region and account as the container association.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string ClusterArn { get; set; }

        /// <summary>
        /// Checks to see if the ClusterArn property is set.
        /// </summary>
        internal bool IsSetClusterArn() => this.ClusterArn != null;
    }
}
