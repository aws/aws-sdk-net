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
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Amazon.Runtime;
using Amazon.Runtime.Internal.Util;
using Amazon.S3.Model;
using Amazon.S3.Util;

namespace Amazon.S3.Transfer.Internal
{
    /// <summary>
    /// Coordinates multipart downloads using PART or RANGE strategies per SEP spec.
    /// Handles discovery, concurrent downloads.
    /// </summary>
    internal class MultipartDownloadManager : IDownloadManager
    {
        private readonly IAmazonS3 _s3Client;
        private readonly BaseDownloadRequest _request;
        private readonly DownloadManagerConfiguration _config;
        private readonly IPartDataHandler _dataHandler;
        private readonly SemaphoreSlim _httpConcurrencySlots;
        private readonly bool _ownsHttpThrottler;
        private readonly RequestEventHandler _requestEventHandler;
        private bool _disposed = false;
        private bool _discoveryCompleted = false;
        private Task _downloadCompletionTask;

        private string _savedETag;
        private int _discoveredPartCount;

        // Progress tracking fields for multipart download aggregation
        private long _totalTransferredBytes = 0;
        private long _totalObjectSize = 0;
        private EventHandler<WriteObjectProgressArgs> _userProgressCallback;
        
        // Atomic flag to ensure completion event fires exactly once
        // Without this, concurrent parts completing simultaneously can both see
        // transferredBytes == _totalObjectSize and fire duplicate completion events
        // Uses long instead of bool for compatibility with Interlocked operations
        private long _completionEventFired = 0;  // 0 = false, 1 = true

        // Set when a part fails for good. The parts queued after it still run, but are no longer retried
        private volatile bool _partFailed;

        private readonly Logger _logger = Logger.GetLogger(typeof(MultipartDownloadManager));

        /// <summary>
        /// Task that completes when all downloads finish (successfully or with error).
        /// For file-based downloads, await this before returning to ensure file is committed.
        /// For stream-based downloads, this can be ignored as the consumer naturally waits.
        /// Returns a completed task if downloads haven't started or completed synchronously.
        /// </summary>
        public Task DownloadCompletionTask => _downloadCompletionTask ?? Task.CompletedTask;

        /// <summary>
        /// Initializes a new instance of the <see cref="MultipartDownloadManager"/> for single file downloads.
        /// This constructor creates and owns its own HTTP concurrency throttler based on the configuration.
        /// </summary>
        /// <param name="s3Client">The <see cref="IAmazonS3"/> client used to make GetObject requests to S3.</param>
        /// <param name="request">The <see cref="BaseDownloadRequest"/> containing bucket, key, version, and download strategy configuration.</param>
        /// <param name="config">The <see cref="DownloadManagerConfiguration"/> specifying concurrency limits and part size settings.</param>
        /// <param name="dataHandler">The <see cref="IPartDataHandler"/> responsible for buffering and processing downloaded part data.</param>
        /// <param name="requestEventHandler">Optional request event handler for adding custom headers or tracking requests. May be null.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="s3Client"/>, <paramref name="request"/>, <paramref name="config"/>, or <paramref name="dataHandler"/> is null.
        /// </exception>
        /// <remarks>
        /// This constructor is used for single file downloads where each download manages its own HTTP concurrency.
        /// The created <see cref="SemaphoreSlim"/> throttler will be disposed when this instance is disposed.
        /// For directory downloads with shared concurrency management, use the overload that accepts a shared throttler.
        /// </remarks>
        /// <seealso cref="DownloadManagerConfiguration"/>
        /// <seealso cref="IPartDataHandler"/>
        /// <seealso cref="MultipartDownloadType"/>
        /// <exception cref="NotSupportedException">Thrown when using S3 encryption client, which does not support multipart downloads.</exception>
        public MultipartDownloadManager(IAmazonS3 s3Client, BaseDownloadRequest request, DownloadManagerConfiguration config, IPartDataHandler dataHandler, RequestEventHandler requestEventHandler = null)
            : this(s3Client, request, config, dataHandler, requestEventHandler, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MultipartDownloadManager"/> for directory downloads or scenarios requiring shared concurrency control.
        /// This constructor allows using a shared HTTP concurrency throttler across multiple concurrent file downloads.
        /// </summary>
        /// <param name="s3Client">The <see cref="IAmazonS3"/> client used to make GetObject requests to S3.</param>
        /// <param name="request">The <see cref="BaseDownloadRequest"/> containing bucket, key, version, and download strategy configuration.</param>
        /// <param name="config">The <see cref="DownloadManagerConfiguration"/> specifying concurrency limits and part size settings.</param>
        /// <param name="dataHandler">The <see cref="IPartDataHandler"/> responsible for buffering and processing downloaded part data.</param>
        /// <param name="requestEventHandler">Optional request event handler for adding custom headers or tracking requests. May be null.</param>
        /// <param name="sharedHttpThrottler">
        /// Optional shared <see cref="SemaphoreSlim"/> for coordinating HTTP concurrency across multiple downloads.
        /// If null, a new throttler will be created and owned by this instance.
        /// If provided, the caller retains ownership and responsibility for disposal.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="s3Client"/>, <paramref name="request"/>, <paramref name="config"/>, or <paramref name="dataHandler"/> is null.
        /// </exception>
        /// <remarks>
        /// <para>
        /// This constructor is typically used by directory download operations where multiple files are being downloaded
        /// concurrently and need to share a global HTTP concurrency limit.
        /// </para>
        /// <para>
        /// <strong>Resource Ownership:</strong>
        /// If <paramref name="sharedHttpThrottler"/> is provided, this instance does NOT take ownership and will NOT dispose it.
        /// If <paramref name="sharedHttpThrottler"/> is null, this instance creates and owns the throttler and will dispose it.
        /// </para>
        /// </remarks>
        /// <seealso cref="DownloadManagerConfiguration"/>
        /// <seealso cref="IPartDataHandler"/>
        /// <seealso cref="MultipartDownloadType"/>
        /// <seealso cref="StartDownloadAsync"/>
        /// <exception cref="NotSupportedException">Thrown when using S3 encryption client, which does not support multipart downloads.</exception>
        public MultipartDownloadManager(IAmazonS3 s3Client, BaseDownloadRequest request, DownloadManagerConfiguration config, IPartDataHandler dataHandler, RequestEventHandler requestEventHandler, SemaphoreSlim sharedHttpThrottler)
        {
            _s3Client = s3Client ?? throw new ArgumentNullException(nameof(s3Client));
            _request = request ?? throw new ArgumentNullException(nameof(request));
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _dataHandler = dataHandler ?? throw new ArgumentNullException(nameof(dataHandler));

            // Validate that S3 encryption client is not being used for multipart downloads
            if (_s3Client is Amazon.S3.Internal.IAmazonS3Encryption)
            {
                throw new NotSupportedException("Multipart download is not supported when using Amazon.S3.Internal.IAmazonS3Encryption client. Please use the Amazon.S3.AmazonS3Client for multipart download.");
            }

            _requestEventHandler = requestEventHandler;
            
            // Use shared throttler if provided, otherwise create our own
            if (sharedHttpThrottler != null)
            {
                _httpConcurrencySlots = sharedHttpThrottler;
                _ownsHttpThrottler = false; // Don't dispose - directory command owns it
            }
            else
            {
                _httpConcurrencySlots = new SemaphoreSlim(
                    _config.ConcurrentServiceRequests,  // initialCount
                    _config.ConcurrentServiceRequests   // maxCount - prevents exceeding configured limit
                );
                _ownsHttpThrottler = true; // We own it, so we dispose it
            }
        }

        /// <summary>
        /// Discovers the download strategy and starts concurrent downloads in a single unified operation.
        /// This eliminates resource leakage by managing HTTP slots and buffer capacity internally.
        /// </summary>
        /// <param name="progressCallback">Optional callback for progress tracking events.</param>
        /// <param name="cancellationToken">A token to cancel the download operation.</param>
        /// <returns>
        /// A <see cref="DownloadResult"/> containing information about the object size, part count,
        /// and the initial GetObject response.
        /// </returns>
        /// <remarks>
        /// This method performs both discovery and download operations atomically:
        /// 1. Acquires HTTP slot and buffer capacity
        /// 2. Makes initial GetObject request to discover download strategy
        /// 3. Processes Part 1 immediately
        /// 4. Starts background downloads for remaining parts (if multipart)
        /// 5. Returns after Part 1 is processed, allowing consumer to begin reading
        /// 
        /// Resources (HTTP slots, buffer capacity) are managed internally and released
        /// at the appropriate times
        /// </remarks>
        /// <exception cref="ObjectDisposedException">Thrown if the manager has been disposed.</exception>
        /// <exception cref="InvalidOperationException">Thrown if download has already been started.</exception>
        /// <exception cref="OperationCanceledException">Thrown if the operation is cancelled.</exception>
        /// <inheritdoc/>
        public async Task<DownloadResult> StartDownloadAsync(EventHandler<WriteObjectProgressArgs> progressCallback, CancellationToken cancellationToken)
        {
            ThrowIfDisposed();
            
            if (_discoveryCompleted)
                throw new InvalidOperationException("Download has already been started");

            // Step 1: Perform discovery (acquires resources, downloads Part 1)
            var discoveryResult = await PerformDiscoveryAsync(cancellationToken).ConfigureAwait(false);
            
            // Step 2: Process Part 1 and start remaining downloads
            await PerformDownloadsAsync(discoveryResult, progressCallback, cancellationToken).ConfigureAwait(false);
            
            // Step 3: Return results to caller
            return discoveryResult;
        }

        /// <summary>
        /// Performs the discovery phase by making an initial GetObject request.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token to cancel the discovery operation.</param>
        /// <returns>
        /// A <see cref="DownloadResult"/> containing information about the object size, part count,
        /// and the initial GetObject response.
        /// </returns>
        /// <remarks>
        /// This method acquires an HTTP concurrency slot and buffer capacity, then makes the initial
        /// GetObject request to determine the download strategy. The HTTP slot is held until
        /// PerformDownloadsAsync processes Part 1.
        /// </remarks>
        private async Task<DownloadResult> PerformDiscoveryAsync(CancellationToken cancellationToken)
        {
            ThrowIfDisposed();
            
            if (_discoveryCompleted)
                throw new InvalidOperationException("Discovery has already been performed");

            _logger.DebugFormat("MultipartDownloadManager: Starting discovery with strategy={0}",
                _request.MultipartDownloadType);

            try
            {
                // Use strategy-specific discovery based on MultipartDownloadType
                var result = _request.MultipartDownloadType == MultipartDownloadType.PART
                    ? await DiscoverUsingPartStrategyAsync(cancellationToken).ConfigureAwait(false)
                    : await DiscoverUsingRangeStrategyAsync(cancellationToken).ConfigureAwait(false);
                
                _discoveryCompleted = true;

                _logger.InfoFormat("MultipartDownloadManager: Discovery complete - ObjectSize={0}, TotalParts={1}, Strategy={2}, ETagPresent={3}",
                    result.ObjectSize,
                    result.TotalParts,
                    _request.MultipartDownloadType,
                    !string.IsNullOrEmpty(_savedETag));
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "MultipartDownloadManager: Discovery failed");
                throw;
            }
        }

        /// <summary>
        /// Processes Part 1 and starts downloading remaining parts for multipart downloads.
        /// Returns immediately after processing Part 1 to allow the consumer to begin reading.
        /// </summary>
        /// <param name="downloadResult">
        /// The download result from discovery containing object metadata and the initial GetObject response.
        /// </param>
        /// <param name="progressCallback">
        /// Optional progress callback that will be invoked as parts are downloaded. For multipart downloads,
        /// progress is aggregated across all concurrent part downloads.
        /// </param>
        /// <param name="cancellationToken">Cancellation token to cancel the download operation.</param>
        /// <returns>
        /// A task that completes after Part 1 is processed. For multipart downloads, remaining parts
        /// continue downloading in the background (monitor via <see cref="DownloadCompletionTask"/>).
        /// </returns>
        /// <remarks>
        /// This is a private method called by StartDownloadAsync after discovery completes.
        /// It processes Part 1 and starts background downloads for remaining parts.
        /// </remarks>
        private async Task PerformDownloadsAsync(DownloadResult downloadResult, EventHandler<WriteObjectProgressArgs> progressCallback, CancellationToken cancellationToken)
        {
            ThrowIfDisposed();
            
            if (downloadResult == null)
                throw new ArgumentNullException(nameof(downloadResult));

            // Store for progress aggregation
            _userProgressCallback = progressCallback;
            _totalObjectSize = downloadResult.ObjectSize;

            _logger.DebugFormat("MultipartDownloadManager: Starting downloads - TotalParts={0}, IsSinglePart={1}",
                downloadResult.TotalParts, downloadResult.IsSinglePart);

            var internalCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            try
            {
                // Create delegate once and reuse for all parts
                var wrappedCallback = progressCallback != null 
                    ? new EventHandler<WriteObjectProgressArgs>(DownloadPartProgressEventCallback)
                    : null;
                
                // Process Part 1 (downloaded during discovery)
                await ProcessFirstPartAsync(downloadResult, wrappedCallback, cancellationToken).ConfigureAwait(false);

                if (downloadResult.IsSinglePart)
                {
                    // Single-part: Part 1 is the entire object
                    _logger.DebugFormat("MultipartDownloadManager: Single-part download complete");
                    _dataHandler.OnDownloadComplete(null);
                    return;
                }

                // Check if already cancelled before creating background task
                cancellationToken.ThrowIfCancellationRequested();

                // Start background task to handle remaining parts
                // This allows the method to return immediately so the consumer can start reading
                // which prevents deadlock when MaxInMemoryParts is reached before consumer begins reading
                _downloadCompletionTask = Task.Run(async () =>
                {
                    await StartBackgroundDownloadsAsync(downloadResult, wrappedCallback, internalCts).ConfigureAwait(false);
                }, cancellationToken);

                // Return immediately to allow consumer to start reading
                // This prevents deadlock when buffer fills up before consumer begins reading
                _logger.DebugFormat("MultipartDownloadManager: Returning to allow consumer to start reading");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "MultipartDownloadManager: Download failed");
                
                HandleDownloadError(ex, internalCts);
                
                // Dispose the CancellationTokenSource if background task was never started
                // This handles the case where an error occurs before Task.Run is called
                internalCts.Dispose();
                
                throw;
            }
        }



        /// <summary>
        /// Processes Part 1 (downloaded during discovery) including preparation, progress tracking, and semaphore release.
        /// </summary>
        private async Task ProcessFirstPartAsync(DownloadResult downloadResult, EventHandler<WriteObjectProgressArgs> wrappedCallback, CancellationToken cancellationToken)
        {
            try
            {
                // Prepare the data handler (e.g., create temp files for file-based downloads)
                await _dataHandler.PrepareAsync(downloadResult, cancellationToken).ConfigureAwait(false);
                
                // Process Part 1 from InitialResponse (applies to both single-part and multipart)
                // NOTE: Semaphore is still held from discovery phase and will be released in finally block
                _logger.DebugFormat("MultipartDownloadManager: Processing Part 1 from discovery response");
                await ProcessPartWithRetriesAsync(1, downloadResult.InitialResponse, downloadResult.ObjectSize, wrappedCallback, cancellationToken).ConfigureAwait(false);
                
                _logger.DebugFormat("MultipartDownloadManager: Part 1 processing completed");
            }
            finally
            {
                // Release semaphore after BOTH network download AND disk write complete for Part 1
                // This ensures ConcurrentServiceRequests controls the entire I/O operation,
                // consistent with Parts 2+ (see CreateDownloadTaskAsync)
                _httpConcurrencySlots.Release();
                _logger.DebugFormat("MultipartDownloadManager: [Part 1] HTTP concurrency slot released (Available: {0}/{1})",
                    _httpConcurrencySlots.CurrentCount, _config.ConcurrentServiceRequests);
            }
        }

        /// <summary>
        /// Starts background downloads for remaining parts (Part 2+) in a multipart download.
        /// Handles capacity acquisition, task creation, completion validation, and error handling.
        /// </summary>
        private async Task StartBackgroundDownloadsAsync(DownloadResult downloadResult, EventHandler<WriteObjectProgressArgs> wrappedCallback, CancellationTokenSource internalCts)
        {
            var downloadTasks = new List<Task>();
            
            try
            {
                _logger.DebugFormat("MultipartDownloadManager: Background task starting capacity acquisition and downloads");
                
                // Multipart: Start concurrent downloads for remaining parts (Part 2 onwards)
                _logger.InfoFormat("MultipartDownloadManager: Starting concurrent downloads for parts 2-{0}",
                    downloadResult.TotalParts);

                // Create download tasks for all remaining parts
                await CreateDownloadTasksAsync(downloadResult, wrappedCallback, internalCts, downloadTasks).ConfigureAwait(false);

                var expectedTaskCount = downloadTasks.Count;
                _logger.DebugFormat("MultipartDownloadManager: Background task waiting for {0} download tasks", expectedTaskCount);
                
                // Wait for all downloads to complete (fails fast on first exception)
                await TaskHelpers.WhenAllFailFastAsync(downloadTasks, internalCts.Token).ConfigureAwait(false);

                _logger.DebugFormat("MultipartDownloadManager: All download tasks completed successfully");

                // Validate completion and mark successful
                ValidateDownloadCompletion(expectedTaskCount, downloadResult.TotalParts);
                
                // Mark successful completion
                _logger.InfoFormat("MultipartDownloadManager: Download completed successfully - TotalParts={0}",
                    downloadResult.TotalParts);
                _dataHandler.OnDownloadComplete(null);
            }
            #pragma warning disable CA1031 // Do not catch general exception types
            catch (Exception ex)
            {
                HandleDownloadError(ex, internalCts);
                throw;
            }
            #pragma warning restore CA1031 // Do not catch general exception types
            finally
            {
                // Dispose the CancellationTokenSource after all background operations complete
                // This ensures the token remains valid for the entire lifetime of download tasks
                internalCts.Dispose();
            }
        }

        /// <summary>
        /// Creates download tasks for all remaining parts (Part 2+) with sequential capacity acquisition.
        /// Pre-acquires capacity in sequential order to prevent race condition deadlock.
        /// </summary>
        private async Task CreateDownloadTasksAsync(DownloadResult downloadResult, EventHandler<WriteObjectProgressArgs> wrappedCallback, CancellationTokenSource internalCts, List<Task> downloadTasks)
        {
            // Pre-acquire capacity in sequential order to prevent race condition deadlock
            // This ensures Part 2 gets capacity before Part 3, etc., preventing out-of-order
            // parts from consuming all buffer slots and blocking the next expected part
            for (int partNum = 2; partNum <= downloadResult.TotalParts && !internalCts.IsCancellationRequested; partNum++)
            {
                _logger.DebugFormat("MultipartDownloadManager: [Part {0}] Waiting for buffer space", partNum);

                // Acquire capacity sequentially - guarantees Part 2 before Part 3, etc.
                await _dataHandler.WaitForCapacityAsync(internalCts.Token).ConfigureAwait(false);
                
                // Check cancellation after acquiring capacity - a task may have failed while waiting
                if (internalCts.IsCancellationRequested)
                {
                    _logger.InfoFormat("MultipartDownloadManager: [Part {0}] Stopping early - cancellation requested after capacity acquired", partNum);
                    _dataHandler.ReleaseCapacity();
                    break;
                }
                
                _logger.DebugFormat("MultipartDownloadManager: [Part {0}] Buffer space acquired", partNum);

                _logger.DebugFormat("MultipartDownloadManager: [Part {0}] Waiting for HTTP concurrency slot (Available: {1}/{2})",
                    partNum, _httpConcurrencySlots.CurrentCount, _config.ConcurrentServiceRequests);

                // Acquire HTTP slot in the loop before creating task
                // Loop will block here if all slots are in use
                await _httpConcurrencySlots.WaitAsync(internalCts.Token).ConfigureAwait(false);
                
                // Check cancellation after acquiring HTTP slot - a task may have failed while waiting
                if (internalCts.IsCancellationRequested)
                {
                    _logger.InfoFormat("MultipartDownloadManager: [Part {0}] Stopping early - cancellation requested after HTTP slot acquired", partNum);
                    _httpConcurrencySlots.Release();
                    _dataHandler.ReleaseCapacity();
                    break;
                }

                _logger.DebugFormat("MultipartDownloadManager: [Part {0}] HTTP concurrency slot acquired", partNum);

                try
                {
                    var task = CreateDownloadTaskAsync(partNum, downloadResult.ObjectSize, wrappedCallback, internalCts.Token);
                    downloadTasks.Add(task);
                }
                catch (Exception ex)
                {
                    // If task creation fails, release the HTTP slot we just acquired
                    _httpConcurrencySlots.Release();
                    _dataHandler.ReleaseCapacity();
                    _logger.DebugFormat("MultipartDownloadManager: [Part {0}] HTTP concurrency slot released due to task creation failure: {1}", partNum, ex);
                    throw;
                }
            }
            
            if (internalCts.IsCancellationRequested && downloadTasks.Count < downloadResult.TotalParts - 1)
            {
                _logger.InfoFormat("MultipartDownloadManager: Stopped queuing early at {0} parts due to cancellation", downloadTasks.Count);
            }
        }

        /// <summary>
        /// Validates that the expected number of parts were downloaded for SEP compliance.
        /// </summary>
        private void ValidateDownloadCompletion(int expectedTaskCount, int totalParts)
        {
            // SEP Part GET Step 6 / Ranged GET Step 8:
            // "validate that the total number of part GET requests sent matches with the expected PartsCount"
            // Note: This should always be true if we reach this point, since WhenAllFailFastAsync
            // ensures all tasks completed successfully (or threw on first failure).
            // The check serves as a defensive assertion for SEP compliance.
            // Note: expectedTaskCount + 1 accounts for Part 1 being buffered during discovery
            if (expectedTaskCount + 1 != totalParts)
            {
                throw new InvalidOperationException(
                    $"Request count mismatch. Expected {totalParts} parts, " +
                    $"but sent {expectedTaskCount + 1} requests");
            }
        }

        /// <summary>
        /// Handles download errors by cancelling remaining downloads and notifying the data handler.
        /// </summary>
        private void HandleDownloadError(Exception ex, CancellationTokenSource internalCts)
        {
            // Cancel all remaining downloads immediately to prevent cascading timeout errors
            // This ensures that when one part fails, other tasks stop gracefully instead of
            // continuing until they hit their own timeout/cancellation errors
            // Check if cancellation was already requested to avoid ObjectDisposedException
            if (!internalCts.IsCancellationRequested)
            {
                try
                {
                    internalCts.Cancel();
                    _logger.DebugFormat("MultipartDownloadManager: Cancelled all in-flight downloads due to error");
                }
                catch (ObjectDisposedException)
                {
                    // CancellationTokenSource was already disposed, ignore
                    _logger.DebugFormat("MultipartDownloadManager: CancellationTokenSource already disposed during cancellation");
                }
            }
            
            _dataHandler.OnDownloadComplete(ex);
        }

        private async Task CreateDownloadTaskAsync(int partNumber, long objectSize, EventHandler<WriteObjectProgressArgs> progressCallback, CancellationToken cancellationToken)
        {            
            try
            {
                // HTTP slot was already acquired in the for loop before this task was created
                // We just need to use it and release it when done
                
                try
                {
                    var response = await GetPartAsync(partNumber, objectSize, cancellationToken).ConfigureAwait(false);

                    _logger.DebugFormat("MultipartDownloadManager: [Part {0}] Processing part (handler will decide: stream or buffer)", partNumber);
                    
                    // Delegate data handling to the handler
                    // IMPORTANT: Handler takes ownership of response and is responsible for disposing it in ALL cases:
                    // - If streaming: StreamingDataSource takes ownership and disposes when consumer finishes reading
                    // - If buffering: Handler disposes immediately after copying data to buffer
                    // - On error: Handler disposes in its catch block before rethrowing
                    await ProcessPartWithRetriesAsync(partNumber, response, objectSize, progressCallback, cancellationToken).ConfigureAwait(false);

                    _logger.DebugFormat("MultipartDownloadManager: [Part {0}] Processing completed successfully", partNumber);
                }
                catch
                {
                    // Set before the HTTP slot is released, so that the next part sees it
                    _partFailed = true;
                    throw;
                }
                finally
                {
                    // Release semaphore after BOTH network download AND disk write complete
                    // Slot was acquired in the for loop before this task was created
                    _httpConcurrencySlots.Release();
                    _logger.DebugFormat("MultipartDownloadManager: [Part {0}] HTTP concurrency slot released (Available: {1}/{2})",
                        partNumber, _httpConcurrencySlots.CurrentCount, _config.ConcurrentServiceRequests);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "MultipartDownloadManager: [Part {0}] Download failed", partNumber);
                
                // Release capacity on failure
                _dataHandler.ReleaseCapacity();
                throw;
            }
        }

        /// <summary>
        /// Requests one part and validates the response against the object found during discovery.
        /// The caller owns the returned response.
        /// </summary>
        private async Task<GetObjectResponse> GetPartAsync(int partNumber, long objectSize, CancellationToken cancellationToken)
        {
            GetObjectResponse response = null;

            try
            {
                // Create strategy-specific request
                GetObjectRequest getObjectRequest;
                
                if (_request.MultipartDownloadType == MultipartDownloadType.PART)
                {
                    // PART strategy: Use part number from original upload
                    getObjectRequest = CreateGetObjectRequest();
                    getObjectRequest.PartNumber = partNumber;
                    
                    // SEP Part GET Step 4: "The S3 Transfer Manager MUST also set IfMatch member 
                    // for each request to the Etag value saved from Step 3"
                    getObjectRequest.EtagToMatch = _savedETag;

                    _logger.DebugFormat("MultipartDownloadManager: [Part {0}] Sending GetObject request with PartNumber={1}, IfMatchPresent={2}",
                        partNumber, partNumber, !string.IsNullOrEmpty(_savedETag));
                }
                else
                {
                    // RANGE strategy: Use calculated byte range
                    var (startByte, endByte) = CalculatePartRange(partNumber, objectSize);
                    
                    getObjectRequest = CreateGetObjectRequest();
                    getObjectRequest.ByteRange = new ByteRange(startByte, endByte);
                    
                    // SEP Ranged GET Step 6: "The S3 Transfer Manager MUST also set IfMatch member 
                    // for each request to the value saved from Step 5"
                    getObjectRequest.EtagToMatch = _savedETag;

                    _logger.DebugFormat("MultipartDownloadManager: [Part {0}] Sending GetObject request with ByteRange={1}-{2}, IfMatchPresent={3}",
                        partNumber, startByte, endByte, !string.IsNullOrEmpty(_savedETag));
                }
                
                response = await _s3Client.GetObjectAsync(getObjectRequest, cancellationToken).ConfigureAwait(false);

                _logger.DebugFormat("MultipartDownloadManager: [Part {0}] GetObject response received - ContentLength={1}",
                    partNumber, response.ContentLength);
                
                // SEP Part GET Step 5 / Ranged GET Step 7: Validate ContentRange matches request
                ValidateContentRange(response, partNumber, objectSize);

                _logger.DebugFormat("MultipartDownloadManager: [Part {0}] ContentRange validation passed", partNumber);
                
                // Validate ETag consistency for SEP compliance
                if (!string.IsNullOrEmpty(_savedETag) && !string.Equals(_savedETag, response.ETag, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.Error(null, "MultipartDownloadManager: [Part {0}] ETag mismatch detected - object modified during download", partNumber);
                    throw new InvalidOperationException($"ETag mismatch detected for part {partNumber} - object may have been modified during download");
                }

                _logger.DebugFormat("MultipartDownloadManager: [Part {0}] ETag validation passed", partNumber);

                return response;
            }
            catch
            {
                response?.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Passes a part to the data handler, and requests the part again if the connection breaks while its body is read.
        /// The client's own retries end once the response headers arrive. The errors, limit and wait are those of <see cref="DownloadCommand"/>.
        /// </summary>
        /// <remarks>
        /// A part that the handler streams directly to the consumer is not retried. The handler returns before the body
        /// is read, and the consumer may already have received some of the bytes.
        /// </remarks>
        private async Task ProcessPartWithRetriesAsync(int partNumber, GetObjectResponse response, long objectSize, EventHandler<WriteObjectProgressArgs> progressCallback, CancellationToken cancellationToken)
        {
            // Every attempt starts at the first byte of the part, so only report bytes past the furthest earlier attempt
            var progressLock = new object();
            long reportedBytes = 0;
            EventHandler<WriteObjectProgressArgs> partProgressCallback = (sender, e) =>
            {
                long increment;
                lock (progressLock)
                {
                    if (e.TransferredBytes < reportedBytes)
                        return;

                    increment = e.TransferredBytes - reportedBytes;
                    reportedBytes = e.TransferredBytes;
                }

                progressCallback(sender, CreateProgressArgs(increment, e.TransferredBytes));
            };

            for (var retries = 1; ; retries++)
            {
                if (progressCallback != null)
                {
                    response.WriteObjectProgressEvent += partProgressCallback;
                }

                try
                {
                    await _dataHandler.ProcessPartAsync(partNumber, response, cancellationToken).ConfigureAwait(false);
                    return;
                }
                catch (Exception ex) when (
                    !cancellationToken.IsCancellationRequested &&
                    !_partFailed &&
                    response.ContentLength > 0 &&
                    !string.IsNullOrEmpty(_savedETag) && // Without IfMatch, the new response could be a different object
                    DownloadCommand.HandleExceptionForHttpClient(ex, retries, _s3Client.Config.MaxErrorRetry))
                {
                    _logger.InfoFormat("MultipartDownloadManager: [Part {0}] Reading the response failed, requesting the part again: {1}", partNumber, ex.Message);
                }
                finally
                {
                    // Always detach the event handler to prevent memory leak
                    response.WriteObjectProgressEvent -= partProgressCallback;
                }

                await Task.Delay(DownloadCommand.GetRetryDelay(retries), cancellationToken).ConfigureAwait(false);
                response = await GetPartAsync(partNumber, objectSize, cancellationToken).ConfigureAwait(false);
            }
        }


        private async Task<DownloadResult> DiscoverUsingPartStrategyAsync(CancellationToken cancellationToken)
        {
            // Check for cancellation before making any S3 calls
            cancellationToken.ThrowIfCancellationRequested();
            
            // SEP Part GET Step 1: "create a new GetObject request copying all fields in DownloadRequest. 
            // Set partNumber to 1."
            var firstPartRequest = CreateGetObjectRequest();
            firstPartRequest.PartNumber = 1;
            
            // Wait for both capacity types before making HTTP request (consistent with background parts)
            _logger.DebugFormat("MultipartDownloadManager: [Part 1 Discovery] Waiting for buffer capacity");
            await _dataHandler.WaitForCapacityAsync(cancellationToken).ConfigureAwait(false);

            _logger.DebugFormat("MultipartDownloadManager: [Part 1 Discovery] Waiting for HTTP concurrency slot");
            await _httpConcurrencySlots.WaitAsync(cancellationToken).ConfigureAwait(false);

            GetObjectResponse firstPartResponse = null;
            
            // NOTE: Semaphore is NOT released here - it will be released in StartDownloadsAsync
            // after Part 1 is processed. This ensures the semaphore controls both network download
            // AND disk write for Part 1, consistent with Parts 2+ (see CreateDownloadTaskAsync)
            
            try
            {
                // SEP Part GET Step 2: "send the request and wait for the response in a non-blocking fashion"
                firstPartResponse = await _s3Client.GetObjectAsync(firstPartRequest, cancellationToken).ConfigureAwait(false);
                
                if (firstPartResponse == null)
                    throw new InvalidOperationException("Failed to retrieve object from S3");
                
                // SEP Part GET Step 3: Save ETag for later IfMatch validation in subsequent requests
                _savedETag = firstPartResponse.ETag;
                
                // SEP Part GET Step 3: "check the response. First parse total content length from ContentRange 
                // of the GetObject response and save the value in a variable. The length is the numeric value 
                // after / delimiter. For example, given ContentRange=bytes 0-1/5, 5 is the total content length. 
                // Then check PartsCount."
                if (firstPartResponse.PartsCount.HasValue && firstPartResponse.PartsCount.Value > 1)
                {
                    // SEP Part GET Step 3: "If PartsCount in the response is larger than 1, it indicates there 
                    // are more parts available to download. The S3 Transfer Manager MUST save etag from the 
                    // response to a variable."
                    _discoveredPartCount = firstPartResponse.PartsCount.Value;
                    
                    // Parse total content length from ContentRange header
                    // For example, "bytes 0-5242879/52428800" -> extract 52428800
                    var totalObjectSize = ExtractTotalSizeFromContentRange(firstPartResponse.ContentRange);
                    
                    // SEP Part GET Step 7 will use this response for creating DownloadResponse
                    // Keep the response with its stream (will be buffered in StartDownloadsAsync)
                    return new DownloadResult
                    {
                        TotalParts = firstPartResponse.PartsCount.Value,
                        ObjectSize = totalObjectSize,
                        InitialResponse = firstPartResponse  // Keep response with stream
                    };
                }
                else
                {
                    // SEP Part GET Step 3: "If PartsCount is 1, go to Step 7."
                    _discoveredPartCount = 1;
                    
                    // Single part upload - return the response for immediate use (SEP Step 7)
                    return new DownloadResult
                    {
                        TotalParts = 1,
                        ObjectSize = firstPartResponse.ContentLength,
                        InitialResponse = firstPartResponse  // Keep response with stream
                    };
                }
            }
            catch
            {
                // On error, release semaphore and dispose response before rethrowing
                _httpConcurrencySlots.Release();
                firstPartResponse?.Dispose();
                throw;
            }
        }

        private async Task<DownloadResult> DiscoverUsingRangeStrategyAsync(CancellationToken cancellationToken)
        {
            // Check for cancellation before making any S3 calls
            cancellationToken.ThrowIfCancellationRequested();
            
            // Get target part size for RANGE strategy (already set in config from request or default)
            var targetPartSize = _config.TargetPartSizeBytes;
            
            // Wait for both capacity types before making HTTP request (consistent with background parts)
            _logger.DebugFormat("MultipartDownloadManager: [Part 1 Discovery] Waiting for buffer capacity");
            await _dataHandler.WaitForCapacityAsync(cancellationToken).ConfigureAwait(false);

            _logger.DebugFormat("MultipartDownloadManager: [Part 1 Discovery] Waiting for HTTP concurrency slot");
            await _httpConcurrencySlots.WaitAsync(cancellationToken).ConfigureAwait(false);

            GetObjectResponse firstRangeResponse = null;

            // NOTE: Semaphore is NOT released here - it will be released in StartDownloadsAsync
            // after Part 1 is processed. This ensures the semaphore controls both network download
            // AND disk write for Part 1, consistent with Parts 2+ (see CreateDownloadTaskAsync)

            try
            {
                // SEP Ranged GET Steps 1-2: build and send the first ranged GET (bytes=0-{targetPartSize-1}) and
                // wait for the response. This helper also transparently handles the empty-object edge case where
                // S3 rejects the ranged GET with 416 (Range Not Satisfiable); see the helper for details.
                firstRangeResponse = await SendFirstRangeRequestWithEmptyObjectFallbackAsync(targetPartSize, cancellationToken).ConfigureAwait(false);

                // Defensive null check
                if (firstRangeResponse == null)
                    throw new InvalidOperationException("Failed to retrieve object from S3");
                
                // SEP Ranged GET Step 5: "save Etag from the response to a variable" 
                // (for IfMatch validation in subsequent requests)
                _savedETag = firstRangeResponse.ETag;
                
                // SEP Ranged GET Step 3: "parse total content length from ContentRange of the GetObject response 
                // and save the value in a variable. The length is the numeric value after / delimiter. 
                // For example, given ContentRange=bytes0-1/5, 5 is the total content length."
                // Check if ContentRange is null (object smaller than requested range)
                if (firstRangeResponse.ContentRange == null)
                {
                    // No ContentRange means we got the entire small object
                    _discoveredPartCount = 1;
                    
                    return new DownloadResult
                    {
                        TotalParts = 1,
                        ObjectSize = firstRangeResponse.ContentLength,
                        InitialResponse = firstRangeResponse  // Keep response with stream
                    };
                }
                
                
                // Parse total object size from ContentRange (e.g., "bytes 0-5242879/52428800" -> 52428800)
                var totalContentLength = ExtractTotalSizeFromContentRange(firstRangeResponse.ContentRange);
                
                // SEP Ranged GET Step 4: "compare the parsed total content length from Step 3 with ContentLength 
                // of the response. If the parsed total content length equals to the value from ContentLength, 
                // it indicates this request contains all of the data. The request is finished, return the response."
                if (totalContentLength == firstRangeResponse.ContentLength)
                {
                    // Single part: total size equals returned ContentLength
                    // This request contains all of the data
                    _discoveredPartCount = 1;
                    
                    return new DownloadResult
                    {
                        TotalParts = 1,
                        ObjectSize = totalContentLength,
                        InitialResponse = firstRangeResponse  // Keep response with stream
                    };
                }
                
                // SEP Ranged GET Step 4: "If they do not match, it indicates there are more parts available 
                // to download. Add a validation to verify that ContentLength equals to the targetPartSizeBytes."
                if (firstRangeResponse.ContentLength != targetPartSize)
                {
                    throw new InvalidOperationException(
                        $"Expected first part size {targetPartSize} bytes, but received {firstRangeResponse.ContentLength} bytes. " +
                        $"Total object size is {totalContentLength} bytes.");
                }
                
                // SEP Ranged GET Step 5: "calculate number of requests required by performing integer division 
                // of total contentLength/targetPartSizeBytes. Save the number of ranged GET requests in a variable."
                _discoveredPartCount = (int)Math.Ceiling((double)totalContentLength / targetPartSize);
                
                // SEP Ranged GET Step 9 will use this response for creating DownloadResponse
                // Keep the response with its stream (will be buffered in StartDownloadsAsync)
                return new DownloadResult
                {
                    TotalParts = _discoveredPartCount,
                    ObjectSize = totalContentLength,
                    InitialResponse = firstRangeResponse  // Keep response with stream
                };
            }
            catch
            {
                // On error, release semaphore and dispose response before rethrowing
                _httpConcurrencySlots.Release();
                firstRangeResponse?.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Sends the first ranged GET (bytes=0-{targetPartSize-1}) for RANGE-strategy discovery, transparently
        /// handling the empty-object edge case.
        /// <para>
        /// S3 rejects a ranged GET against a zero-byte object with 416 (Range Not Satisfiable) because there is
        /// no byte 0 to satisfy. A <c>partNumber=1</c> GET, by contrast, succeeds on an empty object. So on a 416
        /// we probe with a <c>partNumber=1</c> GET: if it confirms the object is empty (ContentLength == 0) we
        /// return that response (which has no ContentRange, so the caller treats it as a single empty part). If
        /// the probe instead shows a non-empty object, the object was replaced server-side between our ranged GET
        /// and the probe; we surface that as an error so the caller can retry the whole download, consistent with
        /// how the IfMatch (ETag) guard fails subsequent parts when an object changes mid-download.
        /// </para>
        /// </summary>
        private async Task<GetObjectResponse> SendFirstRangeRequestWithEmptyObjectFallbackAsync(long targetPartSize, CancellationToken cancellationToken)
        {
            // SEP Ranged GET Step 1: "create a new GetObject request copying all fields in the original request.
            // Set range value to bytes=0-{targetPartSizeBytes-1} to request the first part."
            var firstRangeRequest = CreateGetObjectRequest();
            firstRangeRequest.ByteRange = new ByteRange(0, targetPartSize - 1);

            try
            {
                // SEP Ranged GET Step 2: "send the request and wait for the response in a non-blocking fashion"
                return await _s3Client.GetObjectAsync(firstRangeRequest, cancellationToken).ConfigureAwait(false);
            }
            catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.RequestedRangeNotSatisfiable)
            {
                _logger.DebugFormat("MultipartDownloadManager: [Part 1 Discovery] Received 416 Range Not Satisfiable on the ranged GET; " +
                    "probing with a partNumber=1 GET to confirm the object is empty.");

                var partProbeRequest = CreateGetObjectRequest();
                partProbeRequest.PartNumber = 1;

                var partProbeResponse = await _s3Client.GetObjectAsync(partProbeRequest, cancellationToken).ConfigureAwait(false);

                if (partProbeResponse != null && partProbeResponse.ContentLength == 0 && partProbeResponse.ContentRange == null)
                {
                    // Confirmed empty. This response has no ContentRange, so the caller's ContentRange == null
                    // branch treats it as a single empty part and completes with a 0-byte file.
                    return partProbeResponse;
                }

                // The object is no longer empty: it must have been replaced server-side between our ranged GET
                // and this probe. Surface it as an error rather than silently re-discovering; the caller can
                // retry the whole download.
                partProbeResponse?.Dispose();

                throw new InvalidOperationException(
                    "Multipart RANGE download discovery failed because the object changed during discovery: the ranged GET returned " +
                    "416 Range Not Satisfiable (empty object) but a subsequent partNumber=1 probe returned a non-empty object. " +
                    "Retry the download.",
                    ex);
            }
        }

        private GetObjectRequest CreateGetObjectRequest()
        {
            var request = RequestMapper.MapToGetObjectRequest(_request);
            
            // Attach user agent handler if provided
            if (_requestEventHandler != null)
            {
                ((Amazon.Runtime.Internal.IAmazonWebServiceRequest)request)
                    .AddBeforeRequestHandler(_requestEventHandler);
            }
            
            return request;
        }

        internal (long startByte, long endByte) CalculatePartRange(int partNumber, long objectSize)
        {
            var targetPartSize = _config.TargetPartSizeBytes;
            
            var startByte = (partNumber - 1) * targetPartSize;
            var endByte = Math.Min(startByte + targetPartSize - 1, objectSize - 1);
            return (startByte, endByte);
        }

        internal (long startByte, long endByte, long totalSize) ParseContentRange(string contentRange)
        {
            // Delegate to centralized ContentRange parsing utility
            return ContentRangeParser.Parse(contentRange);
        }

        internal long ExtractTotalSizeFromContentRange(string contentRange)
        {
            // Delegate to centralized ContentRange parsing utility
            return ContentRangeParser.GetTotalSize(contentRange);
        }

        internal void ValidateContentRange(GetObjectResponse response, int partNumber, long objectSize)
        {
            // Ranged GET Step 7: 
            // "validate that ContentRange matches with the requested range"            
            if (_request.MultipartDownloadType == MultipartDownloadType.RANGE)
            {
                var (expectedStartByte, expectedEndByte) = CalculatePartRange(partNumber, objectSize);

                // Parse actual ContentRange from response using unified helper
                if (string.IsNullOrEmpty(response.ContentRange))
                {
                    throw new InvalidOperationException($"ContentRange header missing from part {partNumber} response");
                }

                var (actualStartByte, actualEndByte, _) = ParseContentRange(response.ContentRange);

                // Validate range matches what we requested
                if (actualStartByte != expectedStartByte || actualEndByte != expectedEndByte)
                {
                    throw new InvalidOperationException(
                        $"ContentRange mismatch for part {partNumber}. " +
                        $"Expected: bytes {expectedStartByte}-{expectedEndByte}, " +
                        $"Actual: bytes {actualStartByte}-{actualEndByte}");
                }
            }
        }

        /// <summary>
        /// Creates progress args with aggregated values for multipart downloads.
        /// </summary>
        private WriteObjectProgressArgs CreateProgressArgs(long incrementTransferred, long transferredBytes, bool completed = false)
        {
            string filePath = (_request as TransferUtilityDownloadRequest)?.FilePath;
            
            return new WriteObjectProgressArgs(
                _request.BucketName,
                _request.Key,
                filePath,
                _request.VersionId,
                incrementTransferred,
                transferredBytes,
                _totalObjectSize,
                completed
            );
        }

        /// <summary>
        /// Progress aggregation callback that combines progress across all concurrent part downloads.
        /// Uses thread-safe counter increment to handle concurrent updates.
        /// Detects completion naturally when transferred bytes reaches total size.
        /// Uses atomic flag to ensure completion event fires exactly once and prevents any events after completion.
        /// </summary>
        private void DownloadPartProgressEventCallback(object sender, WriteObjectProgressArgs e)
        {
            long transferredBytes = Interlocked.Add(ref _totalTransferredBytes, e.IncrementTransferred);
            
            // Check if completion was already fired - if so, skip this event entirely
            // This prevents the race condition where per-part completion events arrive after
            // the aggregated completion event has already been fired
            if (Interlocked.Read(ref _completionEventFired) == 1)
            {
                return; // Already completed, don't fire any more events
            }
            
            // Use atomic CompareExchange to ensure only first thread fires completion
            bool isComplete = false;
            if (transferredBytes == _totalObjectSize)
            {
                // CompareExchange returns the original value before the exchange
                // If original value was 0 (false), we're the first thread and should fire completion
                long originalValue = Interlocked.CompareExchange(ref _completionEventFired, 1, 0);
                if (originalValue == 0)  // Was false, now set to true
                {
                    isComplete = true;
                }
                else
                {
                    // Another thread already fired completion, skip this event
                    return;
                }
            }
            
            // Create and fire aggregated progress event
            // Only reached if completion hasn't been fired yet
            var aggregatedArgs = CreateProgressArgs(e.IncrementTransferred, transferredBytes, isComplete);
            _userProgressCallback?.Invoke(this, aggregatedArgs);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(MultipartDownloadManager));
        }

        #region Dispose Pattern

        /// <inheritdoc/>
        [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Dispose methods should not throw exceptions")]
        public void Dispose()
        {
            if (!_disposed)
            {
                try
                {
                    // Only dispose HTTP throttler if we own it
                    if (_ownsHttpThrottler)
                    {
                        _httpConcurrencySlots?.Dispose();
                    }
                    _dataHandler?.Dispose();
                }
                catch (Exception)
                {
                    // Suppressing CA1031: Dispose methods should not throw exceptions
                    // Continue disposal process silently on any errors
                }
                
                _disposed = true;
            }
        }

        #endregion
    }
}
