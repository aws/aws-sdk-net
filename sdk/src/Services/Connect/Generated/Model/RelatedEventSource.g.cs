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

namespace Amazon.Connect.Model
{
    /// <summary>
    /// An event source that the metric joins onto its primary event source, or onto another
    /// related event source, to add attributes to the metric. Calculation components and
    /// metric filters read these attributes, qualified by the related event source's <c>Alias</c>.
    /// </summary>
    public partial class RelatedEventSource
    {
        /// <summary>
        /// Gets and sets the property Alias. 
        /// <para>
        /// The identifier for this related event source. This value qualifies the attributes
        /// contributed by the source, so it must be unique within the metric definition and distinct
        /// from the attribute names of the primary event source. Later related event sources
        /// can refer to this source by setting their <c>ParentAlias</c> to this value.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Alias { get; set; }

        /// <summary>
        /// Checks to see if the Alias property is set.
        /// </summary>
        internal bool IsSetAlias() => this.Alias != null;

        /// <summary>
        /// Gets and sets the property Conditions. 
        /// <para>
        /// The conditions on the related event source's attributes that determine which related
        /// rows belong to each row of the primary event source.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 5)]
        public List<RelatedEventSourceCondition> Conditions { get; set; } = AWSConfigs.InitializeCollections ? new List<RelatedEventSourceCondition>() : null;

        /// <summary>
        /// Checks to see if the Conditions property is set.
        /// </summary>
        internal bool IsSetConditions() => this.Conditions != null && (this.Conditions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ParentAlias. 
        /// <para>
        /// The <c>Alias</c> of an earlier related event source to join from. If omitted, the
        /// source is joined onto the metric's primary event source.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ParentAlias { get; set; }

        /// <summary>
        /// Checks to see if the ParentAlias property is set.
        /// </summary>
        internal bool IsSetParentAlias() => this.ParentAlias != null;

        /// <summary>
        /// Gets and sets the property Relationship. 
        /// <para>
        /// The relationship that joins this related event source. For example, <c>FLOW_EVENT.CONTACT</c>
        /// joins a flow event to its contact. Valid values: <c>CONTACT.EVALUATIONS</c>, <c>CONTACT.FLOW_EVENTS</c>,
        /// <c>EVALUATION.CONTACT</c>, and <c>FLOW_EVENT.CONTACT</c>. The relationship starts
        /// from the primary event source, or from the parent related event source if you provide
        /// <c>ParentAlias</c>. Several related event sources can use the same relationship, and
        /// each one is joined separately under its own <c>Alias</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string Relationship { get; set; }

        /// <summary>
        /// Checks to see if the Relationship property is set.
        /// </summary>
        internal bool IsSetRelationship() => this.Relationship != null;

        /// <summary>
        /// Gets and sets the property RelationshipCardinality. 
        /// <para>
        /// The cardinality of the relationship, derived from <c>Relationship</c>. Amazon Connect
        /// returns this value in responses and ignores it if you provide it in a request. Valid
        /// values: <c>TO_ONE</c> | <c>TO_MANY</c>.
        /// </para>
        /// </summary>
        public RelationshipCardinality RelationshipCardinality { get; set; }

        /// <summary>
        /// Checks to see if the RelationshipCardinality property is set.
        /// </summary>
        internal bool IsSetRelationshipCardinality() => this.RelationshipCardinality != null;

        /// <summary>
        /// Gets and sets the property RelationshipCardinalityReduction. 
        /// <para>
        /// How the metric reduces the related rows to a single value for each row of the primary
        /// event source. You can't provide this field for a <c>TO_ONE</c> relationship. It is
        /// optional for a <c>TO_MANY</c> relationship. If you don't provide it, the metric can
        /// read only <c>&lt;Alias&gt;.$COUNT</c> and <c>&lt;Alias&gt;.$EXISTS</c> from the related
        /// event source.
        /// </para>
        /// </summary>
        public RelationshipCardinalityReduction RelationshipCardinalityReduction { get; set; }

        /// <summary>
        /// Checks to see if the RelationshipCardinalityReduction property is set.
        /// </summary>
        internal bool IsSetRelationshipCardinalityReduction() => this.RelationshipCardinalityReduction != null;
    }
}
