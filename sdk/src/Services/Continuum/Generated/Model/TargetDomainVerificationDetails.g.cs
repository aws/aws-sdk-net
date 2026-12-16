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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// Verification details to verify registered target domain.
    /// </summary>
    public partial class TargetDomainVerificationDetails
    {
        /// <summary>
        /// Gets and sets the property DnsTxt. 
        /// <para>
        /// Represents dns txt verification details.
        /// </para>
        /// </summary>
        public TargetDomainDnsVerification DnsTxt { get; set; }

        /// <summary>
        /// Checks to see if the DnsTxt property is set.
        /// </summary>
        internal bool IsSetDnsTxt() => this.DnsTxt != null;

        /// <summary>
        /// Gets and sets the property HttpRoute. 
        /// <para>
        /// Represents http route verification details.
        /// </para>
        /// </summary>
        public TargetDomainHttpVerification HttpRoute { get; set; }

        /// <summary>
        /// Checks to see if the HttpRoute property is set.
        /// </summary>
        internal bool IsSetHttpRoute() => this.HttpRoute != null;

        /// <summary>
        /// Gets and sets the property Method. 
        /// <para>
        /// Type of domain ownership verification method.
        /// </para>
        /// </summary>
        public DomainVerificationMethod Method { get; set; }

        /// <summary>
        /// Checks to see if the Method property is set.
        /// </summary>
        internal bool IsSetMethod() => this.Method != null;
    }
}
