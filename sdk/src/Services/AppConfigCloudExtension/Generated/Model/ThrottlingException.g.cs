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

namespace Amazon.AppConfigCloudExtension.Model
{
    /// <summary>
    /// The call was throttled. Retry after the time Retry-After gives, when it is set. The
    /// reason says what throttled it.
    /// </summary>
#if !NETSTANDARD
    [Serializable]
#endif
    public partial class ThrottlingException : AmazonAppConfigCloudExtensionException
    {
        /// <summary>
        /// Default constructor for ThrottlingException
        /// message.
        /// </summary>
        public ThrottlingException() : base() { }

        /// <summary>
        /// Constructs a new ThrottlingException with the specified error
        /// message.
        /// </summary>
        /// <param name="message">
        /// Describes the error encountered.
        /// </param>
        public ThrottlingException(string message) : base(message) { }

        /// <summary>
        /// Construct instance of ThrottlingException
        /// </summary>
        public ThrottlingException(string message, Exception innerException) : base(message, innerException) { }

        /// <summary>
        /// Construct instance of ThrottlingException
        /// </summary>
        public ThrottlingException(Exception innerException) : base(innerException) { }

        /// <summary>
        /// Construct instance of ThrottlingException
        /// </summary>
        public ThrottlingException(string message, Exception innerException, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, innerException, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Construct instance of ThrottlingException
        /// </summary>
        public ThrottlingException(string message, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Gets and sets the property Extension. The Extension the call is for.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Extension { get; set; }

        /// <summary>
        /// Checks to see if the Extension property is set.
        /// </summary>
        internal bool IsSetExtension() => this.Extension != null;

        /// <summary>
        /// Gets and sets the property Reason. What throttled the call.
        /// </summary>
        [AWSProperty(Required = true)]
        public ThrottlingReason Reason { get; set; }

        /// <summary>
        /// Checks to see if the Reason property is set.
        /// </summary>
        internal bool IsSetReason() => this.Reason != null;

        /// <summary>
        /// Gets and sets the property RetryAfterSeconds. Not set by AWS SDK clients: AWS Cloud
        /// Extensions sends the retry delay, in seconds, only in the Retry-After response header.
        /// </summary>
        public int? RetryAfterSeconds { get; set; }

        /// <summary>
        /// Checks to see if the RetryAfterSeconds property is set.
        /// </summary>
        internal bool IsSetRetryAfterSeconds() => this.RetryAfterSeconds.HasValue;

#if !NETSTANDARD
        /// <summary>
        /// Constructs a new instance of the ThrottlingException class with serialized data.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        /// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is null. </exception>
        /// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
        protected ThrottlingException(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
            this.Extension = (string)info.GetValue("Extension", typeof(string));
            this.Reason = (ThrottlingReason)info.GetValue("Reason", typeof(ThrottlingReason));
            this.RetryAfterSeconds = (int?)info.GetValue("RetryAfterSeconds", typeof(int?));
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
            info.AddValue("Extension", this.Extension);
            info.AddValue("Reason", this.Reason);
            info.AddValue("RetryAfterSeconds", this.RetryAfterSeconds);
        }
#endif

        /// <summary>
        /// Flag indicating if the exception is retryable and the associated retry
        /// details. A null value indicates that the exception is not retryable.
        /// </summary>
        public override RetryableDetails Retryable { get; } = new RetryableDetails(true);
    }
}
