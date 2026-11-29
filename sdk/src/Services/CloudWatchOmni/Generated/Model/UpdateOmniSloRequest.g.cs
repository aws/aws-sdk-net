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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateOmniSlo operation. Updates an existing SLO.
    /// Omitted members are left unchanged, and a member that is present replaces that block
    /// whole, so read the SLO, change it, and write it back. Changing the SLI starts a new
    /// revision, which restarts the window totals.
    /// </summary>
    public partial class UpdateOmniSloRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property Description. A new description.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Name. A new display name. Renaming never changes the sloId
        /// or the ARN.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Objective. Replaces the whole objective, including the
        /// time window, so resend every member to keep. The error budget is recomputed from the
        /// stored window totals; no new revision starts.
        /// </summary>
        public SloObjective Objective { get; set; }

        /// <summary>
        /// Checks to see if the Objective property is set.
        /// </summary>
        internal bool IsSetObjective() => this.Objective != null;

        /// <summary>
        /// Gets and sets the property ServiceAttributes. Replaces the whole service attributes
        /// block, so resend every member to keep. Omit it to leave the stored attributes unchanged.
        /// </summary>
        public SloServiceAttributes ServiceAttributes { get; set; }

        /// <summary>
        /// Checks to see if the ServiceAttributes property is set.
        /// </summary>
        internal bool IsSetServiceAttributes() => this.ServiceAttributes != null;

        /// <summary>
        /// Gets and sets the property Sli. Replaces the whole SLI. Starts a new revision.
        /// </summary>
        public Sli Sli { get; set; }

        /// <summary>
        /// Checks to see if the Sli property is set.
        /// </summary>
        internal bool IsSetSli() => this.Sli != null;

        /// <summary>
        /// Gets and sets the property SloId. The SLO to update.
        /// </summary>
        [AWSProperty(Required = true, Min = 32, Max = 32)]
        public string SloId { get; set; }

        /// <summary>
        /// Checks to see if the SloId property is set.
        /// </summary>
        internal bool IsSetSloId() => this.SloId != null;

        /// <summary>
        /// Gets and sets the property SpaceId. The unique ID of the space that owns the SLO.
        /// </summary>
        [AWSProperty(Required = true)]
        public string SpaceId { get; set; }

        /// <summary>
        /// Checks to see if the SpaceId property is set.
        /// </summary>
        internal bool IsSetSpaceId() => this.SpaceId != null;
    }
}
