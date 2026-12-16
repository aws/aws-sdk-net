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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// Projected content for a PATCH artifact: the remediation patch for one repository,
    /// with the descriptors needed to verify and apply it and the state of its delivery to
    /// the customer's own bucket or repository.
    /// </summary>
    public partial class PatchBody
    {
        /// <summary>
        /// Gets and sets the property Delivery. 
        /// <para>
        /// Delivery of a patch to a destination the customer owns: an object in the environment's
        /// source bucket or a pull request in the source repository.
        /// </para>
        /// </summary>
        public PatchDelivery Delivery { get; set; }

        /// <summary>
        /// Checks to see if the Delivery property is set.
        /// </summary>
        internal bool IsSetDelivery() => this.Delivery != null;

        /// <summary>
        /// Gets and sets the property Format. 
        /// <para>
        /// The format.
        /// </para>
        /// </summary>
        public PatchFormat Format { get; set; }

        /// <summary>
        /// Checks to see if the Format property is set.
        /// </summary>
        internal bool IsSetFormat() => this.Format != null;

        /// <summary>
        /// Gets and sets the property Patch. 
        /// <para>
        /// The patch.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 5242880)]
        public string Patch { get; set; }

        /// <summary>
        /// Checks to see if the Patch property is set.
        /// </summary>
        internal bool IsSetPatch() => this.Patch != null;

        /// <summary>
        /// Gets and sets the property PatchSha256. 
        /// <para>
        /// The patch Sha256.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 64, Max = 64)]
        public string PatchSha256 { get; set; }

        /// <summary>
        /// Checks to see if the PatchSha256 property is set.
        /// </summary>
        internal bool IsSetPatchSha256() => this.PatchSha256 != null;

        /// <summary>
        /// Gets and sets the property RepositoryName. 
        /// <para>
        /// The repository Name.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string RepositoryName { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryName property is set.
        /// </summary>
        internal bool IsSetRepositoryName() => this.RepositoryName != null;

        /// <summary>
        /// Gets and sets the property SizeBytes. 
        /// <para>
        /// The size Bytes.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public long? SizeBytes { get; set; }

        /// <summary>
        /// Checks to see if the SizeBytes property is set.
        /// </summary>
        internal bool IsSetSizeBytes() => this.SizeBytes.HasValue;
    }
}
