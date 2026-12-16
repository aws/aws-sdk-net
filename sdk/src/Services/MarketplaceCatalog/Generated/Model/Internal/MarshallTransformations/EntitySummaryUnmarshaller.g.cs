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

using Amazon.MarketplaceCatalog.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.MarketplaceCatalog.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for EntitySummary Object
    /// </summary>
    public partial class EntitySummaryUnmarshaller : IJsonUnmarshaller<EntitySummary, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public EntitySummary Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new EntitySummary();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("AmiProductSummary", targetDepth, ref reader))
                {
                    var unmarshaller = AmiProductSummaryUnmarshaller.Instance;
                    unmarshalledObject.AmiProductSummary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ContainerProductSummary", targetDepth, ref reader))
                {
                    var unmarshaller = ContainerProductSummaryUnmarshaller.Instance;
                    unmarshalledObject.ContainerProductSummary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("DataProductSummary", targetDepth, ref reader))
                {
                    var unmarshaller = DataProductSummaryUnmarshaller.Instance;
                    unmarshalledObject.DataProductSummary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("EntityArn", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.EntityArn = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("EntityId", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.EntityId = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("EntityType", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.EntityType = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ExpressPrivateOfferConfigurationSummary", targetDepth, ref reader))
                {
                    var unmarshaller = ExpressPrivateOfferConfigurationSummaryUnmarshaller.Instance;
                    unmarshalledObject.ExpressPrivateOfferConfigurationSummary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("LastModifiedDate", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.LastModifiedDate = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("MachineLearningProductSummary", targetDepth, ref reader))
                {
                    var unmarshaller = MachineLearningProductSummaryUnmarshaller.Instance;
                    unmarshalledObject.MachineLearningProductSummary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("Name", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Name = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("OfferSetSummary", targetDepth, ref reader))
                {
                    var unmarshaller = OfferSetSummaryUnmarshaller.Instance;
                    unmarshalledObject.OfferSetSummary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("OfferSummary", targetDepth, ref reader))
                {
                    var unmarshaller = OfferSummaryUnmarshaller.Instance;
                    unmarshalledObject.OfferSummary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("PrincipalOfferSummary", targetDepth, ref reader))
                {
                    var unmarshaller = PrincipalOfferSummaryUnmarshaller.Instance;
                    unmarshalledObject.PrincipalOfferSummary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ResaleAuthorizationSummary", targetDepth, ref reader))
                {
                    var unmarshaller = ResaleAuthorizationSummaryUnmarshaller.Instance;
                    unmarshalledObject.ResaleAuthorizationSummary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("SaaSProductSummary", targetDepth, ref reader))
                {
                    var unmarshaller = SaaSProductSummaryUnmarshaller.Instance;
                    unmarshalledObject.SaaSProductSummary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("SubsidiaryAuthorizationSummary", targetDepth, ref reader))
                {
                    var unmarshaller = SubsidiaryAuthorizationSummaryUnmarshaller.Instance;
                    unmarshalledObject.SubsidiaryAuthorizationSummary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("Visibility", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Visibility = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static EntitySummaryUnmarshaller _instance = new EntitySummaryUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static EntitySummaryUnmarshaller Instance => _instance;
    }
}
