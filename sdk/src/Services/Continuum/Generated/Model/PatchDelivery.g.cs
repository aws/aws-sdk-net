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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// Delivery of a patch to a destination the customer owns: an object in the environment's
    /// source bucket or a pull request in the source repository.
    /// </summary>
    public partial class PatchDelivery
    {
        /// <summary>
        /// Gets and sets the property ChangeRequest. 
        /// <para>
        /// The pull request (GitHub) or merge request (GitLab) this patch was delivered as, as
        /// Continuum last read it from the provider. Absent until Continuum first reads it, and
        /// for deliveries that are not a pull or merge request.
        /// </para>
        /// </summary>
        public DeliveredChangeRequest ChangeRequest { get; set; }

        /// <summary>
        /// Checks to see if the ChangeRequest property is set.
        /// </summary>
        internal bool IsSetChangeRequest() => this.ChangeRequest != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The current status of the resource.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DeliveryStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Target. 
        /// <para>
        /// The target.
        /// </para>
        /// </summary>
        public DestinationTarget Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The timestamp when the resource was last updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
