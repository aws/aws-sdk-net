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
    /// Maps operator attributes to value expressions. IAM CODA uses the mapping to set the
    /// operator context keys of each grant context that the IssueGrantContext operation of
    /// IAM CODA Access returns: <c>aws:CodaOperator</c>, <c>aws:CodaOperatorEntity</c>, <c>aws:CodaOperatorDepartment</c>,
    /// and <c>aws:CodaOperatorTeam</c>. You can use these keys in IAM policy conditions.
    /// They are not session tags, and they are not present in sessions that a capability
    /// provider obtains through IAM CODA Capability. If <c>Operator</c> or <c>OperatorEntity</c>
    /// cannot be resolved, that operation fails with <c>ValidationException</c>. If a resolved
    /// value is longer than 256 characters or contains characters that are not allowed, it
    /// fails with <c>AccessDeniedException</c>.
    /// </summary>
    public partial class SessionContextMapping
    {
        /// <summary>
        /// Gets and sets the property Operator. 
        /// <para>
        /// The value expression for the operator, which sets <c>aws:CodaOperator</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Operator { get; set; }

        /// <summary>
        /// Checks to see if the Operator property is set.
        /// </summary>
        internal bool IsSetOperator() => this.Operator != null;

        /// <summary>
        /// Gets and sets the property OperatorDepartment. 
        /// <para>
        /// The value expression for the operator department, which sets <c>aws:CodaOperatorDepartment</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string OperatorDepartment { get; set; }

        /// <summary>
        /// Checks to see if the OperatorDepartment property is set.
        /// </summary>
        internal bool IsSetOperatorDepartment() => this.OperatorDepartment != null;

        /// <summary>
        /// Gets and sets the property OperatorEntity. 
        /// <para>
        /// The value expression for the operator entity, which sets <c>aws:CodaOperatorEntity</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string OperatorEntity { get; set; }

        /// <summary>
        /// Checks to see if the OperatorEntity property is set.
        /// </summary>
        internal bool IsSetOperatorEntity() => this.OperatorEntity != null;

        /// <summary>
        /// Gets and sets the property OperatorTeam. 
        /// <para>
        /// The value expression for the operator team, which sets <c>aws:CodaOperatorTeam</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string OperatorTeam { get; set; }

        /// <summary>
        /// Checks to see if the OperatorTeam property is set.
        /// </summary>
        internal bool IsSetOperatorTeam() => this.OperatorTeam != null;
    }
}
