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

namespace Amazon.CODA.Model
{
    /// <summary>
    /// The customer target of a delegation: a single account, an entire organization in Organizations,
    /// or specific organizational units (OUs) within an organization.
    /// </summary>
    public partial class DelegationTarget
    {
        /// <summary>
        /// Gets and sets the property Account. 
        /// <para>
        /// A single customer account.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 12, Max = 12)]
        public string Account { get; set; }

        /// <summary>
        /// Checks to see if the Account property is set.
        /// </summary>
        internal bool IsSetAccount() => this.Account != null;

        /// <summary>
        /// Gets and sets the property Organization. 
        /// <para>
        /// An entire customer organization.
        /// </para>
        /// </summary>
        public OrganizationTarget Organization { get; set; }

        /// <summary>
        /// Checks to see if the Organization property is set.
        /// </summary>
        internal bool IsSetOrganization() => this.Organization != null;

        /// <summary>
        /// Gets and sets the property OrganizationalUnits. 
        /// <para>
        /// Specific organizational units (OUs) within a customer organization.
        /// </para>
        /// </summary>
        public OrganizationalUnitsTarget OrganizationalUnits { get; set; }

        /// <summary>
        /// Checks to see if the OrganizationalUnits property is set.
        /// </summary>
        internal bool IsSetOrganizationalUnits() => this.OrganizationalUnits != null;
    }
}
