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

using Amazon.S3.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Globalization;
using Amazon.Util;
#pragma warning disable CS0612,CS0618

namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for ListParts operation.
    /// </summary>
    public partial class ListPartsResponseUnmarshaller : S3ReponseUnmarshaller
    {
        /// <summary>
        /// Unmarshaller the response from the service to the response class.
        /// </summary>
        public override AmazonWebServiceResponse Unmarshall(XmlUnmarshallerContext context)
        {
            ListPartsResponse unmarshalledObject = new ListPartsResponse();
            UnmarshallResult(context, unmarshalledObject);
            if (context.ResponseData.IsHeaderPresent("x-amz-abort-date"))
            {
                unmarshalledObject.AbortDate = DateTime.Parse(context.ResponseData.GetHeaderValue("x-amz-abort-date"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-abort-rule-id"))
            {
                unmarshalledObject.AbortRuleId = context.ResponseData.GetHeaderValue("x-amz-abort-rule-id");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-request-charged"))
            {
                unmarshalledObject.RequestCharged = context.ResponseData.GetHeaderValue("x-amz-request-charged");
            }
            if (context.ResponseData.IsHeaderPresent("x-amz-version-id"))
            {
                unmarshalledObject.VersionId = context.ResponseData.GetHeaderValue("x-amz-version-id");
            }

            PostUnmarshallCustomization(context, unmarshalledObject);
            return unmarshalledObject;
        }

        private static void UnmarshallResult(XmlUnmarshallerContext context, ListPartsResponse unmarshalledObject)
        {
            int originalDepth = context.CurrentDepth;
            int targetDepth = originalDepth + 1;
            if (context.IsStartOfDocument)
            {
                targetDepth += 1;
            }
            if (context.IsEmptyResponse)
            {
                return;
            }
            while (context.Read())
            {
                if (context.IsStartElement || context.IsAttribute)
                {
                    if (context.TestExpression("Bucket", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.BucketName = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ChecksumAlgorithm", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ChecksumAlgorithm = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ChecksumType", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ChecksumType = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("Initiator", targetDepth))
                    {
                        var unmarshaller = InitiatorUnmarshaller.Instance;
                        unmarshalledObject.Initiator = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("IsTruncated", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.IsTruncated = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("Key", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Key = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("MaxParts", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.MaxParts = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("NextPartNumberMarker", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.NextPartNumberMarker = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("Owner", targetDepth))
                    {
                        var unmarshaller = OwnerUnmarshaller.Instance;
                        unmarshalledObject.Owner = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("PartNumberMarker", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.PartNumberMarker = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("Part", targetDepth))
                    {
                        if (unmarshalledObject.Parts == null)
                        {
                            unmarshalledObject.Parts = new List<PartDetail>();
                        }
                        var unmarshaller = PartDetailUnmarshaller.Instance;
                        unmarshalledObject.Parts.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("StorageClass", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.StorageClass = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("UploadId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.UploadId = unmarshaller.Unmarshall(context);
                        continue;
                    }
                }
                else if (context.IsEndElement && context.CurrentDepth < originalDepth)
                {
                    return;
                }
            }
            return;
        }

        partial void PostUnmarshallCustomization(XmlUnmarshallerContext context, ListPartsResponse unmarshalledObject);
        private static ListPartsResponseUnmarshaller _instance = new ListPartsResponseUnmarshaller();

        internal static ListPartsResponseUnmarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ListPartsResponseUnmarshaller Instance => _instance;
    }
}
