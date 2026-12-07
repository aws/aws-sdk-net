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

using Amazon.Context.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.Context.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// TaskInputConfiguration Marshaller
    /// </summary>
    public partial class TaskInputConfigurationMarshaller : IRequestMarshaller<TaskInputConfiguration, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(TaskInputConfiguration requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetImportDataDictionary())
            {
                context.Writer.WriteTextString("importDataDictionary");
                context.Writer.WriteStartMap(null);

                var marshaller = ImportDataDictionaryTaskConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.ImportDataDictionary, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetImportOntology())
            {
                context.Writer.WriteTextString("importOntology");
                context.Writer.WriteStartMap(null);

                var marshaller = ImportOntologyTaskConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.ImportOntology, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetImportVerifiedQueries())
            {
                context.Writer.WriteTextString("importVerifiedQueries");
                context.Writer.WriteStartMap(null);

                var marshaller = ImportVerifiedQueriesTaskConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.ImportVerifiedQueries, context);

                context.Writer.WriteEndMap();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static TaskInputConfigurationMarshaller Instance = new TaskInputConfigurationMarshaller();
    }
}
