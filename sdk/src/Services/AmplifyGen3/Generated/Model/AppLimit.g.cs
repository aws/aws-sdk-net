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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// An app whose usage of a per-app limit exceeds the target plan's limit.
    /// </summary>
    public partial class AppLimit
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the app.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property Current. 
        /// <para>
        /// The app's current usage.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? Current { get; set; }

        /// <summary>
        /// Checks to see if the Current property is set.
        /// </summary>
        internal bool IsSetCurrent() => this.Current.HasValue;

        /// <summary>
        /// Gets and sets the property Region. 
        /// <para>
        /// The AWS Region of the app.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Region { get; set; }

        /// <summary>
        /// Checks to see if the Region property is set.
        /// </summary>
        internal bool IsSetRegion() => this.Region != null;

        /// <summary>
        /// Gets and sets the property TargetLimit. 
        /// <para>
        /// The target plan's limit for each app.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? TargetLimit { get; set; }

        /// <summary>
        /// Checks to see if the TargetLimit property is set.
        /// </summary>
        internal bool IsSetTargetLimit() => this.TargetLimit.HasValue;
    }
}
