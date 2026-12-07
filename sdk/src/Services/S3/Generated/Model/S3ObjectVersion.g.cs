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

namespace Amazon.S3.Model
{
    /// <summary>
    /// The version of an object.
    /// </summary>
    public partial class S3ObjectVersion : S3Object
    {
        /// <summary>
        /// Gets and sets the property IsLatest. 
        /// <para>
        /// Specifies whether the object is (true) or is not (false) the latest version of an
        /// object.
        /// </para>
        /// </summary>
        public bool? IsLatest { get; set; }

        /// <summary>
        /// Checks to see if the IsLatest property is set.
        /// </summary>
        internal bool IsSetIsLatest() => this.IsLatest.HasValue;

        /// <summary>
        /// Gets and sets the property VersionId. 
        /// <para>
        /// Version ID of an object.
        /// </para>
        /// </summary>
        public string VersionId { get; set; }

        /// <summary>
        /// Checks to see if the VersionId property is set.
        /// </summary>
        internal bool IsSetVersionId() => this.VersionId != null;
    }
}
