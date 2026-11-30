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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// The Amazon CloudWatch tracing configuration of a SageMaker endpoint. Traces include
    /// the request and response payloads, and SageMaker sends them to the Amazon CloudWatch
    /// Logs log group <c>/aws/sagemaker/Endpoints/&lt;endpoint-name&gt;/traces</c>.
    /// 
    ///  
    /// <para>
    /// You can't enable tracing together with data capture (<c>EnableCapture</c> set to <c>True</c>
    /// in <c>DataCaptureConfig</c>), with serverless variants, or with multi-model endpoints.
    /// </para>
    /// </summary>
    public partial class TracingConfig
    {
        /// <summary>
        /// Gets and sets the property EnableTracing. 
        /// <para>
        /// Specifies whether tracing is enabled. Set to <c>true</c> to send traces to the log
        /// group. If you don't specify <c>TracingConfig</c>, tracing is disabled.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? EnableTracing { get; set; }

        /// <summary>
        /// Checks to see if the EnableTracing property is set.
        /// </summary>
        internal bool IsSetEnableTracing() => this.EnableTracing.HasValue;

        /// <summary>
        /// Gets and sets the property InitialSamplingPercentage. 
        /// <para>
        /// The percentage of inference requests to trace. Valid values: <c>0</c> to <c>100</c>.
        /// With <c>0</c>, SageMaker traces no requests.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 100)]
        public int? InitialSamplingPercentage { get; set; }

        /// <summary>
        /// Checks to see if the InitialSamplingPercentage property is set.
        /// </summary>
        internal bool IsSetInitialSamplingPercentage() => this.InitialSamplingPercentage.HasValue;

        /// <summary>
        /// Gets and sets the property KmsKeyId. 
        /// <para>
        /// The ID or ARN of the Key Management Service key that SageMaker uses to encrypt the
        /// payloads that it delivers to <c>LargePayloadDeliveryS3Uri</c>. If you specify a key,
        /// you also need to specify <c>LargePayloadDeliveryS3Uri</c>.
        /// </para>
        ///  
        /// <para>
        /// The <c>KmsKeyId</c> can be any of the following formats, in the endpoint's Region:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Key ID – the unique identifier of the key
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Key ARN – the Amazon Resource Name (ARN) of the key
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Alias name – an alias for the key, starting with <c>alias/</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Alias ARN – the ARN of the alias
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Min = 0, Max = 2048)]
        public string KmsKeyId { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyId property is set.
        /// </summary>
        internal bool IsSetKmsKeyId() => this.KmsKeyId != null;

        /// <summary>
        /// Gets and sets the property LargePayloadDeliveryS3Uri. 
        /// <para>
        /// The Amazon S3 URI that SageMaker delivers large request and response payloads of traced
        /// requests to. SageMaker truncates payloads larger than 512 KiB in the trace and delivers
        /// the full payload to the specified S3 URI. If you don't specify one, only the truncated
        /// payload is available.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 512)]
        public string LargePayloadDeliveryS3Uri { get; set; }

        /// <summary>
        /// Checks to see if the LargePayloadDeliveryS3Uri property is set.
        /// </summary>
        internal bool IsSetLargePayloadDeliveryS3Uri() => this.LargePayloadDeliveryS3Uri != null;
    }
}
