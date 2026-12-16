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

namespace Amazon.PartnerCentralAccount.Model
{
    /// <summary>
    /// Container for the parameters to the PutBusinessPlanSettings operation. Updates your
    /// business plan settings for a catalog. To allow AWS to make changes to your business
    /// plans in the catalog, set <c>AllowAwsEngagement</c> to <c>ENABLED</c>. To stop allowing
    /// changes, set it to <c>DISABLED</c>. The setting doesn't affect AWS access to view
    /// your plans. <para> AWS can make changes only when your account also has the <c>AWSServiceRoleForPartnerCentralAccount</c>
    /// service-linked role. This operation doesn't create the role. For more information,
    /// see <a href="https://docs.aws.amazon.com/partner-central/latest/getting-started/using-roles-for-partner-central-account.html">Managing
    /// service-linked roles for business plans</a> in the <i>AWS Partner Central Getting
    /// Started Guide</i>. </para>
    /// </summary>
    public partial class PutBusinessPlanSettingsRequest : AmazonPartnerCentralAccountRequest
    {
        /// <summary>
        /// Gets and sets the property AllowAwsEngagement. 
        /// <para>
        /// Specifies whether you allow AWS to make changes to your business plans in the catalog.
        /// If you don't provide a value, the current value doesn't change.
        /// </para>
        /// </summary>
        public AwsEngagement AllowAwsEngagement { get; set; }

        /// <summary>
        /// Checks to see if the AllowAwsEngagement property is set.
        /// </summary>
        internal bool IsSetAllowAwsEngagement() => this.AllowAwsEngagement != null;

        /// <summary>
        /// Gets and sets the property Catalog. 
        /// <para>
        /// The catalog to update the settings for. The setting applies only to this catalog.
        /// Use one of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>AWS</c> - For production.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Sandbox</c> - For testing.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Catalog { get; set; }

        /// <summary>
        /// Checks to see if the Catalog property is set.
        /// </summary>
        internal bool IsSetCatalog() => this.Catalog != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If you retry a request with the same token and the
        /// same parameters, the operation doesn't make the change again and returns the result
        /// of the first request. If you use the same token with different parameters, the operation
        /// returns a <c>ConflictException</c>. If you use an AWS SDK and don't provide a token,
        /// the SDK generates one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;
    }
}
