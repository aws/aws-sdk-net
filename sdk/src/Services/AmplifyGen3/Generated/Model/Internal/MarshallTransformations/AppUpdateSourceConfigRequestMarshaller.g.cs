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
    /// AppUpdateSourceConfigRequest Marshaller
    /// </summary>
    public partial class AppUpdateSourceConfigRequestMarshaller : IRequestMarshaller<AppUpdateSourceConfigRequest, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AppUpdateSourceConfigRequest requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetGitHubSource())
            {
                context.Writer.WritePropertyName("GitHubSource");
                context.Writer.WriteStartObject();

                var marshaller = AppUpdateGitHubSourceRequestMarshaller.Instance;
                marshaller.Marshall(requestObject.GitHubSource, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetGitLabSource())
            {
                context.Writer.WritePropertyName("GitLabSource");
                context.Writer.WriteStartObject();

                var marshaller = AppUpdateGitLabSourceRequestMarshaller.Instance;
                marshaller.Marshall(requestObject.GitLabSource, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetNoSource())
            {
                context.Writer.WritePropertyName("NoSource");
                context.Writer.WriteStartObject();

                var marshaller = NoSourceMarshaller.Instance;
                marshaller.Marshall(requestObject.NoSource, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AppUpdateSourceConfigRequestMarshaller Instance = new AppUpdateSourceConfigRequestMarshaller();
    }
}
