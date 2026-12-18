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

using Amazon.Util;
using System;
using System.Globalization;
using System.Text;

namespace Amazon.Runtime.Internal.Auth
{
    /// <summary>
    /// Encapsulates the various fields and eventual signing value that makes up 
    /// an AWS4 signature. This can be used to retrieve the required authorization string
    /// or authorization query parameters for the final request as well as hold ongoing
    /// signature computations for subsequent calls related to the initial signing.
    /// </summary>
    public class AWS4SigningResult : AWSSigningResultBase
    {
        private readonly string _awsSecretAccessKey;
        private readonly byte[] _signingKey;
        private readonly byte[] _signature;

        /// <summary>
        /// Constructs a new signing result instance for a computed signature
        /// </summary>
        /// <param name="awsAccessKeyId">The access key that was included in the signature</param>
        /// <param name="awsSecretAccessKey">The secret key that was used to compute the signature</param>
        /// <param name="signedAt">Date/time (UTC) that the signature was computed</param>
        /// <param name="signedHeaders">The collection of headers names that were included in the signature</param>
        /// <param name="scope">Formatted 'scope' value for signing (YYYYMMDD/region/service/aws4_request)</param>
        /// <param name="signingKey">Returns the key that was used to compute the signature</param>
        /// <param name="signature">Computed signature</param>
        public AWS4SigningResult(string awsAccessKeyId,
                                 string  awsSecretAccessKey,
                                 DateTime signedAt,
                                 string signedHeaders,
                                 string scope,
                                 byte[] signingKey,
                                 byte[] signature) :
            base(awsAccessKeyId, signedAt, signedHeaders, scope)
        {
            _awsSecretAccessKey = awsSecretAccessKey;
            _signingKey = signingKey;
            _signature = signature;
        }

        /// <summary>
        /// Returns a copy of the key that was used to compute the signature
        /// </summary>
        public byte[] GetSigningKey()
        {
            var kSigningCopy = new byte[_signingKey.Length];
            _signingKey.CopyTo(kSigningCopy, 0);
            return kSigningCopy;
        }

        /// <summary>
        /// Returns the hex string representing the signature
        /// </summary>
        public override string Signature
        {
            get { return AWSSDKUtils.ToHex(_signature, true); }
        }

        /// <summary>
        /// The secret key that was used to compute the signature
        /// </summary>
        public string SecretKey
        {
            get { return _awsSecretAccessKey; }
        }

        /// <summary>
        /// Returns the signature in a form usable as an 'Authorization' header value.
        /// </summary>
        public override string ForAuthorizationHeader
        {
            get
            {
                const string prefix = AWS4Signer.AWS4AlgorithmTag + " " + AWS4Signer.Credential + "=";
                const string signedHeadersPrefix = ", " + AWS4Signer.SignedHeaders + "=";
                const string signaturePrefix = ", " + AWS4Signer.Signature + "=";

                int totalLength = prefix.Length + AccessKeyId.Length + 1 + Scope.Length +
                                  signedHeadersPrefix.Length + SignedHeaders.Length +
                                  signaturePrefix.Length + _signature.Length * 2;

#if NET8_0_OR_GREATER
                return string.Create(totalLength, (AccessKeyId, Scope, SignedHeaders, _signature), static (chars, state) =>
                {
                    int pos = 0;
                    prefix.AsSpan().CopyTo(chars.Slice(pos)); pos += prefix.Length;
                    state.AccessKeyId.AsSpan().CopyTo(chars.Slice(pos)); pos += state.AccessKeyId.Length;
                    chars[pos++] = '/';
                    state.Scope.AsSpan().CopyTo(chars.Slice(pos)); pos += state.Scope.Length;
                    signedHeadersPrefix.AsSpan().CopyTo(chars.Slice(pos)); pos += signedHeadersPrefix.Length;
                    state.SignedHeaders.AsSpan().CopyTo(chars.Slice(pos)); pos += state.SignedHeaders.Length;
                    signaturePrefix.AsSpan().CopyTo(chars.Slice(pos)); pos += signaturePrefix.Length;
                    AWSSDKUtils.ToHexString(state._signature, chars.Slice(pos), lowercase: true);
                });
#else
                var builder = new ThirdParty.RuntimeBackports.ValueStringBuilder(totalLength);
                builder.Append(prefix);
                builder.Append(AccessKeyId);
                builder.Append('/');
                builder.Append(Scope);
                builder.Append(signedHeadersPrefix);
                builder.Append(SignedHeaders);
                builder.Append(signaturePrefix);
                AWSSDKUtils.ToHexString(_signature, builder.AppendSpan(_signature.Length * 2), lowercase: true);
                return builder.ToString();
#endif
            }
        }

        /// <summary>
        /// Returns the signature in a form usable as a set of query string parameters.
        /// </summary>
        public override string ForQueryParameters
        {
            get
            {
                var authParams = new StringBuilder()
                    .AppendFormat("{0}={1}", AWSSDKUtils.UrlEncode(HeaderKeys.XAmzAlgorithm, false), AWSSDKUtils.UrlEncode(AWS4Signer.AWS4AlgorithmTag, false))
                    .AppendFormat("&{0}={1}", AWSSDKUtils.UrlEncode(HeaderKeys.XAmzCredential, false), AWSSDKUtils.UrlEncode(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", AccessKeyId, Scope), false))
                    .AppendFormat("&{0}={1}", AWSSDKUtils.UrlEncode(HeaderKeys.XAmzDateHeader, false), AWSSDKUtils.UrlEncode(ISO8601DateTime, false))
                    .AppendFormat("&{0}={1}", AWSSDKUtils.UrlEncode(HeaderKeys.XAmzSignedHeadersHeader, false), AWSSDKUtils.UrlEncode(SignedHeaders, false))
                    .AppendFormat("&{0}={1}", AWSSDKUtils.UrlEncode(HeaderKeys.XAmzSignature, false), AWSSDKUtils.UrlEncode(Signature, false));

                return authParams.ToString();
            }
        }
    }
}
