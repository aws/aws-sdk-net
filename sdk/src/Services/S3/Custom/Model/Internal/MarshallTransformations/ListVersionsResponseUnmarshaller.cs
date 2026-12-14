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
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.S3.Model;
using Amazon.S3.Util;
using System;
using System.Collections.Generic;
using System.Net;

namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    /// <summary>
    ///    Response Unmarshaller for ListVersions operation
    /// </summary>
    public partial class ListVersionsResponseUnmarshaller : S3ReponseUnmarshaller
    {
        private static void DeleteItemCustomUnmarshall(XmlUnmarshallerContext context, ListVersionsResponse response)
        {
            if (response.Versions == null)
            {
                response.Versions = new List<S3ObjectVersion>();
            }

            var version = S3ObjectVersionUnmarshaller.Instance.Unmarshall(context);
            version.IsDeleteMarker = true;
            response.Versions.Add(version);
            return;
        }
        private static void VersionsItemCustomUnmarshall(XmlUnmarshallerContext context, ListVersionsResponse response)
        {
            if (response.Versions == null)
            {
                response.Versions = new List<S3ObjectVersion>();
            }

            var version = S3ObjectVersionUnmarshaller.Instance.Unmarshall(context);
            response.Versions.Add(version);
            return;
        }

        // <Name> may come after the <Version> and <DeleteMarker> elements, so BucketName is set once the whole result is read.
        partial void PostUnmarshallCustomization(XmlUnmarshallerContext context, ListVersionsResponse unmarshalledObject)
        {
            if (unmarshalledObject.Versions == null)
            {
                return;
            }

            foreach (var version in unmarshalledObject.Versions)
            {
                version.BucketName = unmarshalledObject.Name;
            }
        }
    }
}
    
