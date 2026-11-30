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

namespace Amazon.CustomerProfiles.Model
{
    /// <summary>
    /// An error for an intent type that couldn't be generated.
    /// </summary>
    public partial class IntentError
    {
        /// <summary>
        /// Gets and sets the property Code. 
        /// <para>
        /// The error code that describes why the intent couldn't be generated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public IntentErrorCode Code { get; set; }

        /// <summary>
        /// Checks to see if the Code property is set.
        /// </summary>
        internal bool IsSetCode() => this.Code != null;

        /// <summary>
        /// Gets and sets the property IntentType. 
        /// <para>
        /// The intent type that couldn't be generated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public IntentType IntentType { get; set; }

        /// <summary>
        /// Checks to see if the IntentType property is set.
        /// </summary>
        internal bool IsSetIntentType() => this.IntentType != null;

        /// <summary>
        /// Gets and sets the property Message. 
        /// <para>
        /// A message that describes the error.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Message { get; set; }

        /// <summary>
        /// Checks to see if the Message property is set.
        /// </summary>
        internal bool IsSetMessage() => this.Message != null;
    }
}
