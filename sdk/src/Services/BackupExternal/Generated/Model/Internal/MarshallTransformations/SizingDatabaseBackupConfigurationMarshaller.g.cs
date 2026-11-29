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
    /// SizingDatabaseBackupConfiguration Marshaller
    /// </summary>
    public partial class SizingDatabaseBackupConfigurationMarshaller : IRequestMarshaller<SizingDatabaseBackupConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(SizingDatabaseBackupConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetBackupRules())
            {
                context.Writer.WritePropertyName("BackupRules");
                context.Writer.WriteStartArray();
                foreach (var requestObjectBackupRulesListValue in requestObject.BackupRules)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = SizingBackupRuleMarshaller.Instance;
                    marshaller.Marshall(requestObjectBackupRulesListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetFullBackupAfterDays())
            {
                context.Writer.WritePropertyName("FullBackupAfterDays");
                context.Writer.WriteNumberValue(requestObject.FullBackupAfterDays.Value);
            }

            if (requestObject.IsSetLogChangeRatePercent())
            {
                context.Writer.WritePropertyName("LogChangeRatePercent");
                if (StringUtils.IsSpecialDoubleValue(requestObject.LogChangeRatePercent.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.LogChangeRatePercent.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.LogChangeRatePercent.Value);
                }
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static SizingDatabaseBackupConfigurationMarshaller Instance = new SizingDatabaseBackupConfigurationMarshaller();
    }
}
