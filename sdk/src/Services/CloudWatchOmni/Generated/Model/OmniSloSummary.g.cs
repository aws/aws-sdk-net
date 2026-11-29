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
    /// A summary of an SLO, returned by ListOmniSlos. It omits the definition; use GetOmniSlo
    /// for it.
    /// </summary>
    public partial class OmniSloSummary
    {
        /// <summary>
        /// Gets and sets the property Name. The display name of the SLO.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Objective. The target, warning ratio and time window of
        /// the SLO, so a list page can show them without a GetOmniSlo per item.
        /// </summary>
        public SloObjective Objective { get; set; }

        /// <summary>
        /// Checks to see if the Objective property is set.
        /// </summary>
        internal bool IsSetObjective() => this.Objective != null;

        /// <summary>
        /// Gets and sets the property ServiceAttributes. The service the SLO is about. Absent
        /// when the SLO has none.
        /// </summary>
        public SloServiceAttributes ServiceAttributes { get; set; }

        /// <summary>
        /// Checks to see if the ServiceAttributes property is set.
        /// </summary>
        internal bool IsSetServiceAttributes() => this.ServiceAttributes != null;

        /// <summary>
        /// Gets and sets the property SloArn. The Amazon Resource Name (ARN) of the SLO.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string SloArn { get; set; }

        /// <summary>
        /// Checks to see if the SloArn property is set.
        /// </summary>
        internal bool IsSetSloArn() => this.SloArn != null;

        /// <summary>
        /// Gets and sets the property SloId. The stable identifier of the SLO.
        /// </summary>
        [AWSProperty(Required = true, Min = 32, Max = 32)]
        public string SloId { get; set; }

        /// <summary>
        /// Checks to see if the SloId property is set.
        /// </summary>
        internal bool IsSetSloId() => this.SloId != null;

        /// <summary>
        /// Gets and sets the property SpaceId. The ID of the space that owns the SLO.
        /// </summary>
        [AWSProperty(Required = true)]
        public string SpaceId { get; set; }

        /// <summary>
        /// Checks to see if the SpaceId property is set.
        /// </summary>
        internal bool IsSetSpaceId() => this.SpaceId != null;

        /// <summary>
        /// Gets and sets the property State. The current state of the SLO. Absent when the SLO
        /// has not been evaluated yet.
        /// </summary>
        public SloStateInfo State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. The timestamp when the SLO was last updated.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
