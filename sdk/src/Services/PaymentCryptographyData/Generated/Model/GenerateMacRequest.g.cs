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

/*
 * Do not modify this file. This file is generated from the smithy.json service model.
 */
using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

#pragma warning disable CS0612,CS0618,CS1570

namespace Amazon.PaymentCryptographyData.Model
{
    /// <summary>
    /// Container for the parameters to the GenerateMac operation. Generates a Message Authentication
    /// Code (MAC) cryptogram within Amazon Web Services Payment Cryptography. <para> You
    /// can use this operation to authenticate card-related data by using known data values
    /// to generate MAC for data validation between the sending and receiving parties. This
    /// operation uses message data, a secret encryption key and MAC algorithm to generate
    /// a unique MAC value for transmission. The receiving party of the MAC must use the same
    /// message data, secret encryption key and MAC algorithm to reproduce another MAC value
    /// for comparision. </para> <para> You can use this operation to generate a DUPKT, CMAC,
    /// HMAC or EMV MAC by setting generation attributes and algorithm to the associated values.
    /// The MAC generation encryption key must have valid values for <c>KeyUsage</c> such
    /// as <c>TR31_M7_HMAC_KEY</c> for HMAC generation, and the key must have <c>KeyModesOfUse</c>
    /// set to <c>Generate</c>. </para> <para> To generate a MAC using DK (ZKA) session key
    /// derivation, you must already have a DK (ZKA) key in your account with <c>KeyUsage</c>
    /// set to <c>TR31_11_ZKA_MASTER_KEY</c>, <c>KeyAlgorithm</c> set to <c>TDES_2KEY</c>,
    /// and <c>KeyModesOfUse</c> set to <c>DeriveKey</c>. </para> <para> For information about
    /// valid keys for this operation, see <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/keys-validattributes.html">Understanding
    /// key attributes</a> and <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/crypto-ops-validkeys-ops.html">Key
    /// types for specific data operations</a> in the <i>Amazon Web Services Payment Cryptography
    /// User Guide</i>. </para> <para> <b>Cross-account use</b>: This operation supports cross-account
    /// use when the key has a resource-based policy that grants access. For more information,
    /// see <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/security_iam_resource-based-policies.html">Resource-based
    /// policies</a>. </para> <para> <b>Related operations:</b> </para> <ul> <li> <para> <a>VerifyMac</a>
    /// </para> </li> </ul>
    /// </summary>
    public partial class GenerateMacRequest : AmazonPaymentCryptographyDataRequest
    {
        /// <summary>
        /// Gets and sets the property GenerationAttributes. 
        /// <para>
        /// The attributes and data values to use for MAC generation within Amazon Web Services
        /// Payment Cryptography.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public MacAttributes GenerationAttributes { get; set; }

        /// <summary>
        /// Checks to see if the GenerationAttributes property is set.
        /// </summary>
        internal bool IsSetGenerationAttributes() => this.GenerationAttributes != null;

        /// <summary>
        /// Gets and sets the property KeyIdentifier. 
        /// <para>
        /// The <c>keyARN</c> of the MAC generation encryption key.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 7, Max = 322)]
        public string KeyIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the KeyIdentifier property is set.
        /// </summary>
        internal bool IsSetKeyIdentifier() => this.KeyIdentifier != null;

        /// <summary>
        /// Gets and sets the property MacLength. 
        /// <para>
        /// The length of a MAC under generation. The unit and valid values depend on the MAC
        /// algorithm:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ISO9797_ALGORITHM1</c>, <c>ISO9797_ALGORITHM3</c>, and <c>CMAC</c> with a TDES
        /// key: 8 or 16 hexadecimal characters.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CMAC</c> with an AES key: 8, 16, or 32 hexadecimal characters.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AS2805_4_1</c>: 8 hexadecimal characters.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DukptCmac</c>, <c>DukptIso9797Algorithm1</c>, and <c>DukptIso9797Algorithm3</c>:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// TDES working key: 8 or 16 hexadecimal characters.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// AES working key: 8, 16, or 32 hexadecimal characters.
        /// </para>
        ///  </li> </ul> </li> <li> 
        /// <para>
        ///  <c>EmvMac</c>: 4 or 8 bytes.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ZkaGenerate</c>: 8 or 16 hexadecimal characters.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// HMAC: this value is currently ignored. The MAC is always the full output of the hash
        /// algorithm: 56, 64, 96, or 128 hexadecimal characters for SHA-224, SHA-256, SHA-384,
        /// or SHA-512.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Min = 4, Max = 32)]
        public int? MacLength { get; set; }

        /// <summary>
        /// Checks to see if the MacLength property is set.
        /// </summary>
        internal bool IsSetMacLength() => this.MacLength.HasValue;

        /// <summary>
        /// Gets and sets the property MessageData. 
        /// <para>
        /// The data for which a MAC is under generation. This value must be hexBinary.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 2, Max = 8192)]
        public string MessageData { get; set; }

        /// <summary>
        /// Checks to see if the MessageData property is set.
        /// </summary>
        internal bool IsSetMessageData() => this.MessageData != null;
    }
}
