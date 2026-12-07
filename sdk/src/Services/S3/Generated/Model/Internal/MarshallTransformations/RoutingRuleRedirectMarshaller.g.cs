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
    /// RoutingRuleRedirect Marshaller
    /// </summary>
    public partial class RoutingRuleRedirectMarshaller : IRequestMarshaller<RoutingRuleRedirect, XmlMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(RoutingRuleRedirect requestObject, XmlMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetHostName())
            {
                context.Writer.WriteElementString("HostName", StringUtils.FromString(requestObject.HostName));
            }
            if (requestObject.IsSetHttpRedirectCode())
            {
                context.Writer.WriteElementString("HttpRedirectCode", StringUtils.FromString(requestObject.HttpRedirectCode));
            }
            if (requestObject.IsSetProtocol())
            {
                context.Writer.WriteElementString("Protocol", StringUtils.FromString(requestObject.Protocol));
            }
            if (requestObject.IsSetReplaceKeyPrefixWith())
            {
                context.Writer.WriteElementString("ReplaceKeyPrefixWith", StringUtils.FromString(requestObject.ReplaceKeyPrefixWith));
            }
            if (requestObject.IsSetReplaceKeyWith())
            {
                context.Writer.WriteElementString("ReplaceKeyWith", StringUtils.FromString(requestObject.ReplaceKeyWith));
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static RoutingRuleRedirectMarshaller Instance = new RoutingRuleRedirectMarshaller();
    }
}
