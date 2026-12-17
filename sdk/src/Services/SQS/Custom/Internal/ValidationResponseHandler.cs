using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
#if NET8_0_OR_GREATER
using System.Security.Cryptography;
#endif
using System.Text;

using Amazon.Runtime;
using Amazon.Runtime.Internal.Util;
using Amazon.SQS.Model;
using Amazon.Runtime.Internal;
using Amazon.Util;

namespace Amazon.SQS.Internal
{
    /// <summary>
    /// Custom pipeline handler
    /// </summary>
    public class ValidationResponseHandler : PipelineHandler
    {
        /// <summary>
        /// Calls the post invoke logic after calling the next handler 
        /// in the pipeline.
        /// </summary>
        /// <param name="executionContext">The execution context which contains both the
        /// requests and response context.</param>
        public override void InvokeSync(IExecutionContext executionContext)
        {
            base.InvokeSync(executionContext);
            PostInvoke(executionContext);
        }

        /// <summary>
        /// Calls the and post invoke logic after calling the next handler 
        /// in the pipeline.
        /// </summary>
        /// <typeparam name="T">The response type for the current request.</typeparam>
        /// <param name="executionContext">The execution context, it contains the
        /// request and response context.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public override async System.Threading.Tasks.Task<T> InvokeAsync<T>(IExecutionContext executionContext)
        {
            var response = await base.InvokeAsync<T>(executionContext).ConfigureAwait(false);
            PostInvoke(executionContext);
            return response;
        }

        /// <summary>
        /// Custom pipeline handler
        /// </summary>
        /// <param name="executionContext"></param>
        protected virtual void PostInvoke(IExecutionContext executionContext)
        {
            var request = executionContext.RequestContext.Request;
            var response = executionContext.ResponseContext.Response;
            ReceiveMessageResponse receiveMessageResponse = response as ReceiveMessageResponse;
            if (receiveMessageResponse != null)
            {
                ValidateReceiveMessage(receiveMessageResponse);
            }

            SendMessageResponse sendMessageResponse = response as SendMessageResponse;
            SendMessageRequest sendMessageRequest = request.OriginalRequest as SendMessageRequest;
            if (sendMessageRequest != null && sendMessageResponse != null)
            {
                ValidateSendMessage(sendMessageRequest, sendMessageResponse);
            }

            SendMessageBatchRequest sendMessageBatchRequest = request.OriginalRequest as SendMessageBatchRequest;
            SendMessageBatchResponse sendMessageBatchResponse = response as SendMessageBatchResponse;
            if (sendMessageBatchRequest != null && sendMessageBatchResponse != null)
            {
                ValidateSendMessageBatch(sendMessageBatchRequest, sendMessageBatchResponse);
            }
        }

        private const byte STRING_TYPE = 1;
        private const byte BINARY_TYPE = 2;
        private const byte STRING_LIST_TYPE = 3;
        private const byte BINARY_LIST_TYPE = 4;
        private const int Md5HashSizeBytes = 16;
        private const int StackAllocUtf8Threshold = 512;

#if NET8_0_OR_GREATER
        private static bool _md5HashDataAvailable = true;
#endif

        private sealed class AttributeKeyComparer : IComparer<KeyValuePair<string, MessageAttributeValue>>
        {
            public static readonly AttributeKeyComparer Instance = new AttributeKeyComparer();

            public int Compare(KeyValuePair<string, MessageAttributeValue> x, KeyValuePair<string, MessageAttributeValue> y)
                => string.CompareOrdinal(x.Key, y.Key);
        }

        private ref struct PooledAttributeWriter
        {
            private byte[] _buffer;
            private int _pos;

            public PooledAttributeWriter(int initialCapacity)
            {
                _buffer = ArrayPool<byte>.Shared.Rent(initialCapacity);
                _pos = 0;
            }

            public byte[] Buffer => _buffer;
            public int Length => _pos;

            public void Write(string value)
            {
                if (value == null) throw new ArgumentNullException(nameof(value));

                int maxBytes = Encoding.UTF8.GetMaxByteCount(value.Length);
                EnsureCapacity(4 + maxBytes);
                int written = Encoding.UTF8.GetBytes(value, 0, value.Length, _buffer, _pos + 4);
                WriteInt32BigEndian(_buffer, _pos, written);
                _pos += 4 + written;
            }

            public void Write(MemoryStream ms)
            {
                if (ms == null) throw new ArgumentNullException(nameof(ms));

                int len = (int)ms.Length;
                EnsureCapacity(4 + len);
                WriteInt32BigEndian(_buffer, _pos, len);
                _pos += 4;

                if (ms.TryGetBuffer(out var segment))
                {
                    System.Buffer.BlockCopy(segment.Array, segment.Offset, _buffer, _pos, segment.Count);
                    _pos += segment.Count;
                }
                else
                {
                    var bytes = ms.ToArray();
                    System.Buffer.BlockCopy(bytes, 0, _buffer, _pos, bytes.Length);
                    _pos += bytes.Length;
                }
            }

            public void Write(byte value)
            {
                EnsureCapacity(1);
                _buffer[_pos++] = value;
            }

            private void EnsureCapacity(int additional)
            {
                if (_pos + additional <= _buffer.Length)
                    return;

                int newSize = Math.Max(_buffer.Length * 2, _pos + additional);
                var next = ArrayPool<byte>.Shared.Rent(newSize);
                System.Buffer.BlockCopy(_buffer, 0, next, 0, _pos);
                ArrayPool<byte>.Shared.Return(_buffer);
                _buffer = next;
            }

            private static void WriteInt32BigEndian(byte[] buffer, int offset, int value)
            {
                buffer[offset] = (byte)(value >> 24);
                buffer[offset + 1] = (byte)(value >> 16);
                buffer[offset + 2] = (byte)(value >> 8);
                buffer[offset + 3] = (byte)value;
            }

            public void Dispose()
            {
                if (_buffer != null)
                {
                    ArrayPool<byte>.Shared.Return(_buffer);
                    _buffer = null;
                }
            }
        }

        private static void WriteAttributes(ref PooledAttributeWriter writer, Dictionary<string, MessageAttributeValue> attributes)
        {
            int count = attributes.Count;
            if (count == 0)
                return;

            var rented = ArrayPool<KeyValuePair<string, MessageAttributeValue>>.Shared.Rent(count);
            try
            {
                int idx = 0;
                foreach (var kvp in attributes)
                {
                    rented[idx++] = kvp;
                }

                if (count > 1)
                {
                    Array.Sort(rented, 0, count, AttributeKeyComparer.Instance);
                }

                for (int i = 0; i < count; i++)
                {
                    var name = rented[i].Key;
                    var value = rented[i].Value;
                    writer.Write(name);
                    writer.Write(value.DataType);

                    if (value.StringValue != null)
                    {
                        writer.Write(STRING_TYPE);
                        writer.Write(value.StringValue);
                    }
                    else if (value.BinaryValue != null)
                    {
                        writer.Write(BINARY_TYPE);
                        writer.Write(value.BinaryValue);
                    }
                    else if (value.StringListValues != null)
                    {
                        writer.Write(STRING_LIST_TYPE);
                        foreach (var item in value.StringListValues)
                        {
                            writer.Write(item);
                        }
                    }
                    else if (value.BinaryListValues != null)
                    {
                        writer.Write(BINARY_LIST_TYPE);
                        foreach (var item in value.BinaryListValues)
                        {
                            writer.Write(item);
                        }
                    }
                }
            }
            finally
            {
                ArrayPool<KeyValuePair<string, MessageAttributeValue>>.Shared.Return(rented, clearArray: true);
            }
        }

        private static void ComputeMD5Into(byte[] data, int offset, int count, Span<byte> destination)
        {
#if NET8_0_OR_GREATER
            if (_md5HashDataAvailable)
            {
                try
                {
                    MD5.HashData(data.AsSpan(offset, count), destination);
                    return;
                }
                catch (CryptographicException)
                {
                    _md5HashDataAvailable = false;
                }
            }
#endif
            var hash = CryptoUtilFactory.CryptoInstance.ComputeMD5Hash(data, offset, count);
            hash.AsSpan().CopyTo(destination);
        }

#if NET8_0_OR_GREATER
        private static void ComputeMD5Into(ReadOnlySpan<byte> data, Span<byte> destination)
        {
            if (_md5HashDataAvailable)
            {
                try
                {
                    MD5.HashData(data, destination);
                    return;
                }
                catch (CryptographicException)
                {
                    _md5HashDataAvailable = false;
                }
            }

            var rented = ArrayPool<byte>.Shared.Rent(data.Length);
            try
            {
                data.CopyTo(rented);
                var hash = CryptoUtilFactory.CryptoInstance.ComputeMD5Hash(rented, 0, data.Length);
                hash.AsSpan().CopyTo(destination);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rented);
            }
        }
#endif

        private static string FormatMD5Hex(ReadOnlySpan<byte> hash)
        {
#if NET9_0_OR_GREATER
            return Convert.ToHexStringLower(hash);
#elif NET8_0_OR_GREATER
            Span<char> chars = stackalloc char[Md5HashSizeBytes * 2];
            WriteLowerHex(hash, chars);
            return new string(chars);
#else
            var rented = ArrayPool<char>.Shared.Rent(Md5HashSizeBytes * 2);
            try
            {
                WriteLowerHex(hash, rented.AsSpan(0, Md5HashSizeBytes * 2));
                return new string(rented, 0, Md5HashSizeBytes * 2);
            }
            finally
            {
                ArrayPool<char>.Shared.Return(rented);
            }
#endif
        }

        private static bool HexEquals(ReadOnlySpan<byte> hash, string md5FromService)
        {
            if (md5FromService == null || md5FromService.Length != Md5HashSizeBytes * 2)
                return false;

            for (int i = 0; i < Md5HashSizeBytes; i++)
            {
                byte b = hash[i];
                int hi = b >> 4;
                int lo = b & 0xF;
                char expectedHi = (char)(hi < 10 ? '0' + hi : 'a' + hi - 10);
                char expectedLo = (char)(lo < 10 ? '0' + lo : 'a' + lo - 10);

                char actualHi = md5FromService[i * 2];
                if (actualHi >= 'A' && actualHi <= 'F') actualHi = (char)(actualHi | 0x20);
                if (actualHi != expectedHi) return false;

                char actualLo = md5FromService[i * 2 + 1];
                if (actualLo >= 'A' && actualLo <= 'F') actualLo = (char)(actualLo | 0x20);
                if (actualLo != expectedLo) return false;
            }
            return true;
        }

        private static void WriteLowerHex(ReadOnlySpan<byte> source, Span<char> destination)
        {
            for (int i = 0; i < source.Length; i++)
            {
                byte b = source[i];
                int hi = b >> 4;
                int lo = b & 0xF;
                destination[i * 2] = (char)(hi < 10 ? '0' + hi : 'a' + hi - 10);
                destination[i * 2 + 1] = (char)(lo < 10 ? '0' + lo : 'a' + lo - 10);
            }
        }

        /// <summary>
        /// Calculate the MD5 of the message attributes
        /// </summary>
        /// <param name="attributes"></param>
        /// <returns></returns>
        public static string CalculateMD5(Dictionary<string, MessageAttributeValue> attributes)
        {
            var writer = new PooledAttributeWriter(256);
            try
            {
                WriteAttributes(ref writer, attributes);
                Span<byte> hash = stackalloc byte[Md5HashSizeBytes];
                ComputeMD5Into(writer.Buffer, 0, writer.Length, hash);
                return FormatMD5Hex(hash);
            }
            finally
            {
                writer.Dispose();
            }
        }

        /// <summary>
        /// Calculate the MD5
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static string CalculateMD5(string message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            var maxByteCount = Encoding.UTF8.GetMaxByteCount(message.Length);
            Span<byte> hash = stackalloc byte[Md5HashSizeBytes];
#if NET8_0_OR_GREATER
            if (maxByteCount <= StackAllocUtf8Threshold)
            {
                Span<byte> utf8 = stackalloc byte[maxByteCount];
                int written = Encoding.UTF8.GetBytes(message.AsSpan(), utf8);
                ComputeMD5Into(utf8.Slice(0, written), hash);
                return FormatMD5Hex(hash);
            }
#endif
            var rentedBytes = ArrayPool<byte>.Shared.Rent(maxByteCount);
            try
            {
                var written = Encoding.UTF8.GetBytes(message, 0, message.Length, rentedBytes, 0);
                ComputeMD5Into(rentedBytes, 0, written, hash);
                return FormatMD5Hex(hash);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rentedBytes);
            }
        }

        /// <summary>
        /// Calculate the MD5
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static string CalculateMD5(byte[] bytes)
        {
            Span<byte> hash = stackalloc byte[Md5HashSizeBytes];
            ComputeMD5Into(bytes, 0, bytes.Length, hash);
            return FormatMD5Hex(hash);
        }

        /// <summary>
        /// Calculate the MD5
        /// </summary>
        /// <param name="bytes">bytes to compute the hash code for</param>
        /// <param name="offset">Offset into the byte array from which to begin using data</param>
        /// <param name="count">Number of bytes in the array to use as data</param>
        /// <returns></returns>
        public static string CalculateMD5(byte[] bytes, int offset, int count)
        {
            Span<byte> hash = stackalloc byte[Md5HashSizeBytes];
            ComputeMD5Into(bytes, offset, count, hash);
            return FormatMD5Hex(hash);
        }

        /// <summary>
        /// Compare the MD5
        /// </summary>
        /// <param name="message"></param>
        /// <param name="md5FromService"></param>
        /// <returns></returns>
        public static bool CompareMD5(string message, string md5FromService)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            var maxByteCount = Encoding.UTF8.GetMaxByteCount(message.Length);
            Span<byte> hash = stackalloc byte[Md5HashSizeBytes];
#if NET8_0_OR_GREATER
            if (maxByteCount <= StackAllocUtf8Threshold)
            {
                Span<byte> utf8 = stackalloc byte[maxByteCount];
                int written = Encoding.UTF8.GetBytes(message.AsSpan(), utf8);
                ComputeMD5Into(utf8.Slice(0, written), hash);
                return HexEquals(hash, md5FromService);
            }
#endif
            var rentedBytes = ArrayPool<byte>.Shared.Rent(maxByteCount);
            try
            {
                var written = Encoding.UTF8.GetBytes(message, 0, message.Length, rentedBytes, 0);
                ComputeMD5Into(rentedBytes, 0, written, hash);
                return HexEquals(hash, md5FromService);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rentedBytes);
            }
        }

        /// <summary>
        /// Compare the MD5
        /// </summary>
        /// <param name="attributes"></param>
        /// <param name="md5FromService"></param>
        /// <returns></returns>
        public static bool CompareMD5(Dictionary<string, MessageAttributeValue> attributes, string md5FromService)
        {
            var writer = new PooledAttributeWriter(256);
            try
            {
                WriteAttributes(ref writer, attributes);
                Span<byte> hash = stackalloc byte[Md5HashSizeBytes];
                ComputeMD5Into(writer.Buffer, 0, writer.Length, hash);
                return HexEquals(hash, md5FromService);
            }
            finally
            {
                writer.Dispose();
            }
        }

        /// <summary>
        /// Validate the MD5
        /// </summary>
        /// <param name="message"></param>
        /// <param name="md5FromService"></param>
        public static void ValidateMD5(string message, string md5FromService)
        {
            if (!CompareMD5(message, md5FromService))
                throw new AmazonSQSException("MD5 hash mismatch");
        }

        /// <summary>
        /// Validate the MD5
        /// </summary>
        /// <param name="attributes"></param>
        /// <param name="md5FromService"></param>
        public static void ValidateMD5(Dictionary<string, MessageAttributeValue> attributes, string md5FromService)
        {
            if (!CompareMD5(attributes, md5FromService))
                throw new AmazonSQSException("Attribute MD5 hash mismatch");
        }

        /// <summary>
        /// Validate the MD5
        /// </summary>
        /// <param name="message"></param>
        /// <param name="messageId"></param>
        /// <param name="md5FromService"></param>
        public static void ValidateMD5(string message, string messageId, string md5FromService)
        {
            if (!CompareMD5(message, md5FromService))
                throw new AmazonSQSException(string.Format(CultureInfo.InvariantCulture, "MD5 hash mismatch for message id {0}", messageId));
        }

        /// <summary>
        /// Validate the MD5
        /// </summary>
        /// <param name="attributes"></param>
        /// <param name="messageId"></param>
        /// <param name="md5FromService"></param>
        public static void ValidateMD5(Dictionary<string, MessageAttributeValue> attributes, string messageId, string md5FromService)
        {
            if (!CompareMD5(attributes, md5FromService))
                throw new AmazonSQSException(string.Format(CultureInfo.InvariantCulture, "Attribute MD5 hash mismatch for message id {0}", messageId));
        }

        /// <summary>
        /// Validate the MD5
        /// </summary>
        /// <param name="message"></param>
        public static void ValidateMD5(Message message)
        {
            ValidateMD5(message.Body, message.MessageId, message.MD5OfBody);
            if (message.MessageAttributes != null && message.MessageAttributes.Count > 0 && !string.IsNullOrEmpty(message.MD5OfMessageAttributes))
                ValidateMD5(message.MessageAttributes, message.MessageId, message.MD5OfMessageAttributes);
        }

        /// <summary>
        /// Validate the Message
        /// </summary>
        /// <param name="response"></param>
        public static void ValidateReceiveMessage(ReceiveMessageResponse response)
        {
            if (response != null && response.Messages != null && response.Messages.Count > 0)
            {
                foreach (Message message in response.Messages)
                {
                    ValidateMD5(message);
                }
            }
        }

        /// <summary>
        /// Validate the Message
        /// </summary>
        /// <param name="request"></param>
        /// <param name="response"></param>
        public static void ValidateSendMessage(SendMessageRequest request, SendMessageResponse response)
        {
            if (request != null && response != null && request.MessageBody != null &&
                !string.IsNullOrEmpty(request.MessageBody) &&
                !string.IsNullOrEmpty(response.MD5OfMessageBody))
            {
                ValidateMD5(request.MessageBody, response.MD5OfMessageBody);
            }

            if (request != null && response != null &&
                request.MessageAttributes != null && request.MessageAttributes.Count > 0 &&
                !string.IsNullOrEmpty(response.MD5OfMessageAttributes))
            {
                ValidateMD5(request.MessageAttributes, response.MD5OfMessageAttributes);
            }

        }

        /// <summary>
        /// Validate the Message
        /// </summary>
        /// <param name="request"></param>
        /// <param name="response"></param>
        public static void ValidateSendMessageBatch(SendMessageBatchRequest request, SendMessageBatchResponse response)
        {
            if (response != null && response.Successful != null && response.Successful.Count > 0)
            {
                var requestEntries = request.Entries;
                Dictionary<string, SendMessageBatchRequestEntry> requestMessages = requestEntries.Count > 16
                    ? requestEntries.ToDictionary(entry => entry.Id, StringComparer.Ordinal)
                    : null;

                List<SendMessageBatchResultEntry> resultEntries = response.Successful;
                for (int i = 0; i < resultEntries.Count; i++)
                {
                    var entry = resultEntries[i];
                    SendMessageBatchRequestEntry message;
                    if (requestMessages != null)
                    {
                        message = requestMessages[entry.Id];
                    }
                    else
                    {
                        message = FindBatchEntry(requestEntries, entry.Id, i);
                    }

                    string id = entry.MessageId;

                    var body = message.MessageBody;
                    var bodyMd5 = entry.MD5OfMessageBody;
                    ValidateMD5(body, id, bodyMd5);

                    var attributes = message.MessageAttributes;
                    var attributesMd5 = entry.MD5OfMessageAttributes;
                    if (attributes != null && attributes.Count > 0 && !string.IsNullOrEmpty(attributesMd5))
                        ValidateMD5(attributes, id, attributesMd5);
                }
            }
        }

        private static SendMessageBatchRequestEntry FindBatchEntry(List<SendMessageBatchRequestEntry> entries, string id, int hintIndex)
        {
            if (hintIndex < entries.Count && string.Equals(entries[hintIndex].Id, id, StringComparison.Ordinal))
            {
                return entries[hintIndex];
            }

            for (int i = 0; i < entries.Count; i++)
            {
                if (string.Equals(entries[i].Id, id, StringComparison.Ordinal))
                {
                    return entries[i];
                }
            }

            throw new KeyNotFoundException($"The given key '{id}' was not present in the dictionary.");
        }
    }
}
