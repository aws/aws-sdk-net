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

using Amazon.RDS.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
#pragma warning disable CS0612,CS0618

namespace Amazon.RDS.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for DBCluster Object
    /// </summary>
    public partial class DBClusterUnmarshaller : IXmlUnmarshaller<DBCluster, XmlUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public DBCluster Unmarshall(XmlUnmarshallerContext context)
        {
            DBCluster unmarshalledObject = new DBCluster();
            int originalDepth = context.CurrentDepth;
            int targetDepth = originalDepth + 1;
            if (context.IsStartOfDocument)
            {
                targetDepth += 2;
            }

            while (context.Read())
            {
                if (context.IsStartElement || context.IsAttribute)
                {
                    if (context.TestExpression("ActivityStreamKinesisStreamName", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ActivityStreamKinesisStreamName = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ActivityStreamKmsKeyId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ActivityStreamKmsKeyId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ActivityStreamMode", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ActivityStreamMode = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ActivityStreamStatus", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ActivityStreamStatus = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("AllocatedStorage", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.AllocatedStorage = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("AssociatedRoles/DBClusterRole", targetDepth))
                    {
                        if (unmarshalledObject.AssociatedRoles == null)
                        {
                            unmarshalledObject.AssociatedRoles = new List<DBClusterRole>();
                        }
                        var unmarshaller = DBClusterRoleUnmarshaller.Instance;
                        unmarshalledObject.AssociatedRoles.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("AutoMinorVersionUpgrade", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.AutoMinorVersionUpgrade = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("AutomaticRestartTime", targetDepth))
                    {
                        var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                        unmarshalledObject.AutomaticRestartTime = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("AvailabilityZones/AvailabilityZone", targetDepth))
                    {
                        if (unmarshalledObject.AvailabilityZones == null)
                        {
                            unmarshalledObject.AvailabilityZones = new List<string>();
                        }
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.AvailabilityZones.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("AwsBackupRecoveryPointArn", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.AwsBackupRecoveryPointArn = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("BacktrackConsumedChangeRecords", targetDepth))
                    {
                        var unmarshaller = NullableLongUnmarshaller.Instance;
                        unmarshalledObject.BacktrackConsumedChangeRecords = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("BacktrackWindow", targetDepth))
                    {
                        var unmarshaller = NullableLongUnmarshaller.Instance;
                        unmarshalledObject.BacktrackWindow = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("BackupRetentionPeriod", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.BackupRetentionPeriod = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("Capacity", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.Capacity = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("CertificateDetails", targetDepth))
                    {
                        var unmarshaller = CertificateDetailsUnmarshaller.Instance;
                        unmarshalledObject.CertificateDetails = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("CharacterSetName", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.CharacterSetName = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("CloneGroupId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.CloneGroupId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ClusterCreateTime", targetDepth))
                    {
                        var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                        unmarshalledObject.ClusterCreateTime = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ClusterScalabilityType", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ClusterScalabilityType = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("CopyTagsToSnapshot", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.CopyTagsToSnapshot = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("CrossAccountClone", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.CrossAccountClone = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("CustomDataGroupPresent", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.CustomDataGroupPresent = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("CustomEndpoints/member", targetDepth))
                    {
                        if (unmarshalledObject.CustomEndpoints == null)
                        {
                            unmarshalledObject.CustomEndpoints = new List<string>();
                        }
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.CustomEndpoints.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("DBClusterArn", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DBClusterArn = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DBClusterGroupIdentifier", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DBClusterGroupIdentifier = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DBClusterGroupUpgradeWave", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.DBClusterGroupUpgradeWave = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DBClusterIdentifier", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DBClusterIdentifier = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DBClusterInstanceClass", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DBClusterInstanceClass = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DBClusterMembers/DBClusterMember", targetDepth))
                    {
                        if (unmarshalledObject.DBClusterMembers == null)
                        {
                            unmarshalledObject.DBClusterMembers = new List<DBClusterMember>();
                        }
                        var unmarshaller = DBClusterMemberUnmarshaller.Instance;
                        unmarshalledObject.DBClusterMembers.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("DBClusterOptionGroupMemberships/DBClusterOptionGroup", targetDepth))
                    {
                        if (unmarshalledObject.DBClusterOptionGroupMemberships == null)
                        {
                            unmarshalledObject.DBClusterOptionGroupMemberships = new List<DBClusterOptionGroupStatus>();
                        }
                        var unmarshaller = DBClusterOptionGroupStatusUnmarshaller.Instance;
                        unmarshalledObject.DBClusterOptionGroupMemberships.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("DBClusterParameterGroup", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DBClusterParameterGroup = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DBSubnetGroup", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DBSubnetGroup = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DBSystemId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DBSystemId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DataGroupDomainIdentifier", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DataGroupDomainIdentifier = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DatabaseInsightsMode", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DatabaseInsightsMode = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DatabaseName", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DatabaseName = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DbClusterResourceId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DbClusterResourceId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DeletionProtection", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.DeletionProtection = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DomainMemberships/DomainMembership", targetDepth))
                    {
                        if (unmarshalledObject.DomainMemberships == null)
                        {
                            unmarshalledObject.DomainMemberships = new List<DomainMembership>();
                        }
                        var unmarshaller = DomainMembershipUnmarshaller.Instance;
                        unmarshalledObject.DomainMemberships.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("EarliestBacktrackTime", targetDepth))
                    {
                        var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                        unmarshalledObject.EarliestBacktrackTime = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("EarliestRestorableTime", targetDepth))
                    {
                        var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                        unmarshalledObject.EarliestRestorableTime = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("EnabledCloudwatchLogsExports/member", targetDepth))
                    {
                        if (unmarshalledObject.EnabledCloudwatchLogsExports == null)
                        {
                            unmarshalledObject.EnabledCloudwatchLogsExports = new List<string>();
                        }
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.EnabledCloudwatchLogsExports.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("Endpoint", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Endpoint = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("Engine", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Engine = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("EngineLifecycleSupport", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.EngineLifecycleSupport = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("EngineMode", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.EngineMode = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("EngineVersion", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.EngineVersion = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("GlobalClusterIdentifier", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.GlobalClusterIdentifier = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("GlobalWriteForwardingRequested", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.GlobalWriteForwardingRequested = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("GlobalWriteForwardingStatus", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.GlobalWriteForwardingStatus = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("HostedZoneId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.HostedZoneId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("HttpEndpointEnabled", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.HttpEndpointEnabled = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("IAMDatabaseAuthenticationEnabled", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.IAMDatabaseAuthenticationEnabled = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("IOOptimizedNextAllowedModificationTime", targetDepth))
                    {
                        var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                        unmarshalledObject.IOOptimizedNextAllowedModificationTime = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("InternetAccessGatewayEnabled", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.InternetAccessGatewayEnabled = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("Iops", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.Iops = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("KmsKeyId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.KmsKeyId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("LatestRestorableTime", targetDepth))
                    {
                        var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                        unmarshalledObject.LatestRestorableTime = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("LimitlessDatabase", targetDepth))
                    {
                        var unmarshaller = LimitlessDatabaseUnmarshaller.Instance;
                        unmarshalledObject.LimitlessDatabase = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("LocalWriteForwardingStatus", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.LocalWriteForwardingStatus = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("MasterUserSecret", targetDepth))
                    {
                        var unmarshaller = MasterUserSecretUnmarshaller.Instance;
                        unmarshalledObject.MasterUserSecret = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("MasterUsername", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.MasterUsername = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("MonitoringInterval", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.MonitoringInterval = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("MonitoringRoleArn", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.MonitoringRoleArn = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("MultiAZ", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.MultiAZ = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("NetworkType", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.NetworkType = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("PendingModifiedValues", targetDepth))
                    {
                        var unmarshaller = ClusterPendingModifiedValuesUnmarshaller.Instance;
                        unmarshalledObject.PendingModifiedValues = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("PercentProgress", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.PercentProgress = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("PerformanceInsightsEnabled", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.PerformanceInsightsEnabled = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("PerformanceInsightsKMSKeyId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.PerformanceInsightsKMSKeyId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("PerformanceInsightsRetentionPeriod", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.PerformanceInsightsRetentionPeriod = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("Port", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.Port = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("PreferredBackupWindow", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.PreferredBackupWindow = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("PreferredMaintenanceWindow", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.PreferredMaintenanceWindow = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("PubliclyAccessible", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.PubliclyAccessible = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("RdsCustomClusterConfiguration", targetDepth))
                    {
                        var unmarshaller = RdsCustomClusterConfigurationUnmarshaller.Instance;
                        unmarshalledObject.RdsCustomClusterConfiguration = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ReadReplicaIdentifiers/ReadReplicaIdentifier", targetDepth))
                    {
                        if (unmarshalledObject.ReadReplicaIdentifiers == null)
                        {
                            unmarshalledObject.ReadReplicaIdentifiers = new List<string>();
                        }
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ReadReplicaIdentifiers.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("ReaderEndpoint", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ReaderEndpoint = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ReplicationSourceIdentifier", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ReplicationSourceIdentifier = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ScalingConfigurationInfo", targetDepth))
                    {
                        var unmarshaller = ScalingConfigurationInfoUnmarshaller.Instance;
                        unmarshalledObject.ScalingConfigurationInfo = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ServerlessV2PlatformVersion", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ServerlessV2PlatformVersion = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ServerlessV2ScalingConfiguration", targetDepth))
                    {
                        var unmarshaller = ServerlessV2ScalingConfigurationInfoUnmarshaller.Instance;
                        unmarshalledObject.ServerlessV2ScalingConfiguration = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("Status", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Status = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("StatusInfos/DBClusterStatusInfo", targetDepth))
                    {
                        if (unmarshalledObject.StatusInfos == null)
                        {
                            unmarshalledObject.StatusInfos = new List<DBClusterStatusInfo>();
                        }
                        var unmarshaller = DBClusterStatusInfoUnmarshaller.Instance;
                        unmarshalledObject.StatusInfos.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("StorageEncrypted", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.StorageEncrypted = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("StorageEncryptionType", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.StorageEncryptionType = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("StorageThroughput", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.StorageThroughput = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("StorageType", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.StorageType = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("TagList/Tag", targetDepth))
                    {
                        if (unmarshalledObject.TagList == null)
                        {
                            unmarshalledObject.TagList = new List<Tag>();
                        }
                        var unmarshaller = TagUnmarshaller.Instance;
                        unmarshalledObject.TagList.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("UpgradeRolloutOrder", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.UpgradeRolloutOrder = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("VPCNetworkingEnabled", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.VPCNetworkingEnabled = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("VpcSecurityGroups/VpcSecurityGroupMembership", targetDepth))
                    {
                        if (unmarshalledObject.VpcSecurityGroups == null)
                        {
                            unmarshalledObject.VpcSecurityGroups = new List<VpcSecurityGroupMembership>();
                        }
                        var unmarshaller = VpcSecurityGroupMembershipUnmarshaller.Instance;
                        unmarshalledObject.VpcSecurityGroups.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }
                }
                else if (context.IsEndElement && context.CurrentDepth < originalDepth)
                {
                    return unmarshalledObject;
                }
            }

            return unmarshalledObject;
        }

        private static DBClusterUnmarshaller _instance = new DBClusterUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static DBClusterUnmarshaller Instance => _instance;
    }
}
