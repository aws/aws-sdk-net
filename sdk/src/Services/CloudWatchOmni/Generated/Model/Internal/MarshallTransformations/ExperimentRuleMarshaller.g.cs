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

using Amazon.CloudWatchOmni.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.CloudWatchOmni.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ExperimentRule Marshaller
    /// </summary>
    public partial class ExperimentRuleMarshaller : IRequestMarshaller<ExperimentRule, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ExperimentRule requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetCaseCriteria())
            {
                context.Writer.WriteTextString("caseCriteria");
                context.Writer.WriteStartArray(requestObject.CaseCriteria.Count);
                foreach (var requestObjectCaseCriteriaListValue in requestObject.CaseCriteria)
                {
                    context.Writer.WriteStartMap(null);

                    var marshaller = CaseCriterionMarshaller.Instance;
                    marshaller.Marshall(requestObjectCaseCriteriaListValue, context);

                    context.Writer.WriteEndMap();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetContentHash())
            {
                context.Writer.WriteTextString("contentHash");
                context.Writer.WriteTextString(requestObject.ContentHash);
            }

            if (requestObject.IsSetGates())
            {
                context.Writer.WriteTextString("gates");
                context.Writer.WriteStartArray(requestObject.Gates.Count);
                foreach (var requestObjectGatesListValue in requestObject.Gates)
                {
                    context.Writer.WriteStartMap(null);

                    var marshaller = RunGateMarshaller.Instance;
                    marshaller.Marshall(requestObjectGatesListValue, context);

                    context.Writer.WriteEndMap();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetName())
            {
                context.Writer.WriteTextString("name");
                context.Writer.WriteTextString(requestObject.Name);
            }

            if (requestObject.IsSetSource())
            {
                context.Writer.WriteTextString("source");
                context.Writer.WriteTextString(requestObject.Source);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ExperimentRuleMarshaller Instance = new ExperimentRuleMarshaller();
    }
}
