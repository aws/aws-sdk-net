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
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Amazon.Runtime.Serde.Internal;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// <see cref="Utf8Key"/> packs the first seven bytes of a name and its length into one number. Equal keys mean equal names
    /// only up to seven bytes; a longer name matches on its prefix and length, and the reader confirms it with a text compare.
    /// </summary>
    [TestClass]
    public class Utf8KeyTests
    {
        private static ulong Key(string name) => Utf8Key.Of(Encoding.UTF8.GetBytes(name));

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ANameOfUpToSevenBytesIsItsBytesInTheLowBytesAndItsLengthInTheTopByte()
        {
            Assert.AreEqual(0UL, Key(""));
            Assert.AreEqual(0x02UL << 56 | 0x6261UL, Key("ab"));
            Assert.AreEqual(0x07UL << 56 | 0x67666564636261UL, Key("abcdefg"));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ShortNamesThatDifferInContentOrLengthHaveDifferentKeys()
        {
            Assert.AreNotEqual(Key("abc"), Key("abd"));
            Assert.AreNotEqual(Key("a"), Key("aa"));
            Assert.AreNotEqual(Key("Name"), Key("name"));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ALongerNameKeepsOnlyItsFirstSevenBytesAndItsLength()
        {
            // The same seven-byte prefix and length: the keys collide, which is why the reader compares the text too.
            Assert.AreEqual(Key("abcdefgh"), Key("abcdefgz"));
            Assert.AreNotEqual(Key("abcdefgh"), Key("abcdefghi"));
            Assert.AreNotEqual(Key("abcdefgh"), Key("zbcdefgh"));
            Assert.AreEqual(0x08UL << 56 | 0x67666564636261UL, Key("abcdefgh"));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TheLengthStopsAt255()
        {
            Assert.AreEqual(Key(new string('a', 256)), Key(new string('a', 300)));
            Assert.AreEqual(255UL, Key(new string('a', 300)) >> 56);
        }
    }
}
