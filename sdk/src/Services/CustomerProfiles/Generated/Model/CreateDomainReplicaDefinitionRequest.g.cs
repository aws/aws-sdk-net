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

namespace Amazon.CustomerProfiles.Model
{
    /// <summary>
    /// Container for the parameters to the CreateDomainReplicaDefinition operation. Creates
    /// a replica definition for a domain. The replica definition enables replication of the
    /// domain's Customer Profiles configuration to the specified replica Region. <para> This
    /// API is available only to Amazon Connect Global Resiliency customers. To onboard Customer
    /// Profiles to Amazon Connect Global Resiliency, contact AWS Support. </para> <para>
    /// A domain can have only one replica definition. Replication is supported between US
    /// East (N. Virginia) and US West (Oregon), so the replica Region is the other Region
    /// of this pair. You can create a replica definition only for a domain that contains
    /// no profiles, and you cannot create one for a domain that was itself created by replication.
    /// After you create a replica definition, you cannot change its <c>KmsKey</c>. </para>
    /// <para> If the domain is associated with an Amazon Connect instance, it must be an
    /// Amazon Connect Customer instance, and the caller must have permission to call <c>connect:DescribeInstanceAttribute</c>
    /// on it. </para>
    /// </summary>
    public partial class CreateDomainReplicaDefinitionRequest : AmazonCustomerProfilesRequest
    {
        /// <summary>
        /// Gets and sets the property DeadLetterQueueUrl. 
        /// <para>
        /// The URL of the SQS dead letter queue in the replica Region, which is used for reporting
        /// errors associated with ingesting data from third party applications.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 255)]
        public string DeadLetterQueueUrl { get; set; }

        /// <summary>
        /// Checks to see if the DeadLetterQueueUrl property is set.
        /// </summary>
        internal bool IsSetDeadLetterQueueUrl() => this.DeadLetterQueueUrl != null;

        /// <summary>
        /// Gets and sets the property DomainName. 
        /// <para>
        /// The unique name of the domain.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string DomainName { get; set; }

        /// <summary>
        /// Checks to see if the DomainName property is set.
        /// </summary>
        internal bool IsSetDomainName() => this.DomainName != null;

        /// <summary>
        /// Gets and sets the property KmsKey. 
        /// <para>
        /// The customer managed AWS Key Management Service key ARN in the replica Region. Customer
        /// Profiles uses this key to encrypt the domain's data in the replica Region. You cannot
        /// change this value after the replica definition is created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 255)]
        public string KmsKey { get; set; }

        /// <summary>
        /// Checks to see if the KmsKey property is set.
        /// </summary>
        internal bool IsSetKmsKey() => this.KmsKey != null;

        /// <summary>
        /// Gets and sets the property Region. 
        /// <para>
        /// The Region to replicate the domain to. If you call this API in US East (N. Virginia),
        /// this must be US West (Oregon), and the other way around.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 8, Max = 31)]
        public string Region { get; set; }

        /// <summary>
        /// Checks to see if the Region property is set.
        /// </summary>
        internal bool IsSetRegion() => this.Region != null;
    }
}
