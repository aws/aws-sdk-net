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
    /// An object that represents the image tag details for an image in a premium repository
    /// that you're entitled to.
    /// </summary>
    public partial class EntitledImageTagDetail
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The time stamp that indicates when the image tag was created.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ImageDetail. 
        /// <para>
        /// An object that describes the details of the image.
        /// </para>
        /// </summary>
        public ReferencedImageDetail ImageDetail { get; set; }

        /// <summary>
        /// Checks to see if the ImageDetail property is set.
        /// </summary>
        internal bool IsSetImageDetail() => this.ImageDetail != null;

        /// <summary>
        /// Gets and sets the property ImageTag. 
        /// <para>
        /// The tag that's associated with the image.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 300)]
        public string ImageTag { get; set; }

        /// <summary>
        /// Checks to see if the ImageTag property is set.
        /// </summary>
        internal bool IsSetImageTag() => this.ImageTag != null;
    }
}
