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

using Amazon.S3Tables.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.S3Tables.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// StorageLensConfiguration Marshaller
    /// </summary>
    public partial class StorageLensConfigurationMarshaller : IRequestMarshaller<StorageLensConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(StorageLensConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAdvancedMetricsCategories())
            {
                context.Writer.WritePropertyName("advancedMetricsCategories");
                context.Writer.WriteStartArray();
                foreach (var requestObjectAdvancedMetricsCategoriesListValue in requestObject.AdvancedMetricsCategories)
                {
                    context.Writer.WriteStringValue(requestObjectAdvancedMetricsCategoriesListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetAwsOrg())
            {
                context.Writer.WritePropertyName("awsOrg");
                context.Writer.WriteStartObject();

                var marshaller = StorageLensAwsOrgMarshaller.Instance;
                marshaller.Marshall(requestObject.AwsOrg, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetDataExport())
            {
                context.Writer.WritePropertyName("dataExport");
                context.Writer.WriteStartObject();

                var marshaller = StorageLensDataExportMarshaller.Instance;
                marshaller.Marshall(requestObject.DataExport, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetExclude())
            {
                context.Writer.WritePropertyName("exclude");
                context.Writer.WriteStartObject();

                var marshaller = StorageLensScopeMarshaller.Instance;
                marshaller.Marshall(requestObject.Exclude, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetId())
            {
                context.Writer.WritePropertyName("id");
                context.Writer.WriteStringValue(requestObject.Id);
            }

            if (requestObject.IsSetInclude())
            {
                context.Writer.WritePropertyName("include");
                context.Writer.WriteStartObject();

                var marshaller = StorageLensScopeMarshaller.Instance;
                marshaller.Marshall(requestObject.Include, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetIsEnabled())
            {
                context.Writer.WritePropertyName("isEnabled");
                context.Writer.WriteBooleanValue(requestObject.IsEnabled.Value);
            }

            if (requestObject.IsSetStorageLensArn())
            {
                context.Writer.WritePropertyName("storageLensArn");
                context.Writer.WriteStringValue(requestObject.StorageLensArn);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static StorageLensConfigurationMarshaller Instance = new StorageLensConfigurationMarshaller();
    }
}
