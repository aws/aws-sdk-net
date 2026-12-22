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

namespace Amazon.Account.Model
{
    /// <summary>
    /// This is the response object from the GetMpaConfiguration operation.
    /// </summary>
    public partial class GetMpaConfigurationResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ConfigurationRequest. 
        /// <para>
        /// The pending configuration request, if one exists. Otherwise, the most recent completed
        /// configuration request. This member is omitted if the account has never made a configuration
        /// request.
        /// </para>
        /// </summary>
        public ConfigurationRequestDetails ConfigurationRequest { get; set; }

        /// <summary>
        /// Checks to see if the ConfigurationRequest property is set.
        /// </summary>
        internal bool IsSetConfigurationRequest() => this.ConfigurationRequest != null;

        /// <summary>
        /// Gets and sets the property MpaApprovalTeamArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the multi-party approval team associated with the
        /// account. This member is omitted when multi-party approval isn't enabled.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string MpaApprovalTeamArn { get; set; }

        /// <summary>
        /// Checks to see if the MpaApprovalTeamArn property is set.
        /// </summary>
        internal bool IsSetMpaApprovalTeamArn() => this.MpaApprovalTeamArn != null;

        /// <summary>
        /// Gets and sets the property ProtectedActionsVersion. 
        /// <para>
        /// The version of protected actions in effect for the account. This member is omitted
        /// when multi-party approval isn't enabled.
        /// </para>
        /// </summary>
        public ProtectedActionsVersion ProtectedActionsVersion { get; set; }

        /// <summary>
        /// Checks to see if the ProtectedActionsVersion property is set.
        /// </summary>
        internal bool IsSetProtectedActionsVersion() => this.ProtectedActionsVersion != null;
    }
}
