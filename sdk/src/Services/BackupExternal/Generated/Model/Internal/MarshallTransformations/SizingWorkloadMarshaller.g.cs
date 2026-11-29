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
    /// SizingWorkload Marshaller
    /// </summary>
    public partial class SizingWorkloadMarshaller : IRequestMarshaller<SizingWorkload, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(SizingWorkload requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAnnualGrowthRatePercent())
            {
                context.Writer.WritePropertyName("AnnualGrowthRatePercent");
                if (StringUtils.IsSpecialDoubleValue(requestObject.AnnualGrowthRatePercent.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.AnnualGrowthRatePercent.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.AnnualGrowthRatePercent.Value);
                }
            }

            if (requestObject.IsSetBackupConfiguration())
            {
                context.Writer.WritePropertyName("BackupConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = SizingBackupConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.BackupConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetChangeRatePercent())
            {
                context.Writer.WritePropertyName("ChangeRatePercent");
                if (StringUtils.IsSpecialDoubleValue(requestObject.ChangeRatePercent.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.ChangeRatePercent.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.ChangeRatePercent.Value);
                }
            }

            if (requestObject.IsSetCompletionWindowMinutes())
            {
                context.Writer.WritePropertyName("CompletionWindowMinutes");
                context.Writer.WriteNumberValue(requestObject.CompletionWindowMinutes.Value);
            }

            if (requestObject.IsSetEnableCopyToCloud())
            {
                context.Writer.WritePropertyName("EnableCopyToCloud");
                context.Writer.WriteBooleanValue(requestObject.EnableCopyToCloud.Value);
            }

            if (requestObject.IsSetInitialSizeTiB())
            {
                context.Writer.WritePropertyName("InitialSizeTiB");
                if (StringUtils.IsSpecialDoubleValue(requestObject.InitialSizeTiB.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.InitialSizeTiB.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.InitialSizeTiB.Value);
                }
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static SizingWorkloadMarshaller Instance = new SizingWorkloadMarshaller();
    }
}
