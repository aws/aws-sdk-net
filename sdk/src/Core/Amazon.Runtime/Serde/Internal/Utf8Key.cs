using System;
using System.Buffers.Binary;

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// A UTF-8 name folded into one ulong so names compare as integers: bytes 0-6 of the name in the low seven bytes,
    /// the length in the top byte. A name of up to <see cref="ExactLength"/> bytes fits whole, so equal keys mean
    /// equal names; a longer name only matches on its prefix and length and needs a text comparison.
    /// </summary>
    public static class Utf8Key
    {
        public const int ExactLength = 7;

        public static ulong Of(ReadOnlySpan<byte> utf8)
        {
            ulong key;
            if (utf8.Length >= 8)
            {
                // Read 8 bytes at once and drop the eighth; the length goes there.
                key = BinaryPrimitives.ReadUInt64LittleEndian(utf8) & 0x00FF_FFFF_FFFF_FFFF;
            }
            else
            {
                // Too short for one read: place each byte, as little-endian would.
                key = 0;
                for (int i = 0; i < utf8.Length; i++)
                {
                    key |= (ulong)utf8[i] << (8 * i);
                }
            }
            return key | (ulong)Math.Min(utf8.Length, 255) << 56;
        }
    }
}
