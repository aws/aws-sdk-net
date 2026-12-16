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
    /// The configuration for delivering log events to an HTTPS endpoint that accepts OpenTelemetry
    /// Protocol (OTLP) data over HTTP. CloudWatch Logs sends gzip-compressed protobuf payloads.
    /// 
    ///  
    /// <para>
    /// Each signal that the subscription filter delivers needs a URL. Spans, which are log
    /// events whose <c>@data_format</c> is <c>AWS-OTEL-TRACE-V1</c>, go to <c>tracesEndpoint</c>,
    /// or to <c>endpoint</c> with <c>/v1/traces</c> appended. All other log events go to
    /// <c>logsEndpoint</c>, or to <c>endpoint</c> with <c>/v1/logs</c> appended. Unless <c>fieldSelectionCriteria</c>
    /// limits <c>@data_format</c>, the filter delivers both signals, so specify <c>endpoint</c>
    /// or both <c>logsEndpoint</c> and <c>tracesEndpoint</c>.
    /// </para>
    ///  
    /// <para>
    /// Each URL must use HTTPS on port 443 or 4318, and must name a DNS host that resolves
    /// only to public IP addresses. A URL can't be an IP address, and can't contain user
    /// information, a query string, or a fragment. URLs can't point to CloudWatch Logs or
    /// X-Ray endpoints. CloudWatch Logs doesn't follow HTTP redirects.
    /// </para>
    /// </summary>
    public partial class OtlpDestinationConfiguration
    {
        /// <summary>
        /// Gets and sets the property Authentication. 
        /// <para>
        /// How CloudWatch Logs authenticates to the endpoint. The credential is stored in Secrets
        /// Manager, and the subscription filter stores only the ARN of the secret.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public HttpAuthentication Authentication { get; set; }

        /// <summary>
        /// Checks to see if the Authentication property is set.
        /// </summary>
        internal bool IsSetAuthentication() => this.Authentication != null;

        /// <summary>
        /// Gets and sets the property Endpoint. 
        /// <para>
        /// The base HTTPS URL of the OTLP endpoint. CloudWatch Logs appends <c>/v1/logs</c> for
        /// logs and <c>/v1/traces</c> for traces. If you also specify <c>logsEndpoint</c> or
        /// <c>tracesEndpoint</c>, that URL is used for its signal instead.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 9, Max = 2048)]
        public string Endpoint { get; set; }

        /// <summary>
        /// Checks to see if the Endpoint property is set.
        /// </summary>
        internal bool IsSetEndpoint() => this.Endpoint != null;

        /// <summary>
        /// Gets and sets the property Headers. 
        /// <para>
        /// Up to 20 additional HTTP headers to send with every request, for example vendor-specific
        /// settings. Header names can't be standard HTTP header names, can't start with <c>x-amz-</c>
        /// or <c>proxy-</c>, and can't be the header that <c>authentication</c> sets. Don't use
        /// headers for credentials. Use <c>authentication</c> instead.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public Dictionary<string, string> Headers { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Headers property is set.
        /// </summary>
        internal bool IsSetHeaders() => this.Headers != null && (this.Headers.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property LogsEndpoint. 
        /// <para>
        /// The full HTTPS URL to send logs to. CloudWatch Logs uses this URL exactly as given.
        /// If you specify both <c>endpoint</c> and <c>logsEndpoint</c>, logs are sent to <c>logsEndpoint</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 9, Max = 2048)]
        public string LogsEndpoint { get; set; }

        /// <summary>
        /// Checks to see if the LogsEndpoint property is set.
        /// </summary>
        internal bool IsSetLogsEndpoint() => this.LogsEndpoint != null;

        /// <summary>
        /// Gets and sets the property MaxPayloadSizeInBytes. 
        /// <para>
        /// The maximum uncompressed size, in bytes, of the body of one request to the endpoint.
        /// Valid values are from 65,536 to 4,194,304. The default is 1,048,576.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 65536, Max = 4194304)]
        public int? MaxPayloadSizeInBytes { get; set; }

        /// <summary>
        /// Checks to see if the MaxPayloadSizeInBytes property is set.
        /// </summary>
        internal bool IsSetMaxPayloadSizeInBytes() => this.MaxPayloadSizeInBytes.HasValue;

        /// <summary>
        /// Gets and sets the property TracesEndpoint. 
        /// <para>
        /// The full HTTPS URL to send traces to. CloudWatch Logs uses this URL exactly as given.
        /// If you specify both <c>endpoint</c> and <c>tracesEndpoint</c>, traces are sent to
        /// <c>tracesEndpoint</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 9, Max = 2048)]
        public string TracesEndpoint { get; set; }

        /// <summary>
        /// Checks to see if the TracesEndpoint property is set.
        /// </summary>
        internal bool IsSetTracesEndpoint() => this.TracesEndpoint != null;
    }
}
