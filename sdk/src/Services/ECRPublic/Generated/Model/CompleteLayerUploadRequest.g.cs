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
    /// Container for the parameters to the CompleteLayerUpload operation. Informs Amazon
    /// ECR that the image layer upload is complete for a specified public registry, repository
    /// name, and upload ID. You can optionally provide a <c>sha256</c> digest of the image
    /// layer for data validation purposes. <para> When an image is pushed, the CompleteLayerUpload
    /// API is called once for each new image layer to verify that the upload is complete.
    /// </para> <note> <para> This operation is used by the Amazon ECR proxy and is not generally
    /// used by customers for pulling and pushing images. In most cases, you should use the
    /// <c>docker</c> CLI to pull, tag, and push images. </para> </note>
    /// </summary>
    public partial class CompleteLayerUploadRequest : AmazonECRPublicRequest
    {
        /// <summary>
        /// Gets and sets the property LayerDigests. 
        /// <para>
        /// The <c>sha256</c> digest of the image layer.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 100)]
        public List<string> LayerDigests { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the LayerDigests property is set.
        /// </summary>
        internal bool IsSetLayerDigests() => this.LayerDigests != null && (this.LayerDigests.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The Amazon Web Services account ID, or registry alias, associated with the registry
        /// where layers are uploaded. If you do not specify a registry, the default public registry
        /// is assumed.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 2, Max = 50)]
        public string RegistryId { get; set; }

        /// <summary>
        /// Checks to see if the RegistryId property is set.
        /// </summary>
        internal bool IsSetRegistryId() => this.RegistryId != null;

        /// <summary>
        /// Gets and sets the property RepositoryName. 
        /// <para>
        /// The name of the repository in a public registry to associate with the image layer.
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
        /// The type of the repository. If you don't specify a type, Amazon ECR uses <c>FREE</c>.
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>FREE</c>: A free repository.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PREMIUM</c>: A premium repository that holds paid content.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public RepositoryType RepositoryType { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryType property is set.
        /// </summary>
        internal bool IsSetRepositoryType() => this.RepositoryType != null;

        /// <summary>
        /// Gets and sets the property UploadId. 
        /// <para>
        /// The upload ID from a previous <c>InitiateLayerUpload</c> operation to associate with
        /// the image layer.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string UploadId { get; set; }

        /// <summary>
        /// Checks to see if the UploadId property is set.
        /// </summary>
        internal bool IsSetUploadId() => this.UploadId != null;
    }
}
