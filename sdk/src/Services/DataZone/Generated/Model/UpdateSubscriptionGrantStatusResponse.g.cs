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

namespace Amazon.DataZone.Model
{
    /// <summary>
    /// This is the response object from the UpdateSubscriptionGrantStatus operation.
    /// </summary>
    public partial class UpdateSubscriptionGrantStatusResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Assets. 
        /// <para>
        /// The details of the asset for which the subscription grant is created.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<SubscribedAsset> Assets { get; set; } = AWSConfigs.InitializeCollections ? new List<SubscribedAsset>() : null;

        /// <summary>
        /// Checks to see if the Assets property is set.
        /// </summary>
        internal bool IsSetAssets() => this.Assets != null && (this.Assets.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The timestamp of when the subscription grant status was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property CreatedBy. 
        /// <para>
        /// The Amazon DataZone domain user who created the subscription grant status.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string CreatedBy { get; set; }

        /// <summary>
        /// Checks to see if the CreatedBy property is set.
        /// </summary>
        internal bool IsSetCreatedBy() => this.CreatedBy != null;

        /// <summary>
        /// Gets and sets the property DomainId. 
        /// <para>
        /// The identifier of the Amazon DataZone domain in which a subscription grant status
        /// is to be updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string DomainId { get; set; }

        /// <summary>
        /// Checks to see if the DomainId property is set.
        /// </summary>
        internal bool IsSetDomainId() => this.DomainId != null;

        /// <summary>
        /// Gets and sets the property EnvironmentId. 
        /// <para>
        /// The ID of the environment in which the subscription grant is updated.
        /// </para>
        /// </summary>
        public string EnvironmentId { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentId property is set.
        /// </summary>
        internal bool IsSetEnvironmentId() => this.EnvironmentId != null;

        /// <summary>
        /// Gets and sets the property GrantedEntity. 
        /// <para>
        /// The granted entity to be updated as part of the <c>UpdateSubscriptionGrantStatus</c>
        /// action.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public GrantedEntity GrantedEntity { get; set; }

        /// <summary>
        /// Checks to see if the GrantedEntity property is set.
        /// </summary>
        internal bool IsSetGrantedEntity() => this.GrantedEntity != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The identifier of the subscription grant.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status to be updated as part of the <c>UpdateSubscriptionGrantStatus</c> action.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SubscriptionGrantOverallStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property SubscribedLocation. 
        /// <para>
        /// The location in which the subscription grant is fulfilled.
        /// </para>
        /// </summary>
        public SubscribedLocation SubscribedLocation { get; set; }

        /// <summary>
        /// Checks to see if the SubscribedLocation property is set.
        /// </summary>
        internal bool IsSetSubscribedLocation() => this.SubscribedLocation != null;

        /// <summary>
        /// Gets and sets the property SubscribedPrincipal. 
        /// <para>
        /// The principal that has the subscription grant.
        /// </para>
        /// </summary>
        public SubscribedPrincipal SubscribedPrincipal { get; set; }

        /// <summary>
        /// Checks to see if the SubscribedPrincipal property is set.
        /// </summary>
        internal bool IsSetSubscribedPrincipal() => this.SubscribedPrincipal != null;

        /// <summary>
        /// Gets and sets the property SubscriptionId. 
        /// <para>
        /// The identifier of the subscription.
        /// </para>
        /// </summary>
        [Obsolete("Multiple subscriptions can exist for a single grant")]
        public string SubscriptionId { get; set; }

        /// <summary>
        /// Checks to see if the SubscriptionId property is set.
        /// </summary>
        internal bool IsSetSubscriptionId() => this.SubscriptionId != null;

        /// <summary>
        /// Gets and sets the property SubscriptionTargetId. 
        /// <para>
        /// The identifier of the subscription target whose subscription grant status is to be
        /// updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string SubscriptionTargetId { get; set; }

        /// <summary>
        /// Checks to see if the SubscriptionTargetId property is set.
        /// </summary>
        internal bool IsSetSubscriptionTargetId() => this.SubscriptionTargetId != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The timestamp of when the subscription grant status is to be updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property UpdatedBy. 
        /// <para>
        /// The Amazon DataZone user who updated the subscription grant status.
        /// </para>
        /// </summary>
        public string UpdatedBy { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedBy property is set.
        /// </summary>
        internal bool IsSetUpdatedBy() => this.UpdatedBy != null;
    }
}
