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
using System;
using System.Net;
using System.Collections.Generic;
using Amazon.S3.Model;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.S3.Util;

namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    /// <summary>
    ///    Response Unmarshaller for ListObjects operation
    /// </summary>
    public partial class ListObjectsV2ResponseUnmarshaller : S3ReponseUnmarshaller
    {
        private static void CustomContentsUnmarshall(XmlUnmarshallerContext context, ListObjectsV2Response response)
        {           
            // adding the bucket name into the S3Object instance enables
            // a better pipelining experience in PowerShell
            if (response.S3Objects == null)
            {
                response.S3Objects = new List<S3Object>();
            }
            var s3Object = S3ObjectUnmarshaller.Instance.Unmarshall(context);
            response.S3Objects.Add(s3Object);
        }

        // <Name> may come after the <Contents> elements, so BucketName is set once the whole result is read.
        partial void PostUnmarshallCustomization(XmlUnmarshallerContext context, ListObjectsV2Response unmarshalledObject)
        {
            if (unmarshalledObject.S3Objects == null)
            {
                return;
            }

            foreach (var s3Object in unmarshalledObject.S3Objects)
            {
                s3Object.BucketName = unmarshalledObject.Name;
            }
        }
    }
}
