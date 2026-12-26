/*******************************************************************************
 *  Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
 *  Licensed under the Apache License, Version 2.0 (the "License"). You may not use
 *  this file except in compliance with the License. A copy of the License is located at
 *
 *  http://aws.amazon.com/apache2.0
 *
 *  or in the "license" file accompanying this file.
 *  This file is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR
 *  CONDITIONS OF ANY KIND, either express or implied. See the License for the
 *  specific language governing permissions and limitations under the License.
 * *****************************************************************************
 *    __  _    _  ___
 *   (  )( \/\/ )/ __)
 *   /__\ \    / \__ \
 *  (_)(_) \/\/  (___/
 *
 *  AWS SDK for .NET
 *  API Version: 2006-03-01
 *
 */
using System;
using System.Collections.Generic;
using System.Text;

using Amazon.S3;
using Amazon.S3.Model;
using System.Threading;
using Amazon.Runtime.Internal.Util;
using System.Net;
using Amazon.Util;
using System.IO;

namespace Amazon.S3.Transfer.Internal
{
    internal partial class DownloadCommand : BaseCommand<TransferUtilityDownloadResponse>
    {
        static int MAX_BACKOFF_IN_MILLISECONDS = (int)TimeSpan.FromSeconds(30).TotalMilliseconds;



#if NETFRAMEWORK
        // Set of web exception status codes to retry on.
        private static ICollection<WebExceptionStatus> WebExceptionStatusesToRetryOn = new HashSet<WebExceptionStatus>
        {
            WebExceptionStatus.ConnectFailure,

            WebExceptionStatus.ConnectionClosed,
            WebExceptionStatus.KeepAliveFailure,
            WebExceptionStatus.NameResolutionFailure,
            WebExceptionStatus.ReceiveFailure
        };
#endif

        static Logger Logger
        {
            get
            {
                return Logger.GetLogger(typeof(TransferUtility));
            }
        }

        IAmazonS3 _s3Client;
        TransferUtilityDownloadRequest _request;
        long _totalTransferredBytes;

        #region Event Firing Methods

        private void FireTransferInitiatedEvent()
        {
            var transferInitiatedEventArgs = new DownloadInitiatedEventArgs(_request, _request.FilePath);
            _request.OnRaiseTransferInitiatedEvent(transferInitiatedEventArgs);
        }

        private void FireTransferCompletedEvent(TransferUtilityDownloadResponse response, string filePath, long transferredBytes, long totalBytes)
        {
            var transferCompletedEventArgs = new DownloadCompletedEventArgs(
                _request, 
                response, 
                filePath, 
                transferredBytes, 
                totalBytes);
            _request.OnRaiseTransferCompletedEvent(transferCompletedEventArgs);
        }

        private void FireTransferFailedEvent(string filePath, long transferredBytes, long totalBytes = -1)
        {
            var eventArgs = new DownloadFailedEventArgs(this._request, filePath, transferredBytes, totalBytes);
            this._request.OnRaiseTransferFailedEvent(eventArgs);
        }

        #endregion

        internal DownloadCommand(IAmazonS3 s3Client, TransferUtilityDownloadRequest request)
        {
            this._s3Client = s3Client;
            this._request = request;
        }

        private void ValidateRequest()
        {
            if (!this._request.IsSetBucketName())
            {
                throw new InvalidOperationException("The BucketName specified is null or empty!");
            }
#if NETFRAMEWORK
            if (!this._request.IsSetFilePath())
            {
                throw new InvalidOperationException("The filepath specified is null or empty!");
            }
#endif
            if (!this._request.IsSetKey())
            {
                throw new InvalidOperationException("The Key specified is null or empty!");
            }
        }

        void OnWriteObjectProgressEvent(object sender, WriteObjectProgressArgs e)
        {
            // Keep track of the total transferred bytes so that we can also return this value in case of failure
            Interlocked.Add(ref _totalTransferredBytes, e.IncrementTransferred);
            
            // Set the Request property to enable access to the original download request
            e.Request = this._request;
            
            this._request.OnRaiseProgressEvent(e);
        }

        private static bool HandleException(Exception exception, int retries, int maxRetries)
        {
            var canRetry = true;
            if (exception is IOException)
            {
#if NETFRAMEWORK
                while (exception.InnerException != null)
                {
                    if (exception.InnerException is ThreadAbortException)
                    {
                        Logger.Error(exception, "Encountered a IOException caused by a ThreadAbortException.");
                        return false;
                    }
                    exception = exception.InnerException;
                }
#endif
                if (retries < maxRetries)
                {
                    Logger.InfoFormat("Encountered an IOException. Retrying, retry {0} of {1}.",
                        retries, maxRetries);
                    return true;
                }
                else
                    canRetry = false;
            }

#if NETFRAMEWORK
            var webException = exception as WebException;
            if (webException != null)
            {
                Logger.Error(exception, "Encountered a WebException ({1}).", webException.GetType().Name, webException.Status);
                if (WebExceptionStatusesToRetryOn.Contains(webException.Status) && retries < maxRetries)
                {

                    Logger.InfoFormat("Encountered a WebException ({0}). Retrying, retry {1} of {2}.",
                        webException.Status, retries, maxRetries);
                    return true;
                }
                else
                    canRetry = false;
            }
#endif
            if (!canRetry)
            {
                Logger.Error(exception, "Encountered a {0}. Reached maximum retries {1} of {2}.", exception.GetType().Name, retries, maxRetries);
                return false;
            }

            Logger.Error(exception, "Encountered a non retryable {0}, rethrowing exception.", exception.GetType().Name);
            return false;
        }

        /// <summary>
        /// Computes the exponential backoff delay (in milliseconds) to wait before the
        /// given retry attempt. Shared by both the blocking (sync) and awaited (async)
        /// wait paths so the backoff schedule stays in one place.
        /// </summary>
        internal static int GetRetryDelay(int retries)
        {
            // Clamp in double BEFORE converting to int. Math.Pow(4, retries) grows very
            // quickly, so casting the raw product to int first would overflow (yielding a
            // bogus, possibly negative delay that makes Task.Delay throw) before Math.Min
            // could clamp it. Clamping first keeps the result within [0, MAX_BACKOFF].
            double delay = Math.Min(Math.Pow(4, retries) * 100, MAX_BACKOFF_IN_MILLISECONDS);
            return (int)delay;
        }

        /// <summary>
        /// Returns the amount of bytes remaining that need to be pulled down from S3.
        /// </summary>
        /// <param name="filepath">The fully qualified path of the file.</param>
        /// <returns></returns>
        static ByteRange ByteRangeRemainingForDownload(string filepath)
        {
            /*
             * Initialize the ByteRange as the whole file.
             * long.MaxValue works regardless of the size because
             * S3 will stop sending bits if you specify beyond the
             * size of the file anyways.
             */
            ByteRange byteRange = new ByteRange(0, long.MaxValue);

            if (File.Exists(filepath))
            {
                FileInfo info = new FileInfo(filepath);
                byteRange.Start = info.Length;
            }

            return byteRange;
        }
    }
}
