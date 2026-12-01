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
    /// DefaultEnvironmentConfiguration Marshaller
    /// </summary>
    public partial class DefaultEnvironmentConfigurationMarshaller : IRequestMarshaller<DefaultEnvironmentConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(DefaultEnvironmentConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetBackend())
            {
                context.Writer.WritePropertyName("Backend");
                context.Writer.WriteStartObject();

                var marshaller = EnvironmentBackendConfigRequestMarshaller.Instance;
                marshaller.Marshall(requestObject.Backend, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetEnvironmentNetworkConfig())
            {
                context.Writer.WritePropertyName("EnvironmentNetworkConfig");
                context.Writer.WriteStartObject();

                var marshaller = EnvironmentNetworkConfigRequestMarshaller.Instance;
                marshaller.Marshall(requestObject.EnvironmentNetworkConfig, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetEnvironmentPermissionsConfig())
            {
                context.Writer.WritePropertyName("EnvironmentPermissionsConfig");
                context.Writer.WriteStartObject();

                var marshaller = EnvironmentPermissionsConfigRequestMarshaller.Instance;
                marshaller.Marshall(requestObject.EnvironmentPermissionsConfig, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetEnvironmentType())
            {
                context.Writer.WritePropertyName("EnvironmentType");
                context.Writer.WriteStringValue(requestObject.EnvironmentType);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static DefaultEnvironmentConfigurationMarshaller Instance = new DefaultEnvironmentConfigurationMarshaller();
    }
}
