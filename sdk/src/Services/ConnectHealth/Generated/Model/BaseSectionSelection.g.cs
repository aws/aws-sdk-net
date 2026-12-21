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

namespace Amazon.ConnectHealth.Model
{
    /// <summary>
    /// The standard sections of the base template to keep in the note. Specify exactly one
    /// of <c>allSections</c> or <c>sectionNames</c>. Neither member has a default. If you
    /// omit <c>baseSectionsToInclude</c>, the note contains only the sections that <c>templateInstructions</c>
    /// define.
    /// </summary>
    public partial class BaseSectionSelection
    {
        /// <summary>
        /// Gets and sets the property AllSections. 
        /// <para>
        /// Specifies that the note keeps every standard section of the base template.
        /// </para>
        /// </summary>
        public AllBaseSections AllSections { get; set; }

        /// <summary>
        /// Checks to see if the AllSections property is set.
        /// </summary>
        internal bool IsSetAllSections() => this.AllSections != null;

        /// <summary>
        /// Gets and sets the property SectionNames. 
        /// <para>
        /// The standard sections of the base template to keep in the note. The note leaves out
        /// the standard sections that you don't list. Specify 1 to 50 names, with no duplicates.
        /// Names are case sensitive.
        /// </para>
        ///  
        /// <para>
        /// Each name must be a standard section of <c>HISTORY_AND_PHYSICAL</c>: <c>CHIEF_COMPLAINT</c>,
        /// <c>HISTORY_OF_PRESENT_ILLNESS</c>, <c>REVIEW_OF_SYSTEMS</c>, <c>PAST_MEDICAL_HISTORY</c>,
        /// <c>PAST_FAMILY_HISTORY</c>, <c>PAST_SOCIAL_HISTORY</c>, <c>PHYSICAL_EXAMINATION</c>,
        /// <c>DIAGNOSTIC_TESTING</c>, <c>ASSESSMENT</c>, or <c>PLAN</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public List<string> SectionNames { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the SectionNames property is set.
        /// </summary>
        internal bool IsSetSectionNames() => this.SectionNames != null && (this.SectionNames.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
