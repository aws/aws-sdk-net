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
using Amazon.Runtime;

namespace Amazon.NetworkManager
{
    /// <summary>
    /// Constants used for properties of type AttachmentErrorCode.
    /// </summary>
    public class AttachmentErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant CREATION_FAILED for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode CREATION_FAILED = new AttachmentErrorCode("CREATION_FAILED");

        /// <summary>
        /// Constant DELETION_FAILED for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode DELETION_FAILED = new AttachmentErrorCode("DELETION_FAILED");

        /// <summary>
        /// Constant DIRECT_CONNECT_GATEWAY_EXISTING_ATTACHMENTS for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode DIRECT_CONNECT_GATEWAY_EXISTING_ATTACHMENTS = new AttachmentErrorCode("DIRECT_CONNECT_GATEWAY_EXISTING_ATTACHMENTS");

        /// <summary>
        /// Constant DIRECT_CONNECT_GATEWAY_NOT_FOUND for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode DIRECT_CONNECT_GATEWAY_NOT_FOUND = new AttachmentErrorCode("DIRECT_CONNECT_GATEWAY_NOT_FOUND");

        /// <summary>
        /// Constant DIRECT_CONNECT_GATEWAY_NO_PRIVATE_VIF for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode DIRECT_CONNECT_GATEWAY_NO_PRIVATE_VIF = new AttachmentErrorCode("DIRECT_CONNECT_GATEWAY_NO_PRIVATE_VIF");

        /// <summary>
        /// Constant DIRECT_CONNECT_GATEWAY_TOPOLOGY_RESTRICTIONS for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode DIRECT_CONNECT_GATEWAY_TOPOLOGY_RESTRICTIONS = new AttachmentErrorCode("DIRECT_CONNECT_GATEWAY_TOPOLOGY_RESTRICTIONS");

        /// <summary>
        /// Constant MAXIMUM_NO_ENCAP_LIMIT_EXCEEDED for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode MAXIMUM_NO_ENCAP_LIMIT_EXCEEDED = new AttachmentErrorCode("MAXIMUM_NO_ENCAP_LIMIT_EXCEEDED");

        /// <summary>
        /// Constant SECURITY_GROUP_REFERENCING_UNSUPPORTED_AVAILABILITY_ZONE for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode SECURITY_GROUP_REFERENCING_UNSUPPORTED_AVAILABILITY_ZONE = new AttachmentErrorCode("SECURITY_GROUP_REFERENCING_UNSUPPORTED_AVAILABILITY_ZONE");

        /// <summary>
        /// Constant SUBNET_DUPLICATED_IN_AVAILABILITY_ZONE for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode SUBNET_DUPLICATED_IN_AVAILABILITY_ZONE = new AttachmentErrorCode("SUBNET_DUPLICATED_IN_AVAILABILITY_ZONE");

        /// <summary>
        /// Constant SUBNET_NOT_FOUND for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode SUBNET_NOT_FOUND = new AttachmentErrorCode("SUBNET_NOT_FOUND");

        /// <summary>
        /// Constant SUBNET_NO_FREE_ADDRESSES for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode SUBNET_NO_FREE_ADDRESSES = new AttachmentErrorCode("SUBNET_NO_FREE_ADDRESSES");

        /// <summary>
        /// Constant SUBNET_NO_IPV6_CIDRS for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode SUBNET_NO_IPV6_CIDRS = new AttachmentErrorCode("SUBNET_NO_IPV6_CIDRS");

        /// <summary>
        /// Constant SUBNET_UNSUPPORTED_AVAILABILITY_ZONE for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode SUBNET_UNSUPPORTED_AVAILABILITY_ZONE = new AttachmentErrorCode("SUBNET_UNSUPPORTED_AVAILABILITY_ZONE");

        /// <summary>
        /// Constant UPDATE_FAILED for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode UPDATE_FAILED = new AttachmentErrorCode("UPDATE_FAILED");

        /// <summary>
        /// Constant VPC_NOT_FOUND for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode VPC_NOT_FOUND = new AttachmentErrorCode("VPC_NOT_FOUND");

        /// <summary>
        /// Constant VPC_UNSUPPORTED_FEATURES for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode VPC_UNSUPPORTED_FEATURES = new AttachmentErrorCode("VPC_UNSUPPORTED_FEATURES");

        /// <summary>
        /// Constant VPN_CONNECTION_NOT_FOUND for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode VPN_CONNECTION_NOT_FOUND = new AttachmentErrorCode("VPN_CONNECTION_NOT_FOUND");

        /// <summary>
        /// Constant VPN_EXISTING_ASSOCIATIONS for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode VPN_EXISTING_ASSOCIATIONS = new AttachmentErrorCode("VPN_EXISTING_ASSOCIATIONS");

        /// <summary>
        /// Constant VPN_STATIC_ROUTES_NAT_UNSUPPORTED for AttachmentErrorCode
        /// </summary>
        public static readonly AttachmentErrorCode VPN_STATIC_ROUTES_NAT_UNSUPPORTED = new AttachmentErrorCode("VPN_STATIC_ROUTES_NAT_UNSUPPORTED");

        /// <summary>
        /// Constructs a custom AttachmentErrorCode for a value not among the defined constants.
        /// </summary>
        public AttachmentErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AttachmentErrorCode FindValue(string value)
        {
            return FindValue<AttachmentErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AttachmentErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AttachmentState.
    /// </summary>
    public class AttachmentState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for AttachmentState
        /// </summary>
        public static readonly AttachmentState AVAILABLE = new AttachmentState("AVAILABLE");

        /// <summary>
        /// Constant CREATING for AttachmentState
        /// </summary>
        public static readonly AttachmentState CREATING = new AttachmentState("CREATING");

        /// <summary>
        /// Constant DELETING for AttachmentState
        /// </summary>
        public static readonly AttachmentState DELETING = new AttachmentState("DELETING");

        /// <summary>
        /// Constant FAILED for AttachmentState
        /// </summary>
        public static readonly AttachmentState FAILED = new AttachmentState("FAILED");

        /// <summary>
        /// Constant PENDING_ATTACHMENT_ACCEPTANCE for AttachmentState
        /// </summary>
        public static readonly AttachmentState PENDING_ATTACHMENT_ACCEPTANCE = new AttachmentState("PENDING_ATTACHMENT_ACCEPTANCE");

        /// <summary>
        /// Constant PENDING_NETWORK_UPDATE for AttachmentState
        /// </summary>
        public static readonly AttachmentState PENDING_NETWORK_UPDATE = new AttachmentState("PENDING_NETWORK_UPDATE");

        /// <summary>
        /// Constant PENDING_TAG_ACCEPTANCE for AttachmentState
        /// </summary>
        public static readonly AttachmentState PENDING_TAG_ACCEPTANCE = new AttachmentState("PENDING_TAG_ACCEPTANCE");

        /// <summary>
        /// Constant REJECTED for AttachmentState
        /// </summary>
        public static readonly AttachmentState REJECTED = new AttachmentState("REJECTED");

        /// <summary>
        /// Constant UPDATING for AttachmentState
        /// </summary>
        public static readonly AttachmentState UPDATING = new AttachmentState("UPDATING");

        /// <summary>
        /// Constructs a custom AttachmentState for a value not among the defined constants.
        /// </summary>
        public AttachmentState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AttachmentState FindValue(string value)
        {
            return FindValue<AttachmentState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AttachmentState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AttachmentType.
    /// </summary>
    public class AttachmentType : ConstantClass
    {
        /// <summary>
        /// Constant CONNECT for AttachmentType
        /// </summary>
        public static readonly AttachmentType CONNECT = new AttachmentType("CONNECT");

        /// <summary>
        /// Constant DIRECT_CONNECT_GATEWAY for AttachmentType
        /// </summary>
        public static readonly AttachmentType DIRECT_CONNECT_GATEWAY = new AttachmentType("DIRECT_CONNECT_GATEWAY");

        /// <summary>
        /// Constant SITE_TO_SITE_VPN for AttachmentType
        /// </summary>
        public static readonly AttachmentType SITE_TO_SITE_VPN = new AttachmentType("SITE_TO_SITE_VPN");

        /// <summary>
        /// Constant TRANSIT_GATEWAY_ROUTE_TABLE for AttachmentType
        /// </summary>
        public static readonly AttachmentType TRANSIT_GATEWAY_ROUTE_TABLE = new AttachmentType("TRANSIT_GATEWAY_ROUTE_TABLE");

        /// <summary>
        /// Constant VPC for AttachmentType
        /// </summary>
        public static readonly AttachmentType VPC = new AttachmentType("VPC");

        /// <summary>
        /// Constructs a custom AttachmentType for a value not among the defined constants.
        /// </summary>
        public AttachmentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AttachmentType FindValue(string value)
        {
            return FindValue<AttachmentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AttachmentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeAction.
    /// </summary>
    public class ChangeAction : ConstantClass
    {
        /// <summary>
        /// Constant ADD for ChangeAction
        /// </summary>
        public static readonly ChangeAction ADD = new ChangeAction("ADD");

        /// <summary>
        /// Constant MODIFY for ChangeAction
        /// </summary>
        public static readonly ChangeAction MODIFY = new ChangeAction("MODIFY");

        /// <summary>
        /// Constant REMOVE for ChangeAction
        /// </summary>
        public static readonly ChangeAction REMOVE = new ChangeAction("REMOVE");

        /// <summary>
        /// Constructs a custom ChangeAction for a value not among the defined constants.
        /// </summary>
        public ChangeAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeAction FindValue(string value)
        {
            return FindValue<ChangeAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeSetState.
    /// </summary>
    public class ChangeSetState : ConstantClass
    {
        /// <summary>
        /// Constant EXECUTING for ChangeSetState
        /// </summary>
        public static readonly ChangeSetState EXECUTING = new ChangeSetState("EXECUTING");

        /// <summary>
        /// Constant EXECUTION_SUCCEEDED for ChangeSetState
        /// </summary>
        public static readonly ChangeSetState EXECUTION_SUCCEEDED = new ChangeSetState("EXECUTION_SUCCEEDED");

        /// <summary>
        /// Constant FAILED_GENERATION for ChangeSetState
        /// </summary>
        public static readonly ChangeSetState FAILED_GENERATION = new ChangeSetState("FAILED_GENERATION");

        /// <summary>
        /// Constant OUT_OF_DATE for ChangeSetState
        /// </summary>
        public static readonly ChangeSetState OUT_OF_DATE = new ChangeSetState("OUT_OF_DATE");

        /// <summary>
        /// Constant PENDING_GENERATION for ChangeSetState
        /// </summary>
        public static readonly ChangeSetState PENDING_GENERATION = new ChangeSetState("PENDING_GENERATION");

        /// <summary>
        /// Constant READY_TO_EXECUTE for ChangeSetState
        /// </summary>
        public static readonly ChangeSetState READY_TO_EXECUTE = new ChangeSetState("READY_TO_EXECUTE");

        /// <summary>
        /// Constructs a custom ChangeSetState for a value not among the defined constants.
        /// </summary>
        public ChangeSetState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeSetState FindValue(string value)
        {
            return FindValue<ChangeSetState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeSetState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeStatus.
    /// </summary>
    public class ChangeStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETE for ChangeStatus
        /// </summary>
        public static readonly ChangeStatus COMPLETE = new ChangeStatus("COMPLETE");

        /// <summary>
        /// Constant FAILED for ChangeStatus
        /// </summary>
        public static readonly ChangeStatus FAILED = new ChangeStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for ChangeStatus
        /// </summary>
        public static readonly ChangeStatus IN_PROGRESS = new ChangeStatus("IN_PROGRESS");

        /// <summary>
        /// Constant NOT_STARTED for ChangeStatus
        /// </summary>
        public static readonly ChangeStatus NOT_STARTED = new ChangeStatus("NOT_STARTED");

        /// <summary>
        /// Constructs a custom ChangeStatus for a value not among the defined constants.
        /// </summary>
        public ChangeStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeStatus FindValue(string value)
        {
            return FindValue<ChangeStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeType.
    /// </summary>
    public class ChangeType : ConstantClass
    {
        /// <summary>
        /// Constant ATTACHMENT_MAPPING for ChangeType
        /// </summary>
        public static readonly ChangeType ATTACHMENT_MAPPING = new ChangeType("ATTACHMENT_MAPPING");

        /// <summary>
        /// Constant ATTACHMENT_POLICIES_CONFIGURATION for ChangeType
        /// </summary>
        public static readonly ChangeType ATTACHMENT_POLICIES_CONFIGURATION = new ChangeType("ATTACHMENT_POLICIES_CONFIGURATION");

        /// <summary>
        /// Constant ATTACHMENT_ROUTE_PROPAGATION for ChangeType
        /// </summary>
        public static readonly ChangeType ATTACHMENT_ROUTE_PROPAGATION = new ChangeType("ATTACHMENT_ROUTE_PROPAGATION");

        /// <summary>
        /// Constant ATTACHMENT_ROUTE_STATIC for ChangeType
        /// </summary>
        public static readonly ChangeType ATTACHMENT_ROUTE_STATIC = new ChangeType("ATTACHMENT_ROUTE_STATIC");

        /// <summary>
        /// Constant CORE_NETWORK_CONFIGURATION for ChangeType
        /// </summary>
        public static readonly ChangeType CORE_NETWORK_CONFIGURATION = new ChangeType("CORE_NETWORK_CONFIGURATION");

        /// <summary>
        /// Constant CORE_NETWORK_EDGE for ChangeType
        /// </summary>
        public static readonly ChangeType CORE_NETWORK_EDGE = new ChangeType("CORE_NETWORK_EDGE");

        /// <summary>
        /// Constant CORE_NETWORK_SEGMENT for ChangeType
        /// </summary>
        public static readonly ChangeType CORE_NETWORK_SEGMENT = new ChangeType("CORE_NETWORK_SEGMENT");

        /// <summary>
        /// Constant NETWORK_FUNCTION_GROUP for ChangeType
        /// </summary>
        public static readonly ChangeType NETWORK_FUNCTION_GROUP = new ChangeType("NETWORK_FUNCTION_GROUP");

        /// <summary>
        /// Constant ROUTING_POLICY for ChangeType
        /// </summary>
        public static readonly ChangeType ROUTING_POLICY = new ChangeType("ROUTING_POLICY");

        /// <summary>
        /// Constant ROUTING_POLICY_ATTACHMENT_ASSOCIATION for ChangeType
        /// </summary>
        public static readonly ChangeType ROUTING_POLICY_ATTACHMENT_ASSOCIATION = new ChangeType("ROUTING_POLICY_ATTACHMENT_ASSOCIATION");

        /// <summary>
        /// Constant ROUTING_POLICY_EDGE_ASSOCIATION for ChangeType
        /// </summary>
        public static readonly ChangeType ROUTING_POLICY_EDGE_ASSOCIATION = new ChangeType("ROUTING_POLICY_EDGE_ASSOCIATION");

        /// <summary>
        /// Constant ROUTING_POLICY_SEGMENT_ASSOCIATION for ChangeType
        /// </summary>
        public static readonly ChangeType ROUTING_POLICY_SEGMENT_ASSOCIATION = new ChangeType("ROUTING_POLICY_SEGMENT_ASSOCIATION");

        /// <summary>
        /// Constant SEGMENTS_CONFIGURATION for ChangeType
        /// </summary>
        public static readonly ChangeType SEGMENTS_CONFIGURATION = new ChangeType("SEGMENTS_CONFIGURATION");

        /// <summary>
        /// Constant SEGMENT_ACTIONS_CONFIGURATION for ChangeType
        /// </summary>
        public static readonly ChangeType SEGMENT_ACTIONS_CONFIGURATION = new ChangeType("SEGMENT_ACTIONS_CONFIGURATION");

        /// <summary>
        /// Constructs a custom ChangeType for a value not among the defined constants.
        /// </summary>
        public ChangeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeType FindValue(string value)
        {
            return FindValue<ChangeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectPeerAssociationState.
    /// </summary>
    public class ConnectPeerAssociationState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for ConnectPeerAssociationState
        /// </summary>
        public static readonly ConnectPeerAssociationState AVAILABLE = new ConnectPeerAssociationState("AVAILABLE");

        /// <summary>
        /// Constant DELETED for ConnectPeerAssociationState
        /// </summary>
        public static readonly ConnectPeerAssociationState DELETED = new ConnectPeerAssociationState("DELETED");

        /// <summary>
        /// Constant DELETING for ConnectPeerAssociationState
        /// </summary>
        public static readonly ConnectPeerAssociationState DELETING = new ConnectPeerAssociationState("DELETING");

        /// <summary>
        /// Constant PENDING for ConnectPeerAssociationState
        /// </summary>
        public static readonly ConnectPeerAssociationState PENDING = new ConnectPeerAssociationState("PENDING");

        /// <summary>
        /// Constructs a custom ConnectPeerAssociationState for a value not among the defined constants.
        /// </summary>
        public ConnectPeerAssociationState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectPeerAssociationState FindValue(string value)
        {
            return FindValue<ConnectPeerAssociationState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectPeerAssociationState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectPeerErrorCode.
    /// </summary>
    public class ConnectPeerErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant CREATION_FAILED for ConnectPeerErrorCode
        /// </summary>
        public static readonly ConnectPeerErrorCode CREATION_FAILED = new ConnectPeerErrorCode("CREATION_FAILED");

        /// <summary>
        /// Constant DELETION_FAILED for ConnectPeerErrorCode
        /// </summary>
        public static readonly ConnectPeerErrorCode DELETION_FAILED = new ConnectPeerErrorCode("DELETION_FAILED");

        /// <summary>
        /// Constant EDGE_LOCATION_NO_FREE_IPS for ConnectPeerErrorCode
        /// </summary>
        public static readonly ConnectPeerErrorCode EDGE_LOCATION_NO_FREE_IPS = new ConnectPeerErrorCode("EDGE_LOCATION_NO_FREE_IPS");

        /// <summary>
        /// Constant EDGE_LOCATION_PEER_DUPLICATE for ConnectPeerErrorCode
        /// </summary>
        public static readonly ConnectPeerErrorCode EDGE_LOCATION_PEER_DUPLICATE = new ConnectPeerErrorCode("EDGE_LOCATION_PEER_DUPLICATE");

        /// <summary>
        /// Constant INVALID_INSIDE_CIDR_BLOCK for ConnectPeerErrorCode
        /// </summary>
        public static readonly ConnectPeerErrorCode INVALID_INSIDE_CIDR_BLOCK = new ConnectPeerErrorCode("INVALID_INSIDE_CIDR_BLOCK");

        /// <summary>
        /// Constant IP_OUTSIDE_SUBNET_CIDR_RANGE for ConnectPeerErrorCode
        /// </summary>
        public static readonly ConnectPeerErrorCode IP_OUTSIDE_SUBNET_CIDR_RANGE = new ConnectPeerErrorCode("IP_OUTSIDE_SUBNET_CIDR_RANGE");

        /// <summary>
        /// Constant NO_ASSOCIATED_CIDR_BLOCK for ConnectPeerErrorCode
        /// </summary>
        public static readonly ConnectPeerErrorCode NO_ASSOCIATED_CIDR_BLOCK = new ConnectPeerErrorCode("NO_ASSOCIATED_CIDR_BLOCK");

        /// <summary>
        /// Constant SUBNET_NOT_FOUND for ConnectPeerErrorCode
        /// </summary>
        public static readonly ConnectPeerErrorCode SUBNET_NOT_FOUND = new ConnectPeerErrorCode("SUBNET_NOT_FOUND");

        /// <summary>
        /// Constructs a custom ConnectPeerErrorCode for a value not among the defined constants.
        /// </summary>
        public ConnectPeerErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectPeerErrorCode FindValue(string value)
        {
            return FindValue<ConnectPeerErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectPeerErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectPeerState.
    /// </summary>
    public class ConnectPeerState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for ConnectPeerState
        /// </summary>
        public static readonly ConnectPeerState AVAILABLE = new ConnectPeerState("AVAILABLE");

        /// <summary>
        /// Constant CREATING for ConnectPeerState
        /// </summary>
        public static readonly ConnectPeerState CREATING = new ConnectPeerState("CREATING");

        /// <summary>
        /// Constant DELETING for ConnectPeerState
        /// </summary>
        public static readonly ConnectPeerState DELETING = new ConnectPeerState("DELETING");

        /// <summary>
        /// Constant FAILED for ConnectPeerState
        /// </summary>
        public static readonly ConnectPeerState FAILED = new ConnectPeerState("FAILED");

        /// <summary>
        /// Constructs a custom ConnectPeerState for a value not among the defined constants.
        /// </summary>
        public ConnectPeerState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectPeerState FindValue(string value)
        {
            return FindValue<ConnectPeerState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectPeerState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectionState.
    /// </summary>
    public class ConnectionState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for ConnectionState
        /// </summary>
        public static readonly ConnectionState AVAILABLE = new ConnectionState("AVAILABLE");

        /// <summary>
        /// Constant DELETING for ConnectionState
        /// </summary>
        public static readonly ConnectionState DELETING = new ConnectionState("DELETING");

        /// <summary>
        /// Constant PENDING for ConnectionState
        /// </summary>
        public static readonly ConnectionState PENDING = new ConnectionState("PENDING");

        /// <summary>
        /// Constant UPDATING for ConnectionState
        /// </summary>
        public static readonly ConnectionState UPDATING = new ConnectionState("UPDATING");

        /// <summary>
        /// Constructs a custom ConnectionState for a value not among the defined constants.
        /// </summary>
        public ConnectionState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectionState FindValue(string value)
        {
            return FindValue<ConnectionState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectionState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectionStatus.
    /// </summary>
    public class ConnectionStatus : ConstantClass
    {
        /// <summary>
        /// Constant DOWN for ConnectionStatus
        /// </summary>
        public static readonly ConnectionStatus DOWN = new ConnectionStatus("DOWN");

        /// <summary>
        /// Constant UP for ConnectionStatus
        /// </summary>
        public static readonly ConnectionStatus UP = new ConnectionStatus("UP");

        /// <summary>
        /// Constructs a custom ConnectionStatus for a value not among the defined constants.
        /// </summary>
        public ConnectionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectionStatus FindValue(string value)
        {
            return FindValue<ConnectionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectionType.
    /// </summary>
    public class ConnectionType : ConstantClass
    {
        /// <summary>
        /// Constant BGP for ConnectionType
        /// </summary>
        public static readonly ConnectionType BGP = new ConnectionType("BGP");

        /// <summary>
        /// Constant IPSEC for ConnectionType
        /// </summary>
        public static readonly ConnectionType IPSEC = new ConnectionType("IPSEC");

        /// <summary>
        /// Constructs a custom ConnectionType for a value not among the defined constants.
        /// </summary>
        public ConnectionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectionType FindValue(string value)
        {
            return FindValue<ConnectionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContextChangeType.
    /// </summary>
    public class ContextChangeType : ConstantClass
    {
        /// <summary>
        /// Constant ADDED for ContextChangeType
        /// </summary>
        public static readonly ContextChangeType ADDED = new ContextChangeType("ADDED");

        /// <summary>
        /// Constant REMOVED for ContextChangeType
        /// </summary>
        public static readonly ContextChangeType REMOVED = new ContextChangeType("REMOVED");

        /// <summary>
        /// Constructs a custom ContextChangeType for a value not among the defined constants.
        /// </summary>
        public ContextChangeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContextChangeType FindValue(string value)
        {
            return FindValue<ContextChangeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContextChangeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContextStoreAssociationState.
    /// </summary>
    public class ContextStoreAssociationState : ConstantClass
    {
        /// <summary>
        /// Constant ASSOCIATED for ContextStoreAssociationState
        /// </summary>
        public static readonly ContextStoreAssociationState ASSOCIATED = new ContextStoreAssociationState("ASSOCIATED");

        /// <summary>
        /// Constant ASSOCIATING for ContextStoreAssociationState
        /// </summary>
        public static readonly ContextStoreAssociationState ASSOCIATING = new ContextStoreAssociationState("ASSOCIATING");

        /// <summary>
        /// Constant DISASSOCIATING for ContextStoreAssociationState
        /// </summary>
        public static readonly ContextStoreAssociationState DISASSOCIATING = new ContextStoreAssociationState("DISASSOCIATING");

        /// <summary>
        /// Constant FAILED for ContextStoreAssociationState
        /// </summary>
        public static readonly ContextStoreAssociationState FAILED = new ContextStoreAssociationState("FAILED");

        /// <summary>
        /// Constructs a custom ContextStoreAssociationState for a value not among the defined constants.
        /// </summary>
        public ContextStoreAssociationState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContextStoreAssociationState FindValue(string value)
        {
            return FindValue<ContextStoreAssociationState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContextStoreAssociationState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContextStoreState.
    /// </summary>
    public class ContextStoreState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for ContextStoreState
        /// </summary>
        public static readonly ContextStoreState AVAILABLE = new ContextStoreState("AVAILABLE");

        /// <summary>
        /// Constant DELETED for ContextStoreState
        /// </summary>
        public static readonly ContextStoreState DELETED = new ContextStoreState("DELETED");

        /// <summary>
        /// Constant DELETING for ContextStoreState
        /// </summary>
        public static readonly ContextStoreState DELETING = new ContextStoreState("DELETING");

        /// <summary>
        /// Constant PENDING for ContextStoreState
        /// </summary>
        public static readonly ContextStoreState PENDING = new ContextStoreState("PENDING");

        /// <summary>
        /// Constant UPDATING for ContextStoreState
        /// </summary>
        public static readonly ContextStoreState UPDATING = new ContextStoreState("UPDATING");

        /// <summary>
        /// Constructs a custom ContextStoreState for a value not among the defined constants.
        /// </summary>
        public ContextStoreState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContextStoreState FindValue(string value)
        {
            return FindValue<ContextStoreState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContextStoreState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CoreNetworkPolicyAlias.
    /// </summary>
    public class CoreNetworkPolicyAlias : ConstantClass
    {
        /// <summary>
        /// Constant LATEST for CoreNetworkPolicyAlias
        /// </summary>
        public static readonly CoreNetworkPolicyAlias LATEST = new CoreNetworkPolicyAlias("LATEST");

        /// <summary>
        /// Constant LIVE for CoreNetworkPolicyAlias
        /// </summary>
        public static readonly CoreNetworkPolicyAlias LIVE = new CoreNetworkPolicyAlias("LIVE");

        /// <summary>
        /// Constructs a custom CoreNetworkPolicyAlias for a value not among the defined constants.
        /// </summary>
        public CoreNetworkPolicyAlias(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CoreNetworkPolicyAlias FindValue(string value)
        {
            return FindValue<CoreNetworkPolicyAlias>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CoreNetworkPolicyAlias(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CoreNetworkState.
    /// </summary>
    public class CoreNetworkState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for CoreNetworkState
        /// </summary>
        public static readonly CoreNetworkState AVAILABLE = new CoreNetworkState("AVAILABLE");

        /// <summary>
        /// Constant CREATING for CoreNetworkState
        /// </summary>
        public static readonly CoreNetworkState CREATING = new CoreNetworkState("CREATING");

        /// <summary>
        /// Constant DELETING for CoreNetworkState
        /// </summary>
        public static readonly CoreNetworkState DELETING = new CoreNetworkState("DELETING");

        /// <summary>
        /// Constant UPDATING for CoreNetworkState
        /// </summary>
        public static readonly CoreNetworkState UPDATING = new CoreNetworkState("UPDATING");

        /// <summary>
        /// Constructs a custom CoreNetworkState for a value not among the defined constants.
        /// </summary>
        public CoreNetworkState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CoreNetworkState FindValue(string value)
        {
            return FindValue<CoreNetworkState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CoreNetworkState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CustomerGatewayAssociationState.
    /// </summary>
    public class CustomerGatewayAssociationState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for CustomerGatewayAssociationState
        /// </summary>
        public static readonly CustomerGatewayAssociationState AVAILABLE = new CustomerGatewayAssociationState("AVAILABLE");

        /// <summary>
        /// Constant DELETED for CustomerGatewayAssociationState
        /// </summary>
        public static readonly CustomerGatewayAssociationState DELETED = new CustomerGatewayAssociationState("DELETED");

        /// <summary>
        /// Constant DELETING for CustomerGatewayAssociationState
        /// </summary>
        public static readonly CustomerGatewayAssociationState DELETING = new CustomerGatewayAssociationState("DELETING");

        /// <summary>
        /// Constant PENDING for CustomerGatewayAssociationState
        /// </summary>
        public static readonly CustomerGatewayAssociationState PENDING = new CustomerGatewayAssociationState("PENDING");

        /// <summary>
        /// Constructs a custom CustomerGatewayAssociationState for a value not among the defined constants.
        /// </summary>
        public CustomerGatewayAssociationState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CustomerGatewayAssociationState FindValue(string value)
        {
            return FindValue<CustomerGatewayAssociationState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CustomerGatewayAssociationState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeviceState.
    /// </summary>
    public class DeviceState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for DeviceState
        /// </summary>
        public static readonly DeviceState AVAILABLE = new DeviceState("AVAILABLE");

        /// <summary>
        /// Constant DELETING for DeviceState
        /// </summary>
        public static readonly DeviceState DELETING = new DeviceState("DELETING");

        /// <summary>
        /// Constant PENDING for DeviceState
        /// </summary>
        public static readonly DeviceState PENDING = new DeviceState("PENDING");

        /// <summary>
        /// Constant UPDATING for DeviceState
        /// </summary>
        public static readonly DeviceState UPDATING = new DeviceState("UPDATING");

        /// <summary>
        /// Constructs a custom DeviceState for a value not among the defined constants.
        /// </summary>
        public DeviceState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeviceState FindValue(string value)
        {
            return FindValue<DeviceState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeviceState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DryRunChangeState.
    /// </summary>
    public class DryRunChangeState : ConstantClass
    {
        /// <summary>
        /// Constant ADDED for DryRunChangeState
        /// </summary>
        public static readonly DryRunChangeState ADDED = new DryRunChangeState("ADDED");

        /// <summary>
        /// Constant NO_CHANGES for DryRunChangeState
        /// </summary>
        public static readonly DryRunChangeState NO_CHANGES = new DryRunChangeState("NO_CHANGES");

        /// <summary>
        /// Constant REMOVED for DryRunChangeState
        /// </summary>
        public static readonly DryRunChangeState REMOVED = new DryRunChangeState("REMOVED");

        /// <summary>
        /// Constant UPDATED for DryRunChangeState
        /// </summary>
        public static readonly DryRunChangeState UPDATED = new DryRunChangeState("UPDATED");

        /// <summary>
        /// Constructs a custom DryRunChangeState for a value not among the defined constants.
        /// </summary>
        public DryRunChangeState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DryRunChangeState FindValue(string value)
        {
            return FindValue<DryRunChangeState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DryRunChangeState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DryRunState.
    /// </summary>
    public class DryRunState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for DryRunState
        /// </summary>
        public static readonly DryRunState AVAILABLE = new DryRunState("AVAILABLE");

        /// <summary>
        /// Constant FAILED for DryRunState
        /// </summary>
        public static readonly DryRunState FAILED = new DryRunState("FAILED");

        /// <summary>
        /// Constant PENDING for DryRunState
        /// </summary>
        public static readonly DryRunState PENDING = new DryRunState("PENDING");

        /// <summary>
        /// Constant STALE for DryRunState
        /// </summary>
        public static readonly DryRunState STALE = new DryRunState("STALE");

        /// <summary>
        /// Constructs a custom DryRunState for a value not among the defined constants.
        /// </summary>
        public DryRunState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DryRunState FindValue(string value)
        {
            return FindValue<DryRunState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DryRunState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ErrorReasonCode.
    /// </summary>
    public class ErrorReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant NETWORK_MANAGER_SERVICE_ACCESS_NOT_ENABLED for ErrorReasonCode
        /// </summary>
        public static readonly ErrorReasonCode NETWORK_MANAGER_SERVICE_ACCESS_NOT_ENABLED = new ErrorReasonCode("NETWORK_MANAGER_SERVICE_ACCESS_NOT_ENABLED");

        /// <summary>
        /// Constant NETWORK_MANAGER_SERVICE_LINKED_ROLE_NOT_ASSUMABLE for ErrorReasonCode
        /// </summary>
        public static readonly ErrorReasonCode NETWORK_MANAGER_SERVICE_LINKED_ROLE_NOT_ASSUMABLE = new ErrorReasonCode("NETWORK_MANAGER_SERVICE_LINKED_ROLE_NOT_ASSUMABLE");

        /// <summary>
        /// Constant NETWORK_SECURITY_ANALYSIS_POLICY_MANAGEMENT_NOT_DELEGATED for ErrorReasonCode
        /// </summary>
        public static readonly ErrorReasonCode NETWORK_SECURITY_ANALYSIS_POLICY_MANAGEMENT_NOT_DELEGATED = new ErrorReasonCode("NETWORK_SECURITY_ANALYSIS_POLICY_MANAGEMENT_NOT_DELEGATED");

        /// <summary>
        /// Constant NETWORK_SECURITY_ANALYSIS_POLICY_TYPE_NOT_ENABLED for ErrorReasonCode
        /// </summary>
        public static readonly ErrorReasonCode NETWORK_SECURITY_ANALYSIS_POLICY_TYPE_NOT_ENABLED = new ErrorReasonCode("NETWORK_SECURITY_ANALYSIS_POLICY_TYPE_NOT_ENABLED");

        /// <summary>
        /// Constant NETWORK_SECURITY_ANALYSIS_SERVICE_ACCESS_NOT_ENABLED for ErrorReasonCode
        /// </summary>
        public static readonly ErrorReasonCode NETWORK_SECURITY_ANALYSIS_SERVICE_ACCESS_NOT_ENABLED = new ErrorReasonCode("NETWORK_SECURITY_ANALYSIS_SERVICE_ACCESS_NOT_ENABLED");

        /// <summary>
        /// Constant NOT_IN_OWNER_ORGANIZATION for ErrorReasonCode
        /// </summary>
        public static readonly ErrorReasonCode NOT_IN_OWNER_ORGANIZATION = new ErrorReasonCode("NOT_IN_OWNER_ORGANIZATION");

        /// <summary>
        /// Constant SCOPE_OWNER_NOT_NETWORK_MANAGER_DELEGATED_ADMINISTRATOR for ErrorReasonCode
        /// </summary>
        public static readonly ErrorReasonCode SCOPE_OWNER_NOT_NETWORK_MANAGER_DELEGATED_ADMINISTRATOR = new ErrorReasonCode("SCOPE_OWNER_NOT_NETWORK_MANAGER_DELEGATED_ADMINISTRATOR");

        /// <summary>
        /// Constant SCOPE_OWNER_NOT_ORGANIZATION_MEMBER for ErrorReasonCode
        /// </summary>
        public static readonly ErrorReasonCode SCOPE_OWNER_NOT_ORGANIZATION_MEMBER = new ErrorReasonCode("SCOPE_OWNER_NOT_ORGANIZATION_MEMBER");

        /// <summary>
        /// Constructs a custom ErrorReasonCode for a value not among the defined constants.
        /// </summary>
        public ErrorReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ErrorReasonCode FindValue(string value)
        {
            return FindValue<ErrorReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ErrorReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GlobalNetworkState.
    /// </summary>
    public class GlobalNetworkState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for GlobalNetworkState
        /// </summary>
        public static readonly GlobalNetworkState AVAILABLE = new GlobalNetworkState("AVAILABLE");

        /// <summary>
        /// Constant DELETING for GlobalNetworkState
        /// </summary>
        public static readonly GlobalNetworkState DELETING = new GlobalNetworkState("DELETING");

        /// <summary>
        /// Constant PENDING for GlobalNetworkState
        /// </summary>
        public static readonly GlobalNetworkState PENDING = new GlobalNetworkState("PENDING");

        /// <summary>
        /// Constant UPDATING for GlobalNetworkState
        /// </summary>
        public static readonly GlobalNetworkState UPDATING = new GlobalNetworkState("UPDATING");

        /// <summary>
        /// Constructs a custom GlobalNetworkState for a value not among the defined constants.
        /// </summary>
        public GlobalNetworkState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GlobalNetworkState FindValue(string value)
        {
            return FindValue<GlobalNetworkState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GlobalNetworkState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LinkAssociationState.
    /// </summary>
    public class LinkAssociationState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for LinkAssociationState
        /// </summary>
        public static readonly LinkAssociationState AVAILABLE = new LinkAssociationState("AVAILABLE");

        /// <summary>
        /// Constant DELETED for LinkAssociationState
        /// </summary>
        public static readonly LinkAssociationState DELETED = new LinkAssociationState("DELETED");

        /// <summary>
        /// Constant DELETING for LinkAssociationState
        /// </summary>
        public static readonly LinkAssociationState DELETING = new LinkAssociationState("DELETING");

        /// <summary>
        /// Constant PENDING for LinkAssociationState
        /// </summary>
        public static readonly LinkAssociationState PENDING = new LinkAssociationState("PENDING");

        /// <summary>
        /// Constructs a custom LinkAssociationState for a value not among the defined constants.
        /// </summary>
        public LinkAssociationState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LinkAssociationState FindValue(string value)
        {
            return FindValue<LinkAssociationState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LinkAssociationState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LinkState.
    /// </summary>
    public class LinkState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for LinkState
        /// </summary>
        public static readonly LinkState AVAILABLE = new LinkState("AVAILABLE");

        /// <summary>
        /// Constant DELETING for LinkState
        /// </summary>
        public static readonly LinkState DELETING = new LinkState("DELETING");

        /// <summary>
        /// Constant PENDING for LinkState
        /// </summary>
        public static readonly LinkState PENDING = new LinkState("PENDING");

        /// <summary>
        /// Constant UPDATING for LinkState
        /// </summary>
        public static readonly LinkState UPDATING = new LinkState("UPDATING");

        /// <summary>
        /// Constructs a custom LinkState for a value not among the defined constants.
        /// </summary>
        public LinkState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LinkState FindValue(string value)
        {
            return FindValue<LinkState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LinkState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MultipathResilienceMode.
    /// </summary>
    public class MultipathResilienceMode : ConstantClass
    {
        /// <summary>
        /// Constant BestEffort for MultipathResilienceMode
        /// </summary>
        public static readonly MultipathResilienceMode BestEffort = new MultipathResilienceMode("best-effort");

        /// <summary>
        /// Constant Disabled for MultipathResilienceMode
        /// </summary>
        public static readonly MultipathResilienceMode Disabled = new MultipathResilienceMode("disabled");

        /// <summary>
        /// Constructs a custom MultipathResilienceMode for a value not among the defined constants.
        /// </summary>
        public MultipathResilienceMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MultipathResilienceMode FindValue(string value)
        {
            return FindValue<MultipathResilienceMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MultipathResilienceMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NatGatewaySupportState.
    /// </summary>
    public class NatGatewaySupportState : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for NatGatewaySupportState
        /// </summary>
        public static readonly NatGatewaySupportState DISABLED = new NatGatewaySupportState("DISABLED");

        /// <summary>
        /// Constant DISABLING for NatGatewaySupportState
        /// </summary>
        public static readonly NatGatewaySupportState DISABLING = new NatGatewaySupportState("DISABLING");

        /// <summary>
        /// Constant ENABLED for NatGatewaySupportState
        /// </summary>
        public static readonly NatGatewaySupportState ENABLED = new NatGatewaySupportState("ENABLED");

        /// <summary>
        /// Constant ENABLING for NatGatewaySupportState
        /// </summary>
        public static readonly NatGatewaySupportState ENABLING = new NatGatewaySupportState("ENABLING");

        /// <summary>
        /// Constant PENDING_ATTACHMENT_ACCEPTANCE for NatGatewaySupportState
        /// </summary>
        public static readonly NatGatewaySupportState PENDING_ATTACHMENT_ACCEPTANCE = new NatGatewaySupportState("PENDING_ATTACHMENT_ACCEPTANCE");

        /// <summary>
        /// Constructs a custom NatGatewaySupportState for a value not among the defined constants.
        /// </summary>
        public NatGatewaySupportState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NatGatewaySupportState FindValue(string value)
        {
            return FindValue<NatGatewaySupportState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NatGatewaySupportState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NatGatewaySupportValue.
    /// </summary>
    public class NatGatewaySupportValue : ConstantClass
    {
        /// <summary>
        /// Constant DISABLE for NatGatewaySupportValue
        /// </summary>
        public static readonly NatGatewaySupportValue DISABLE = new NatGatewaySupportValue("DISABLE");

        /// <summary>
        /// Constant ENABLE for NatGatewaySupportValue
        /// </summary>
        public static readonly NatGatewaySupportValue ENABLE = new NatGatewaySupportValue("ENABLE");

        /// <summary>
        /// Constructs a custom NatGatewaySupportValue for a value not among the defined constants.
        /// </summary>
        public NatGatewaySupportValue(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NatGatewaySupportValue FindValue(string value)
        {
            return FindValue<NatGatewaySupportValue>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NatGatewaySupportValue(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NatRuleState.
    /// </summary>
    public class NatRuleState : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVATED for NatRuleState
        /// </summary>
        public static readonly NatRuleState ACTIVATED = new NatRuleState("ACTIVATED");

        /// <summary>
        /// Constant ACTIVATING for NatRuleState
        /// </summary>
        public static readonly NatRuleState ACTIVATING = new NatRuleState("ACTIVATING");

        /// <summary>
        /// Constant CREATING for NatRuleState
        /// </summary>
        public static readonly NatRuleState CREATING = new NatRuleState("CREATING");

        /// <summary>
        /// Constant DEACTIVATED for NatRuleState
        /// </summary>
        public static readonly NatRuleState DEACTIVATED = new NatRuleState("DEACTIVATED");

        /// <summary>
        /// Constant DEACTIVATING for NatRuleState
        /// </summary>
        public static readonly NatRuleState DEACTIVATING = new NatRuleState("DEACTIVATING");

        /// <summary>
        /// Constant DELETING for NatRuleState
        /// </summary>
        public static readonly NatRuleState DELETING = new NatRuleState("DELETING");

        /// <summary>
        /// Constant FAILED for NatRuleState
        /// </summary>
        public static readonly NatRuleState FAILED = new NatRuleState("FAILED");

        /// <summary>
        /// Constant MODIFYING for NatRuleState
        /// </summary>
        public static readonly NatRuleState MODIFYING = new NatRuleState("MODIFYING");

        /// <summary>
        /// Constant PENDING_ATTACHMENT_ACCEPTANCE for NatRuleState
        /// </summary>
        public static readonly NatRuleState PENDING_ATTACHMENT_ACCEPTANCE = new NatRuleState("PENDING_ATTACHMENT_ACCEPTANCE");

        /// <summary>
        /// Constructs a custom NatRuleState for a value not among the defined constants.
        /// </summary>
        public NatRuleState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NatRuleState FindValue(string value)
        {
            return FindValue<NatRuleState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NatRuleState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkScopeAccessMode.
    /// </summary>
    public class NetworkScopeAccessMode : ConstantClass
    {
        /// <summary>
        /// Constant ACCOUNTS for NetworkScopeAccessMode
        /// </summary>
        public static readonly NetworkScopeAccessMode ACCOUNTS = new NetworkScopeAccessMode("ACCOUNTS");

        /// <summary>
        /// Constant ORGANIZATIONS for NetworkScopeAccessMode
        /// </summary>
        public static readonly NetworkScopeAccessMode ORGANIZATIONS = new NetworkScopeAccessMode("ORGANIZATIONS");

        /// <summary>
        /// Constructs a custom NetworkScopeAccessMode for a value not among the defined constants.
        /// </summary>
        public NetworkScopeAccessMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkScopeAccessMode FindValue(string value)
        {
            return FindValue<NetworkScopeAccessMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkScopeAccessMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkScopePrincipalState.
    /// </summary>
    public class NetworkScopePrincipalState : ConstantClass
    {
        /// <summary>
        /// Constant ASSOCIATED for NetworkScopePrincipalState
        /// </summary>
        public static readonly NetworkScopePrincipalState ASSOCIATED = new NetworkScopePrincipalState("ASSOCIATED");

        /// <summary>
        /// Constant ASSOCIATING for NetworkScopePrincipalState
        /// </summary>
        public static readonly NetworkScopePrincipalState ASSOCIATING = new NetworkScopePrincipalState("ASSOCIATING");

        /// <summary>
        /// Constant DISASSOCIATED for NetworkScopePrincipalState
        /// </summary>
        public static readonly NetworkScopePrincipalState DISASSOCIATED = new NetworkScopePrincipalState("DISASSOCIATED");

        /// <summary>
        /// Constant DISASSOCIATING for NetworkScopePrincipalState
        /// </summary>
        public static readonly NetworkScopePrincipalState DISASSOCIATING = new NetworkScopePrincipalState("DISASSOCIATING");

        /// <summary>
        /// Constant FAILED for NetworkScopePrincipalState
        /// </summary>
        public static readonly NetworkScopePrincipalState FAILED = new NetworkScopePrincipalState("FAILED");

        /// <summary>
        /// Constant INACTIVE for NetworkScopePrincipalState
        /// </summary>
        public static readonly NetworkScopePrincipalState INACTIVE = new NetworkScopePrincipalState("INACTIVE");

        /// <summary>
        /// Constructs a custom NetworkScopePrincipalState for a value not among the defined constants.
        /// </summary>
        public NetworkScopePrincipalState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkScopePrincipalState FindValue(string value)
        {
            return FindValue<NetworkScopePrincipalState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkScopePrincipalState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkScopePrincipalStateReasonCode.
    /// </summary>
    public class NetworkScopePrincipalStateReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant NETWORK_MANAGER_SERVICE_ACCESS_NOT_ENABLED for NetworkScopePrincipalStateReasonCode
        /// </summary>
        public static readonly NetworkScopePrincipalStateReasonCode NETWORK_MANAGER_SERVICE_ACCESS_NOT_ENABLED = new NetworkScopePrincipalStateReasonCode("NETWORK_MANAGER_SERVICE_ACCESS_NOT_ENABLED");

        /// <summary>
        /// Constant NETWORK_MANAGER_SERVICE_LINKED_ROLE_NOT_ASSUMABLE for NetworkScopePrincipalStateReasonCode
        /// </summary>
        public static readonly NetworkScopePrincipalStateReasonCode NETWORK_MANAGER_SERVICE_LINKED_ROLE_NOT_ASSUMABLE = new NetworkScopePrincipalStateReasonCode("NETWORK_MANAGER_SERVICE_LINKED_ROLE_NOT_ASSUMABLE");

        /// <summary>
        /// Constant NETWORK_SECURITY_ANALYSIS_POLICY_ATTACHMENT_LIMIT_EXCEEDED for NetworkScopePrincipalStateReasonCode
        /// </summary>
        public static readonly NetworkScopePrincipalStateReasonCode NETWORK_SECURITY_ANALYSIS_POLICY_ATTACHMENT_LIMIT_EXCEEDED = new NetworkScopePrincipalStateReasonCode("NETWORK_SECURITY_ANALYSIS_POLICY_ATTACHMENT_LIMIT_EXCEEDED");

        /// <summary>
        /// Constant NETWORK_SECURITY_ANALYSIS_POLICY_MANAGEMENT_NOT_DELEGATED for NetworkScopePrincipalStateReasonCode
        /// </summary>
        public static readonly NetworkScopePrincipalStateReasonCode NETWORK_SECURITY_ANALYSIS_POLICY_MANAGEMENT_NOT_DELEGATED = new NetworkScopePrincipalStateReasonCode("NETWORK_SECURITY_ANALYSIS_POLICY_MANAGEMENT_NOT_DELEGATED");

        /// <summary>
        /// Constant NOT_IN_OWNER_ORGANIZATION for NetworkScopePrincipalStateReasonCode
        /// </summary>
        public static readonly NetworkScopePrincipalStateReasonCode NOT_IN_OWNER_ORGANIZATION = new NetworkScopePrincipalStateReasonCode("NOT_IN_OWNER_ORGANIZATION");

        /// <summary>
        /// Constant ORGANIZATIONAL_UNIT_DELETED for NetworkScopePrincipalStateReasonCode
        /// </summary>
        public static readonly NetworkScopePrincipalStateReasonCode ORGANIZATIONAL_UNIT_DELETED = new NetworkScopePrincipalStateReasonCode("ORGANIZATIONAL_UNIT_DELETED");

        /// <summary>
        /// Constant ORGANIZATION_ACCESS_LOST for NetworkScopePrincipalStateReasonCode
        /// </summary>
        public static readonly NetworkScopePrincipalStateReasonCode ORGANIZATION_ACCESS_LOST = new NetworkScopePrincipalStateReasonCode("ORGANIZATION_ACCESS_LOST");

        /// <summary>
        /// Constant REGION_NOT_ENABLED for NetworkScopePrincipalStateReasonCode
        /// </summary>
        public static readonly NetworkScopePrincipalStateReasonCode REGION_NOT_ENABLED = new NetworkScopePrincipalStateReasonCode("REGION_NOT_ENABLED");

        /// <summary>
        /// Constant SCOPE_OWNER_NOT_NETWORK_MANAGER_DELEGATED_ADMINISTRATOR for NetworkScopePrincipalStateReasonCode
        /// </summary>
        public static readonly NetworkScopePrincipalStateReasonCode SCOPE_OWNER_NOT_NETWORK_MANAGER_DELEGATED_ADMINISTRATOR = new NetworkScopePrincipalStateReasonCode("SCOPE_OWNER_NOT_NETWORK_MANAGER_DELEGATED_ADMINISTRATOR");

        /// <summary>
        /// Constant SCOPE_OWNER_NOT_ORGANIZATION_MEMBER for NetworkScopePrincipalStateReasonCode
        /// </summary>
        public static readonly NetworkScopePrincipalStateReasonCode SCOPE_OWNER_NOT_ORGANIZATION_MEMBER = new NetworkScopePrincipalStateReasonCode("SCOPE_OWNER_NOT_ORGANIZATION_MEMBER");

        /// <summary>
        /// Constructs a custom NetworkScopePrincipalStateReasonCode for a value not among the defined constants.
        /// </summary>
        public NetworkScopePrincipalStateReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkScopePrincipalStateReasonCode FindValue(string value)
        {
            return FindValue<NetworkScopePrincipalStateReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkScopePrincipalStateReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkScopeState.
    /// </summary>
    public class NetworkScopeState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for NetworkScopeState
        /// </summary>
        public static readonly NetworkScopeState AVAILABLE = new NetworkScopeState("AVAILABLE");

        /// <summary>
        /// Constant DELETED for NetworkScopeState
        /// </summary>
        public static readonly NetworkScopeState DELETED = new NetworkScopeState("DELETED");

        /// <summary>
        /// Constant DELETING for NetworkScopeState
        /// </summary>
        public static readonly NetworkScopeState DELETING = new NetworkScopeState("DELETING");

        /// <summary>
        /// Constant FAILED for NetworkScopeState
        /// </summary>
        public static readonly NetworkScopeState FAILED = new NetworkScopeState("FAILED");

        /// <summary>
        /// Constant PENDING for NetworkScopeState
        /// </summary>
        public static readonly NetworkScopeState PENDING = new NetworkScopeState("PENDING");

        /// <summary>
        /// Constant UPDATING for NetworkScopeState
        /// </summary>
        public static readonly NetworkScopeState UPDATING = new NetworkScopeState("UPDATING");

        /// <summary>
        /// Constructs a custom NetworkScopeState for a value not among the defined constants.
        /// </summary>
        public NetworkScopeState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkScopeState FindValue(string value)
        {
            return FindValue<NetworkScopeState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkScopeState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NetworkScopeStateReasonCode.
    /// </summary>
    public class NetworkScopeStateReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant NETWORK_MANAGER_SERVICE_ACCESS_NOT_ENABLED for NetworkScopeStateReasonCode
        /// </summary>
        public static readonly NetworkScopeStateReasonCode NETWORK_MANAGER_SERVICE_ACCESS_NOT_ENABLED = new NetworkScopeStateReasonCode("NETWORK_MANAGER_SERVICE_ACCESS_NOT_ENABLED");

        /// <summary>
        /// Constant NETWORK_SECURITY_ANALYSIS_POLICY_MANAGEMENT_NOT_DELEGATED for NetworkScopeStateReasonCode
        /// </summary>
        public static readonly NetworkScopeStateReasonCode NETWORK_SECURITY_ANALYSIS_POLICY_MANAGEMENT_NOT_DELEGATED = new NetworkScopeStateReasonCode("NETWORK_SECURITY_ANALYSIS_POLICY_MANAGEMENT_NOT_DELEGATED");

        /// <summary>
        /// Constant NETWORK_SECURITY_ANALYSIS_POLICY_TYPE_NOT_ENABLED for NetworkScopeStateReasonCode
        /// </summary>
        public static readonly NetworkScopeStateReasonCode NETWORK_SECURITY_ANALYSIS_POLICY_TYPE_NOT_ENABLED = new NetworkScopeStateReasonCode("NETWORK_SECURITY_ANALYSIS_POLICY_TYPE_NOT_ENABLED");

        /// <summary>
        /// Constant NETWORK_SECURITY_ANALYSIS_SERVICE_ACCESS_NOT_ENABLED for NetworkScopeStateReasonCode
        /// </summary>
        public static readonly NetworkScopeStateReasonCode NETWORK_SECURITY_ANALYSIS_SERVICE_ACCESS_NOT_ENABLED = new NetworkScopeStateReasonCode("NETWORK_SECURITY_ANALYSIS_SERVICE_ACCESS_NOT_ENABLED");

        /// <summary>
        /// Constant PRINCIPALS_NOT_FULLY_COVERED for NetworkScopeStateReasonCode
        /// </summary>
        public static readonly NetworkScopeStateReasonCode PRINCIPALS_NOT_FULLY_COVERED = new NetworkScopeStateReasonCode("PRINCIPALS_NOT_FULLY_COVERED");

        /// <summary>
        /// Constant SCOPE_OWNER_NOT_NETWORK_MANAGER_DELEGATED_ADMINISTRATOR for NetworkScopeStateReasonCode
        /// </summary>
        public static readonly NetworkScopeStateReasonCode SCOPE_OWNER_NOT_NETWORK_MANAGER_DELEGATED_ADMINISTRATOR = new NetworkScopeStateReasonCode("SCOPE_OWNER_NOT_NETWORK_MANAGER_DELEGATED_ADMINISTRATOR");

        /// <summary>
        /// Constant SCOPE_OWNER_NOT_ORGANIZATION_MEMBER for NetworkScopeStateReasonCode
        /// </summary>
        public static readonly NetworkScopeStateReasonCode SCOPE_OWNER_NOT_ORGANIZATION_MEMBER = new NetworkScopeStateReasonCode("SCOPE_OWNER_NOT_ORGANIZATION_MEMBER");

        /// <summary>
        /// Constructs a custom NetworkScopeStateReasonCode for a value not among the defined constants.
        /// </summary>
        public NetworkScopeStateReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NetworkScopeStateReasonCode FindValue(string value)
        {
            return FindValue<NetworkScopeStateReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NetworkScopeStateReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PeeringErrorCode.
    /// </summary>
    public class PeeringErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant CREATION_FAILED for PeeringErrorCode
        /// </summary>
        public static readonly PeeringErrorCode CREATION_FAILED = new PeeringErrorCode("CREATION_FAILED");

        /// <summary>
        /// Constant DELETION_FAILED for PeeringErrorCode
        /// </summary>
        public static readonly PeeringErrorCode DELETION_FAILED = new PeeringErrorCode("DELETION_FAILED");

        /// <summary>
        /// Constant EDGE_LOCATION_PEER_DUPLICATE for PeeringErrorCode
        /// </summary>
        public static readonly PeeringErrorCode EDGE_LOCATION_PEER_DUPLICATE = new PeeringErrorCode("EDGE_LOCATION_PEER_DUPLICATE");

        /// <summary>
        /// Constant INTERNAL_ERROR for PeeringErrorCode
        /// </summary>
        public static readonly PeeringErrorCode INTERNAL_ERROR = new PeeringErrorCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant INVALID_TRANSIT_GATEWAY_STATE for PeeringErrorCode
        /// </summary>
        public static readonly PeeringErrorCode INVALID_TRANSIT_GATEWAY_STATE = new PeeringErrorCode("INVALID_TRANSIT_GATEWAY_STATE");

        /// <summary>
        /// Constant MISSING_PERMISSIONS for PeeringErrorCode
        /// </summary>
        public static readonly PeeringErrorCode MISSING_PERMISSIONS = new PeeringErrorCode("MISSING_PERMISSIONS");

        /// <summary>
        /// Constant TRANSIT_GATEWAY_ENCRYPTION_NOT_SUPPORTED for PeeringErrorCode
        /// </summary>
        public static readonly PeeringErrorCode TRANSIT_GATEWAY_ENCRYPTION_NOT_SUPPORTED = new PeeringErrorCode("TRANSIT_GATEWAY_ENCRYPTION_NOT_SUPPORTED");

        /// <summary>
        /// Constant TRANSIT_GATEWAY_NOT_FOUND for PeeringErrorCode
        /// </summary>
        public static readonly PeeringErrorCode TRANSIT_GATEWAY_NOT_FOUND = new PeeringErrorCode("TRANSIT_GATEWAY_NOT_FOUND");

        /// <summary>
        /// Constant TRANSIT_GATEWAY_PEERS_LIMIT_EXCEEDED for PeeringErrorCode
        /// </summary>
        public static readonly PeeringErrorCode TRANSIT_GATEWAY_PEERS_LIMIT_EXCEEDED = new PeeringErrorCode("TRANSIT_GATEWAY_PEERS_LIMIT_EXCEEDED");

        /// <summary>
        /// Constructs a custom PeeringErrorCode for a value not among the defined constants.
        /// </summary>
        public PeeringErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PeeringErrorCode FindValue(string value)
        {
            return FindValue<PeeringErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PeeringErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PeeringState.
    /// </summary>
    public class PeeringState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for PeeringState
        /// </summary>
        public static readonly PeeringState AVAILABLE = new PeeringState("AVAILABLE");

        /// <summary>
        /// Constant CREATING for PeeringState
        /// </summary>
        public static readonly PeeringState CREATING = new PeeringState("CREATING");

        /// <summary>
        /// Constant DELETING for PeeringState
        /// </summary>
        public static readonly PeeringState DELETING = new PeeringState("DELETING");

        /// <summary>
        /// Constant FAILED for PeeringState
        /// </summary>
        public static readonly PeeringState FAILED = new PeeringState("FAILED");

        /// <summary>
        /// Constructs a custom PeeringState for a value not among the defined constants.
        /// </summary>
        public PeeringState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PeeringState FindValue(string value)
        {
            return FindValue<PeeringState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PeeringState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PeeringType.
    /// </summary>
    public class PeeringType : ConstantClass
    {
        /// <summary>
        /// Constant TRANSIT_GATEWAY for PeeringType
        /// </summary>
        public static readonly PeeringType TRANSIT_GATEWAY = new PeeringType("TRANSIT_GATEWAY");

        /// <summary>
        /// Constructs a custom PeeringType for a value not among the defined constants.
        /// </summary>
        public PeeringType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PeeringType FindValue(string value)
        {
            return FindValue<PeeringType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PeeringType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RouteAnalysisCompletionReasonCode.
    /// </summary>
    public class RouteAnalysisCompletionReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant BLACKHOLE_ROUTE_FOR_DESTINATION_FOUND for RouteAnalysisCompletionReasonCode
        /// </summary>
        public static readonly RouteAnalysisCompletionReasonCode BLACKHOLE_ROUTE_FOR_DESTINATION_FOUND = new RouteAnalysisCompletionReasonCode("BLACKHOLE_ROUTE_FOR_DESTINATION_FOUND");

        /// <summary>
        /// Constant CYCLIC_PATH_DETECTED for RouteAnalysisCompletionReasonCode
        /// </summary>
        public static readonly RouteAnalysisCompletionReasonCode CYCLIC_PATH_DETECTED = new RouteAnalysisCompletionReasonCode("CYCLIC_PATH_DETECTED");

        /// <summary>
        /// Constant INACTIVE_ROUTE_FOR_DESTINATION_FOUND for RouteAnalysisCompletionReasonCode
        /// </summary>
        public static readonly RouteAnalysisCompletionReasonCode INACTIVE_ROUTE_FOR_DESTINATION_FOUND = new RouteAnalysisCompletionReasonCode("INACTIVE_ROUTE_FOR_DESTINATION_FOUND");

        /// <summary>
        /// Constant MAX_HOPS_EXCEEDED for RouteAnalysisCompletionReasonCode
        /// </summary>
        public static readonly RouteAnalysisCompletionReasonCode MAX_HOPS_EXCEEDED = new RouteAnalysisCompletionReasonCode("MAX_HOPS_EXCEEDED");

        /// <summary>
        /// Constant NO_DESTINATION_ARN_PROVIDED for RouteAnalysisCompletionReasonCode
        /// </summary>
        public static readonly RouteAnalysisCompletionReasonCode NO_DESTINATION_ARN_PROVIDED = new RouteAnalysisCompletionReasonCode("NO_DESTINATION_ARN_PROVIDED");

        /// <summary>
        /// Constant POSSIBLE_MIDDLEBOX for RouteAnalysisCompletionReasonCode
        /// </summary>
        public static readonly RouteAnalysisCompletionReasonCode POSSIBLE_MIDDLEBOX = new RouteAnalysisCompletionReasonCode("POSSIBLE_MIDDLEBOX");

        /// <summary>
        /// Constant ROUTE_NOT_FOUND for RouteAnalysisCompletionReasonCode
        /// </summary>
        public static readonly RouteAnalysisCompletionReasonCode ROUTE_NOT_FOUND = new RouteAnalysisCompletionReasonCode("ROUTE_NOT_FOUND");

        /// <summary>
        /// Constant TRANSIT_GATEWAY_ATTACHMENT_ATTACH_ARN_NO_MATCH for RouteAnalysisCompletionReasonCode
        /// </summary>
        public static readonly RouteAnalysisCompletionReasonCode TRANSIT_GATEWAY_ATTACHMENT_ATTACH_ARN_NO_MATCH = new RouteAnalysisCompletionReasonCode("TRANSIT_GATEWAY_ATTACHMENT_ATTACH_ARN_NO_MATCH");

        /// <summary>
        /// Constant TRANSIT_GATEWAY_ATTACHMENT_NOT_FOUND for RouteAnalysisCompletionReasonCode
        /// </summary>
        public static readonly RouteAnalysisCompletionReasonCode TRANSIT_GATEWAY_ATTACHMENT_NOT_FOUND = new RouteAnalysisCompletionReasonCode("TRANSIT_GATEWAY_ATTACHMENT_NOT_FOUND");

        /// <summary>
        /// Constant TRANSIT_GATEWAY_ATTACHMENT_NOT_IN_TRANSIT_GATEWAY for RouteAnalysisCompletionReasonCode
        /// </summary>
        public static readonly RouteAnalysisCompletionReasonCode TRANSIT_GATEWAY_ATTACHMENT_NOT_IN_TRANSIT_GATEWAY = new RouteAnalysisCompletionReasonCode("TRANSIT_GATEWAY_ATTACHMENT_NOT_IN_TRANSIT_GATEWAY");

        /// <summary>
        /// Constant TRANSIT_GATEWAY_ATTACHMENT_STABLE_ROUTE_TABLE_NOT_FOUND for RouteAnalysisCompletionReasonCode
        /// </summary>
        public static readonly RouteAnalysisCompletionReasonCode TRANSIT_GATEWAY_ATTACHMENT_STABLE_ROUTE_TABLE_NOT_FOUND = new RouteAnalysisCompletionReasonCode("TRANSIT_GATEWAY_ATTACHMENT_STABLE_ROUTE_TABLE_NOT_FOUND");

        /// <summary>
        /// Constructs a custom RouteAnalysisCompletionReasonCode for a value not among the defined constants.
        /// </summary>
        public RouteAnalysisCompletionReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RouteAnalysisCompletionReasonCode FindValue(string value)
        {
            return FindValue<RouteAnalysisCompletionReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RouteAnalysisCompletionReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RouteAnalysisCompletionResultCode.
    /// </summary>
    public class RouteAnalysisCompletionResultCode : ConstantClass
    {
        /// <summary>
        /// Constant CONNECTED for RouteAnalysisCompletionResultCode
        /// </summary>
        public static readonly RouteAnalysisCompletionResultCode CONNECTED = new RouteAnalysisCompletionResultCode("CONNECTED");

        /// <summary>
        /// Constant NOT_CONNECTED for RouteAnalysisCompletionResultCode
        /// </summary>
        public static readonly RouteAnalysisCompletionResultCode NOT_CONNECTED = new RouteAnalysisCompletionResultCode("NOT_CONNECTED");

        /// <summary>
        /// Constructs a custom RouteAnalysisCompletionResultCode for a value not among the defined constants.
        /// </summary>
        public RouteAnalysisCompletionResultCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RouteAnalysisCompletionResultCode FindValue(string value)
        {
            return FindValue<RouteAnalysisCompletionResultCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RouteAnalysisCompletionResultCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RouteAnalysisStatus.
    /// </summary>
    public class RouteAnalysisStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for RouteAnalysisStatus
        /// </summary>
        public static readonly RouteAnalysisStatus COMPLETED = new RouteAnalysisStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for RouteAnalysisStatus
        /// </summary>
        public static readonly RouteAnalysisStatus FAILED = new RouteAnalysisStatus("FAILED");

        /// <summary>
        /// Constant RUNNING for RouteAnalysisStatus
        /// </summary>
        public static readonly RouteAnalysisStatus RUNNING = new RouteAnalysisStatus("RUNNING");

        /// <summary>
        /// Constructs a custom RouteAnalysisStatus for a value not among the defined constants.
        /// </summary>
        public RouteAnalysisStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RouteAnalysisStatus FindValue(string value)
        {
            return FindValue<RouteAnalysisStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RouteAnalysisStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RouteState.
    /// </summary>
    public class RouteState : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for RouteState
        /// </summary>
        public static readonly RouteState ACTIVE = new RouteState("ACTIVE");

        /// <summary>
        /// Constant BLACKHOLE for RouteState
        /// </summary>
        public static readonly RouteState BLACKHOLE = new RouteState("BLACKHOLE");

        /// <summary>
        /// Constant PENDING_DEPLOYMENT for RouteState
        /// </summary>
        public static readonly RouteState PENDING_DEPLOYMENT = new RouteState("PENDING_DEPLOYMENT");

        /// <summary>
        /// Constructs a custom RouteState for a value not among the defined constants.
        /// </summary>
        public RouteState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RouteState FindValue(string value)
        {
            return FindValue<RouteState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RouteState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RouteTableType.
    /// </summary>
    public class RouteTableType : ConstantClass
    {
        /// <summary>
        /// Constant CORE_NETWORK_SEGMENT for RouteTableType
        /// </summary>
        public static readonly RouteTableType CORE_NETWORK_SEGMENT = new RouteTableType("CORE_NETWORK_SEGMENT");

        /// <summary>
        /// Constant NETWORK_FUNCTION_GROUP for RouteTableType
        /// </summary>
        public static readonly RouteTableType NETWORK_FUNCTION_GROUP = new RouteTableType("NETWORK_FUNCTION_GROUP");

        /// <summary>
        /// Constant TRANSIT_GATEWAY_ROUTE_TABLE for RouteTableType
        /// </summary>
        public static readonly RouteTableType TRANSIT_GATEWAY_ROUTE_TABLE = new RouteTableType("TRANSIT_GATEWAY_ROUTE_TABLE");

        /// <summary>
        /// Constructs a custom RouteTableType for a value not among the defined constants.
        /// </summary>
        public RouteTableType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RouteTableType FindValue(string value)
        {
            return FindValue<RouteTableType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RouteTableType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RouteType.
    /// </summary>
    public class RouteType : ConstantClass
    {
        /// <summary>
        /// Constant PROPAGATED for RouteType
        /// </summary>
        public static readonly RouteType PROPAGATED = new RouteType("PROPAGATED");

        /// <summary>
        /// Constant STATIC for RouteType
        /// </summary>
        public static readonly RouteType STATIC = new RouteType("STATIC");

        /// <summary>
        /// Constant SYSTEM for RouteType
        /// </summary>
        public static readonly RouteType SYSTEM = new RouteType("SYSTEM");

        /// <summary>
        /// Constructs a custom RouteType for a value not among the defined constants.
        /// </summary>
        public RouteType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RouteType FindValue(string value)
        {
            return FindValue<RouteType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RouteType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RoutingPolicyDirection.
    /// </summary>
    public class RoutingPolicyDirection : ConstantClass
    {
        /// <summary>
        /// Constant Inbound for RoutingPolicyDirection
        /// </summary>
        public static readonly RoutingPolicyDirection Inbound = new RoutingPolicyDirection("inbound");

        /// <summary>
        /// Constant Outbound for RoutingPolicyDirection
        /// </summary>
        public static readonly RoutingPolicyDirection Outbound = new RoutingPolicyDirection("outbound");

        /// <summary>
        /// Constructs a custom RoutingPolicyDirection for a value not among the defined constants.
        /// </summary>
        public RoutingPolicyDirection(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RoutingPolicyDirection FindValue(string value)
        {
            return FindValue<RoutingPolicyDirection>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RoutingPolicyDirection(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SegmentActionServiceInsertion.
    /// </summary>
    public class SegmentActionServiceInsertion : ConstantClass
    {
        /// <summary>
        /// Constant SendTo for SegmentActionServiceInsertion
        /// </summary>
        public static readonly SegmentActionServiceInsertion SendTo = new SegmentActionServiceInsertion("send-to");

        /// <summary>
        /// Constant SendVia for SegmentActionServiceInsertion
        /// </summary>
        public static readonly SegmentActionServiceInsertion SendVia = new SegmentActionServiceInsertion("send-via");

        /// <summary>
        /// Constructs a custom SegmentActionServiceInsertion for a value not among the defined constants.
        /// </summary>
        public SegmentActionServiceInsertion(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SegmentActionServiceInsertion FindValue(string value)
        {
            return FindValue<SegmentActionServiceInsertion>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SegmentActionServiceInsertion(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SendViaMode.
    /// </summary>
    public class SendViaMode : ConstantClass
    {
        /// <summary>
        /// Constant DualHop for SendViaMode
        /// </summary>
        public static readonly SendViaMode DualHop = new SendViaMode("dual-hop");

        /// <summary>
        /// Constant SingleHop for SendViaMode
        /// </summary>
        public static readonly SendViaMode SingleHop = new SendViaMode("single-hop");

        /// <summary>
        /// Constructs a custom SendViaMode for a value not among the defined constants.
        /// </summary>
        public SendViaMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SendViaMode FindValue(string value)
        {
            return FindValue<SendViaMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SendViaMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SiteState.
    /// </summary>
    public class SiteState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for SiteState
        /// </summary>
        public static readonly SiteState AVAILABLE = new SiteState("AVAILABLE");

        /// <summary>
        /// Constant DELETING for SiteState
        /// </summary>
        public static readonly SiteState DELETING = new SiteState("DELETING");

        /// <summary>
        /// Constant PENDING for SiteState
        /// </summary>
        public static readonly SiteState PENDING = new SiteState("PENDING");

        /// <summary>
        /// Constant UPDATING for SiteState
        /// </summary>
        public static readonly SiteState UPDATING = new SiteState("UPDATING");

        /// <summary>
        /// Constructs a custom SiteState for a value not among the defined constants.
        /// </summary>
        public SiteState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SiteState FindValue(string value)
        {
            return FindValue<SiteState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SiteState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SseConnectPartnerLinkStatus.
    /// </summary>
    public class SseConnectPartnerLinkStatus : ConstantClass
    {
        /// <summary>
        /// Constant LINKED for SseConnectPartnerLinkStatus
        /// </summary>
        public static readonly SseConnectPartnerLinkStatus LINKED = new SseConnectPartnerLinkStatus("LINKED");

        /// <summary>
        /// Constant NOT_LINKED for SseConnectPartnerLinkStatus
        /// </summary>
        public static readonly SseConnectPartnerLinkStatus NOT_LINKED = new SseConnectPartnerLinkStatus("NOT_LINKED");

        /// <summary>
        /// Constant PENDING for SseConnectPartnerLinkStatus
        /// </summary>
        public static readonly SseConnectPartnerLinkStatus PENDING = new SseConnectPartnerLinkStatus("PENDING");

        /// <summary>
        /// Constructs a custom SseConnectPartnerLinkStatus for a value not among the defined constants.
        /// </summary>
        public SseConnectPartnerLinkStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SseConnectPartnerLinkStatus FindValue(string value)
        {
            return FindValue<SseConnectPartnerLinkStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SseConnectPartnerLinkStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SseConnectPeerHealthStatus.
    /// </summary>
    public class SseConnectPeerHealthStatus : ConstantClass
    {
        /// <summary>
        /// Constant HEALTHY for SseConnectPeerHealthStatus
        /// </summary>
        public static readonly SseConnectPeerHealthStatus HEALTHY = new SseConnectPeerHealthStatus("HEALTHY");

        /// <summary>
        /// Constant UNHEALTHY for SseConnectPeerHealthStatus
        /// </summary>
        public static readonly SseConnectPeerHealthStatus UNHEALTHY = new SseConnectPeerHealthStatus("UNHEALTHY");

        /// <summary>
        /// Constructs a custom SseConnectPeerHealthStatus for a value not among the defined constants.
        /// </summary>
        public SseConnectPeerHealthStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SseConnectPeerHealthStatus FindValue(string value)
        {
            return FindValue<SseConnectPeerHealthStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SseConnectPeerHealthStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SseConnectRouteSource.
    /// </summary>
    public class SseConnectRouteSource : ConstantClass
    {
        /// <summary>
        /// Constant ATTACHED_NETWORK for SseConnectRouteSource
        /// </summary>
        public static readonly SseConnectRouteSource ATTACHED_NETWORK = new SseConnectRouteSource("ATTACHED_NETWORK");

        /// <summary>
        /// Constant SSE for SseConnectRouteSource
        /// </summary>
        public static readonly SseConnectRouteSource SSE = new SseConnectRouteSource("SSE");

        /// <summary>
        /// Constructs a custom SseConnectRouteSource for a value not among the defined constants.
        /// </summary>
        public SseConnectRouteSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SseConnectRouteSource FindValue(string value)
        {
            return FindValue<SseConnectRouteSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SseConnectRouteSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SseConnectState.
    /// </summary>
    public class SseConnectState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for SseConnectState
        /// </summary>
        public static readonly SseConnectState AVAILABLE = new SseConnectState("AVAILABLE");

        /// <summary>
        /// Constant CREATING for SseConnectState
        /// </summary>
        public static readonly SseConnectState CREATING = new SseConnectState("CREATING");

        /// <summary>
        /// Constant DELETED for SseConnectState
        /// </summary>
        public static readonly SseConnectState DELETED = new SseConnectState("DELETED");

        /// <summary>
        /// Constant DELETING for SseConnectState
        /// </summary>
        public static readonly SseConnectState DELETING = new SseConnectState("DELETING");

        /// <summary>
        /// Constant FAILED for SseConnectState
        /// </summary>
        public static readonly SseConnectState FAILED = new SseConnectState("FAILED");

        /// <summary>
        /// Constant UPDATING for SseConnectState
        /// </summary>
        public static readonly SseConnectState UPDATING = new SseConnectState("UPDATING");

        /// <summary>
        /// Constructs a custom SseConnectState for a value not among the defined constants.
        /// </summary>
        public SseConnectState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SseConnectState FindValue(string value)
        {
            return FindValue<SseConnectState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SseConnectState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SseConnectTransitGatewayAttachmentState.
    /// </summary>
    public class SseConnectTransitGatewayAttachmentState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for SseConnectTransitGatewayAttachmentState
        /// </summary>
        public static readonly SseConnectTransitGatewayAttachmentState AVAILABLE = new SseConnectTransitGatewayAttachmentState("AVAILABLE");

        /// <summary>
        /// Constant CREATING for SseConnectTransitGatewayAttachmentState
        /// </summary>
        public static readonly SseConnectTransitGatewayAttachmentState CREATING = new SseConnectTransitGatewayAttachmentState("CREATING");

        /// <summary>
        /// Constant DELETED for SseConnectTransitGatewayAttachmentState
        /// </summary>
        public static readonly SseConnectTransitGatewayAttachmentState DELETED = new SseConnectTransitGatewayAttachmentState("DELETED");

        /// <summary>
        /// Constant DELETING for SseConnectTransitGatewayAttachmentState
        /// </summary>
        public static readonly SseConnectTransitGatewayAttachmentState DELETING = new SseConnectTransitGatewayAttachmentState("DELETING");

        /// <summary>
        /// Constant FAILED for SseConnectTransitGatewayAttachmentState
        /// </summary>
        public static readonly SseConnectTransitGatewayAttachmentState FAILED = new SseConnectTransitGatewayAttachmentState("FAILED");

        /// <summary>
        /// Constant PENDING_ATTACHMENT_ACCEPTANCE for SseConnectTransitGatewayAttachmentState
        /// </summary>
        public static readonly SseConnectTransitGatewayAttachmentState PENDING_ATTACHMENT_ACCEPTANCE = new SseConnectTransitGatewayAttachmentState("PENDING_ATTACHMENT_ACCEPTANCE");

        /// <summary>
        /// Constant REJECTED for SseConnectTransitGatewayAttachmentState
        /// </summary>
        public static readonly SseConnectTransitGatewayAttachmentState REJECTED = new SseConnectTransitGatewayAttachmentState("REJECTED");

        /// <summary>
        /// Constant UPDATING for SseConnectTransitGatewayAttachmentState
        /// </summary>
        public static readonly SseConnectTransitGatewayAttachmentState UPDATING = new SseConnectTransitGatewayAttachmentState("UPDATING");

        /// <summary>
        /// Constructs a custom SseConnectTransitGatewayAttachmentState for a value not among the defined constants.
        /// </summary>
        public SseConnectTransitGatewayAttachmentState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SseConnectTransitGatewayAttachmentState FindValue(string value)
        {
            return FindValue<SseConnectTransitGatewayAttachmentState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SseConnectTransitGatewayAttachmentState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SseConnectTransitGatewayAttachmentStateReasonCode.
    /// </summary>
    public class SseConnectTransitGatewayAttachmentStateReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant TRANSIT_GATEWAY_OWNER_REJECTED for SseConnectTransitGatewayAttachmentStateReasonCode
        /// </summary>
        public static readonly SseConnectTransitGatewayAttachmentStateReasonCode TRANSIT_GATEWAY_OWNER_REJECTED = new SseConnectTransitGatewayAttachmentStateReasonCode("TRANSIT_GATEWAY_OWNER_REJECTED");

        /// <summary>
        /// Constructs a custom SseConnectTransitGatewayAttachmentStateReasonCode for a value not among the defined constants.
        /// </summary>
        public SseConnectTransitGatewayAttachmentStateReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SseConnectTransitGatewayAttachmentStateReasonCode FindValue(string value)
        {
            return FindValue<SseConnectTransitGatewayAttachmentStateReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SseConnectTransitGatewayAttachmentStateReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SseLicenseModel.
    /// </summary>
    public class SseLicenseModel : ConstantClass
    {
        /// <summary>
        /// Constant AWS_MARKETPLACE for SseLicenseModel
        /// </summary>
        public static readonly SseLicenseModel AWS_MARKETPLACE = new SseLicenseModel("AWS_MARKETPLACE");

        /// <summary>
        /// Constant BRING_YOUR_OWN_LICENSE for SseLicenseModel
        /// </summary>
        public static readonly SseLicenseModel BRING_YOUR_OWN_LICENSE = new SseLicenseModel("BRING_YOUR_OWN_LICENSE");

        /// <summary>
        /// Constructs a custom SseLicenseModel for a value not among the defined constants.
        /// </summary>
        public SseLicenseModel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SseLicenseModel FindValue(string value)
        {
            return FindValue<SseLicenseModel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SseLicenseModel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SseRouteType.
    /// </summary>
    public class SseRouteType : ConstantClass
    {
        /// <summary>
        /// Constant DEFAULT for SseRouteType
        /// </summary>
        public static readonly SseRouteType DEFAULT = new SseRouteType("DEFAULT");

        /// <summary>
        /// Constant SNAT for SseRouteType
        /// </summary>
        public static readonly SseRouteType SNAT = new SseRouteType("SNAT");

        /// <summary>
        /// Constructs a custom SseRouteType for a value not among the defined constants.
        /// </summary>
        public SseRouteType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SseRouteType FindValue(string value)
        {
            return FindValue<SseRouteType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SseRouteType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TransitGatewayConnectPeerAssociationState.
    /// </summary>
    public class TransitGatewayConnectPeerAssociationState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for TransitGatewayConnectPeerAssociationState
        /// </summary>
        public static readonly TransitGatewayConnectPeerAssociationState AVAILABLE = new TransitGatewayConnectPeerAssociationState("AVAILABLE");

        /// <summary>
        /// Constant DELETED for TransitGatewayConnectPeerAssociationState
        /// </summary>
        public static readonly TransitGatewayConnectPeerAssociationState DELETED = new TransitGatewayConnectPeerAssociationState("DELETED");

        /// <summary>
        /// Constant DELETING for TransitGatewayConnectPeerAssociationState
        /// </summary>
        public static readonly TransitGatewayConnectPeerAssociationState DELETING = new TransitGatewayConnectPeerAssociationState("DELETING");

        /// <summary>
        /// Constant PENDING for TransitGatewayConnectPeerAssociationState
        /// </summary>
        public static readonly TransitGatewayConnectPeerAssociationState PENDING = new TransitGatewayConnectPeerAssociationState("PENDING");

        /// <summary>
        /// Constructs a custom TransitGatewayConnectPeerAssociationState for a value not among the defined constants.
        /// </summary>
        public TransitGatewayConnectPeerAssociationState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TransitGatewayConnectPeerAssociationState FindValue(string value)
        {
            return FindValue<TransitGatewayConnectPeerAssociationState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TransitGatewayConnectPeerAssociationState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TransitGatewayRegistrationState.
    /// </summary>
    public class TransitGatewayRegistrationState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for TransitGatewayRegistrationState
        /// </summary>
        public static readonly TransitGatewayRegistrationState AVAILABLE = new TransitGatewayRegistrationState("AVAILABLE");

        /// <summary>
        /// Constant DELETED for TransitGatewayRegistrationState
        /// </summary>
        public static readonly TransitGatewayRegistrationState DELETED = new TransitGatewayRegistrationState("DELETED");

        /// <summary>
        /// Constant DELETING for TransitGatewayRegistrationState
        /// </summary>
        public static readonly TransitGatewayRegistrationState DELETING = new TransitGatewayRegistrationState("DELETING");

        /// <summary>
        /// Constant FAILED for TransitGatewayRegistrationState
        /// </summary>
        public static readonly TransitGatewayRegistrationState FAILED = new TransitGatewayRegistrationState("FAILED");

        /// <summary>
        /// Constant PENDING for TransitGatewayRegistrationState
        /// </summary>
        public static readonly TransitGatewayRegistrationState PENDING = new TransitGatewayRegistrationState("PENDING");

        /// <summary>
        /// Constructs a custom TransitGatewayRegistrationState for a value not among the defined constants.
        /// </summary>
        public TransitGatewayRegistrationState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TransitGatewayRegistrationState FindValue(string value)
        {
            return FindValue<TransitGatewayRegistrationState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TransitGatewayRegistrationState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TunnelProtocol.
    /// </summary>
    public class TunnelProtocol : ConstantClass
    {
        /// <summary>
        /// Constant GRE for TunnelProtocol
        /// </summary>
        public static readonly TunnelProtocol GRE = new TunnelProtocol("GRE");

        /// <summary>
        /// Constant NO_ENCAP for TunnelProtocol
        /// </summary>
        public static readonly TunnelProtocol NO_ENCAP = new TunnelProtocol("NO_ENCAP");

        /// <summary>
        /// Constructs a custom TunnelProtocol for a value not among the defined constants.
        /// </summary>
        public TunnelProtocol(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TunnelProtocol FindValue(string value)
        {
            return FindValue<TunnelProtocol>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TunnelProtocol(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ValidationExceptionReason.
    /// </summary>
    public class ValidationExceptionReason : ConstantClass
    {
        /// <summary>
        /// Constant CannotParse for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason CannotParse = new ValidationExceptionReason("CannotParse");

        /// <summary>
        /// Constant FieldValidationFailed for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason FieldValidationFailed = new ValidationExceptionReason("FieldValidationFailed");

        /// <summary>
        /// Constant Other for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason Other = new ValidationExceptionReason("Other");

        /// <summary>
        /// Constant UnknownOperation for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason UnknownOperation = new ValidationExceptionReason("UnknownOperation");

        /// <summary>
        /// Constructs a custom ValidationExceptionReason for a value not among the defined constants.
        /// </summary>
        public ValidationExceptionReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ValidationExceptionReason FindValue(string value)
        {
            return FindValue<ValidationExceptionReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ValidationExceptionReason(string value)
        {
            return FindValue(value);
        }
    }
}
