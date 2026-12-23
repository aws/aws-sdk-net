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

namespace Amazon.CognitoIdentityProvider.Model
{
    /// <summary>
    /// A summary of a managed login branding style. Doesn't include the style's settings
    /// and assets.
    /// </summary>
    public partial class ManagedLoginBrandingsDescriptionType
    {
        /// <summary>
        /// Gets and sets the property CreationDate. 
        /// <para>
        /// The date and time when the item was created. Amazon Cognito returns this timestamp
        /// in UNIX epoch time format. Your SDK might render the output in a human-readable format
        /// like ISO 8601 or a Java <c>Date</c> object.
        /// </para>
        /// </summary>
        public DateTime? CreationDate { get; set; }

        /// <summary>
        /// Checks to see if the CreationDate property is set.
        /// </summary>
        internal bool IsSetCreationDate() => this.CreationDate.HasValue;

        /// <summary>
        /// Gets and sets the property LastModifiedDate. 
        /// <para>
        /// The date and time when the item was modified. Amazon Cognito returns this timestamp
        /// in UNIX epoch time format. Your SDK might render the output in a human-readable format
        /// like ISO 8601 or a Java <c>Date</c> object.
        /// </para>
        /// </summary>
        public DateTime? LastModifiedDate { get; set; }

        /// <summary>
        /// Checks to see if the LastModifiedDate property is set.
        /// </summary>
        internal bool IsSetLastModifiedDate() => this.LastModifiedDate.HasValue;

        /// <summary>
        /// Gets and sets the property ManagedLoginBrandingId. 
        /// <para>
        /// The ID of the branding style.
        /// </para>
        /// </summary>
        public string ManagedLoginBrandingId { get; set; }

        /// <summary>
        /// Checks to see if the ManagedLoginBrandingId property is set.
        /// </summary>
        internal bool IsSetManagedLoginBrandingId() => this.ManagedLoginBrandingId != null;

        /// <summary>
        /// Gets and sets the property ManagedLoginBrandingName. 
        /// <para>
        /// The friendly name of the branding style.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ManagedLoginBrandingName { get; set; }

        /// <summary>
        /// Checks to see if the ManagedLoginBrandingName property is set.
        /// </summary>
        internal bool IsSetManagedLoginBrandingName() => this.ManagedLoginBrandingName != null;

        /// <summary>
        /// Gets and sets the property UseCognitoProvidedValues. 
        /// <para>
        /// Specifies whether the style applies the default branding style options that are managed
        /// by Amazon Cognito.
        /// </para>
        /// </summary>
        public bool? UseCognitoProvidedValues { get; set; }

        /// <summary>
        /// Checks to see if the UseCognitoProvidedValues property is set.
        /// </summary>
        internal bool IsSetUseCognitoProvidedValues() => this.UseCognitoProvidedValues.HasValue;

        /// <summary>
        /// Gets and sets the property UserPoolId. 
        /// <para>
        /// The ID of the user pool that contains the branding style.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 55)]
        public string UserPoolId { get; set; }

        /// <summary>
        /// Checks to see if the UserPoolId property is set.
        /// </summary>
        internal bool IsSetUserPoolId() => this.UserPoolId != null;
    }
}
