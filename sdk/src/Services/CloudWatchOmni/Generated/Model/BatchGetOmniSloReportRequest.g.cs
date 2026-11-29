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
    /// Container for the parameters to the BatchGetOmniSloReport operation. Returns the current
    /// measurements of up to 50 SLOs in one space: state, attainment, error budget consumed,
    /// burn rate over one recent window, and the estimated time the budget runs out. GetOmniSlo
    /// and ListOmniSlos report the measurement taken when the state last changed; this operation
    /// reports it as of now. Each requested SLO appears exactly once, in reports or in errors.
    /// An SLO that does not exist in the space is a NOT_FOUND entry in errors, not a failure
    /// of the call.
    /// </summary>
    public partial class BatchGetOmniSloReportRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property BurnRate. The burn-rate window. Omitted means a 60-minute
        /// window.
        /// </summary>
        public SloReportBurnRateInput BurnRate { get; set; }

        /// <summary>
        /// Checks to see if the BurnRate property is set.
        /// </summary>
        internal bool IsSetBurnRate() => this.BurnRate != null;

        /// <summary>
        /// Gets and sets the property SloIds. The SLOs to report on: 1 to 50 identifiers, each
        /// at most once.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public List<string> SloIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the SloIds property is set.
        /// </summary>
        internal bool IsSetSloIds() => this.SloIds != null && (this.SloIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SpaceId. The unique ID of the space that owns the SLOs.
        /// </summary>
        [AWSProperty(Required = true)]
        public string SpaceId { get; set; }

        /// <summary>
        /// Checks to see if the SpaceId property is set.
        /// </summary>
        internal bool IsSetSpaceId() => this.SpaceId != null;
    }
}
