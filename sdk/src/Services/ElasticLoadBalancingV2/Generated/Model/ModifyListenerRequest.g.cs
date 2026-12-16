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

namespace Amazon.ElasticLoadBalancingV2.Model
{
    /// <summary>
    /// Container for the parameters to the ModifyListener operation. Replaces the specified
    /// properties of the specified listener. Any properties that you do not specify remain
    /// unchanged. <para> Changing the protocol from HTTPS to HTTP, or from TLS to TCP, removes
    /// the security policy and default certificate properties. If you change the protocol
    /// from HTTP to HTTPS, or from TCP to TLS, you must add the security policy and default
    /// certificate properties. </para> <para> To add an item to a list, remove an item from
    /// a list, or update an item in a list, you must provide the entire list. For example,
    /// to add an action, specify a list with the current actions plus the new action. </para>
    /// </summary>
    public partial class ModifyListenerRequest : AmazonElasticLoadBalancingV2Request
    {
        /// <summary>
        /// Gets and sets the property AlpnPolicy. 
        /// <para>
        /// [TLS listeners] The name of the Application-Layer Protocol Negotiation (ALPN) policy.
        /// You can specify one policy name. The following are the possible values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>HTTP1Only</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>HTTP2Only</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>HTTP2Optional</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>HTTP2Preferred</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>None</c> 
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/elasticloadbalancing/latest/network/load-balancer-listeners.html#alpn-policies">ALPN
        /// policies</a> in the <i>Network Load Balancers Guide</i>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> AlpnPolicy { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AlpnPolicy property is set.
        /// </summary>
        internal bool IsSetAlpnPolicy() => this.AlpnPolicy != null && (this.AlpnPolicy.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Certificates. 
        /// <para>
        /// [HTTPS and TLS listeners] The default certificate for the listener. You must provide
        /// exactly one certificate. Set <c>CertificateArn</c> to the certificate ARN but do not
        /// set <c>IsDefault</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Certificate> Certificates { get; set; } = AWSConfigs.InitializeCollections ? new List<Certificate>() : null;

        /// <summary>
        /// Checks to see if the Certificates property is set.
        /// </summary>
        internal bool IsSetCertificates() => this.Certificates != null && (this.Certificates.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DefaultActions. 
        /// <para>
        /// The actions for the default rule.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Action> DefaultActions { get; set; } = AWSConfigs.InitializeCollections ? new List<Action>() : null;

        /// <summary>
        /// Checks to see if the DefaultActions property is set.
        /// </summary>
        internal bool IsSetDefaultActions() => this.DefaultActions != null && (this.DefaultActions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ListenerArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the listener.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string ListenerArn { get; set; }

        /// <summary>
        /// Checks to see if the ListenerArn property is set.
        /// </summary>
        internal bool IsSetListenerArn() => this.ListenerArn != null;

        /// <summary>
        /// Gets and sets the property MutualAuthentication. 
        /// <para>
        /// [HTTPS and TLS listeners] The mutual authentication configuration information.
        /// </para>
        /// </summary>
        public MutualAuthenticationAttributes MutualAuthentication { get; set; }

        /// <summary>
        /// Checks to see if the MutualAuthentication property is set.
        /// </summary>
        internal bool IsSetMutualAuthentication() => this.MutualAuthentication != null;

        /// <summary>
        /// Gets and sets the property Port. 
        /// <para>
        /// The port for connections from clients to the load balancer. You can't specify a port
        /// for a Gateway Load Balancer.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 65535)]
        public int? Port { get; set; }

        /// <summary>
        /// Checks to see if the Port property is set.
        /// </summary>
        internal bool IsSetPort() => this.Port.HasValue;

        /// <summary>
        /// Gets and sets the property Protocol. 
        /// <para>
        /// The protocol for connections from clients to the load balancer. Application Load Balancers
        /// support the HTTP and HTTPS protocols. Network Load Balancers support the TCP, TLS,
        /// UDP, TCP_UDP, QUIC, and TCP_QUIC protocols. You can’t change the protocol to UDP,
        /// TCP_UDP, QUIC, or TCP_QUIC if dual-stack mode is enabled. You can't specify a protocol
        /// for a Gateway Load Balancer.
        /// </para>
        /// </summary>
        public ProtocolEnum Protocol { get; set; }

        /// <summary>
        /// Checks to see if the Protocol property is set.
        /// </summary>
        internal bool IsSetProtocol() => this.Protocol != null;

        /// <summary>
        /// Gets and sets the property SslPolicy. 
        /// <para>
        /// [HTTPS and TLS listeners] The security policy that defines which protocols and ciphers
        /// are supported.
        /// </para>
        ///  
        /// <para>
        /// We recommend <c>ELBSecurityPolicy-TLS13-1-2-Res-PQ-2025-09</c>, which supports TLS
        /// 1.3 and TLS 1.2 and offers hybrid post-quantum key exchange. For more information
        /// about post-quantum cryptography, see <a href="http://aws.amazon.com/security/post-quantum-cryptography/migrating-to-post-quantum-cryptography/">Migrating
        /// to quantum-resistant cryptography</a> on the Amazon Web Services website.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// If you need a FIPS security policy, we recommend <c>ELBSecurityPolicy-TLS13-1-2-Res-FIPS-PQ-2025-09</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// [Application Load Balancers] If you need a CNSA 2.0 security policy, we recommend
        /// <c>ELBSecurityPolicy-TLS13-1-2-CNSA2-INTEROP2-FIPS-PQ-2026-07</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/elasticloadbalancing/latest/application/describe-ssl-policies.html">Security
        /// policies</a> in the <i>Application Load Balancers Guide</i> or <a href="https://docs.aws.amazon.com/elasticloadbalancing/latest/network/describe-ssl-policies.html">Security
        /// policies</a> in the <i>Network Load Balancers Guide</i>.
        /// </para>
        /// </summary>
        public string SslPolicy { get; set; }

        /// <summary>
        /// Checks to see if the SslPolicy property is set.
        /// </summary>
        internal bool IsSetSslPolicy() => this.SslPolicy != null;
    }
}
