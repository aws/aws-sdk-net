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

namespace Amazon.SecurityIR.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateResolverType operation. Updates the resolver
    /// type for a case. <important> <para> This operation only supports changing a case from
    /// Self-managed to AWS-supported resolution. Once a case is changed to AWS-supported,
    /// it cannot be changed back to Self-managed. </para> </important>
    /// </summary>
    public partial class UpdateResolverTypeRequest : AmazonSecurityIRRequest
    {
        /// <summary>
        /// Gets and sets the property CaseId. 
        /// <para>
        /// Required element for UpdateResolverType to identify the case to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 10, Max = 32)]
        public string CaseId { get; set; }

        /// <summary>
        /// Checks to see if the CaseId property is set.
        /// </summary>
        internal bool IsSetCaseId() => this.CaseId != null;

        /// <summary>
        /// Gets and sets the property ResolverType. 
        /// <para>
        /// Required element for UpdateResolverType to identify the new resolver.
        /// </para>
        ///  
        /// <para>
        /// Valid values are <c>AWS</c> (for AWS-supported) or <c>Self</c> (for Self-managed).
        /// Note that you can only transition from Self-managed to AWS-supported. Attempting to
        /// change an AWS-supported case to Self-managed will result in an error.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ResolverType ResolverType { get; set; }

        /// <summary>
        /// Checks to see if the ResolverType property is set.
        /// </summary>
        internal bool IsSetResolverType() => this.ResolverType != null;
    }
}
