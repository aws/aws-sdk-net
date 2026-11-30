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

using Amazon.BedrockAgentCore.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.BedrockAgentCore.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for PaymentIntent Object
    /// </summary>
    public partial class PaymentIntentUnmarshaller : IJsonUnmarshaller<PaymentIntent, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public PaymentIntent Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new PaymentIntent();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("authorizedAmount", targetDepth, ref reader))
                {
                    var unmarshaller = PaymentIntentAmountUnmarshaller.Instance;
                    unmarshalledObject.AuthorizedAmount = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("buyerApprovalStatus", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.BuyerApprovalStatus = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("captureStrategy", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.CaptureStrategy = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("capturedAmount", targetDepth, ref reader))
                {
                    var unmarshaller = PaymentIntentAmountUnmarshaller.Instance;
                    unmarshalledObject.CapturedAmount = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("captures", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<Capture, CaptureUnmarshaller>(CaptureUnmarshaller.Instance);
                    unmarshalledObject.Captures = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("checkoutDetails", targetDepth, ref reader))
                {
                    var unmarshaller = PaymentIntentCheckoutDetailsUnmarshaller.Instance;
                    unmarshalledObject.CheckoutDetails = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("createdAt", targetDepth, ref reader))
                {
                    var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                    unmarshalledObject.CreatedAt = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("partnerAuthorizationReference", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.PartnerAuthorizationReference = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("partnerIntentReference", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.PartnerIntentReference = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("paymentConnectorId", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.PaymentConnectorId = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("paymentIntentId", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.PaymentIntentId = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("paymentManagerArn", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.PaymentManagerArn = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("status", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Status = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("updatedAt", targetDepth, ref reader))
                {
                    var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                    unmarshalledObject.UpdatedAt = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("version", targetDepth, ref reader))
                {
                    var unmarshaller = NullableIntUnmarshaller.Instance;
                    unmarshalledObject.Version = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static PaymentIntentUnmarshaller _instance = new PaymentIntentUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PaymentIntentUnmarshaller Instance => _instance;
    }
}
