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


using System.IO;
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Codecs;

namespace AWSSDK_DotNet.UnitTests.TestTools
{
    /// <summary>Byte-array forms of <see cref="Codec.Serialize"/> and <see cref="Codec.Deserialize{T}"/> for the tests.</summary>
    public static class CodecTestExtensions
    {
        public static byte[] ToBytes(this Codec codec, ISerializableStruct shape)
        {
            using (var stream = new MemoryStream())
            {
                codec.Serialize(shape, stream);
                return stream.ToArray();
            }
        }

        public static T FromBytes<T>(this Codec codec, byte[] data) where T : class, ISerializableStruct, new()
        {
            using (var stream = new MemoryStream(data))
            {
                return codec.Deserialize<T>(stream);
            }
        }
    }
}
