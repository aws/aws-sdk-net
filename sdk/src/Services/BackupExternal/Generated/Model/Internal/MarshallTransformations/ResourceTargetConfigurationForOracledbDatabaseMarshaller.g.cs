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

using Amazon.BackupExternal.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.BackupExternal.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ResourceTargetConfigurationForOracledbDatabase Marshaller
    /// </summary>
    public partial class ResourceTargetConfigurationForOracledbDatabaseMarshaller : IRequestMarshaller<ResourceTargetConfigurationForOracledbDatabase, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ResourceTargetConfigurationForOracledbDatabase requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetBackupChannelCount())
            {
                context.Writer.WritePropertyName("BackupChannelCount");
                context.Writer.WriteNumberValue(requestObject.BackupChannelCount.Value);
            }

            if (requestObject.IsSetBackupNodeHostName())
            {
                context.Writer.WritePropertyName("BackupNodeHostName");
                context.Writer.WriteStringValue(requestObject.BackupNodeHostName);
            }

            if (requestObject.IsSetFullBackupAfterDays())
            {
                context.Writer.WritePropertyName("FullBackupAfterDays");
                context.Writer.WriteNumberValue(requestObject.FullBackupAfterDays.Value);
            }

            if (requestObject.IsSetFullBackupAfterScheduleExpression())
            {
                context.Writer.WritePropertyName("FullBackupAfterScheduleExpression");
                context.Writer.WriteStringValue(requestObject.FullBackupAfterScheduleExpression);
            }

            if (requestObject.IsSetLogBackupFrequencyInMinutes())
            {
                context.Writer.WritePropertyName("LogBackupFrequencyInMinutes");
                context.Writer.WriteNumberValue(requestObject.LogBackupFrequencyInMinutes.Value);
            }

            if (requestObject.IsSetLogRetentionOnHostInHours())
            {
                context.Writer.WritePropertyName("LogRetentionOnHostInHours");
                context.Writer.WriteNumberValue(requestObject.LogRetentionOnHostInHours.Value);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ResourceTargetConfigurationForOracledbDatabaseMarshaller Instance = new ResourceTargetConfigurationForOracledbDatabaseMarshaller();
    }
}
