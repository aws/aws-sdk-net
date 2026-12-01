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
    /// ChangeSetOperation Marshaller
    /// </summary>
    public partial class ChangeSetOperationMarshaller : IRequestMarshaller<ChangeSetOperation, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ChangeSetOperation requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetDelete())
            {
                context.Writer.WriteTextString("delete");
                context.Writer.WriteStartMap(null);

                var marshaller = DeleteOperationMarshaller.Instance;
                marshaller.Marshall(requestObject.Delete, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetPut())
            {
                context.Writer.WriteTextString("put");
                context.Writer.WriteStartMap(null);

                var marshaller = PutOperationMarshaller.Instance;
                marshaller.Marshall(requestObject.Put, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetUpdate())
            {
                context.Writer.WriteTextString("update");
                context.Writer.WriteStartMap(null);

                var marshaller = UpdateOperationMarshaller.Instance;
                marshaller.Marshall(requestObject.Update, context);

                context.Writer.WriteEndMap();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ChangeSetOperationMarshaller Instance = new ChangeSetOperationMarshaller();
    }
}
