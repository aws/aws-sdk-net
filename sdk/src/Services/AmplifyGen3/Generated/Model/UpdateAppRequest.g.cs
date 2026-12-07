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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateApp operation. Updates a Gen 3 app.
    /// </summary>
    public partial class UpdateAppRequest : AmazonAmplifyGen3Request
    {
        /// <summary>
        /// Gets and sets the property AppName. 
        /// <para>
        /// The name of the app.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 40)]
        public string AppName { get; set; }

        /// <summary>
        /// Checks to see if the AppName property is set.
        /// </summary>
        internal bool IsSetAppName() => this.AppName != null;

        /// <summary>
        /// Gets and sets the property Backend. 
        /// <para>
        /// The backend settings for the app. Specify this to add a backend to an app that doesn't
        /// have one. For an app that already has a backend, you can change only the migrations
        /// directory. Omit this to leave the backend unchanged.
        /// </para>
        /// </summary>
        public AppBackendRequest Backend { get; set; }

        /// <summary>
        /// Checks to see if the Backend property is set.
        /// </summary>
        internal bool IsSetBackend() => this.Backend != null;

        /// <summary>
        /// Gets and sets the property SourceConfig. 
        /// <para>
        /// The source configuration for the app.
        /// </para>
        /// </summary>
        public AppUpdateSourceConfigRequest SourceConfig { get; set; }

        /// <summary>
        /// Checks to see if the SourceConfig property is set.
        /// </summary>
        internal bool IsSetSourceConfig() => this.SourceConfig != null;

        /// <summary>
        /// Gets and sets the property Web. 
        /// <para>
        /// The web hosting settings for the app.
        /// </para>
        /// </summary>
        public AppUpdateWebConfigRequest Web { get; set; }

        /// <summary>
        /// Checks to see if the Web property is set.
        /// </summary>
        internal bool IsSetWeb() => this.Web != null;
    }
}
