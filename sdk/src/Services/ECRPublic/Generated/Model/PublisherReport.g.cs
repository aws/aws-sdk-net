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

namespace Amazon.ECRPublic.Model
{
    /// <summary>
    /// An object that describes a publisher report for a public registry.
    /// </summary>
    public partial class PublisherReport
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time that the report was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Granularity. 
        /// <para>
        /// The time period that the report covers. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>WEEKLY</c>: Each report covers one week, from Monday to Sunday.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MONTHLY</c>: Each report covers one calendar month.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public PublisherReportGranularity Granularity { get; set; }

        /// <summary>
        /// Checks to see if the Granularity property is set.
        /// </summary>
        internal bool IsSetGranularity() => this.Granularity != null;

        /// <summary>
        /// Gets and sets the property Period. 
        /// <para>
        /// The first and last dates of the time period that the report covers.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PublisherReportPeriod Period { get; set; }

        /// <summary>
        /// Checks to see if the Period property is set.
        /// </summary>
        internal bool IsSetPeriod() => this.Period != null;

        /// <summary>
        /// Gets and sets the property ReportId. 
        /// <para>
        /// The ID of the report. Use this ID with <c>GetDownloadUrlForPublisherReport</c> to
        /// download the report.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string ReportId { get; set; }

        /// <summary>
        /// Checks to see if the ReportId property is set.
        /// </summary>
        internal bool IsSetReportId() => this.ReportId != null;

        /// <summary>
        /// Gets and sets the property ReportType. 
        /// <para>
        /// The type of the report. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>SUMMARY</c>: The number of pulls and version checks for each image.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TRENDS</c>: The same counts for each image, broken down by the country, cloud
        /// provider, client, domain and company of the puller.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public PublisherReportType ReportType { get; set; }

        /// <summary>
        /// Checks to see if the ReportType property is set.
        /// </summary>
        internal bool IsSetReportType() => this.ReportType != null;

        /// <summary>
        /// Gets and sets the property SizeInBytes. 
        /// <para>
        /// The size of the compressed report file, in bytes.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public long? SizeInBytes { get; set; }

        /// <summary>
        /// Checks to see if the SizeInBytes property is set.
        /// </summary>
        internal bool IsSetSizeInBytes() => this.SizeInBytes.HasValue;
    }
}
