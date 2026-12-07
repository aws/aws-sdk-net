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
    /// Container for the parameters to the PutRegistryCatalogData operation. Create or update
    /// the catalog data for a public registry.
    /// </summary>
    public partial class PutRegistryCatalogDataRequest : AmazonECRPublicRequest
    {
        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the public registry. This description is shown in the Amazon ECR
        /// Public Gallery.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property DisplayName. 
        /// <para>
        /// The display name for a public registry. The display name is shown as the repository
        /// author in the Amazon ECR Public Gallery.
        /// </para>
        ///  <note> 
        /// <para>
        /// The registry display name is only publicly visible in the Amazon ECR Public Gallery
        /// for verified accounts.
        /// </para>
        ///  </note>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Checks to see if the DisplayName property is set.
        /// </summary>
        internal bool IsSetDisplayName() => this.DisplayName != null;

        /// <summary>
        /// Gets and sets the property LogoImageBlob. 
        /// <para>
        /// The base64-encoded logo image for the public registry. This logo is shown in the Amazon
        /// ECR Public Gallery.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 512000)]
        public MemoryStream LogoImageBlob { get; set; }

        /// <summary>
        /// Checks to see if the LogoImageBlob property is set.
        /// </summary>
        internal bool IsSetLogoImageBlob() => this.LogoImageBlob != null;
    }
}
