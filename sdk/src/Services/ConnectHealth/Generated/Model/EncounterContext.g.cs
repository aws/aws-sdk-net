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
    /// Context information about the clinical encounter
    /// </summary>
    public partial class EncounterContext
    {
        /// <summary>
        /// Gets and sets the property MedicalCodingContext. 
        /// <para>
        /// Structured patient and encounter context for medical code generation.
        /// </para>
        /// </summary>
        public MedicalCodingContext MedicalCodingContext { get; set; }

        /// <summary>
        /// Checks to see if the MedicalCodingContext property is set.
        /// </summary>
        internal bool IsSetMedicalCodingContext() => this.MedicalCodingContext != null;

        /// <summary>
        /// Gets and sets the property UnstructuredContext. 
        /// <para>
        /// Unstructured context information in markdown format. The service uses this field for
        /// two purposes:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Clinical documentation: You can include background not spoken aloud during the visit,
        /// such as the reason for the visit, active problems, current medications, and allergies.
        /// After the session, the service uses this context together with the transcript to generate
        /// the clinical documentation.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Real-time periodontal charting: You can include a periodontal exam setup block, described
        /// below, to specify which teeth are missing and the charting order. The block can share
        /// this field with other context.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Real-time extraction is in preview release for Amazon Connect Health and is subject
        /// to change. To request access to this feature, contact your AWS account team.
        /// </para>
        ///  
        /// <para>
        /// If the session includes a periodontal exam, you can include a periodontal exam setup
        /// block in this field. The block tells the service which teeth are missing and the order
        /// in which the clinician charts the mouth. With that information, the service charts
        /// dictated values that don't name a tooth at the correct position. The block is optional.
        /// Without it, the service assumes that all 32 teeth are present and charts them in the
        /// <c>quadrant_by_quadrant</c> order.
        /// </para>
        ///  
        /// <para>
        /// The block starts with a line that contains only <c>[PERIO_EXAM_SETUP v1]</c> and ends
        /// with a line that contains only <c>[/PERIO_EXAM_SETUP]</c>. These two lines must appear
        /// exactly as shown. Keys and values are not case sensitive, and every key is optional.
        /// </para>
        ///  
        /// <para>
        /// Each line between the two marker lines contains one of the following keys, followed
        /// by a colon and a value:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>numbering</c>: The tooth numbering system, for example <c>numbering: universal</c>.
        /// The only valid value is <c>universal</c>, which is the default.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>route</c>: The order in which the clinician charts the mouth, for example <c>route:
        /// quadrant_by_quadrant</c>. The default is <c>quadrant_by_quadrant</c>. For the valid
        /// values, see the next list.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>missing_teeth</c>: A comma-separated list of the teeth that are missing, by tooth
        /// number from 1 to 32, for example <c>missing_teeth: 1,16,17,32</c>. These teeth appear
        /// in the periodontal chart with <c>missing</c> set to <c>true</c>, and the service skips
        /// them when it charts dictated values. By default, no teeth are missing.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The <c>route</c> key accepts the following values, in which you can separate words
        /// with underscores, hyphens, or spaces:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>quadrant_by_quadrant</c>: One quadrant at a time, in the order teeth 1 to 8, 9
        /// to 16, 17 to 24, and 25 to 32. In each quadrant, the buccal surfaces in ascending
        /// tooth order, then the lingual surfaces in descending order.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>arch_buccal_then_lingual</c>: The upper arch (teeth 1 to 16), then the lower arch
        /// (teeth 17 to 32). In each arch, the buccal surfaces in ascending tooth order, then
        /// the lingual surfaces in descending order.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>reverse_start_upper_left</c>: The upper arch, then the lower arch. In each arch,
        /// the buccal surfaces in descending tooth order, then the lingual surfaces in ascending
        /// order.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>all_buccal_then_all_lingual</c>: The buccal surfaces of all teeth from 1 to 32,
        /// then the lingual surfaces from 32 to 1.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>sextant_serpentine</c>: One sextant at a time, in the order teeth 1 to 5, 6 to
        /// 11, 12 to 16, 17 to 21, 22 to 27, and 28 to 32. In each sextant, the buccal surfaces,
        /// then the lingual surfaces, with the direction reversed from one sextant to the next.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The block, including the marker lines, can contain up to 1,024 characters. The service
        /// ignores a longer block. If this field contains more than one block, the service uses
        /// only the first. If the service can't read the block, for example because it contains
        /// a value that isn't valid, it charts the session as if the block were absent and adds
        /// a review item with the reason <c>SESSION_ISSUE</c> to the first periodontal chart
        /// event.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string UnstructuredContext { get; set; }

        /// <summary>
        /// Checks to see if the UnstructuredContext property is set.
        /// </summary>
        internal bool IsSetUnstructuredContext() => this.UnstructuredContext != null;
    }
}
