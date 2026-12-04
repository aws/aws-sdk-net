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
    /// ReplicationDestination Marshaller
    /// </summary>
    public partial class ReplicationDestinationMarshaller : IRequestMarshaller<ReplicationDestination, XmlMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ReplicationDestination requestObject, XmlMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAccessControlTranslation())
            {
                context.Writer.WriteStartElement("AccessControlTranslation");
                AccessControlTranslationMarshaller.Instance.Marshall(requestObject.AccessControlTranslation, context);
                context.Writer.WriteEndElement();
            }
            if (requestObject.IsSetAccountId())
            {
                context.Writer.WriteElementString("Account", StringUtils.FromString(requestObject.AccountId));
            }
            if (requestObject.IsSetBucketArn())
            {
                context.Writer.WriteElementString("Bucket", StringUtils.FromString(requestObject.BucketArn));
            }
            if (requestObject.IsSetEncryptionConfiguration())
            {
                context.Writer.WriteStartElement("EncryptionConfiguration");
                EncryptionConfigurationMarshaller.Instance.Marshall(requestObject.EncryptionConfiguration, context);
                context.Writer.WriteEndElement();
            }
            if (requestObject.IsSetMetrics())
            {
                context.Writer.WriteStartElement("Metrics");
                MetricsMarshaller.Instance.Marshall(requestObject.Metrics, context);
                context.Writer.WriteEndElement();
            }
            if (requestObject.IsSetReplicationTime())
            {
                context.Writer.WriteStartElement("ReplicationTime");
                ReplicationTimeMarshaller.Instance.Marshall(requestObject.ReplicationTime, context);
                context.Writer.WriteEndElement();
            }
            if (requestObject.IsSetStorageClass())
            {
                context.Writer.WriteElementString("StorageClass", StringUtils.FromString(requestObject.StorageClass));
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ReplicationDestinationMarshaller Instance = new ReplicationDestinationMarshaller();
    }
}
