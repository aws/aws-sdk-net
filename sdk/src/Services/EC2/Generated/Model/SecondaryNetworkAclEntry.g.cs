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

namespace Amazon.EC2.Model
{
    /// <summary>
    /// Describes an entry in a secondary network ACL.
    /// </summary>
    public partial class SecondaryNetworkAclEntry
    {
        /// <summary>
        /// Gets and sets the property Action. 
        /// <para>
        /// The action to take on traffic that matches the entry.
        /// </para>
        /// </summary>
        public SecondaryNetworkAclEntryAction Action { get; set; }

        /// <summary>
        /// Checks to see if the Action property is set.
        /// </summary>
        internal bool IsSetAction() => this.Action != null;

        /// <summary>
        /// Gets and sets the property Direction. 
        /// <para>
        /// The direction of traffic that the entry applies to.
        /// </para>
        /// </summary>
        public SecondaryNetworkAclEntryDirection Direction { get; set; }

        /// <summary>
        /// Checks to see if the Direction property is set.
        /// </summary>
        internal bool IsSetDirection() => this.Direction != null;

        /// <summary>
        /// Gets and sets the property IcmpTypeCode. 
        /// <para>
        /// The ICMP type and code that the entry applies to. Returned only for entries that specify
        /// the ICMP (protocol 1) or ICMPv6 (protocol 58) protocol.
        /// </para>
        /// </summary>
        public SecondaryNetworkAclEntryIcmpTypeCode IcmpTypeCode { get; set; }

        /// <summary>
        /// Checks to see if the IcmpTypeCode property is set.
        /// </summary>
        internal bool IsSetIcmpTypeCode() => this.IcmpTypeCode != null;

        /// <summary>
        /// Gets and sets the property Ipv4CidrBlock. 
        /// <para>
        /// The IPv4 CIDR block that the entry matches.
        /// </para>
        /// </summary>
        public string Ipv4CidrBlock { get; set; }

        /// <summary>
        /// Checks to see if the Ipv4CidrBlock property is set.
        /// </summary>
        internal bool IsSetIpv4CidrBlock() => this.Ipv4CidrBlock != null;

        /// <summary>
        /// Gets and sets the property Ipv6CidrBlock. 
        /// <para>
        /// The IPv6 CIDR block that the entry matches.
        /// </para>
        /// </summary>
        public string Ipv6CidrBlock { get; set; }

        /// <summary>
        /// Checks to see if the Ipv6CidrBlock property is set.
        /// </summary>
        internal bool IsSetIpv6CidrBlock() => this.Ipv6CidrBlock != null;

        /// <summary>
        /// Gets and sets the property OwnerId. 
        /// <para>
        /// The ID of the Amazon Web Services account that owns the secondary network ACL.
        /// </para>
        /// </summary>
        public string OwnerId { get; set; }

        /// <summary>
        /// Checks to see if the OwnerId property is set.
        /// </summary>
        internal bool IsSetOwnerId() => this.OwnerId != null;

        /// <summary>
        /// Gets and sets the property PortRange. 
        /// <para>
        /// The range of ports that the entry applies to. For a protocol other than TCP (protocol
        /// 6) or UDP (protocol 17), <c>from</c> and <c>to</c> are both <c>-1</c>.
        /// </para>
        /// </summary>
        public SecondaryNetworkAclEntryPortRange PortRange { get; set; }

        /// <summary>
        /// Checks to see if the PortRange property is set.
        /// </summary>
        internal bool IsSetPortRange() => this.PortRange != null;

        /// <summary>
        /// Gets and sets the property Protocol. 
        /// <para>
        /// The protocol number that the entry applies to.
        /// </para>
        /// </summary>
        public int? Protocol { get; set; }

        /// <summary>
        /// Checks to see if the Protocol property is set.
        /// </summary>
        internal bool IsSetProtocol() => this.Protocol.HasValue;

        /// <summary>
        /// Gets and sets the property RuleNumber. 
        /// <para>
        /// The rule number of the entry. Entries are evaluated in order, starting with the lowest
        /// rule number.
        /// </para>
        /// </summary>
        public int? RuleNumber { get; set; }

        /// <summary>
        /// Checks to see if the RuleNumber property is set.
        /// </summary>
        internal bool IsSetRuleNumber() => this.RuleNumber.HasValue;

        /// <summary>
        /// Gets and sets the property SecondaryNetworkAclId. 
        /// <para>
        /// The ID of the secondary network ACL.
        /// </para>
        /// </summary>
        public string SecondaryNetworkAclId { get; set; }

        /// <summary>
        /// Checks to see if the SecondaryNetworkAclId property is set.
        /// </summary>
        internal bool IsSetSecondaryNetworkAclId() => this.SecondaryNetworkAclId != null;
    }
}
