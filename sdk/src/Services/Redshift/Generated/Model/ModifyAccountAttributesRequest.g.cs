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
    /// Container for the parameters to the ModifyAccountAttributes operation. Modifies the
    /// account-level settings for Amazon Redshift in the current Amazon Web Services Region.
    /// Account-level settings are the default for provisioned clusters and Redshift Serverless
    /// namespaces in the Region that don't override them.
    /// </summary>
    public partial class ModifyAccountAttributesRequest : AmazonRedshiftRequest
    {
        /// <summary>
        /// Gets and sets the property IdentityConfiguration. 
        /// <para>
        /// The identity configuration to apply to the account.
        /// </para>
        /// </summary>
        public AccountIdentityConfiguration IdentityConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the IdentityConfiguration property is set.
        /// </summary>
        internal bool IsSetIdentityConfiguration() => this.IdentityConfiguration != null;
    }
}
