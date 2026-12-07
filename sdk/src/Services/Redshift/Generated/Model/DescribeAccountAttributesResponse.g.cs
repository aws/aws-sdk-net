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

namespace Amazon.Redshift.Model
{
    /// <summary>
    /// This is the response object from the DescribeAccountAttributes operation.
    /// </summary>
    public partial class DescribeAccountAttributesResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AccountAttributes. 
        /// <para>
        /// A list of attributes assigned to an account.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<AccountAttribute> AccountAttributes { get; set; } = AWSConfigs.InitializeCollections ? new List<AccountAttribute>() : null;

        /// <summary>
        /// Checks to see if the AccountAttributes property is set.
        /// </summary>
        internal bool IsSetAccountAttributes() => this.AccountAttributes != null && (this.AccountAttributes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IdentityConfiguration. 
        /// <para>
        /// The account-level identity configuration. Account-level settings are the default for
        /// provisioned clusters and Redshift Serverless namespaces in the Region that don't override
        /// them.
        /// </para>
        /// </summary>
        public AccountIdentityConfiguration IdentityConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the IdentityConfiguration property is set.
        /// </summary>
        internal bool IsSetIdentityConfiguration() => this.IdentityConfiguration != null;
    }
}
