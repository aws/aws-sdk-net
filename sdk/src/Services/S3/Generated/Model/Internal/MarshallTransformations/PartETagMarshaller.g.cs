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
    /// PartETag Marshaller
    /// </summary>
    public partial class PartETagMarshaller : IRequestMarshaller<PartETag, XmlMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(PartETag requestObject, XmlMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetChecksumCRC32())
            {
                context.Writer.WriteElementString("ChecksumCRC32", StringUtils.FromString(requestObject.ChecksumCRC32));
            }
            if (requestObject.IsSetChecksumCRC32C())
            {
                context.Writer.WriteElementString("ChecksumCRC32C", StringUtils.FromString(requestObject.ChecksumCRC32C));
            }
            if (requestObject.IsSetChecksumCRC64NVME())
            {
                context.Writer.WriteElementString("ChecksumCRC64NVME", StringUtils.FromString(requestObject.ChecksumCRC64NVME));
            }
            if (requestObject.IsSetChecksumMD5())
            {
                context.Writer.WriteElementString("ChecksumMD5", StringUtils.FromString(requestObject.ChecksumMD5));
            }
            if (requestObject.IsSetChecksumSHA1())
            {
                context.Writer.WriteElementString("ChecksumSHA1", StringUtils.FromString(requestObject.ChecksumSHA1));
            }
            if (requestObject.IsSetChecksumSHA256())
            {
                context.Writer.WriteElementString("ChecksumSHA256", StringUtils.FromString(requestObject.ChecksumSHA256));
            }
            if (requestObject.IsSetChecksumSHA512())
            {
                context.Writer.WriteElementString("ChecksumSHA512", StringUtils.FromString(requestObject.ChecksumSHA512));
            }
            if (requestObject.IsSetChecksumXXHASH128())
            {
                context.Writer.WriteElementString("ChecksumXXHASH128", StringUtils.FromString(requestObject.ChecksumXXHASH128));
            }
            if (requestObject.IsSetChecksumXXHASH3())
            {
                context.Writer.WriteElementString("ChecksumXXHASH3", StringUtils.FromString(requestObject.ChecksumXXHASH3));
            }
            if (requestObject.IsSetChecksumXXHASH64())
            {
                context.Writer.WriteElementString("ChecksumXXHASH64", StringUtils.FromString(requestObject.ChecksumXXHASH64));
            }
            if (requestObject.IsSetETag())
            {
                context.Writer.WriteElementString("ETag", StringUtils.FromString(requestObject.ETag));
            }
            if (requestObject.IsSetPartNumber())
            {
                context.Writer.WriteElementString("PartNumber", StringUtils.FromInt(requestObject.PartNumber.Value));
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static PartETagMarshaller Instance = new PartETagMarshaller();
    }
}
