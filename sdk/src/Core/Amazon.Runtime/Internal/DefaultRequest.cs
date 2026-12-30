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
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

using Amazon.Runtime.Endpoints;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Internal.Auth;
using Amazon.Util;
using Amazon.Runtime.EventStreams;

namespace Amazon.Runtime.Internal
{
    /// <summary>
    /// Default implementation of the IRequest interface.
    /// <para>
    /// This class is only intended for internal use inside the AWS client libraries.
    /// Callers shouldn't ever interact directly with objects of this class.
    /// </para>
    /// </summary>
    public class DefaultRequest : IRequest
    {
        readonly Dictionary<string, string> headers;
        // Created on first use: many requests have no parameters, subresources or path resources, and few have
        // trailing headers or event headers.
        ParameterCollection parametersCollection;
        IDictionary<string, string> parametersFacade;
        IDictionary<string, string> subResources;
        IDictionary<string, string> pathResources;
        IDictionary<string, string> trailingHeaders;
        List<EventStreamHeader> eventHeaders;

        Uri endpoint;
        string endpointString;
        string resourcePath;
        string serviceName;
        readonly AmazonWebServiceRequest originalRequest;
        byte[] content;
        Stream contentStream;
        string contentStreamHash;
        string httpMethod = "POST";
        bool useQueryString = false;
        string requestName;
        string canonicalResource;
        RegionEndpoint alternateRegion;
        long originalStreamLength;
        DateTime? signedAt;

        /// <summary>
        /// Constructs a new DefaultRequest with the specified service name and the
        /// original, user facing request object.
        /// </summary>
        /// <param name="request">The orignal request that is being wrapped</param>
        /// <param name="serviceName">The service name</param>
        public DefaultRequest(AmazonWebServiceRequest request, String serviceName)
            : this(request, serviceName, 0)
        {
        }

        internal DefaultRequest(AmazonWebServiceRequest request, string serviceName, int headerCapacity)
        {
            if (request == null) throw new ArgumentNullException("request");
            if (string.IsNullOrEmpty(serviceName)) throw new ArgumentNullException("serviceName");

            this.serviceName = serviceName;
            this.originalRequest = request;
            this.SignatureVersion = ((Amazon.Runtime.Internal.IAmazonWebServiceRequest)this.originalRequest).SignatureVersion;
            this.HostPrefix = string.Empty;
            this.headers = new Dictionary<string, string>(headerCapacity, StringComparer.OrdinalIgnoreCase);
        }

#if NET8_0_OR_GREATER
        internal void EnsureHeaderCapacity(int capacity) => this.headers.EnsureCapacity(capacity);
#endif

        /// <inheritdoc/>
        public IEventStreamPublisher EventStreamPublisher { get; set; }

        /// <inheritdoc/>
        public IHttpRequestStreamPublisher HttpRequestStreamPublisher { get; set; }

        /// <summary>
        /// The time which the request was signed at.
        /// </summary>
        public DateTime? SignedAt
        {
            get
            {
                return signedAt;
            }
            set
            {
                this.signedAt = value;
            }
        }

        /// <summary>
        /// The name of the request
        /// </summary>
        public string RequestName
        {
            get { return this.requestName ??= this.originalRequest.GetType().Name; }
        }


        /// <summary>
        /// Gets and sets the type of http request to make, whether it should be POST,GET or DELETE
        /// </summary>
        public string HttpMethod
        {
            get
            {
                return this.httpMethod;
            }
            set
            {
                this.httpMethod = value;
            }
        }

        /// <summary>
        /// Gets and sets a flag that indicates whether the request is sent as a query string instead of the request body.
        /// </summary>
        public bool UseQueryString
        {
            get
            {
                if (this.HttpMethod == "GET")
                    return true;
                return this.useQueryString;
            }
            set
            {
                this.useQueryString = value;
            }
        }

        /// <summary>
        /// Returns the original, user facing request object which this internal
        /// request object is representing.
        /// </summary>
        public AmazonWebServiceRequest OriginalRequest
        {
            get
            {
                return originalRequest;
            }
        }

        /// <summary>
        /// Returns a dictionary of the headers included in this request.
        /// </summary>
        public IDictionary<string, string> Headers
        {
            get
            {
                return this.headers;
            }
        }

        public IList<EventStreamHeader> EventHeaders
        {
            get
            {
                return this.eventHeaders ??= new List<EventStreamHeader>();
            }
        }


        /// <summary>
        /// Returns a dictionary of the parameters included in this request.
        /// </summary>
        public IDictionary<string, string> Parameters
        {
            get
            {
                return this.parametersFacade ??= new ParametersDictionaryFacade(ParameterCollection);
            }
        }

        /// <summary>
        /// Collection of parameters included in this request.
        /// </summary>
        public ParameterCollection ParameterCollection
        {
            get
            {
                return this.parametersCollection ??= new ParameterCollection();
            }
        }

        /// <summary>
        /// Returns the subresources that should be appended to the resource path.
        /// This is used primarily for Amazon S3, where object keys can contain '?'
        /// characters, making string-splitting of a resource path potentially 
        /// hazardous.
        /// </summary>
        public IDictionary<string, string> SubResources
        {
            get
            {
                return this.subResources ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        /// <summary>
        /// Adds a new null entry to the SubResources collection for the request
        /// </summary>
        /// <param name="subResource">The name of the subresource</param>
        public void AddSubResource(string subResource)
        {
            AddSubResource(subResource, null);
        }

        /// <summary>
        /// Adds a new entry to the SubResources collection for the request
        /// </summary>
        /// <param name="subResource">The name of the subresource</param>
        /// <param name="value">Value of the entry</param>
        public void AddSubResource(string subResource, string value)
        {
            SubResources.Add(subResource, value);
        }

        /// <summary>
        /// Gets and Sets the endpoint for this request.
        /// </summary>
        public Uri Endpoint
        {
            get
            {
                return this.endpoint;
            }
            set
            {
                this.endpoint = value;
                this.endpointString = null;
            }
        }

        /// <summary>
        /// The <see cref="Endpoint"/>, materialized to a string and cached for the lifetime of
        /// this request instance (invalidated whenever <see cref="Endpoint"/> is reassigned).
        /// Signing, retry logging and clock skew tracking all need the endpoint as a string at
        /// least once per attempt; <see cref="Uri.ToString()"/> recomputes it on every call, so
        /// callers on those hot paths should use this instead of calling
        /// <c>Endpoint.ToString()</c> themselves. Internal use only, via <see cref="RequestExtensions.GetEndpointString"/>.
        /// </summary>
        internal string EndpointString => this.endpointString ?? (this.endpointString = this.endpoint.ToString());

        /// <summary>
        /// Gets and Sets the resource path added on to the endpoint.
        /// </summary>
        public string ResourcePath
        {
            get
            {
                return this.resourcePath;
            }
            set
            {
                this.resourcePath = value;
            }
        }

        /// <summary>
        /// Returns the path resources that should be used within the resource path.
        /// This is used for services where path keys can contain '/'
        /// characters, making string-splitting of a resource path potentially 
        /// hazardous.
        /// </summary>
        public IDictionary<string, string> PathResources
        {
            get
            {
                return this.pathResources ??= new Dictionary<string, string>(StringComparer.Ordinal);
            }
        }

        /// <summary>
        /// Adds a new entry to the PathResources collection for the request
        /// </summary>
        /// <param name="key">The name of the pathresource with potential greedy syntax: {key+}</param>
        /// <param name="value">Value of the entry</param>
        public void AddPathResource(string key, string value)
        {
            PathResources.Add(key, value);
        }

        public string CanonicalResource
        {
            get
            {
                return this.canonicalResource;
            }
            set
            {
                this.canonicalResource = value;
            }
        }


        /// <summary>
        /// Gets and Sets the content for this request.
        /// </summary>
        public byte[] Content
        {
            get
            {
                return this.content;
            }
            set
            {
                this.content = value;
            }
        }

        /// <summary>
        /// Flag that signals that Content was and should be set
        /// from the Parameters collection.
        /// </summary>
        public bool SetContentFromParameters { get; set; }

        /// <summary>
        /// Gets and sets the content stream.
        /// </summary>
        public Stream ContentStream
        {
            get { return this.contentStream; }
            set
            {
                this.contentStream = value;
                OriginalStreamPosition = -1;
                if (this.contentStream != null)
                {
                    Stream baseStream = HashStream.GetNonWrapperBaseStream(this.contentStream);
                    if (baseStream.CanSeek)
                        OriginalStreamPosition = baseStream.Position;
                }
            }
        }

        /// <summary>
        /// Gets and sets the original stream position.
        /// If ContentStream is null or does not support seek, this propery
        /// should be equal to -1.
        /// </summary>
        public long OriginalStreamPosition
        {
            get { return this.originalStreamLength; }
            set { this.originalStreamLength = value; }
        }

        /// <summary>
        /// Computes the SHA 256 hash of the content stream. If the stream is not
        /// seekable, it searches the parent stream hierarchy to find a seekable
        /// stream prior to computation. Once computed, the hash is cached for future
        /// use. If a suitable stream cannot be found to use, null is returned.
        /// </summary>
        public string ComputeContentStreamHash()
        {
            if (this.contentStream == null)
                return null;

            if (this.contentStreamHash == null)
            {
#if !NETFRAMEWORK
                // Fast path: hash directly from the pooled buffer without stream seek overhead.
                if (this.contentStream is PooledContentStream pooledStream)
                {
                    var memory = pooledStream.Content;
#if NET8_0_OR_GREATER
                    byte[] payloadHashBytes = System.Security.Cryptography.SHA256.HashData(memory.Span);
#else
                    byte[] payloadHashBytes;
                    if (System.Runtime.InteropServices.MemoryMarshal.TryGetArray(memory, out var segment))
                    {
                        payloadHashBytes = CryptoUtilFactory.CryptoInstance.ComputeSHA256Hash(segment.Array, segment.Offset, segment.Count);
                    }
                    else
                    {
                        payloadHashBytes = CryptoUtilFactory.CryptoInstance.ComputeSHA256Hash(memory.ToArray());
                    }
#endif
                    this.contentStreamHash = AWSSDKUtils.ToHex(payloadHashBytes, true);
                }
                else
#endif
                {
                    var seekableStream = WrapperStream.SearchWrappedStream(this.contentStream, s => s.CanSeek);
                    if (seekableStream != null)
                    {
                        var position = seekableStream.Position;
                        byte[] payloadHashBytes = CryptoUtilFactory.CryptoInstance.ComputeSHA256Hash(seekableStream);
                        this.contentStreamHash = AWSSDKUtils.ToHex(payloadHashBytes, true);
                        seekableStream.Seek(position, SeekOrigin.Begin);
                    }
                }
            }

            return this.contentStreamHash;
        }

        /// <inheritdoc/>
        public string PrecomputedContentSha256 { get; set; }

        /// <summary>
        /// The name of the service to which this request is being sent.
        /// </summary>
        public string ServiceName
        {
            get
            {
                return this.serviceName;
            }
        }

        /// <summary>
        /// Alternate endpoint to use for this request, if any.
        /// </summary>
        public RegionEndpoint AlternateEndpoint
        {
            get
            {
                return this.alternateRegion;
            }
            set
            {
                this.alternateRegion = value;
            }
        }

        /// <summary>
        /// Host prefix value to prepend to the endpoint for this request, if any.
        /// </summary>
        public string HostPrefix { get; set; }

        /// <summary>
        /// Gets and sets the Suppress404Exceptions property. If true then 404s return back from AWS will not cause an exception and 
        /// an empty response object will be returned.
        /// </summary>
        public bool Suppress404Exceptions
        {
            get;
            set;
        }

        /// <summary>
        /// If using AWS4 signing protocol, contains the resultant parts of the
        /// signature that we may need to make use of if we elect to do a chunked
        /// encoding upload.
        /// </summary>
        public AWS4SigningResult AWS4SignerResult { get; set; }

        /// <summary>      
        /// <para><b>WARNING: Setting DisablePayloadSigning to true disables the SigV4 payload signing 
        /// data integrity check on this request.</b></para>  
        /// <para>If using SigV4, the DisablePayloadSigning flag controls if the payload should be 
        /// signed on a request by request basis. By default this flag is null which will use the 
        /// default client behavior. The default client behavior is to sign the payload. When 
        /// DisablePayloadSigning is true, the request will be signed with an UNSIGNED-PAYLOAD value. 
        /// Setting DisablePayloadSigning to true requires that the request is sent over a HTTPS 
        /// connection.</para>        
        /// <para>Under certain circumstances, such as uploading to S3 while using MD5 hashing, it may 
        /// be desireable to use UNSIGNED-PAYLOAD to decrease signing CPU usage.</para>
        /// <para>MD5Stream, SigV4 payload signing, and HTTPS each provide some data integrity 
        /// verification. If DisableMD5Stream is true and DisablePayloadSigning is true, then the 
        /// possibility of data corruption is completely dependant on HTTPS being the only remaining 
        /// source of data integrity verification.</para>
        /// </summary>
        public bool? DisablePayloadSigning { get; set; }

        /// <summary>
        /// If using SigV4a signing protocol, contains the resultant parts of the
        /// signature that we may need to make use of if we elect to do a chunked
        /// encoding upload.
        /// </summary>
        public AWS4aSigningResult AWS4aSignerResult { get; set; }

        /// <summary>
        /// Determine whether to use a chunked encoding upload for the request
        /// (applies to Amazon S3 PutObject and UploadPart requests only).  If 
        /// DisablePayloadSigning is true, UseChunkEncoding will be automatically 
        /// set to false.
        /// </summary>
        public bool UseChunkEncoding { get; set; }

        /// <summary>
        /// Determine whether to use double encoding for request's signer.
        /// Propagated from the endpoint's authSchemes.
        /// Default value is "true".
        /// Currently only S3 and S3 Control will disable double encoding.
        /// </summary>
        public bool UseDoubleEncoding { get; set; } = true;

        /// <summary>
        /// Used for Amazon S3 requests where the bucket name is removed from
        /// the marshalled resource path into the host header. To comply with
        /// AWS2 signature calculation, we need to recover the bucket name
        /// and include it in the resource canonicalization, which we do using
        /// this field.
        /// </summary>
        public string CanonicalResourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// Specifies which signature version shall be used for the current request.
        /// </summary>
        public SignatureVersion SignatureVersion { get; set; }

        /// <summary>
        /// The authentication region to use for the request.
        /// Set from Config.AuthenticationRegion.
        /// </summary>
        public string AuthenticationRegion { get; set; }

        /// <summary>
        /// The region in which the service request was signed.
        /// </summary>
        public string DeterminedSigningRegion { get; set; }

        /// <summary>
        /// If the request needs to be signed with a different service name 
        /// than the client config AuthenticationServiceName, set it here to override
        /// the result of DetermineService in AWS4Signer
        /// </summary>
        public string OverrideSigningServiceName { get; set; }

        /// <summary>
        /// The checksum algorithm that was selected to validate this request's integrity
        /// </summary>
        public CoreChecksumAlgorithm SelectedChecksum { get; set; }

        /// <summary>
        /// Returns a dictionary of the trailing headers included
        /// after this request's content.
        /// </summary>
        public IDictionary<string, string> TrailingHeaders => this.trailingHeaders ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // The request's collection, or null when a DefaultRequest has never created it, so reading doesn't create it.
        internal static IDictionary<string, string> TrailingHeadersOrNull(IRequest request) =>
            request is DefaultRequest defaultRequest ? defaultRequest.trailingHeaders : request.TrailingHeaders;

        internal static ParameterCollection ParameterCollectionOrNull(IRequest request) =>
            request is DefaultRequest defaultRequest ? defaultRequest.parametersCollection : request.ParameterCollection;

        internal static IDictionary<string, string> SubResourcesOrNull(IRequest request) =>
            request is DefaultRequest defaultRequest ? defaultRequest.subResources : request.SubResources;

        internal static IDictionary<string, string> PathResourcesOrNull(IRequest request) =>
            request is DefaultRequest defaultRequest ? defaultRequest.pathResources : request.PathResources;

        /// <summary>
        /// The selected compression algorithm to be used to compress the payload of the request.
        /// </summary>
        public CompressionEncodingAlgorithm CompressionAlgorithm { get; set; }

        /// <summary>
        /// Checksum data to calculate checksum after optionally compressing the request payload
        /// </summary>
        public ChecksumData ChecksumData { get; set; }

        /// <summary>
        /// Checks if the request stream can be rewinded.
        /// </summary>
        /// <returns>Returns true if the request stream can be rewinded ,
        /// else false.</returns>
        public bool IsRequestStreamRewindable()
        {
            // Event stream requests (bidirectional streaming) cannot be retried by the SDK because
            // the event publisher is a forward-only stream that cannot be rewound. Operation-level
            // errors (e.g., throttling) are surfaced to the caller for application-level retry.
            if (this.EventStreamPublisher != null)
                return false;

            var stream = this.ContentStream;
            // Retries may not be possible with a stream
            if (stream != null)
            {
                // Pull out the underlying non-wrapper stream
                stream = WrapperStream.GetNonWrapperBaseStream(stream);

                // Retry is possible if stream is seekable
                return stream.CanSeek;
            }
            return true;
        }

        /// <summary>
        /// Returns true if the request can contain a request body, else false.
        /// </summary>
        /// <returns>Returns true if the currect request can contain a request body, else false.</returns>
        public bool MayContainRequestBody()
        {
            return
                (this.HttpMethod == "POST" ||
                 this.HttpMethod == "PUT" ||
                 this.HttpMethod == "PATCH");
        }

        /// <summary>
        /// Returns true if the request has a body, else false.
        /// </summary>
        /// <returns>Returns true if the request has a body, else false.</returns>
        public bool HasRequestBody()
        {
            var isPutPost = (this.HttpMethod == "POST" || this.HttpMethod == "PUT" || this.HttpMethod == "PATCH");
            var hasContent = this.HasRequestData();
            return (isPutPost && hasContent);
        }

        public string GetHeaderValue(string headerName)
        {
            string headerValue;
            if (headers.TryGetValue(headerName, out headerValue))
                return headerValue;

            return string.Empty;
        }

        /// <summary>
        /// Custom endpoint attributes
        /// </summary>
        public IPropertyBag EndpointAttributes { get; set; }

        /// <summary>
        /// Typed endpoint auth schemes, set when the resolved endpoint carries them.
        /// Preferred over EndpointAttributes["authSchemes"].
        /// </summary>
        public IReadOnlyList<EndpointAuthScheme> EndpointAuthSchemes { get; set; }

        /// <summary>
        /// The version of the HTTP protocol to use. The default is HTTP 1.1.
        /// </summary>
        public Version HttpProtocolVersion { get; set; } = HttpVersion.Version11;

        /// <summary>
        /// Auth scheme chosen for the current request.
        /// </summary>
        public IAuthSchemeOption ChosenAuthScheme { get; set; }

        /// <summary>
        /// Disposes pooled resources held by this request.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes managed resources.
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
#if !NETFRAMEWORK
            if (disposing && contentStream is PooledContentStream)
            {
                contentStream.Dispose();
                contentStream = null;
            }
#endif
        }
    }
}
