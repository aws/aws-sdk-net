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
    /// This is the response object from the DisassociateRepositories operation.
    /// </summary>
    public partial class DisassociateRepositoriesResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AssociatedRepositoryName. 
        /// <para>
        /// The name of the repository that was disassociated from the source repository.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 2, Max = 205)]
        public string AssociatedRepositoryName { get; set; }

        /// <summary>
        /// Checks to see if the AssociatedRepositoryName property is set.
        /// </summary>
        internal bool IsSetAssociatedRepositoryName() => this.AssociatedRepositoryName != null;

        /// <summary>
        /// Gets and sets the property AssociatedRepositoryType. 
        /// <para>
        /// The type of the repository that was disassociated from the source repository.
        /// </para>
        /// </summary>
        public RepositoryType AssociatedRepositoryType { get; set; }

        /// <summary>
        /// Checks to see if the AssociatedRepositoryType property is set.
        /// </summary>
        internal bool IsSetAssociatedRepositoryType() => this.AssociatedRepositoryType != null;

        /// <summary>
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The registry ID that's associated with the request.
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
        /// The name of the source repository.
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
        /// The type of the source repository.
        /// </para>
        /// </summary>
        public RepositoryType RepositoryType { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryType property is set.
        /// </summary>
        internal bool IsSetRepositoryType() => this.RepositoryType != null;
    }
}
