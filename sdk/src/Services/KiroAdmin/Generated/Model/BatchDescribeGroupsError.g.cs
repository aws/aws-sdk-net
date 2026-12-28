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

namespace Amazon.KiroAdmin.Model
{
    /// <summary>
    /// A requested group ID that wasn't described.
    /// </summary>
    public partial class BatchDescribeGroupsError
    {
        /// <summary>
        /// Gets and sets the property Code. Why the group wasn't described. `NOT_FOUND` means
        /// the external identity provider has no group with this ID. `INTERNAL_FAILURE` means
        /// the group couldn't be described this time; retry the request for this ID.
        /// </summary>
        [AWSProperty(Required = true)]
        public BatchDescribeErrorCode Code { get; set; }

        /// <summary>
        /// Checks to see if the Code property is set.
        /// </summary>
        internal bool IsSetCode() => this.Code != null;

        /// <summary>
        /// Gets and sets the property GroupId. The requested group ID.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string GroupId { get; set; }

        /// <summary>
        /// Checks to see if the GroupId property is set.
        /// </summary>
        internal bool IsSetGroupId() => this.GroupId != null;

        /// <summary>
        /// Gets and sets the property Message. A description of why the group wasn't described.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string Message { get; set; }

        /// <summary>
        /// Checks to see if the Message property is set.
        /// </summary>
        internal bool IsSetMessage() => this.Message != null;
    }
}
