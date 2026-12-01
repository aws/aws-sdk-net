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

namespace Amazon.Context.Model
{
    /// <summary>
    /// Filter on entity attributes: a single comparison, or <c>andAll</c> of comparisons
    /// that must all match.
    /// </summary>
    public partial class SearchFilter
    {
        /// <summary>
        /// Gets and sets the property AndAll. 
        /// <para>
        /// Matches entities that match every condition in the list. Specify 2 to 5 conditions.
        /// A condition in the list can't itself be an <c>andAll</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 2, Max = 5)]
        public List<SearchFilter> AndAll { get; set; } = AWSConfigs.InitializeCollections ? new List<SearchFilter>() : null;

        /// <summary>
        /// Checks to see if the AndAll property is set.
        /// </summary>
        internal bool IsSetAndAll() => this.AndAll != null && (this.AndAll.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property EqualTo. 
        /// <para>
        /// Matches entities whose attribute equals the value. The value must be a <c>stringValue</c>,
        /// <c>numberValue</c>, or <c>booleanValue</c>.
        /// </para>
        /// </summary>
        public FilterAttribute EqualTo { get; set; }

        /// <summary>
        /// Checks to see if the EqualTo property is set.
        /// </summary>
        internal bool IsSetEqualTo() => this.EqualTo != null;

        /// <summary>
        /// Gets and sets the property GreaterThan. 
        /// <para>
        /// Matches entities whose attribute is greater than the value. The value must be a <c>stringValue</c>,
        /// <c>numberValue</c>, or <c>booleanValue</c>.
        /// </para>
        /// </summary>
        public FilterAttribute GreaterThan { get; set; }

        /// <summary>
        /// Checks to see if the GreaterThan property is set.
        /// </summary>
        internal bool IsSetGreaterThan() => this.GreaterThan != null;

        /// <summary>
        /// Gets and sets the property GreaterThanOrEqualTo. 
        /// <para>
        /// Matches entities whose attribute is greater than or equal to the value. The value
        /// must be a <c>stringValue</c>, <c>numberValue</c>, or <c>booleanValue</c>.
        /// </para>
        /// </summary>
        public FilterAttribute GreaterThanOrEqualTo { get; set; }

        /// <summary>
        /// Checks to see if the GreaterThanOrEqualTo property is set.
        /// </summary>
        internal bool IsSetGreaterThanOrEqualTo() => this.GreaterThanOrEqualTo != null;

        /// <summary>
        /// Gets and sets the property In. 
        /// <para>
        /// Matches entities whose attribute equals any of the values. The value must be a <c>stringListValue</c>.
        /// </para>
        /// </summary>
        public FilterAttribute In { get; set; }

        /// <summary>
        /// Checks to see if the In property is set.
        /// </summary>
        internal bool IsSetIn() => this.In != null;

        /// <summary>
        /// Gets and sets the property LessThan. 
        /// <para>
        /// Matches entities whose attribute is less than the value. The value must be a <c>stringValue</c>,
        /// <c>numberValue</c>, or <c>booleanValue</c>.
        /// </para>
        /// </summary>
        public FilterAttribute LessThan { get; set; }

        /// <summary>
        /// Checks to see if the LessThan property is set.
        /// </summary>
        internal bool IsSetLessThan() => this.LessThan != null;

        /// <summary>
        /// Gets and sets the property LessThanOrEqualTo. 
        /// <para>
        /// Matches entities whose attribute is less than or equal to the value. The value must
        /// be a <c>stringValue</c>, <c>numberValue</c>, or <c>booleanValue</c>.
        /// </para>
        /// </summary>
        public FilterAttribute LessThanOrEqualTo { get; set; }

        /// <summary>
        /// Checks to see if the LessThanOrEqualTo property is set.
        /// </summary>
        internal bool IsSetLessThanOrEqualTo() => this.LessThanOrEqualTo != null;

        /// <summary>
        /// Gets and sets the property NotEqualTo. 
        /// <para>
        /// Matches entities whose attribute does not equal the value. The value must be a <c>stringValue</c>,
        /// <c>numberValue</c>, or <c>booleanValue</c>.
        /// </para>
        /// </summary>
        public FilterAttribute NotEqualTo { get; set; }

        /// <summary>
        /// Checks to see if the NotEqualTo property is set.
        /// </summary>
        internal bool IsSetNotEqualTo() => this.NotEqualTo != null;
    }
}
