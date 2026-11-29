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

#pragma warning disable CS0612,CS0618,CS1570

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// The service an SLO is about, as OpenTelemetry resource attributes. Only serviceName
    /// is required; set the other members to tell apart services that share a name.
    /// </summary>
    public partial class SloServiceAttributes
    {
        /// <summary>
        /// Gets and sets the property CloudAccountId. The cloud account the service runs in,
        /// the OpenTelemetry cloud.account.id attribute.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string CloudAccountId { get; set; }

        /// <summary>
        /// Checks to see if the CloudAccountId property is set.
        /// </summary>
        internal bool IsSetCloudAccountId() => this.CloudAccountId != null;

        /// <summary>
        /// Gets and sets the property CloudProvider. The cloud provider the service runs on,
        /// the OpenTelemetry cloud.provider attribute, such as aws.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string CloudProvider { get; set; }

        /// <summary>
        /// Checks to see if the CloudProvider property is set.
        /// </summary>
        internal bool IsSetCloudProvider() => this.CloudProvider != null;

        /// <summary>
        /// Gets and sets the property CloudRegion. The cloud region the service runs in, the
        /// OpenTelemetry cloud.region attribute, such as us-east-1.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string CloudRegion { get; set; }

        /// <summary>
        /// Checks to see if the CloudRegion property is set.
        /// </summary>
        internal bool IsSetCloudRegion() => this.CloudRegion != null;

        /// <summary>
        /// Gets and sets the property DeploymentEnvironmentName. The deployment environment of
        /// the service, the OpenTelemetry deployment.environment.name attribute, such as prod.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string DeploymentEnvironmentName { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentEnvironmentName property is set.
        /// </summary>
        internal bool IsSetDeploymentEnvironmentName() => this.DeploymentEnvironmentName != null;

        /// <summary>
        /// Gets and sets the property ServiceName. The name of the service, the OpenTelemetry
        /// service.name attribute.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string ServiceName { get; set; }

        /// <summary>
        /// Checks to see if the ServiceName property is set.
        /// </summary>
        internal bool IsSetServiceName() => this.ServiceName != null;

        /// <summary>
        /// Gets and sets the property ServiceNamespace. The namespace of the service, the OpenTelemetry
        /// service.namespace attribute.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ServiceNamespace { get; set; }

        /// <summary>
        /// Checks to see if the ServiceNamespace property is set.
        /// </summary>
        internal bool IsSetServiceNamespace() => this.ServiceNamespace != null;
    }
}
