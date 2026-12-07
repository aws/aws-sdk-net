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

#pragma warning disable CS0612,CS0618,CS1570

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// One query result. The field that's set shows how the result is grouped.
    /// </summary>
    public partial class ResourceActivitiesEntry
    {
        /// <summary>
        /// Gets and sets the property ActionDetail. 
        /// <para>
        /// The calls that the agent made to one API action.
        /// </para>
        /// </summary>
        public ActionCallDetail ActionDetail { get; set; }

        /// <summary>
        /// Checks to see if the ActionDetail property is set.
        /// </summary>
        internal bool IsSetActionDetail() => this.ActionDetail != null;

        /// <summary>
        /// Gets and sets the property ResourceDetail. 
        /// <para>
        /// The calls that the agent made to one resource.
        /// </para>
        /// </summary>
        public ResourceCallDetail ResourceDetail { get; set; }

        /// <summary>
        /// Checks to see if the ResourceDetail property is set.
        /// </summary>
        internal bool IsSetResourceDetail() => this.ResourceDetail != null;

        /// <summary>
        /// Gets and sets the property SessionDetail. 
        /// <para>
        /// An agent session in the time range of the query.
        /// </para>
        /// </summary>
        public SessionDetail SessionDetail { get; set; }

        /// <summary>
        /// Checks to see if the SessionDetail property is set.
        /// </summary>
        internal bool IsSetSessionDetail() => this.SessionDetail != null;
    }
}
