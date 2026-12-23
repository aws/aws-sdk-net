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

using System.Text;
using System.Collections.Generic;

namespace Amazon.Runtime.Internal.UserAgent
{
    /// <summary>
    /// Represents the User Agent details, including tracked features under User Agent 2.1 (UA2.1).
    /// This class ensures that feature metrics are collected efficiently and the final
    /// User-Agent string is generated only when needed.
    /// </summary>
    public class UserAgentDetails
    {
        private const int MaxSizeBytes = 1024; // 1 KB size limit
        private readonly HashSet<string> _trackedFeatureIds = new HashSet<string>();
        private readonly HashSet<string> _userAgentCustomComponents = new HashSet<string>();

        /// <summary>
        /// Gets the list of tracked feature IDs.
        /// </summary>
        public IEnumerable<string> TrackedFeatureIds => _trackedFeatureIds;

        /// <summary>
        /// Adds a component to the user-agent string. 
        /// </summary>
        /// <param name="component">The user-agent component to append.</param>
        public void AddUserAgentComponent(string component)
        {
            if (!string.IsNullOrWhiteSpace(component))
            {
                _userAgentCustomComponents.Add(component.Trim());
            }
        }

        /// <summary>
        /// Adds a feature metric to be included in the User-Agent string.
        /// Duplicate entries are ignored.
        /// </summary>
        /// <param name="featureId">The feature metric ID to track.</param>
        public void AddFeature(UserAgentFeatureId featureId)
        {
            if (featureId == null) return;
            _trackedFeatureIds.Add(featureId.Value);
        }

        /// <summary>
        /// Returns the user agent components that were explicitly added via AddUserAgentComponent,
        /// </summary>
        public string GetCustomUserAgentComponents()
        {
            return string.Join(" ", _userAgentCustomComponents);
        }

        /// <summary>
        /// Appends the metrics user-agent to the existing user-agent and returns the full string.
        /// </summary>
        /// <returns>The final user-agent string including metrics data.</returns>
        public string GenerateUserAgentWithMetrics()
        {
            var customComponents = string.Join(" ", _userAgentCustomComponents);
            var metrics = GenerateMetricsUserAgent();
            if (metrics.Length == 0)
            {
                return customComponents;
            }
            if (customComponents.Length == 0)
            {
                return metrics;
            }
            return string.Concat(customComponents, " ", metrics);
        }

        /// <summary>
        /// Creates an entry holding <see cref="GenerateUserAgentWithMetrics"/> and the components and features
        /// (in order) it was generated from.
        /// </summary>
        internal GeneratedUserAgent CreateGeneratedUserAgent()
        {
            var components = new string[_userAgentCustomComponents.Count];
            _userAgentCustomComponents.CopyTo(components);
            var featureIds = new string[_trackedFeatureIds.Count];
            _trackedFeatureIds.CopyTo(featureIds);
            return new GeneratedUserAgent(components, featureIds, GenerateUserAgentWithMetrics());
        }

        /// <summary>
        /// Returns true if <paramref name="cached"/> was generated from the same components and features
        /// (same values in the same order) as this instance.
        /// </summary>
        internal bool Matches(GeneratedUserAgent cached)
        {
            return cached != null &&
                SequenceEqual(_userAgentCustomComponents, cached.Components) &&
                SequenceEqual(_trackedFeatureIds, cached.FeatureIds);
        }

        private static bool SequenceEqual(HashSet<string> set, string[] values)
        {
            if (set.Count != values.Length)
                return false;

            int i = 0;
            foreach (var item in set)
            {
                if (!string.Equals(item, values[i++], System.StringComparison.Ordinal))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Copies the custom components and tracked features of <paramref name="source"/> into this instance.
        /// Equivalent to <c>AddUserAgentComponent</c> for each of the source's components followed by
        /// <c>AddFeature</c> for each of <c>source.TrackedFeatureIds</c>.
        /// </summary>
        internal void MergeFrom(UserAgentDetails source)
        {
            foreach (var component in source._userAgentCustomComponents)
            {
                _userAgentCustomComponents.Add(component);
            }
            foreach (var featureId in source._trackedFeatureIds)
            {
                _trackedFeatureIds.Add(featureId);
            }
        }

        /// <summary>
        /// Generates the User-Agent 2.1 metrics segment, <c>m/{id},{id},...</c>.
        /// The comma-separated payload after <c>m/</c> is capped at <see cref="MaxSizeBytes"/> UTF-8 bytes and
        /// only complete feature IDs are kept. Returns an empty string when no ID fits.
        /// </summary>
        /// <returns>The formatted User-Agent metrics string.</returns>
        private string GenerateMetricsUserAgent()
        {
            if (_trackedFeatureIds.Count == 0)
            {
                return string.Empty;
            }

            var payload = string.Join(",", _trackedFeatureIds);
            // UTF-8 never uses more than 3 bytes per UTF-16 char, so short payloads skip counting bytes.
            if (payload.Length * 3 > MaxSizeBytes && Encoding.UTF8.GetByteCount(payload) > MaxSizeBytes)
            {
                payload = TruncateToSize(_trackedFeatureIds);
                if (payload.Length == 0)
                {
                    return string.Empty;
                }
            }

            return "m/" + payload;
        }

        /// <summary>
        /// Joins as many complete feature IDs (in order) as fit within <see cref="MaxSizeBytes"/> UTF-8 bytes,
        /// counting the separating commas.
        /// </summary>
        private static string TruncateToSize(IEnumerable<string> featureIds)
        {
            var sb = new StringBuilder(MaxSizeBytes);
            var byteCount = 0;
            foreach (var featureId in featureIds)
            {
                var separatorBytes = sb.Length == 0 ? 0 : 1;
                var featureBytes = Encoding.UTF8.GetByteCount(featureId);
                if (byteCount + separatorBytes + featureBytes > MaxSizeBytes)
                {
                    break;
                }

                if (separatorBytes != 0)
                {
                    sb.Append(',');
                }
                sb.Append(featureId);
                byteCount += separatorBytes + featureBytes;
            }

            return sb.ToString();
        }
    }

    /// <summary>
    /// A generated User-Agent string together with the ordered components and feature ids it was generated from.
    /// </summary>
    internal sealed class GeneratedUserAgent
    {
        internal GeneratedUserAgent(string[] components, string[] featureIds, string value)
        {
            Components = components;
            FeatureIds = featureIds;
            Value = value;
        }

        internal string[] Components { get; }
        internal string[] FeatureIds { get; }
        internal string Value { get; }
    }
}
