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
    /// Filter Marshaller
    /// </summary>
    public partial class FilterMarshaller : IRequestMarshaller<Filter, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(Filter requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetCreatedAfter())
            {
                context.Writer.WriteTextString("createdAfter");
                context.Writer.WriteDateTime(requestObject.CreatedAfter.Value);
            }

            if (requestObject.IsSetExcludeTags())
            {
                context.Writer.WriteTextString("excludeTags");
                context.Writer.WriteStartArray(requestObject.ExcludeTags.Count);
                foreach (var requestObjectExcludeTagsListValue in requestObject.ExcludeTags)
                {
                    context.Writer.WriteTextString(requestObjectExcludeTagsListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetFileType())
            {
                context.Writer.WriteTextString("fileType");
                context.Writer.WriteTextString(requestObject.FileType);
            }

            if (requestObject.IsSetIncludeTags())
            {
                context.Writer.WriteTextString("includeTags");
                context.Writer.WriteStartArray(requestObject.IncludeTags.Count);
                foreach (var requestObjectIncludeTagsListValue in requestObject.IncludeTags)
                {
                    context.Writer.WriteTextString(requestObjectIncludeTagsListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetMaxDocumentSizeBytes())
            {
                context.Writer.WriteTextString("maxDocumentSizeBytes");
                context.Writer.WriteInt64(requestObject.MaxDocumentSizeBytes.Value);
            }

            if (requestObject.IsSetUpdatedAfter())
            {
                context.Writer.WriteTextString("updatedAfter");
                context.Writer.WriteDateTime(requestObject.UpdatedAfter.Value);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static FilterMarshaller Instance = new FilterMarshaller();
    }
}
