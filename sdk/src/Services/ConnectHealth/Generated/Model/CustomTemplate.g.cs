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
    /// Configuration for using a custom note template with specific instructions
    /// </summary>
    public partial class CustomTemplate
    {
        /// <summary>
        /// Gets and sets the property BaseSectionsToInclude. 
        /// <para>
        /// Additive template customization is in preview release for Amazon Connect Health and
        /// is subject to change. To request access to this feature, contact your AWS account
        /// team.
        /// </para>
        ///  
        /// <para>
        /// The standard sections of the base template (<c>templateType</c>) to keep in the note.
        /// The service generates the sections that you keep as it does for the base template,
        /// so you only need to provide instructions for the sections that you add or rewrite.
        /// You can use this only when <c>templateType</c> is <c>HISTORY_AND_PHYSICAL</c>.
        /// </para>
        /// </summary>
        public BaseSectionSelection BaseSectionsToInclude { get; set; }

        /// <summary>
        /// Checks to see if the BaseSectionsToInclude property is set.
        /// </summary>
        internal bool IsSetBaseSectionsToInclude() => this.BaseSectionsToInclude != null;

        /// <summary>
        /// Gets and sets the property TemplateInstructions. 
        /// <para>
        /// Custom instructions for each section of the template. If you provide instructions,
        /// specify 1 to 20. If you omit them, you must set <c>baseSectionsToInclude</c>, and
        /// the note contains only the standard sections that you keep.
        /// </para>
        ///  
        /// <para>
        /// Without <c>baseSectionsToInclude</c>, the note contains exactly the sections that
        /// these instructions define.
        /// </para>
        ///  
        /// <para>
        /// With <c>baseSectionsToInclude</c>, an instruction whose <c>sectionHeader</c> is the
        /// name of a standard section that you keep rewrites that section. An instruction with
        /// any other header adds a section to the note. The service rejects a header that names
        /// a standard section that you don't keep. It also rejects a header that matches a standard
        /// section name except for case or underscores, for example <c>plan</c> or <c>HistoryOfPresentIllness</c>.
        /// Section headers must be unique.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public List<TemplateSectionInstruction> TemplateInstructions { get; set; } = AWSConfigs.InitializeCollections ? new List<TemplateSectionInstruction>() : null;

        /// <summary>
        /// Checks to see if the TemplateInstructions property is set.
        /// </summary>
        internal bool IsSetTemplateInstructions() => this.TemplateInstructions != null && (this.TemplateInstructions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TemplateType. 
        /// <para>
        /// The base template type to customize
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public CustomTemplateBase TemplateType { get; set; }

        /// <summary>
        /// Checks to see if the TemplateType property is set.
        /// </summary>
        internal bool IsSetTemplateType() => this.TemplateType != null;
    }
}
