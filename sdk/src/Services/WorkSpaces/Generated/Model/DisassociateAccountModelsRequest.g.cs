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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Container for the parameters to the DisassociateAccountModels operation. Removes models
    /// from your account's model list. The operation ignores models that aren't on the list.
    /// WorkSpaces and persona configurations that use a removed model continue to reference
    /// it in their configuration, but the service blocks requests to the model. Your account
    /// must keep at least one model. If the request would remove the last model, the operation
    /// returns <c>ValidationException</c>.
    /// </summary>
    public partial class DisassociateAccountModelsRequest : AmazonWorkSpacesRequest
    {
        /// <summary>
        /// Gets and sets the property ModelIds. 
        /// <para>
        /// The identifiers of the models to remove from your account's model list.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 25)]
        public List<string> ModelIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ModelIds property is set.
        /// </summary>
        internal bool IsSetModelIds() => this.ModelIds != null && (this.ModelIds.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
