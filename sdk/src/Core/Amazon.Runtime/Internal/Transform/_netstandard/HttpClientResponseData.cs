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
using Amazon.Runtime.EventStreams;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Amazon.Runtime.Internal.Transform
{
    public class HttpClientResponseData : IWebResponseData
    {
        private const int FlatHeaderThreshold = 16;

        HttpResponseMessageBody _response;
        string[] _headerNames;
        KeyValuePair<string, string>[] _headerEntries;
        int _headerCount;
        Dictionary<string, string> _headers;
        private Dictionary<string, IEventStreamHeader> _eventHeaders;

        internal HttpClientResponseData(Dictionary<string, IEventStreamHeader> eventHeaders)
        {
            _response = null;
            _eventHeaders = eventHeaders;
        }
        internal HttpClientResponseData(HttpResponseMessage response)
            : this(response, null, false)
        {
        }

        internal HttpClientResponseData(HttpResponseMessage response, HttpClient httpClient, bool disposeClient)
        {
            _response = new HttpResponseMessageBody(response, httpClient, disposeClient);

            this.StatusCode = response.StatusCode;
            this.IsSuccessStatusCode = response.IsSuccessStatusCode;
            this.ContentLength = response.Content.Headers.ContentLength ?? 0;

            if (response.Content.Headers.ContentType != null)
            {
                this.ContentType = response.Content.Headers.ContentType.MediaType;
            }
            CopyHeaderValues(response);
        }

        public HttpStatusCode StatusCode { get; private set; }

        public bool IsSuccessStatusCode { get; private set; }

        public string ContentType { get; private set; }

        public long ContentLength { get; private set; }

        public string GetHeaderValue(string headerName)
        {
            if (headerName == null)
                return string.Empty;

            if (_headers != null)
            {
                if (_headers.TryGetValue(headerName, out var headerValue))
                    return headerValue;

                return string.Empty;
            }

            if (_headerEntries != null)
            {
                for (int i = 0; i < _headerCount; i++)
                {
                    if (string.Equals(_headerEntries[i].Key, headerName, StringComparison.OrdinalIgnoreCase))
                        return _headerEntries[i].Value;
                }
            }

            return string.Empty;
        }

        public bool IsHeaderPresent(string headerName)
        {
            if (headerName == null)
                return false;

            if (_headers != null)
                return _headers.ContainsKey(headerName);

            if (_headerEntries != null)
            {
                for (int i = 0; i < _headerCount; i++)
                {
                    if (string.Equals(_headerEntries[i].Key, headerName, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }

            return false;
        }

        public string[] GetHeaderNames()
        {
            if (_headerNames == null && _response != null)
            {
                if (_headers != null)
                {
                    // Keys enumerate in insertion order (nothing is ever removed), which matches the
                    // response-headers-then-content-headers order they were copied in.
                    var headerNames = new string[_headers.Count];
                    _headers.Keys.CopyTo(headerNames, 0);
                    _headerNames = headerNames;
                }
                else
                {
                    var headerNames = new string[_headerCount];
                    for (int i = 0; i < _headerCount; i++)
                    {
                        headerNames[i] = _headerEntries[i].Key;
                    }
                    _headerNames = headerNames;
                }
            }
            return _headerNames;
        }

        private void CopyHeaderValues(HttpResponseMessage response)
        {
#if NET8_0_OR_GREATER
            int estimatedCount = response.Headers.NonValidated.Count +
                                 (response.Content != null ? response.Content.Headers.NonValidated.Count : 0);
            if (estimatedCount == 0)
            {
                return;
            }

            if (estimatedCount > FlatHeaderThreshold)
            {
                CopyHeaderValuesToDictionary(response, estimatedCount);
                return;
            }

            var entries = new KeyValuePair<string, string>[estimatedCount];
            int count = 0;
#else
            var entries = new KeyValuePair<string, string>[8];
            int count = 0;
#endif
            // The enumerated values are the same parsed values HttpHeaders.TryGetValues returns
            // for the key, so the first value is taken directly instead of looking the key up again.
            foreach (KeyValuePair<string, IEnumerable<string>> kvp in response.Headers)
            {
                AddHeaderEntry(ref entries, ref count, kvp.Key, GetFirstValue(kvp.Value), checkDuplicate: false);
            }

            if (response.Content != null)
            {
                foreach (var kvp in response.Content.Headers)
                {
                    AddHeaderEntry(ref entries, ref count, kvp.Key, GetFirstValue(kvp.Value), checkDuplicate: true);
                }
            }

            if (_headers == null)
            {
                _headerEntries = entries;
                _headerCount = count;
            }
        }

        private void AddHeaderEntry(ref KeyValuePair<string, string>[] entries, ref int count, string key, string value, bool checkDuplicate)
        {
            if (_headers != null)
            {
                if (!checkDuplicate || !_headers.ContainsKey(key))
                {
                    _headers.Add(key, value);
                }
                return;
            }

            if (checkDuplicate)
            {
                for (int i = 0; i < count; i++)
                {
                    if (string.Equals(entries[i].Key, key, StringComparison.OrdinalIgnoreCase))
                        return;
                }
            }

            if (count == entries.Length)
            {
                if (count >= FlatHeaderThreshold)
                {
                    _headers = new Dictionary<string, string>(count + 8, StringComparer.OrdinalIgnoreCase);
                    for (int i = 0; i < count; i++)
                    {
                        _headers.Add(entries[i].Key, entries[i].Value);
                    }
                    _headers.Add(key, value);
                    return;
                }

                Array.Resize(ref entries, Math.Min(entries.Length * 2, FlatHeaderThreshold));
            }

            entries[count++] = new KeyValuePair<string, string>(key, value);
        }

#if NET8_0_OR_GREATER
        private void CopyHeaderValuesToDictionary(HttpResponseMessage response, int capacity)
        {
            _headers = new Dictionary<string, string>(capacity, StringComparer.OrdinalIgnoreCase);

            foreach (KeyValuePair<string, IEnumerable<string>> kvp in response.Headers)
            {
                _headers.Add(kvp.Key, GetFirstValue(kvp.Value));
            }

            if (response.Content != null)
            {
                foreach (var kvp in response.Content.Headers)
                {
                    if (!_headers.ContainsKey(kvp.Key))
                    {
                        _headers.Add(kvp.Key, GetFirstValue(kvp.Value));
                    }
                }
            }
        }
#endif

        private static string GetFirstValue(IEnumerable<string> values)
        {
            if (values is string[] array)
                return array.Length > 0 ? array[0] : null;

            return values.FirstOrDefault();
        }

        public IEventStreamHeader GetEventStreamHeader(string headerName)
        {
            if (_eventHeaders.ContainsKey(headerName))
                return _eventHeaders[headerName];
            return null;
        }

        public bool IsEventHeaderPresent(string headerName)
        {
            return _eventHeaders.ContainsKey(headerName);
        }

        public IHttpResponseBody ResponseBody
        {
            get { return _response; }
        }
    }

    public class HttpResponseMessageBody : IHttpResponseBody
    {
        HttpClient _httpClient;
        HttpResponseMessage _response;
        bool _disposeClient = false;
        bool _disposed = false;

        public HttpResponseMessageBody(HttpResponseMessage response, HttpClient httpClient, bool disposeClient)
        {
            _httpClient = httpClient;
            _response = response;
            _disposeClient = disposeClient;
        }

        public Stream OpenResponse()
        {
            if (_disposed)
                throw new ObjectDisposedException("HttpWebResponseBody");

#if NET8_0_OR_GREATER
            return _response.Content.ReadAsStream();
#else
            return _response.Content.ReadAsStreamAsync().Result;
#endif
        }

        public Task<Stream> OpenResponseAsync()
        {
            if (_disposed)
                throw new ObjectDisposedException("HttpWebResponseBody");

            return _response.Content.ReadAsStreamAsync();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                if (_response != null)
                    _response.Dispose();

                if (_httpClient != null && _disposeClient)
                    _httpClient.Dispose();

                _disposed = true;
            }
        }

        
    }
}
