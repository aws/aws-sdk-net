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

using Amazon.MarketplaceDiscovery.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.MarketplaceDiscovery.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for FulfillmentOption Object
    /// </summary>
    public partial class FulfillmentOptionUnmarshaller : IJsonUnmarshaller<FulfillmentOption, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public FulfillmentOption Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new FulfillmentOption();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("amazonMachineImageFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = AmazonMachineImageFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.AmazonMachineImageFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("apiFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = ApiFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.ApiFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("awsVpcSseConnectFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = AwsVpcSseConnectFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.AwsVpcSseConnectFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("cloudFormationFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = CloudFormationFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.CloudFormationFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("containerFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = ContainerFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.ContainerFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("dataAsAServiceFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = DataAsAServiceFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.DataAsAServiceFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("dataExchangeFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = DataExchangeFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.DataExchangeFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ec2ImageBuilderComponentFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = Ec2ImageBuilderComponentFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.Ec2ImageBuilderComponentFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ecrPublicFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = EcrPublicFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.EcrPublicFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("eksAddOnFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = EksAddOnFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.EksAddOnFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("helmFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = HelmFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.HelmFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("professionalServicesFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = ProfessionalServicesFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.ProfessionalServicesFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("rtbModuleFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = RtbModuleFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.RtbModuleFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("saasFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = SaasFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.SaasFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("sageMakerAlgorithmFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = SageMakerAlgorithmFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.SageMakerAlgorithmFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("sageMakerModelFulfillmentOption", targetDepth, ref reader))
                {
                    var unmarshaller = SageMakerModelFulfillmentOptionUnmarshaller.Instance;
                    unmarshalledObject.SageMakerModelFulfillmentOption = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static FulfillmentOptionUnmarshaller _instance = new FulfillmentOptionUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static FulfillmentOptionUnmarshaller Instance => _instance;
    }
}
