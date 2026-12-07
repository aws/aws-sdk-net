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

using Amazon.RedshiftServerless.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.RedshiftServerless.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// LoggingConfiguration Marshaller
    /// </summary>
    public partial class LoggingConfigurationMarshaller : IRequestMarshaller<LoggingConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(LoggingConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetLogDestinationType())
            {
                context.Writer.WritePropertyName("logDestinationType");
                context.Writer.WriteStringValue(requestObject.LogDestinationType);
            }

            if (requestObject.IsSetLogExports())
            {
                context.Writer.WritePropertyName("logExports");
                context.Writer.WriteStartArray();
                foreach (var requestObjectLogExportsListValue in requestObject.LogExports)
                {
                    context.Writer.WriteStringValue(requestObjectLogExportsListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetS3TableAction())
            {
                context.Writer.WritePropertyName("s3TableAction");
                context.Writer.WriteStringValue(requestObject.S3TableAction);
            }

            if (requestObject.IsSetS3TableGranularity())
            {
                context.Writer.WritePropertyName("s3TableGranularity");
                context.Writer.WriteStringValue(requestObject.S3TableGranularity);
            }

            if (requestObject.IsSetS3TableKmsKeyId())
            {
                context.Writer.WritePropertyName("s3TableKmsKeyId");
                context.Writer.WriteStringValue(requestObject.S3TableKmsKeyId);
            }

            if (requestObject.IsSetS3TableNames())
            {
                context.Writer.WritePropertyName("s3TableNames");
                context.Writer.WriteStartArray();
                foreach (var requestObjectS3TableNamesListValue in requestObject.S3TableNames)
                {
                    context.Writer.WriteStringValue(requestObjectS3TableNamesListValue);
                }
                context.Writer.WriteEndArray();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static LoggingConfigurationMarshaller Instance = new LoggingConfigurationMarshaller();
    }
}
