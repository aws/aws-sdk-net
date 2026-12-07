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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// Summary information for a domain association.
    /// </summary>
    public partial class DomainAssociationSummary
    {
        /// <summary>
        /// Gets and sets the property DomainAssociationArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the domain association.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string DomainAssociationArn { get; set; }

        /// <summary>
        /// Checks to see if the DomainAssociationArn property is set.
        /// </summary>
        internal bool IsSetDomainAssociationArn() => this.DomainAssociationArn != null;

        /// <summary>
        /// Gets and sets the property DomainName. 
        /// <para>
        /// The fully qualified domain name.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 4, Max = 64)]
        public string DomainName { get; set; }

        /// <summary>
        /// Checks to see if the DomainName property is set.
        /// </summary>
        internal bool IsSetDomainName() => this.DomainName != null;

        /// <summary>
        /// Gets and sets the property DomainStatus. 
        /// <para>
        /// The status of the domain association.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DomainAssociationStatus DomainStatus { get; set; }

        /// <summary>
        /// Checks to see if the DomainStatus property is set.
        /// </summary>
        internal bool IsSetDomainStatus() => this.DomainStatus != null;

        /// <summary>
        /// Gets and sets the property Routing. 
        /// <para>
        /// The routing configuration for the domain.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Routing Routing { get; set; }

        /// <summary>
        /// Checks to see if the Routing property is set.
        /// </summary>
        internal bool IsSetRouting() => this.Routing != null;
    }
}
