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
    /// For a deployed app: how many of its users pay today.
    /// </summary>
    public partial class MeasuredConversion
    {
        /// <summary>
        /// Gets and sets the property PayingUsers. Users who pay. At most `users`.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 10000000000)]
        public long? PayingUsers { get; set; }

        /// <summary>
        /// Checks to see if the PayingUsers property is set.
        /// </summary>
        internal bool IsSetPayingUsers() => this.PayingUsers.HasValue;

        /// <summary>
        /// Gets and sets the property Users. Users of the app.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 10000000000)]
        public long? Users { get; set; }

        /// <summary>
        /// Checks to see if the Users property is set.
        /// </summary>
        internal bool IsSetUsers() => this.Users.HasValue;
    }
}
