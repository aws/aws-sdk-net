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
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Xml.Serialization;

using Amazon.S3.Model;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Util;
#pragma warning disable CS0612,CS0618

namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Exception Unmarshaller for ObjectAlreadyInActiveTierErrorException
    /// </summary>
    public partial class ObjectAlreadyInActiveTierErrorExceptionUnmarshaller : IXmlErrorResponseUnmarshaller<ObjectAlreadyInActiveTierErrorException, XmlUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshaller error response to exception.
        /// </summary>
        public ObjectAlreadyInActiveTierErrorException Unmarshall(XmlUnmarshallerContext context)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Unmarshaller error response to exception.
        /// </summary>
        public ObjectAlreadyInActiveTierErrorException Unmarshall(XmlUnmarshallerContext context, Amazon.Runtime.Internal.ErrorResponse errorResponse)
        {
            ObjectAlreadyInActiveTierErrorException unmarshalledObject = new ObjectAlreadyInActiveTierErrorException(errorResponse.Message, errorResponse.InnerException, errorResponse.Type, errorResponse.Code, errorResponse.RequestId, errorResponse.StatusCode, (errorResponse as S3ErrorResponse)?.Id2, (errorResponse as S3ErrorResponse)?.AmzCfId);
            while (context.Read())
            {
                if (context.IsStartElement || context.IsAttribute)
                {
                }
            }
            return unmarshalledObject;
        }

        private static ObjectAlreadyInActiveTierErrorExceptionUnmarshaller _instance = new ObjectAlreadyInActiveTierErrorExceptionUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ObjectAlreadyInActiveTierErrorExceptionUnmarshaller Instance => _instance;
    }
}
