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

namespace Amazon.CloudWatchLogs.Model
{
    /// <summary>
    /// Use this processor to parse Amazon VPC vended logs, extract fields, and and convert
    /// them into a JSON format. This processor always processes the entire log event message.
    /// 
    ///  
    /// <para>
    /// This processor doesn't support custom log formats, such as NAT gateway logs. For more
    /// information about custom log formats in Amazon VPC, see <a href="https://docs.aws.amazon.com/vpc/latest/userguide/flow-logs-records-examples.html#flow-log-example-tcp-flag">
    /// parseVPC</a> For more information about this processor including examples, see <a
    /// href="https://docs.aws.amazon.com/AmazonCloudWatch/latest/logs/CloudWatch-Logs-Transformation-BuiltIn.html#CloudWatch-Logs-Transformation-parseVPC">
    /// parseVPC</a>.
    /// </para>
    ///  <important> 
    /// <para>
    /// If you use this processor, it must be the first processor in your transformer.
    /// </para>
    ///  </important>
    /// </summary>
    public partial class ParseVPC
    {
        /// <summary>
        /// Gets and sets the property Source. 
        /// <para>
        /// Omit this parameter and the whole log message will be processed by this processor.
        /// No other value than <c>@message</c> is allowed for <c>source</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;
    }
}
