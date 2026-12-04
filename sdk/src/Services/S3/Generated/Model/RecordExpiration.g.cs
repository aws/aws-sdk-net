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

namespace Amazon.S3.Model
{
    /// <summary>
    /// The journal table record expiration settings for a journal table in an S3 Metadata
    /// configuration.
    /// </summary>
    public partial class RecordExpiration
    {
        /// <summary>
        /// Gets and sets the property Days. 
        /// <para>
        ///  If you enable journal table record expiration, you can set the number of days to
        /// retain your journal table records. Journal table records must be retained for a minimum
        /// of 7 days. To set this value, specify any whole number from <c>7</c> to <c>2147483647</c>.
        /// For example, to retain your journal table records for one year, set this value to
        /// <c>365</c>. 
        /// </para>
        /// </summary>
        public int? Days { get; set; }

        /// <summary>
        /// Checks to see if the Days property is set.
        /// </summary>
        internal bool IsSetDays() => this.Days.HasValue;

        /// <summary>
        /// Gets and sets the property Expiration. 
        /// <para>
        ///  Specifies whether journal table record expiration is enabled or disabled. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ExpirationState Expiration { get; set; }

        /// <summary>
        /// Checks to see if the Expiration property is set.
        /// </summary>
        internal bool IsSetExpiration() => this.Expiration != null;
    }
}
