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
    /// LifecycleRule Marshaller
    /// </summary>
    public partial class LifecycleRuleMarshaller : IRequestMarshaller<LifecycleRule, XmlMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(LifecycleRule requestObject, XmlMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAbortIncompleteMultipartUpload())
            {
                context.Writer.WriteStartElement("AbortIncompleteMultipartUpload");
                LifecycleRuleAbortIncompleteMultipartUploadMarshaller.Instance.Marshall(requestObject.AbortIncompleteMultipartUpload, context);
                context.Writer.WriteEndElement();
            }
            if (requestObject.IsSetExpiration())
            {
                context.Writer.WriteStartElement("Expiration");
                LifecycleRuleExpirationMarshaller.Instance.Marshall(requestObject.Expiration, context);
                context.Writer.WriteEndElement();
            }
            FilterCustomMarshall(requestObject, context.Writer);
            if (requestObject.IsSetId())
            {
                context.Writer.WriteElementString("ID", StringUtils.FromString(requestObject.Id));
            }
            if (requestObject.IsSetNoncurrentVersionExpiration())
            {
                context.Writer.WriteStartElement("NoncurrentVersionExpiration");
                LifecycleRuleNoncurrentVersionExpirationMarshaller.Instance.Marshall(requestObject.NoncurrentVersionExpiration, context);
                context.Writer.WriteEndElement();
            }
            if (requestObject.IsSetNoncurrentVersionTransitions())
            {
                var requestObjectNoncurrentVersionTransitions = requestObject.NoncurrentVersionTransitions;
                foreach (var requestObjectNoncurrentVersionTransitionsValue in requestObjectNoncurrentVersionTransitions)
                {
                    if (requestObjectNoncurrentVersionTransitionsValue != null)
                    {
                        context.Writer.WriteStartElement("NoncurrentVersionTransition");
                        LifecycleRuleNoncurrentVersionTransitionMarshaller.Instance.Marshall(requestObjectNoncurrentVersionTransitionsValue, context);
                        context.Writer.WriteEndElement();
                    }
                }
            }
            if (requestObject.IsSetPrefix())
            {
                context.Writer.WriteElementString("Prefix", StringUtils.FromString(requestObject.Prefix));
            }
            CustomStatusMarshalling(context.Writer, requestObject);
            if (requestObject.IsSetTransitions())
            {
                var requestObjectTransitions = requestObject.Transitions;
                foreach (var requestObjectTransitionsValue in requestObjectTransitions)
                {
                    if (requestObjectTransitionsValue != null)
                    {
                        context.Writer.WriteStartElement("Transition");
                        LifecycleTransitionMarshaller.Instance.Marshall(requestObjectTransitionsValue, context);
                        context.Writer.WriteEndElement();
                    }
                }
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static LifecycleRuleMarshaller Instance = new LifecycleRuleMarshaller();
    }
}
