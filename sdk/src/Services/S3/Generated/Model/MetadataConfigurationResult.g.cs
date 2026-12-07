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

namespace Amazon.S3.Model
{
    /// <summary>
    /// The S3 Metadata configuration for a general purpose bucket.
    /// </summary>
    public partial class MetadataConfigurationResult
    {
        /// <summary>
        /// Gets and sets the property AnnotationTableConfigurationResult. 
        /// <para>
        /// The annotation table configuration result, if an annotation table is configured.
        /// </para>
        /// </summary>
        public AnnotationTableConfigurationResult AnnotationTableConfigurationResult { get; set; }

        /// <summary>
        /// Checks to see if the AnnotationTableConfigurationResult property is set.
        /// </summary>
        internal bool IsSetAnnotationTableConfigurationResult() => this.AnnotationTableConfigurationResult != null;

        /// <summary>
        /// Gets and sets the property DestinationResult. 
        /// <para>
        ///  The destination settings for a metadata configuration. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DestinationResult DestinationResult { get; set; }

        /// <summary>
        /// Checks to see if the DestinationResult property is set.
        /// </summary>
        internal bool IsSetDestinationResult() => this.DestinationResult != null;

        /// <summary>
        /// Gets and sets the property InventoryTableConfigurationResult. 
        /// <para>
        ///  The inventory table configuration for a metadata configuration. 
        /// </para>
        /// </summary>
        public InventoryTableConfigurationResult InventoryTableConfigurationResult { get; set; }

        /// <summary>
        /// Checks to see if the InventoryTableConfigurationResult property is set.
        /// </summary>
        internal bool IsSetInventoryTableConfigurationResult() => this.InventoryTableConfigurationResult != null;

        /// <summary>
        /// Gets and sets the property JournalTableConfigurationResult. 
        /// <para>
        ///  The journal table configuration for a metadata configuration. 
        /// </para>
        /// </summary>
        public JournalTableConfigurationResult JournalTableConfigurationResult { get; set; }

        /// <summary>
        /// Checks to see if the JournalTableConfigurationResult property is set.
        /// </summary>
        internal bool IsSetJournalTableConfigurationResult() => this.JournalTableConfigurationResult != null;
    }
}
