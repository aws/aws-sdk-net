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

using Amazon.CredentialBrokerControl.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.CredentialBrokerControl.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// OnBehalfOfTokenExchangeConfigurationInput Marshaller
    /// </summary>
    public partial class OnBehalfOfTokenExchangeConfigurationInputMarshaller : IRequestMarshaller<OnBehalfOfTokenExchangeConfigurationInput, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(OnBehalfOfTokenExchangeConfigurationInput requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetSubjectTokenSource())
            {
                context.Writer.WritePropertyName("subjectTokenSource");
                context.Writer.WriteStartObject();

                var marshaller = SubjectTokenSourceConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.SubjectTokenSource, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTokenExchangeActorConfiguration())
            {
                context.Writer.WritePropertyName("tokenExchangeActorConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = TokenExchangeActorConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.TokenExchangeActorConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTokenExchangeRequesterConfiguration())
            {
                context.Writer.WritePropertyName("tokenExchangeRequesterConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = TokenExchangeRequesterConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.TokenExchangeRequesterConfiguration, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static OnBehalfOfTokenExchangeConfigurationInputMarshaller Instance = new OnBehalfOfTokenExchangeConfigurationInputMarshaller();
    }
}
