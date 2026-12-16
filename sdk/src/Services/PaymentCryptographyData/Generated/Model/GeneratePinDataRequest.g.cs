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
    /// Container for the parameters to the GeneratePinData operation. Generates pin-related
    /// data such as PIN, PIN Verification Value (PVV), PIN Block, and PIN Offset during new
    /// card issuance or reissuance. For more information, see <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/generate-pin-data.html">Generate
    /// PIN data</a> in the <i>Amazon Web Services Payment Cryptography User Guide</i>. <para>
    /// PIN data is never transmitted in clear to or from Amazon Web Services Payment Cryptography.
    /// This operation generates PIN, PVV, or PIN Offset and then encrypts it using Pin Encryption
    /// Key (PEK) to create an <c>EncryptedPinBlock</c> for transmission from Amazon Web Services
    /// Payment Cryptography. This operation uses a separate Pin Verification Key (PVK) for
    /// VISA PVV generation. </para> <para> Using ECDH key exchange, you can receive cardholder
    /// selectable PINs into Amazon Web Services Payment Cryptography. The ECDH derived key
    /// protects the incoming PIN block. You can also use it for reveal PIN, wherein the generated
    /// PIN block is protected by the ECDH derived key before transmission from Amazon Web
    /// Services Payment Cryptography. For more information on establishing ECDH derived keys,
    /// see the <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/create-keys.html">Generating
    /// keys</a> in the <i>Amazon Web Services Payment Cryptography User Guide</i>. </para>
    /// <para> For information about valid keys for this operation, see <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/keys-validattributes.html">Understanding
    /// key attributes</a> and <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/crypto-ops-validkeys-ops.html">Key
    /// types for specific data operations</a> in the <i>Amazon Web Services Payment Cryptography
    /// User Guide</i>. </para> <para> <b>Cross-account use</b>: This operation supports cross-account
    /// use when the key has a resource-based policy that grants access. For more information,
    /// see <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/security_iam_resource-based-policies.html">Resource-based
    /// policies</a>. </para> <para> <b>Related operations:</b> </para> <ul> <li> <para> <a>GenerateCardValidationData</a>
    /// </para> </li> <li> <para> <a>TranslatePinData</a> </para> </li> <li> <para> <a>VerifyPinData</a>
    /// </para> </li> </ul>
    /// </summary>
    public partial class GeneratePinDataRequest : AmazonPaymentCryptographyDataRequest
    {
        /// <summary>
        /// Gets and sets the property EncryptionKeyIdentifier. 
        /// <para>
        /// The <c>keyARN</c> of the PEK that Amazon Web Services Payment Cryptography uses to
        /// encrypt the PIN Block. For ECDH, it is the <c>keyARN</c> of the asymmetric ECC key.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 7, Max = 322)]
        public string EncryptionKeyIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionKeyIdentifier property is set.
        /// </summary>
        internal bool IsSetEncryptionKeyIdentifier() => this.EncryptionKeyIdentifier != null;

        /// <summary>
        /// Gets and sets the property EncryptionWrappedKey.
        /// </summary>
        public WrappedKey EncryptionWrappedKey { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionWrappedKey property is set.
        /// </summary>
        internal bool IsSetEncryptionWrappedKey() => this.EncryptionWrappedKey != null;

        /// <summary>
        /// Gets and sets the property GenerationAttributes. 
        /// <para>
        /// The attributes and values to use for PIN, PVV, or PIN Offset generation.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PinGenerationAttributes GenerationAttributes { get; set; }

        /// <summary>
        /// Checks to see if the GenerationAttributes property is set.
        /// </summary>
        internal bool IsSetGenerationAttributes() => this.GenerationAttributes != null;

        /// <summary>
        /// Gets and sets the property GenerationKeyIdentifier. 
        /// <para>
        /// The <c>keyARN</c> of the PEK that Amazon Web Services Payment Cryptography uses for
        /// pin data generation.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 7, Max = 322)]
        public string GenerationKeyIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the GenerationKeyIdentifier property is set.
        /// </summary>
        internal bool IsSetGenerationKeyIdentifier() => this.GenerationKeyIdentifier != null;

        /// <summary>
        /// Gets and sets the property PinBlockFormat. 
        /// <para>
        /// The PIN encoding format for pin data generation as specified in ISO 9564. Amazon Web
        /// Services Payment Cryptography supports <c>ISO_Format_0</c>, <c>ISO_Format_3</c> and
        /// <c>ISO_Format_4</c>.
        /// </para>
        ///  
        /// <para>
        /// The <c>ISO_Format_0</c> PIN block format is equivalent to the ANSI X9.8, VISA-1, and
        /// ECI-1 PIN block formats. It is similar to a VISA-4 PIN block format. It supports a
        /// PIN from 4 to 12 digits in length.
        /// </para>
        ///  
        /// <para>
        /// The <c>ISO_Format_3</c> PIN block format is the same as <c>ISO_Format_0</c> except
        /// that the fill digits are random values from 10 to 15.
        /// </para>
        ///  
        /// <para>
        /// The <c>ISO_Format_4</c> PIN block format is the only one supporting AES encryption.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PinBlockFormatForPinData PinBlockFormat { get; set; }

        /// <summary>
        /// Checks to see if the PinBlockFormat property is set.
        /// </summary>
        internal bool IsSetPinBlockFormat() => this.PinBlockFormat != null;

        /// <summary>
        /// Gets and sets the property PinDataLength. 
        /// <para>
        /// The length of PIN under generation.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 4, Max = 12)]
        public int? PinDataLength { get; set; }

        /// <summary>
        /// Checks to see if the PinDataLength property is set.
        /// </summary>
        internal bool IsSetPinDataLength() => this.PinDataLength.HasValue;

        /// <summary>
        /// Gets and sets the property PrimaryAccountNumber. 
        /// <para>
        /// The Primary Account Number (PAN), a unique identifier for a payment credit or debit
        /// card that associates the card with a specific account holder.
        /// </para>
        ///  
        /// <para>
        /// For the PAN field of <c>ISO_FORMAT_0</c> and <c>ISO_FORMAT_3</c> PIN blocks, Amazon
        /// Web Services Payment Cryptography assumes that a PAN of exactly 12 digits does not
        /// include a check digit, and uses all 12 digits. <c>ISO_FORMAT_4</c> PIN blocks use
        /// the full PAN.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 12, Max = 19)]
        public string PrimaryAccountNumber { get; set; }

        /// <summary>
        /// Checks to see if the PrimaryAccountNumber property is set.
        /// </summary>
        internal bool IsSetPrimaryAccountNumber() => this.PrimaryAccountNumber != null;
    }
}
