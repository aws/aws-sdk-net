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

namespace Amazon.KiroAdmin.Model
{
    /// <summary>
    /// A Kiro profile, with its identity source and credit pools.
    /// </summary>
    public partial class Profile
    {
        /// <summary>
        /// Gets and sets the property Arn. The Amazon Resource Name (ARN) of the profile.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 950)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property CreditPools. The profile's credit pool. Absent until the
        /// credit pool is created.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 1)]
        public List<CreditPool> CreditPools { get; set; } = AWSConfigs.InitializeCollections ? new List<CreditPool>() : null;

        /// <summary>
        /// Checks to see if the CreditPools property is set.
        /// </summary>
        internal bool IsSetCreditPools() => this.CreditPools != null && (this.CreditPools.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Description. The description of the profile.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property IdentityDetails. The identity source that the profile's
        /// users and groups come from.
        /// </summary>
        public IdentityDetails IdentityDetails { get; set; }

        /// <summary>
        /// Checks to see if the IdentityDetails property is set.
        /// </summary>
        internal bool IsSetIdentityDetails() => this.IdentityDetails != null;

        /// <summary>
        /// Gets and sets the property ProfileName. The name of the profile.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 100)]
        public string ProfileName { get; set; }

        /// <summary>
        /// Checks to see if the ProfileName property is set.
        /// </summary>
        internal bool IsSetProfileName() => this.ProfileName != null;

        /// <summary>
        /// Gets and sets the property Status. The status of the profile.
        /// </summary>
        public ProfileStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
