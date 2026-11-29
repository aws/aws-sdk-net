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

namespace Amazon.AppMonetization.Model
{
    /// <summary>
    /// A one-time price for an app: a usage pack a buyer can purchase once to credit a metric.
    /// </summary>
    public partial class OneTimePrice
    {
        /// <summary>
        /// Gets and sets the property AppId. The ID of the app the one-time price belongs to.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AppId { get; set; }

        /// <summary>
        /// Checks to see if the AppId property is set.
        /// </summary>
        internal bool IsSetAppId() => this.AppId != null;

        /// <summary>
        /// Gets and sets the property Arn. The Amazon Resource Name (ARN) of the one-time price.
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property Definition. The definition of the one-time price, including
        /// its display name, price, metric, and credited capacity.
        /// </summary>
        [AWSProperty(Required = true)]
        public OneTimePriceDefinition Definition { get; set; }

        /// <summary>
        /// Checks to see if the Definition property is set.
        /// </summary>
        internal bool IsSetDefinition() => this.Definition != null;

        /// <summary>
        /// Gets and sets the property OneTimePriceId. The service-assigned ID of the one-time
        /// price.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string OneTimePriceId { get; set; }

        /// <summary>
        /// Checks to see if the OneTimePriceId property is set.
        /// </summary>
        internal bool IsSetOneTimePriceId() => this.OneTimePriceId != null;

        /// <summary>
        /// Gets and sets the property Stage. The offering stage the one-time price was read from.
        /// </summary>
        public PlanStage Stage { get; set; }

        /// <summary>
        /// Checks to see if the Stage property is set.
        /// </summary>
        internal bool IsSetStage() => this.Stage != null;
    }
}
