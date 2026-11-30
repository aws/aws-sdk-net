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
    /// Container for the parameters to the SetImageStatus operation. Sets the status of an
    /// image in a premium repository to <c>ACTIVE</c> or <c>DEPRECATED</c>. When you deprecate
    /// an image, Amazon ECR deletes it after the deprecation period ends. You can't use this
    /// operation while the repository is in the <c>DRAFT</c> state.
    /// </summary>
    public partial class SetImageStatusRequest : AmazonECRPublicRequest
    {
        /// <summary>
        /// Gets and sets the property DeprecationPeriodDays. 
        /// <para>
        /// The number of days that Amazon ECR waits before it deletes the deprecated image. You
        /// can specify a value between 90 and 365. This parameter is required when you set <c>status</c>
        /// to <c>DEPRECATED</c>. Don't specify it when you set <c>status</c> to <c>ACTIVE</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 90, Max = 365)]
        public int? DeprecationPeriodDays { get; set; }

        /// <summary>
        /// Checks to see if the DeprecationPeriodDays property is set.
        /// </summary>
        internal bool IsSetDeprecationPeriodDays() => this.DeprecationPeriodDays.HasValue;

        /// <summary>
        /// Gets and sets the property ImageId. 
        /// <para>
        /// The image ID of the image to set the status for. If you specify a tag, the tag is
        /// resolved to the digest of the image that it currently points to, and the status is
        /// set on that image.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ImageIdentifier ImageId { get; set; }

        /// <summary>
        /// Checks to see if the ImageId property is set.
        /// </summary>
        internal bool IsSetImageId() => this.ImageId != null;

        /// <summary>
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The Amazon Web Services account ID that's associated with the public registry that
        /// contains the image. If you do not specify a registry, the default public registry
        /// is assumed. You can specify only your own account ID. Cross-account access through
        /// a repository policy isn't supported for this operation.
        /// </para>
        /// </summary>
        public string RegistryId { get; set; }

        /// <summary>
        /// Checks to see if the RegistryId property is set.
        /// </summary>
        internal bool IsSetRegistryId() => this.RegistryId != null;

        /// <summary>
        /// Gets and sets the property RepositoryName. 
        /// <para>
        /// The name of the repository that contains the image.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 2, Max = 205)]
        public string RepositoryName { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryName property is set.
        /// </summary>
        internal bool IsSetRepositoryName() => this.RepositoryName != null;

        /// <summary>
        /// Gets and sets the property RepositoryType. 
        /// <para>
        /// The type of the repository. You can set the image status only in a <c>PREMIUM</c>
        /// repository.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RepositoryType RepositoryType { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryType property is set.
        /// </summary>
        internal bool IsSetRepositoryType() => this.RepositoryType != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status to set on the image. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ACTIVE</c>: Cancels a pending deletion. You can do this only before the scheduled
        /// deletion time.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DEPRECATED</c>: Schedules the image for deletion after the deprecation period.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// After the scheduled deletion time, you can't change the status of the image.
        /// </para>
        ///  
        /// <para>
        /// If the image is part of a manifest list, Amazon ECR requires that a manifest list
        /// is deleted before the images that it references. To deprecate an image that a manifest
        /// list references, deprecate the manifest list first, with a scheduled deletion time
        /// before the image's. You can't set a manifest list to <c>ACTIVE</c> while it references
        /// deprecated images. Requests that break these rules fail with <c>ValidationException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ImageStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
