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

namespace Amazon.BackupExternal.Model
{
    /// <summary>
    /// Container for the parameters to the StartResourceProviderMigration operation. Starts
    /// migration of the specified resource provider to another appliance. Returns the date
    /// and time that migration started.
    /// </summary>
    public partial class StartResourceProviderMigrationRequest : AmazonBackupExternalRequest
    {
        /// <summary>
        /// Gets and sets the property Arn. The Amazon Resource Name (ARN) of the resource provider.
        /// </summary>
        [AWSProperty(Required = true, Max = 256)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property DestinationApplianceArn. The Amazon Resource Name (ARN)
        /// of the appliance to which the resource provider is migrated.
        /// </summary>
        [AWSProperty(Required = true, Max = 256)]
        public string DestinationApplianceArn { get; set; }

        /// <summary>
        /// Checks to see if the DestinationApplianceArn property is set.
        /// </summary>
        internal bool IsSetDestinationApplianceArn() => this.DestinationApplianceArn != null;
    }
}
