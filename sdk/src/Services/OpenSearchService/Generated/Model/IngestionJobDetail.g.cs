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

namespace Amazon.OpenSearchService.Model
{
    /// <summary>
    /// Details about an ingestion job.
    /// </summary>
    public partial class IngestionJobDetail
    {
        /// <summary>
        /// Gets and sets the property ActiveAlerts. 
        /// <para>
        /// Active alerts about operational issues that currently affect the ingestion job. Alerts
        /// are cleared when the issue is resolved.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<IngestionIssue> ActiveAlerts { get; set; } = AWSConfigs.InitializeCollections ? new List<IngestionIssue>() : null;

        /// <summary>
        /// Checks to see if the ActiveAlerts property is set.
        /// </summary>
        internal bool IsSetActiveAlerts() => this.ActiveAlerts != null && (this.ActiveAlerts.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the ingestion job.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the ingestion job was created.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DomainArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the domain that the ingestion job belongs to.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string DomainArn { get; set; }

        /// <summary>
        /// Checks to see if the DomainArn property is set.
        /// </summary>
        internal bool IsSetDomainArn() => this.DomainArn != null;

        /// <summary>
        /// Gets and sets the property DomainName. 
        /// <para>
        /// The name of the domain that the ingestion job belongs to.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 28)]
        public string DomainName { get; set; }

        /// <summary>
        /// Checks to see if the DomainName property is set.
        /// </summary>
        internal bool IsSetDomainName() => this.DomainName != null;

        /// <summary>
        /// Gets and sets the property FailureIndexName. 
        /// <para>
        /// The name of the index where documents that fail to be ingested are recorded.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string FailureIndexName { get; set; }

        /// <summary>
        /// Checks to see if the FailureIndexName property is set.
        /// </summary>
        internal bool IsSetFailureIndexName() => this.FailureIndexName != null;

        /// <summary>
        /// Gets and sets the property FailureReasons. 
        /// <para>
        /// The reasons that the ingestion job reached a terminal failure state, if applicable.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<IngestionIssue> FailureReasons { get; set; } = AWSConfigs.InitializeCollections ? new List<IngestionIssue>() : null;

        /// <summary>
        /// Checks to see if the FailureReasons property is set.
        /// </summary>
        internal bool IsSetFailureReasons() => this.FailureReasons != null && (this.FailureReasons.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IndexName. 
        /// <para>
        /// The name of the index that documents are ingested into.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string IndexName { get; set; }

        /// <summary>
        /// Checks to see if the IndexName property is set.
        /// </summary>
        internal bool IsSetIndexName() => this.IndexName != null;

        /// <summary>
        /// Gets and sets the property IngestionJobId. 
        /// <para>
        /// The unique identifier of the ingestion job.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 64)]
        public string IngestionJobId { get; set; }

        /// <summary>
        /// Checks to see if the IngestionJobId property is set.
        /// </summary>
        internal bool IsSetIngestionJobId() => this.IngestionJobId != null;

        /// <summary>
        /// Gets and sets the property IngestionJobName. 
        /// <para>
        /// The name of the ingestion job.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 32)]
        public string IngestionJobName { get; set; }

        /// <summary>
        /// Checks to see if the IngestionJobName property is set.
        /// </summary>
        internal bool IsSetIngestionJobName() => this.IngestionJobName != null;

        /// <summary>
        /// Gets and sets the property Source. 
        /// <para>
        /// The Amazon S3 source that the ingestion job ingests data from.
        /// </para>
        /// </summary>
        public IngestionJobSource Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// The current processing state of the ingestion job can be one of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>STARTING</c> - The ingestion job is preparing to process the source.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SCANNING</c> - The ingestion job is listing objects in the Amazon S3 source.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INGESTION_IN_PROGRESS</c> - The ingestion job is indexing documents.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INGESTION_COMPLETE</c> - The ingestion job finished indexing all discovered objects.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>STOPPED</c> - Processing stopped, for example because the job was cancelled.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - Processing stopped because of an error.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public IngestionState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;

        /// <summary>
        /// Gets and sets the property Statistics. 
        /// <para>
        /// Processing statistics for the ingestion job, such as the number of Amazon S3 objects
        /// discovered, ingested, and failed.
        /// </para>
        /// </summary>
        public IngestionStatistics Statistics { get; set; }

        /// <summary>
        /// Checks to see if the Statistics property is set.
        /// </summary>
        internal bool IsSetStatistics() => this.Statistics != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The current lifecycle status of the ingestion job can be one of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CREATING</c> - The ingestion job is being created.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVE</c> - The ingestion job is running.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>COMPLETED</c> - The ingestion job finished processing the source.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CANCELLING</c> - The ingestion job is being cancelled.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CANCELLED</c> - The ingestion job was cancelled.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - The ingestion job stopped because of an error. For details, see <c>FailureReasons</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CREATE_FAILED</c> - The ingestion job could not be created.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CANCEL_FAILED</c> - The ingestion job could not be cancelled.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public IngestionJobStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time when the ingestion job was last updated.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
