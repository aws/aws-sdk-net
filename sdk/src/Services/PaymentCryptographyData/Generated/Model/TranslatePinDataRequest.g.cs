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
    /// Container for the parameters to the TranslatePinData operation. Translates encrypted
    /// PIN block from and to ISO 9564 formats 0,1,3,4. For more information, see <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/translate-pin-data.html">Translate
    /// PIN data</a> in the <i>Amazon Web Services Payment Cryptography User Guide</i>. <para>
    /// PIN block translation involves changing a PIN block from one encryption key to another
    /// and optionally change its format. PIN block translation occurs entirely within the
    /// HSM boundary and PIN data never enters or leaves Amazon Web Services Payment Cryptography
    /// in clear text. The encryption key transformation can be from PEK (Pin Encryption Key)
    /// to BDK (Base Derivation Key) for DUKPT or from BDK for DUKPT to PEK. </para> <para>
    /// Amazon Web Services Payment Cryptography also supports use of dynamic keys, ECDH (Elliptic
    /// Curve Diffie-Hellman) based key exchange, and DK (ZKA) PAC session key derivation
    /// for this operation. </para> <para> Dynamic keys allow you to pass a PEK as a TR-31
    /// WrappedKeyBlock. They can be used when key material is frequently rotated, such as
    /// during every card transaction, and there is need to avoid importing short-lived keys
    /// into Amazon Web Services Payment Cryptography. To translate PIN block using dynamic
    /// keys, the <c>keyARN</c> is the Key Encryption Key (KEK) of the TR-31 wrapped PEK.
    /// The incoming wrapped key shall have a key purpose of P0 with a mode of use of B or
    /// D. For more information, see <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/use-cases-acquirers-dynamickeys.html">Using
    /// Dynamic Keys</a> in the <i>Amazon Web Services Payment Cryptography User Guide</i>.
    /// </para> <para> Using ECDH key exchange, you can receive cardholder selectable PINs
    /// into Amazon Web Services Payment Cryptography. The ECDH derived key protects the incoming
    /// PIN block, which is translated to a PEK encrypted PIN block for use within the service.
    /// You can also use ECDH for reveal PIN, wherein the service translates the PIN block
    /// from PEK to a ECDH derived encryption key. For more information on establishing ECDH
    /// derived keys, see the <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/create-keys.html">Creating
    /// keys</a> in the <i>Amazon Web Services Payment Cryptography User Guide</i>. </para>
    /// <para> To translate a PIN block using DK (ZKA), you must already have a DK (ZKA) key
    /// in your account with <c>KeyUsage</c> set to <c>TR31_11_ZKA_MASTER_KEY</c>, <c>KeyAlgorithm</c>
    /// set to <c>TDES_2KEY</c>, and <c>KeyModesOfUse</c> set to <c>DeriveKey</c>. Only one
    /// side of the translation can use a DK (ZKA) key, and the PIN block on that side must
    /// use ISO 9564 format 0. You can't use a DK (ZKA) key in a translation that specifies
    /// <c>IncomingAs2805Attributes</c>. </para> <para> The allowed combinations of PIN block
    /// format translations are guided by PCI. It is important to note that not all encrypted
    /// PIN block formats (example, format 1) require PAN (Primary Account Number) as input.
    /// And as such, PIN block format that requires PAN (example, formats 0,3,4) cannot be
    /// translated to a format (format 1) that does not require a PAN for generation. </para>
    /// <para> For information about valid keys for this operation, see <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/keys-validattributes.html">Understanding
    /// key attributes</a> and <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/crypto-ops-validkeys-ops.html">Key
    /// types for specific data operations</a> in the <i>Amazon Web Services Payment Cryptography
    /// User Guide</i>. </para> <note> <para> Amazon Web Services Payment Cryptography currently
    /// supports ISO PIN block 4 translation for PIN block built using legacy PAN length.
    /// That is, PAN is the right most 12 digits excluding the check digits. </para> </note>
    /// <para> <b>Cross-account use</b>: This operation supports cross-account use when the
    /// key has a resource-based policy that grants access. For more information, see <a href="https://docs.aws.amazon.com/payment-cryptography/latest/userguide/security_iam_resource-based-policies.html">Resource-based
    /// policies</a>. </para> <para> <b>Related operations:</b> </para> <ul> <li> <para> <a>GeneratePinData</a>
    /// </para> </li> <li> <para> <a>VerifyPinData</a> </para> </li> </ul>
    /// </summary>
    public partial class TranslatePinDataRequest : AmazonPaymentCryptographyDataRequest
    {
        /// <summary>
        /// Gets and sets the property EncryptedPinBlock. 
        /// <para>
        /// The encrypted PIN block data that Amazon Web Services Payment Cryptography translates.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 16, Max = 32)]
        public string EncryptedPinBlock { get; set; }

        /// <summary>
        /// Checks to see if the EncryptedPinBlock property is set.
        /// </summary>
        internal bool IsSetEncryptedPinBlock() => this.EncryptedPinBlock != null;

        /// <summary>
        /// Gets and sets the property IncomingAs2805Attributes. 
        /// <para>
        /// The attributes and values to use for incoming AS2805 encryption key for PIN block
        /// translation.
        /// </para>
        /// </summary>
        public As2805PekDerivationAttributes IncomingAs2805Attributes { get; set; }

        /// <summary>
        /// Checks to see if the IncomingAs2805Attributes property is set.
        /// </summary>
        internal bool IsSetIncomingAs2805Attributes() => this.IncomingAs2805Attributes != null;

        /// <summary>
        /// Gets and sets the property IncomingDukptAttributes. 
        /// <para>
        /// The attributes and values to use for incoming DUKPT encryption key for PIN block translation.
        /// </para>
        /// </summary>
        public DukptDerivationAttributes IncomingDukptAttributes { get; set; }

        /// <summary>
        /// Checks to see if the IncomingDukptAttributes property is set.
        /// </summary>
        internal bool IsSetIncomingDukptAttributes() => this.IncomingDukptAttributes != null;

        /// <summary>
        /// Gets and sets the property IncomingKeyIdentifier. 
        /// <para>
        /// The <c>keyARN</c> of the encryption key under which incoming PIN block data is encrypted.
        /// This key type can be PEK, BDK, or DK (ZKA) key.
        /// </para>
        ///  
        /// <para>
        /// For dynamic keys, it is the <c>keyARN</c> of KEK of the TR-31 wrapped PEK. For ECDH,
        /// it is the <c>keyARN</c> of the asymmetric ECC key.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 7, Max = 322)]
        public string IncomingKeyIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the IncomingKeyIdentifier property is set.
        /// </summary>
        internal bool IsSetIncomingKeyIdentifier() => this.IncomingKeyIdentifier != null;

        /// <summary>
        /// Gets and sets the property IncomingTranslationAttributes. 
        /// <para>
        /// The format of the incoming PIN block data for translation within Amazon Web Services
        /// Payment Cryptography.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TranslationIsoFormats IncomingTranslationAttributes { get; set; }

        /// <summary>
        /// Checks to see if the IncomingTranslationAttributes property is set.
        /// </summary>
        internal bool IsSetIncomingTranslationAttributes() => this.IncomingTranslationAttributes != null;

        /// <summary>
        /// Gets and sets the property IncomingWrappedKey. 
        /// <para>
        /// The WrappedKeyBlock containing the encryption key under which incoming PIN block data
        /// is encrypted.
        /// </para>
        /// </summary>
        public WrappedKey IncomingWrappedKey { get; set; }

        /// <summary>
        /// Checks to see if the IncomingWrappedKey property is set.
        /// </summary>
        internal bool IsSetIncomingWrappedKey() => this.IncomingWrappedKey != null;

        /// <summary>
        /// Gets and sets the property IncomingZkaAttributes. 
        /// <para>
        /// The attributes and values to use for incoming DK (ZKA) key for PIN block translation.
        /// These attributes are required when the incoming key is a DK (ZKA) key, and you can't
        /// use them with any other incoming key.
        /// </para>
        /// </summary>
        public IncomingZkaPekDerivationAttributes IncomingZkaAttributes { get; set; }

        /// <summary>
        /// Checks to see if the IncomingZkaAttributes property is set.
        /// </summary>
        internal bool IsSetIncomingZkaAttributes() => this.IncomingZkaAttributes != null;

        /// <summary>
        /// Gets and sets the property OutgoingDukptAttributes. 
        /// <para>
        /// The attributes and values to use for outgoing DUKPT encryption key after PIN block
        /// translation.
        /// </para>
        /// </summary>
        public DukptDerivationAttributes OutgoingDukptAttributes { get; set; }

        /// <summary>
        /// Checks to see if the OutgoingDukptAttributes property is set.
        /// </summary>
        internal bool IsSetOutgoingDukptAttributes() => this.OutgoingDukptAttributes != null;

        /// <summary>
        /// Gets and sets the property OutgoingKeyIdentifier. 
        /// <para>
        /// The <c>keyARN</c> of the encryption key for encrypting outgoing PIN block data. This
        /// key type can be PEK, BDK, or DK (ZKA) key.
        /// </para>
        ///  
        /// <para>
        /// For ECDH, it is the <c>keyARN</c> of the asymmetric ECC key.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 7, Max = 322)]
        public string OutgoingKeyIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the OutgoingKeyIdentifier property is set.
        /// </summary>
        internal bool IsSetOutgoingKeyIdentifier() => this.OutgoingKeyIdentifier != null;

        /// <summary>
        /// Gets and sets the property OutgoingTranslationAttributes. 
        /// <para>
        /// The format of the outgoing PIN block data after translation by Amazon Web Services
        /// Payment Cryptography.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TranslationIsoFormats OutgoingTranslationAttributes { get; set; }

        /// <summary>
        /// Checks to see if the OutgoingTranslationAttributes property is set.
        /// </summary>
        internal bool IsSetOutgoingTranslationAttributes() => this.OutgoingTranslationAttributes != null;

        /// <summary>
        /// Gets and sets the property OutgoingWrappedKey. 
        /// <para>
        /// The WrappedKeyBlock containing the encryption key for encrypting outgoing PIN block
        /// data.
        /// </para>
        /// </summary>
        public WrappedKey OutgoingWrappedKey { get; set; }

        /// <summary>
        /// Checks to see if the OutgoingWrappedKey property is set.
        /// </summary>
        internal bool IsSetOutgoingWrappedKey() => this.OutgoingWrappedKey != null;

        /// <summary>
        /// Gets and sets the property OutgoingZkaAttributes. 
        /// <para>
        /// The attributes and values to use for outgoing DK (ZKA) key after PIN block translation.
        /// These attributes are optional, and you can use them only when the outgoing key is
        /// a DK (ZKA) key.
        /// </para>
        /// </summary>
        public OutgoingZkaPekDerivationAttributes OutgoingZkaAttributes { get; set; }

        /// <summary>
        /// Checks to see if the OutgoingZkaAttributes property is set.
        /// </summary>
        internal bool IsSetOutgoingZkaAttributes() => this.OutgoingZkaAttributes != null;
    }
}
