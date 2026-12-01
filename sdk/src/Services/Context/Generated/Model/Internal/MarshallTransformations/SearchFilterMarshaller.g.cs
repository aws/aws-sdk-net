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
    /// SearchFilter Marshaller
    /// </summary>
    public partial class SearchFilterMarshaller : IRequestMarshaller<SearchFilter, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(SearchFilter requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAndAll())
            {
                context.Writer.WriteTextString("andAll");
                context.Writer.WriteStartArray(requestObject.AndAll.Count);
                foreach (var requestObjectAndAllListValue in requestObject.AndAll)
                {
                    context.Writer.WriteStartMap(null);

                    var marshaller = SearchFilterMarshaller.Instance;
                    marshaller.Marshall(requestObjectAndAllListValue, context);

                    context.Writer.WriteEndMap();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetEqualTo())
            {
                context.Writer.WriteTextString("equalTo");
                context.Writer.WriteStartMap(null);

                var marshaller = FilterAttributeMarshaller.Instance;
                marshaller.Marshall(requestObject.EqualTo, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetGreaterThan())
            {
                context.Writer.WriteTextString("greaterThan");
                context.Writer.WriteStartMap(null);

                var marshaller = FilterAttributeMarshaller.Instance;
                marshaller.Marshall(requestObject.GreaterThan, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetGreaterThanOrEqualTo())
            {
                context.Writer.WriteTextString("greaterThanOrEqualTo");
                context.Writer.WriteStartMap(null);

                var marshaller = FilterAttributeMarshaller.Instance;
                marshaller.Marshall(requestObject.GreaterThanOrEqualTo, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetIn())
            {
                context.Writer.WriteTextString("in");
                context.Writer.WriteStartMap(null);

                var marshaller = FilterAttributeMarshaller.Instance;
                marshaller.Marshall(requestObject.In, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetLessThan())
            {
                context.Writer.WriteTextString("lessThan");
                context.Writer.WriteStartMap(null);

                var marshaller = FilterAttributeMarshaller.Instance;
                marshaller.Marshall(requestObject.LessThan, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetLessThanOrEqualTo())
            {
                context.Writer.WriteTextString("lessThanOrEqualTo");
                context.Writer.WriteStartMap(null);

                var marshaller = FilterAttributeMarshaller.Instance;
                marshaller.Marshall(requestObject.LessThanOrEqualTo, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetNotEqualTo())
            {
                context.Writer.WriteTextString("notEqualTo");
                context.Writer.WriteStartMap(null);

                var marshaller = FilterAttributeMarshaller.Instance;
                marshaller.Marshall(requestObject.NotEqualTo, context);

                context.Writer.WriteEndMap();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static SearchFilterMarshaller Instance = new SearchFilterMarshaller();
    }
}
