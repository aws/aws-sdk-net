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

namespace Amazon.SecurityToken.Model
{
    /// <summary>
    /// The workload identity provider for the calling session doesn't have a signer for the
    /// type of credential that you requested. To call <c>GetCertificate</c>, the provider
    /// must have an X.509 signer. To call <c>GetWebIdentityToken</c> with a <c>TokenType</c>
    /// of <c>JWT_SVID</c>, the provider must have a JWT signer. Add a signer of that type
    /// to the provider, or ask your administrator to add one, and then retry the request.
    /// </summary>
#if !NETSTANDARD
    [Serializable]
#endif
    public partial class SignerNotConfiguredException : AmazonSecurityTokenServiceException
    {
        /// <summary>
        /// Default constructor for SignerNotConfiguredException
        /// message.
        /// </summary>
        public SignerNotConfiguredException() : base() { }

        /// <summary>
        /// Constructs a new SignerNotConfiguredException with the specified error
        /// message.
        /// </summary>
        /// <param name="message">
        /// Describes the error encountered.
        /// </param>
        public SignerNotConfiguredException(string message) : base(message) { }

        /// <summary>
        /// Construct instance of SignerNotConfiguredException
        /// </summary>
        public SignerNotConfiguredException(string message, Exception innerException) : base(message, innerException) { }

        /// <summary>
        /// Construct instance of SignerNotConfiguredException
        /// </summary>
        public SignerNotConfiguredException(Exception innerException) : base(innerException) { }

        /// <summary>
        /// Construct instance of SignerNotConfiguredException
        /// </summary>
        public SignerNotConfiguredException(string message, Exception innerException, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, innerException, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Construct instance of SignerNotConfiguredException
        /// </summary>
        public SignerNotConfiguredException(string message, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, errorType, errorCode, requestId, statusCode) { }

#if !NETSTANDARD
        /// <summary>
        /// Constructs a new instance of the SignerNotConfiguredException class with serialized data.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        /// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is null. </exception>
        /// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
        protected SignerNotConfiguredException(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with information about the exception.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        /// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is a null reference (Nothing in Visual Basic). </exception>
        [System.Security.SecurityCritical]
        public override void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            base.GetObjectData(info, context);
        }
#endif
    }
}
