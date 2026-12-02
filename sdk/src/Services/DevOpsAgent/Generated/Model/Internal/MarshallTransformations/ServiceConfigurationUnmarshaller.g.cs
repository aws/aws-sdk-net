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

using Amazon.DevOpsAgent.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.DevOpsAgent.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for ServiceConfiguration Object
    /// </summary>
    public partial class ServiceConfigurationUnmarshaller : IJsonUnmarshaller<ServiceConfiguration, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public ServiceConfiguration Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new ServiceConfiguration();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("agentspace", targetDepth, ref reader))
                {
                    var unmarshaller = AgentSpaceConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Agentspace = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("aws", targetDepth, ref reader))
                {
                    var unmarshaller = AWSConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Aws = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("azure", targetDepth, ref reader))
                {
                    var unmarshaller = AzureConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Azure = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("azuredevops", targetDepth, ref reader))
                {
                    var unmarshaller = AzureDevOpsConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Azuredevops = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("dynatrace", targetDepth, ref reader))
                {
                    var unmarshaller = DynatraceConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Dynatrace = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("eventChannel", targetDepth, ref reader))
                {
                    var unmarshaller = EventChannelConfigurationUnmarshaller.Instance;
                    unmarshalledObject.EventChannel = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("github", targetDepth, ref reader))
                {
                    var unmarshaller = GitHubConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Github = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("gitlab", targetDepth, ref reader))
                {
                    var unmarshaller = GitLabConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Gitlab = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("mcpserver", targetDepth, ref reader))
                {
                    var unmarshaller = MCPServerConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Mcpserver = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("mcpserverdatadog", targetDepth, ref reader))
                {
                    var unmarshaller = MCPServerDatadogConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Mcpserverdatadog = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("mcpservergrafana", targetDepth, ref reader))
                {
                    var unmarshaller = MCPServerGrafanaConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Mcpservergrafana = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("mcpservernewrelic", targetDepth, ref reader))
                {
                    var unmarshaller = MCPServerNewRelicConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Mcpservernewrelic = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("mcpserversigv4", targetDepth, ref reader))
                {
                    var unmarshaller = MCPServerSigV4ConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Mcpserversigv4 = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("mcpserversplunk", targetDepth, ref reader))
                {
                    var unmarshaller = MCPServerSplunkConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Mcpserversplunk = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("msteams", targetDepth, ref reader))
                {
                    var unmarshaller = MSTeamsConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Msteams = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("pagerduty", targetDepth, ref reader))
                {
                    var unmarshaller = PagerDutyConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Pagerduty = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("releaseManagement", targetDepth, ref reader))
                {
                    var unmarshaller = ReleaseManagementConfigurationUnmarshaller.Instance;
                    unmarshalledObject.ReleaseManagement = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("remoteagent", targetDepth, ref reader))
                {
                    var unmarshaller = RemoteAgentConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Remoteagent = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("remoteagentsigv4", targetDepth, ref reader))
                {
                    var unmarshaller = RemoteAgentSigV4ConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Remoteagentsigv4 = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("servicenow", targetDepth, ref reader))
                {
                    var unmarshaller = ServiceNowConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Servicenow = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("slack", targetDepth, ref reader))
                {
                    var unmarshaller = SlackConfigurationUnmarshaller.Instance;
                    unmarshalledObject.Slack = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("sourceAws", targetDepth, ref reader))
                {
                    var unmarshaller = SourceAwsConfigurationUnmarshaller.Instance;
                    unmarshalledObject.SourceAws = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("sourceAwsOrg", targetDepth, ref reader))
                {
                    var unmarshaller = SourceAwsOrgConfigurationUnmarshaller.Instance;
                    unmarshalledObject.SourceAwsOrg = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static ServiceConfigurationUnmarshaller _instance = new ServiceConfigurationUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ServiceConfigurationUnmarshaller Instance => _instance;
    }
}
