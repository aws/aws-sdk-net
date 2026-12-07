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

using Amazon.Connect.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.Connect.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// SyntheticCustomerPersona Marshaller
    /// </summary>
    public partial class SyntheticCustomerPersonaMarshaller : IRequestMarshaller<SyntheticCustomerPersona, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(SyntheticCustomerPersona requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetCommunicationStyle())
            {
                context.Writer.WritePropertyName("CommunicationStyle");
                context.Writer.WriteStringValue(requestObject.CommunicationStyle);
            }

            if (requestObject.IsSetCooperativeness())
            {
                context.Writer.WritePropertyName("Cooperativeness");
                context.Writer.WriteStringValue(requestObject.Cooperativeness);
            }

            if (requestObject.IsSetDomainKnowledge())
            {
                context.Writer.WritePropertyName("DomainKnowledge");
                context.Writer.WriteStringValue(requestObject.DomainKnowledge);
            }

            if (requestObject.IsSetEmotionalState())
            {
                context.Writer.WritePropertyName("EmotionalState");
                context.Writer.WriteStringValue(requestObject.EmotionalState);
            }

            if (requestObject.IsSetLanguage())
            {
                context.Writer.WritePropertyName("Language");
                context.Writer.WriteStringValue(requestObject.Language);
            }

            if (requestObject.IsSetName())
            {
                context.Writer.WritePropertyName("Name");
                context.Writer.WriteStringValue(requestObject.Name);
            }

            if (requestObject.IsSetVoice())
            {
                context.Writer.WritePropertyName("Voice");
                context.Writer.WriteStringValue(requestObject.Voice);
            }

            if (requestObject.IsSetVoiceEngine())
            {
                context.Writer.WritePropertyName("VoiceEngine");
                context.Writer.WriteStringValue(requestObject.VoiceEngine);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static SyntheticCustomerPersonaMarshaller Instance = new SyntheticCustomerPersonaMarshaller();
    }
}
