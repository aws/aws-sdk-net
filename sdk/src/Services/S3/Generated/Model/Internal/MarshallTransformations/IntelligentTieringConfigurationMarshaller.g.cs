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
    /// IntelligentTieringConfiguration Marshaller
    /// </summary>
    public partial class IntelligentTieringConfigurationMarshaller : IRequestMarshaller<IntelligentTieringConfiguration, XmlMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(IntelligentTieringConfiguration requestObject, XmlMarshallerContext context)
        {
            if (requestObject == null) return;

            IntelligentTieringFilterCustomMarshall(requestObject, context.Writer);
            if (requestObject.IsSetIntelligentTieringId())
            {
                context.Writer.WriteElementString("Id", StringUtils.FromString(requestObject.IntelligentTieringId));
            }
            if (requestObject.IsSetStatus())
            {
                context.Writer.WriteElementString("Status", StringUtils.FromString(requestObject.Status));
            }
            if (requestObject.IsSetTierings())
            {
                var requestObjectTierings = requestObject.Tierings;
                foreach (var requestObjectTieringsValue in requestObjectTierings)
                {
                    if (requestObjectTieringsValue != null)
                    {
                        context.Writer.WriteStartElement("Tiering");
                        TieringMarshaller.Instance.Marshall(requestObjectTieringsValue, context);
                        context.Writer.WriteEndElement();
                    }
                }
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static IntelligentTieringConfigurationMarshaller Instance = new IntelligentTieringConfigurationMarshaller();
    }
}
