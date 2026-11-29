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

using Amazon.CertificateManager.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.CertificateManager.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for InventoryConfiguration Object
    /// </summary>
    public partial class InventoryConfigurationUnmarshaller : IJsonUnmarshaller<InventoryConfiguration, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public InventoryConfiguration Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new InventoryConfiguration();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("AccountScope", targetDepth, ref reader))
                {
                    var unmarshaller = AccountScopeUnmarshaller.Instance;
                    unmarshalledObject.AccountScope = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("DataRetentionDays", targetDepth, ref reader))
                {
                    var unmarshaller = NullableIntUnmarshaller.Instance;
                    unmarshalledObject.DataRetentionDays = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ExpiryNotification", targetDepth, ref reader))
                {
                    var unmarshaller = InventoryExpiryNotificationUnmarshaller.Instance;
                    unmarshalledObject.ExpiryNotification = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("HomeRegion", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.HomeRegion = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("InventoryTierConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = InventoryTierConfigurationUnmarshaller.Instance;
                    unmarshalledObject.InventoryTierConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("LastDeliveryStatus", targetDepth, ref reader))
                {
                    var unmarshaller = InventoryNotificationDeliveryStatusUnmarshaller.Instance;
                    unmarshalledObject.LastDeliveryStatus = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("LifecycleManagement", targetDepth, ref reader))
                {
                    var unmarshaller = LifecycleManagementConfigurationUnmarshaller.Instance;
                    unmarshalledObject.LifecycleManagement = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ProvisioningStatus", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.ProvisioningStatus = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ProvisioningStatusReason", targetDepth, ref reader))
                {
                    var unmarshaller = ProvisioningStatusReasonUnmarshaller.Instance;
                    unmarshalledObject.ProvisioningStatusReason = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("RegionalScope", targetDepth, ref reader))
                {
                    var unmarshaller = RegionalScopeUnmarshaller.Instance;
                    unmarshalledObject.RegionalScope = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("Status", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Status = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static InventoryConfigurationUnmarshaller _instance = new InventoryConfigurationUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static InventoryConfigurationUnmarshaller Instance => _instance;
    }
}
