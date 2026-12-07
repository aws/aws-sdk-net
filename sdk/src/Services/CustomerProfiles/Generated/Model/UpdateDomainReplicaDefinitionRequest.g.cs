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
    /// Container for the parameters to the UpdateDomainReplicaDefinition operation. Updates
    /// the replica definition of a domain for the specified replica Region. Only <c>DeadLetterQueueUrl</c>
    /// can be updated. <c>Region</c> and <c>KmsKey</c> cannot be changed. <para> If the domain
    /// is associated with an Amazon Connect instance, it must be an Amazon Connect Customer
    /// instance, and the caller must have permission to call <c>connect:DescribeInstanceAttribute</c>
    /// on it. </para> <para> This API is available only to Amazon Connect Global Resiliency
    /// customers. To onboard Customer Profiles to Amazon Connect Global Resiliency, contact
    /// AWS Support. </para>
    /// </summary>
    public partial class UpdateDomainReplicaDefinitionRequest : AmazonCustomerProfilesRequest
    {
        /// <summary>
        /// Gets and sets the property DeadLetterQueueUrl. 
        /// <para>
        /// The URL of the SQS dead letter queue in the replica Region, which is used for reporting
        /// errors associated with ingesting data from third party applications. To remove the
        /// dead letter queue, specify an empty string.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 255)]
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
        /// Gets and sets the property Region. 
        /// <para>
        /// The replica Region of the definition to update.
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
