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
    /// An object that describes the image tag details that are returned by a <c>DescribeImageTags</c>
    /// action.
    /// </summary>
    public partial class ReferencedImageDetail
    {
        /// <summary>
        /// Gets and sets the property ArtifactMediaType. 
        /// <para>
        /// The artifact media type of the image.
        /// </para>
        /// </summary>
        public string ArtifactMediaType { get; set; }

        /// <summary>
        /// Checks to see if the ArtifactMediaType property is set.
        /// </summary>
        internal bool IsSetArtifactMediaType() => this.ArtifactMediaType != null;

        /// <summary>
        /// Gets and sets the property ImageDigest. 
        /// <para>
        /// The <c>sha256</c> digest of the image manifest.
        /// </para>
        /// </summary>
        public string ImageDigest { get; set; }

        /// <summary>
        /// Checks to see if the ImageDigest property is set.
        /// </summary>
        internal bool IsSetImageDigest() => this.ImageDigest != null;

        /// <summary>
        /// Gets and sets the property ImageManifestMediaType. 
        /// <para>
        /// The media type of the image manifest.
        /// </para>
        /// </summary>
        public string ImageManifestMediaType { get; set; }

        /// <summary>
        /// Checks to see if the ImageManifestMediaType property is set.
        /// </summary>
        internal bool IsSetImageManifestMediaType() => this.ImageManifestMediaType != null;

        /// <summary>
        /// Gets and sets the property ImagePushedAt. 
        /// <para>
        /// The date and time, expressed in standard JavaScript date format, which the current
        /// image tag was pushed to the repository at.
        /// </para>
        /// </summary>
        public DateTime? ImagePushedAt { get; set; }

        /// <summary>
        /// Checks to see if the ImagePushedAt property is set.
        /// </summary>
        internal bool IsSetImagePushedAt() => this.ImagePushedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ImageSizeInBytes. 
        /// <para>
        /// The size, in bytes, of the image in the repository.
        /// </para>
        ///  
        /// <para>
        /// If the image is a manifest list, this is the max size of all manifests in the list.
        /// </para>
        ///  <note> 
        /// <para>
        /// Beginning with Docker version 1.9, the Docker client compresses image layers before
        /// pushing them to a V2 Docker registry. The output of the <c>docker images</c> command
        /// shows the uncompressed image size, so it might return a larger image size than the
        /// image sizes that are returned by <c>DescribeImages</c>.
        /// </para>
        ///  </note>
        /// </summary>
        public long? ImageSizeInBytes { get; set; }

        /// <summary>
        /// Checks to see if the ImageSizeInBytes property is set.
        /// </summary>
        internal bool IsSetImageSizeInBytes() => this.ImageSizeInBytes.HasValue;

        /// <summary>
        /// Gets and sets the property ImageStatus. 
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
        public ImageStatus ImageStatus { get; set; }

        /// <summary>
        /// Checks to see if the ImageStatus property is set.
        /// </summary>
        internal bool IsSetImageStatus() => this.ImageStatus != null;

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
    }
}
