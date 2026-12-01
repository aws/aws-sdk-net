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
    /// EnvironmentUpdateBackendRequest Marshaller
    /// </summary>
    public partial class EnvironmentUpdateBackendRequestMarshaller : IRequestMarshaller<EnvironmentUpdateBackendRequest, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(EnvironmentUpdateBackendRequest requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAuth())
            {
                context.Writer.WritePropertyName("Auth");
                context.Writer.WriteStringValue(requestObject.Auth);
            }

            if (requestObject.IsSetDatabase())
            {
                context.Writer.WritePropertyName("Database");
                context.Writer.WriteStartObject();

                var marshaller = DatabaseConfigRequestMarshaller.Instance;
                marshaller.Marshall(requestObject.Database, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetDatabaseLogConfig())
            {
                context.Writer.WritePropertyName("DatabaseLogConfig");
                context.Writer.WriteStartObject();

                var marshaller = DatabaseLogConfigRequestMarshaller.Instance;
                marshaller.Marshall(requestObject.DatabaseLogConfig, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static EnvironmentUpdateBackendRequestMarshaller Instance = new EnvironmentUpdateBackendRequestMarshaller();
    }
}
