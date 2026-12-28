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

namespace Amazon.MediaConvert.Model
{
    /// <summary>
    /// Specify the AMWA AS-10 profile settings for MXF outputs when you set your MXF profile
    /// to AS-10.
    /// </summary>
    public partial class MxfAs10ProfileSettings
    {
        /// <summary>
        /// Gets and sets the property ShimName. Specify the AMWA AS-10 shim (constraint set)
        /// for this output. HIGH_HD_2014 is the only supported shim.
        /// </summary>
        public MxfAs10ShimName ShimName { get; set; }

        /// <summary>
        /// Checks to see if the ShimName property is set.
        /// </summary>
        internal bool IsSetShimName() => this.ShimName != null;
    }
}
