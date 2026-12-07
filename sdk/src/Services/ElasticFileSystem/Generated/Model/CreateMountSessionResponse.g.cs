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

namespace Amazon.ElasticFileSystem.Model
{
    /// <summary>
    /// This is the response object from the CreateMountSession operation.
    /// </summary>
    public partial class CreateMountSessionResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Endpoints. 
        /// <para>
        /// The endpoints that you can use to mount the file system. Each endpoint includes an
        /// IP address, a port, and a mount token.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<MountSessionEndpoint> Endpoints { get; set; } = AWSConfigs.InitializeCollections ? new List<MountSessionEndpoint>() : null;

        /// <summary>
        /// Checks to see if the Endpoints property is set.
        /// </summary>
        internal bool IsSetEndpoints() => this.Endpoints != null && (this.Endpoints.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property FileSystemId. 
        /// <para>
        /// The ID of the file system that the mount session applies to.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 128)]
        public string FileSystemId { get; set; }

        /// <summary>
        /// Checks to see if the FileSystemId property is set.
        /// </summary>
        internal bool IsSetFileSystemId() => this.FileSystemId != null;

        /// <summary>
        /// Gets and sets the property PreferredAvailabilityZoneId. 
        /// <para>
        /// The ID of the preferred Availability Zone that was specified in the request, if any.
        /// The Availability Zone of an individual endpoint can differ from this value.
        /// </para>
        /// </summary>
        public string PreferredAvailabilityZoneId { get; set; }

        /// <summary>
        /// Checks to see if the PreferredAvailabilityZoneId property is set.
        /// </summary>
        internal bool IsSetPreferredAvailabilityZoneId() => this.PreferredAvailabilityZoneId != null;
    }
}
