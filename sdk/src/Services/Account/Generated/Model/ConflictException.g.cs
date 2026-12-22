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
    /// The request could not be processed because of a conflict in the current status of
    /// the resource. This happens in cases such as the following:
    /// 
    ///  <ul> <li> 
    /// <para>
    /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// You try to change an account’s root user email to an email address that is already
    /// in use.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
    /// and before you call <c>VerifyPhoneNumber</c>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
    /// has a pending multi-party approval configuration request.
    /// </para>
    ///  </li> </ul>
    /// </summary>
#if !NETSTANDARD
    [Serializable]
#endif
    public partial class ConflictException : AmazonAccountException
    {
        /// <summary>
        /// Default constructor for ConflictException
        /// message.
        /// </summary>
        public ConflictException() : base() { }

        /// <summary>
        /// Constructs a new ConflictException with the specified error
        /// message.
        /// </summary>
        /// <param name="message">
        /// Describes the error encountered.
        /// </param>
        public ConflictException(string message) : base(message) { }

        /// <summary>
        /// Construct instance of ConflictException
        /// </summary>
        public ConflictException(string message, Exception innerException) : base(message, innerException) { }

        /// <summary>
        /// Construct instance of ConflictException
        /// </summary>
        public ConflictException(Exception innerException) : base(innerException) { }

        /// <summary>
        /// Construct instance of ConflictException
        /// </summary>
        public ConflictException(string message, Exception innerException, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, innerException, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Construct instance of ConflictException
        /// </summary>
        public ConflictException(string message, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Gets and sets the property RequestErrorType. 
        /// <para>
        /// The value populated to the <c>x-amzn-ErrorType</c> response header by API Gateway.
        /// </para>
        /// </summary>
        public string RequestErrorType { get; set; }

        /// <summary>
        /// Checks to see if the RequestErrorType property is set.
        /// </summary>
        internal bool IsSetRequestErrorType() => this.RequestErrorType != null;

#if !NETSTANDARD
        /// <summary>
        /// Constructs a new instance of the ConflictException class with serialized data.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        /// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is null. </exception>
        /// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
        protected ConflictException(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
            this.RequestErrorType = (string)info.GetValue("RequestErrorType", typeof(string));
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
            info.AddValue("RequestErrorType", this.RequestErrorType);
        }
#endif
    }
}
