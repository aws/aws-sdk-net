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
    /// ResourceTargetConfigurationForMssqlDatabase Marshaller
    /// </summary>
    public partial class ResourceTargetConfigurationForMssqlDatabaseMarshaller : IRequestMarshaller<ResourceTargetConfigurationForMssqlDatabase, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ResourceTargetConfigurationForMssqlDatabase requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetBackupStreamCount())
            {
                context.Writer.WritePropertyName("BackupStreamCount");
                context.Writer.WriteNumberValue(requestObject.BackupStreamCount.Value);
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

            if (requestObject.IsSetIsCopyOnlyFull())
            {
                context.Writer.WritePropertyName("IsCopyOnlyFull");
                context.Writer.WriteBooleanValue(requestObject.IsCopyOnlyFull.Value);
            }

            if (requestObject.IsSetLogBackupFrequencyInMinutes())
            {
                context.Writer.WritePropertyName("LogBackupFrequencyInMinutes");
                context.Writer.WriteNumberValue(requestObject.LogBackupFrequencyInMinutes.Value);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ResourceTargetConfigurationForMssqlDatabaseMarshaller Instance = new ResourceTargetConfigurationForMssqlDatabaseMarshaller();
    }
}
