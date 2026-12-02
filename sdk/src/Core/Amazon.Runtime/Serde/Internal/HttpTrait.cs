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

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// The <c>http</c> trait: method, URI pattern and success code. The pattern is parsed once, here, so a request
    /// only substitutes label values.
    /// </summary>
    public sealed class HttpTrait
    {
        private readonly HttpUriLabel[] _labels;
        private readonly KeyValuePair<string, string>[] _queryLiterals;

        public HttpTrait(string method, string uri) : this(method, uri, 200) { }

        /// <remarks>The pattern is not validated: the generator checks every pattern it emits, so a bad one fails the build.</remarks>
        public HttpTrait(string method, string uri, int code)
        {
            Method = method;
            UriPattern = uri;
            StatusCode = code;

            var queryStart = uri.IndexOf('?');
            PathPattern = queryStart < 0 ? uri : uri.Substring(0, queryStart);
            _labels = ParseLabels(PathPattern);
            _queryLiterals = queryStart < 0 ? Array.Empty<KeyValuePair<string, string>>() : ParseQuery(uri.Substring(queryStart + 1));
        }

        /// <summary>The HTTP method, for example <c>PUT</c>.</summary>
        public string Method { get; }

        /// <summary>The URI pattern as modeled, for example <c>/tags/{ResourceArn}?x-id=Tag</c>.</summary>
        public string UriPattern { get; }

        /// <summary>The status code of a successful response.</summary>
        public int StatusCode { get; }

        /// <summary>The pattern without its query string, labels still in place (<c>/tags/{ResourceArn}</c>): the request's resource path.</summary>
        public string PathPattern { get; }

        /// <summary>The labels in the path, in order.</summary>
        public ReadOnlySpan<HttpUriLabel> Labels => _labels;

        /// <summary>The literal query string parameters in the pattern, in order. A parameter without <c>=</c> has a null value.</summary>
        public ReadOnlySpan<KeyValuePair<string, string>> QueryLiterals => _queryLiterals;

        /// <summary>The label named <paramref name="name"/>, or null.</summary>
        public HttpUriLabel FindLabel(string name)
        {
            foreach (var label in _labels)
            {
                if (label.Name == name)
                {
                    return label;
                }
            }
            return null;
        }

        // A label is a whole path segment: {Name}, or {Name+} when greedy.
        private static HttpUriLabel[] ParseLabels(string path)
        {
            var labels = new List<HttpUriLabel>();
            foreach (var segment in path.Split('/'))
            {
                if (segment.Length > 2 && segment[0] == '{' && segment[segment.Length - 1] == '}')
                {
                    var greedy = segment[segment.Length - 2] == '+';
                    labels.Add(new HttpUriLabel(segment.Substring(1, segment.Length - (greedy ? 3 : 2)), greedy));
                }
            }
            return labels.ToArray();
        }

        private static KeyValuePair<string, string>[] ParseQuery(string query)
        {
            if (query.Length == 0)
            {
                return Array.Empty<KeyValuePair<string, string>>();
            }

            var pairs = query.Split('&');
            var literals = new KeyValuePair<string, string>[pairs.Length];
            for (int i = 0; i < pairs.Length; i++)
            {
                // Split on the first '=' only, so a value containing '=' stays intact.
                var equals = pairs[i].IndexOf('=');
                literals[i] = equals < 0
                    ? new KeyValuePair<string, string>(pairs[i], null)
                    : new KeyValuePair<string, string>(pairs[i].Substring(0, equals), pairs[i].Substring(equals + 1));
            }
            return literals;
        }
    }
}
