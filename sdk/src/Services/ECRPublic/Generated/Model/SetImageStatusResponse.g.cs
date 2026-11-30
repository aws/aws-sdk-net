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

namespace Amazon.ECRPublic.Model
{
    /// <summary>
    /// This is the response object from the SetImageStatus operation.
    /// </summary>
    public partial class SetImageStatusResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ImageId. 
        /// <para>
        /// The image ID of the image that the status was set on.
        /// </para>
        /// </summary>
        public ImageIdentifier ImageId { get; set; }

        /// <summary>
        /// Checks to see if the ImageId property is set.
        /// </summary>
        internal bool IsSetImageId() => this.ImageId != null;

        /// <summary>
        /// Gets and sets the property RepositoryName. 
        /// <para>
        /// The repository name that's associated with the request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 2, Max = 205)]
        public string RepositoryName { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryName property is set.
        /// </summary>
        internal bool IsSetRepositoryName() => this.RepositoryName != null;

        /// <summary>
        /// Gets and sets the property RepositoryType. 
        /// <para>
        /// The type of the repository.
        /// </para>
        /// </summary>
        public RepositoryType RepositoryType { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryType property is set.
        /// </summary>
        internal bool IsSetRepositoryType() => this.RepositoryType != null;

        /// <summary>
        /// Gets and sets the property ScheduledDeletionAt. 
        /// <para>
        /// The date and time that the deprecated image is scheduled for deletion. This is the
        /// time of the <c>SetImageStatus</c> request plus the deprecation period. Amazon ECR
        /// deletes the image within 24 hours after this time. Amazon ECR returns this value only
        /// when the image status is <c>DEPRECATED</c>.
        /// </para>
        /// </summary>
        public DateTime? ScheduledDeletionAt { get; set; }

        /// <summary>
        /// Checks to see if the ScheduledDeletionAt property is set.
        /// </summary>
        internal bool IsSetScheduledDeletionAt() => this.ScheduledDeletionAt.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the image. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ACTIVE</c>: The image isn't scheduled for deletion.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DEPRECATED</c>: The image is scheduled for deletion. Entitled buyers can still
        /// pull it until it's deleted.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public ImageStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
