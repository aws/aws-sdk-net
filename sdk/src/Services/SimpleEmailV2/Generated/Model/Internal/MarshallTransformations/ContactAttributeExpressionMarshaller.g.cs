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

using Amazon.SimpleEmailV2.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.SimpleEmailV2.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ContactAttributeExpression Marshaller
    /// </summary>
    public partial class ContactAttributeExpressionMarshaller : IRequestMarshaller<ContactAttributeExpression, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ContactAttributeExpression requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetBooleanExpression())
            {
                context.Writer.WritePropertyName("BooleanExpression");
                context.Writer.WriteStartObject();

                var marshaller = ContactAttributeBooleanExpressionMarshaller.Instance;
                marshaller.Marshall(requestObject.BooleanExpression, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetDateExpression())
            {
                context.Writer.WritePropertyName("DateExpression");
                context.Writer.WriteStartObject();

                var marshaller = ContactAttributeDateExpressionMarshaller.Instance;
                marshaller.Marshall(requestObject.DateExpression, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetExistenceExpression())
            {
                context.Writer.WritePropertyName("ExistenceExpression");
                context.Writer.WriteStartObject();

                var marshaller = ContactAttributeExistenceExpressionMarshaller.Instance;
                marshaller.Marshall(requestObject.ExistenceExpression, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetNumberExpression())
            {
                context.Writer.WritePropertyName("NumberExpression");
                context.Writer.WriteStartObject();

                var marshaller = ContactAttributeNumberExpressionMarshaller.Instance;
                marshaller.Marshall(requestObject.NumberExpression, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetStringExpression())
            {
                context.Writer.WritePropertyName("StringExpression");
                context.Writer.WriteStartObject();

                var marshaller = ContactAttributeStringExpressionMarshaller.Instance;
                marshaller.Marshall(requestObject.StringExpression, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ContactAttributeExpressionMarshaller Instance = new ContactAttributeExpressionMarshaller();
    }
}
