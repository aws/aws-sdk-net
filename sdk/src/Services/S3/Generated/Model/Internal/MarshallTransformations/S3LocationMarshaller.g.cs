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
using System.Text;
using System.Xml;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

using Amazon.S3.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// S3Location Marshaller
    /// </summary>
    public partial class S3LocationMarshaller : IRequestMarshaller<S3Location, XmlMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(S3Location requestObject, XmlMarshallerContext context)
        {
            if (requestObject == null) return;

            AccessControlListCustomMarshall(context.Writer, requestObject);
            if (requestObject.IsSetBucketName())
            {
                context.Writer.WriteElementString("BucketName", StringUtils.FromString(requestObject.BucketName));
            }
            if (requestObject.IsSetCannedACL())
            {
                context.Writer.WriteElementString("CannedACL", StringUtils.FromString(requestObject.CannedACL));
            }
            if (requestObject.IsSetEncryption())
            {
                context.Writer.WriteStartElement("Encryption");
                S3EncryptionMarshaller.Instance.Marshall(requestObject.Encryption, context);
                context.Writer.WriteEndElement();
            }
            if (requestObject.IsSetPrefix())
            {
                context.Writer.WriteElementString("Prefix", StringUtils.FromString(requestObject.Prefix));
            }
            if (requestObject.IsSetStorageClass())
            {
                context.Writer.WriteElementString("StorageClass", StringUtils.FromString(requestObject.StorageClass));
            }
            if (requestObject.IsSetTagging())
            {
                context.Writer.WriteStartElement("Tagging");
                TaggingMarshaller.Instance.Marshall(requestObject.Tagging, context);
                context.Writer.WriteEndElement();
            }
            UserMetadataCustomMarshall(context.Writer, requestObject);
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static S3LocationMarshaller Instance = new S3LocationMarshaller();
    }
}
