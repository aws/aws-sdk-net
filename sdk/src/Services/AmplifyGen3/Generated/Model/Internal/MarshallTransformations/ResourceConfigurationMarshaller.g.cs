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

using Amazon.AmplifyGen3.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.AmplifyGen3.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ResourceConfiguration Marshaller
    /// </summary>
    public partial class ResourceConfigurationMarshaller : IRequestMarshaller<ResourceConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ResourceConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetBedrock())
            {
                context.Writer.WritePropertyName("Bedrock");
                context.Writer.WriteStartObject();

                var marshaller = BedrockConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.Bedrock, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetCustom())
            {
                context.Writer.WritePropertyName("Custom");
                context.Writer.WriteStartObject();

                var marshaller = CustomConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.Custom, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetDsql())
            {
                context.Writer.WritePropertyName("Dsql");
                context.Writer.WriteStartObject();

                var marshaller = DsqlConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.Dsql, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetS3())
            {
                context.Writer.WritePropertyName("S3");
                context.Writer.WriteStartObject();

                var marshaller = S3ConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.S3, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ResourceConfigurationMarshaller Instance = new ResourceConfigurationMarshaller();
    }
}
