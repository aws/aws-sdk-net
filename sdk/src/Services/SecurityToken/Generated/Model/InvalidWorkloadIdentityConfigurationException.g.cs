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
    /// Amazon Web Services STS can't issue a workload identity context because the workload
    /// identity template or workload identity provider has a configuration that Amazon Web
    /// Services STS can't use, or that doesn't work with the values in the request. The <c>reason</c>
    /// member says why. Ask the administrator of the resource to correct it, and then retry
    /// the request.
    /// </summary>
#if !NETSTANDARD
    [Serializable]
#endif
    public partial class InvalidWorkloadIdentityConfigurationException : AmazonSecurityTokenServiceException
    {
        /// <summary>
        /// Default constructor for InvalidWorkloadIdentityConfigurationException
        /// message.
        /// </summary>
        public InvalidWorkloadIdentityConfigurationException() : base() { }

        /// <summary>
        /// Constructs a new InvalidWorkloadIdentityConfigurationException with the specified error
        /// message.
        /// </summary>
        /// <param name="message">
        /// Describes the error encountered.
        /// </param>
        public InvalidWorkloadIdentityConfigurationException(string message) : base(message) { }

        /// <summary>
        /// Construct instance of InvalidWorkloadIdentityConfigurationException
        /// </summary>
        public InvalidWorkloadIdentityConfigurationException(string message, Exception innerException) : base(message, innerException) { }

        /// <summary>
        /// Construct instance of InvalidWorkloadIdentityConfigurationException
        /// </summary>
        public InvalidWorkloadIdentityConfigurationException(Exception innerException) : base(innerException) { }

        /// <summary>
        /// Construct instance of InvalidWorkloadIdentityConfigurationException
        /// </summary>
        public InvalidWorkloadIdentityConfigurationException(string message, Exception innerException, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, innerException, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Construct instance of InvalidWorkloadIdentityConfigurationException
        /// </summary>
        public InvalidWorkloadIdentityConfigurationException(string message, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Gets and sets the property Reason. 
        /// <para>
        /// Why Amazon Web Services STS can't issue the context. The value is one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>unrenderableTemplate</c> – Amazon Web Services STS can't build a valid workload
        /// identifier. For example, the template uses a condition key that isn't available for
        /// the request or that has more than one value, a value isn't a valid path segment, or
        /// the domain of the workload identity provider isn't a valid trust domain.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>identifierTooLarge</c> – The workload identifier is longer than 256 characters.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>caseOnlyDuplicateTagKeys</c> – The template has tag keys that differ only in case.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>unsupportedTagKeyCharacters</c> – A tag key on the template contains a character
        /// that Amazon Web Services STS doesn't support.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public InvalidWorkloadIdentityConfigurationReason Reason { get; set; }

        /// <summary>
        /// Checks to see if the Reason property is set.
        /// </summary>
        internal bool IsSetReason() => this.Reason != null;

#if !NETSTANDARD
        /// <summary>
        /// Constructs a new instance of the InvalidWorkloadIdentityConfigurationException class with serialized data.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        /// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is null. </exception>
        /// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
        protected InvalidWorkloadIdentityConfigurationException(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
            this.Reason = (InvalidWorkloadIdentityConfigurationReason)info.GetValue("Reason", typeof(InvalidWorkloadIdentityConfigurationReason));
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
            info.AddValue("Reason", this.Reason);
        }
#endif
    }
}
