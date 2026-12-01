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

namespace Amazon.CostExplorer.Model
{
    /// <summary>
    /// This is the response object from the GetDimensionValues operation.
    /// </summary>
    public partial class GetDimensionValuesResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property DimensionValues. 
        /// <para>
        /// The dimension values that match your request. Some dimensions are available only for
        /// a specific context.
        /// </para>
        ///  
        /// <para>
        /// If you set the context to <c>COST_AND_USAGE</c>, you can use the following dimensions
        /// for searching:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// AZ - The Availability Zone. An example is <c>us-east-1a</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// DATABASE_ENGINE - The Amazon Relational Database Service database engine. Examples
        /// are <c>Aurora MySQL</c>, <c>Aurora PostgreSQL</c>, and <c>MySQL</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// INSTANCE_TYPE - The type of Amazon EC2 instance. An example is <c>m4.xlarge</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// LEGAL_ENTITY_NAME - The name of the organization that sells you Amazon Web Services
        /// services, such as Amazon Web Services.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// LINKED_ACCOUNT - The description in the attribute map that includes the full name
        /// of the member account. The value field contains the Amazon Web Services ID of the
        /// member account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// OPERATING_SYSTEM - The operating system. Examples are <c>Linux/UNIX</c>, <c>Windows
        /// (Amazon VPC)</c>, and <c>Red Hat Enterprise Linux</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// OPERATION - The action performed. Examples include <c>RunInstance</c> and <c>CreateBucket</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// PLATFORM - The operating system or platform of the usage. Examples are <c>Linux/UNIX</c>,
        /// <c>Windows (Amazon VPC)</c>, and <c>Red Hat Enterprise Linux</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// PURCHASE_TYPE - The reservation type of the purchase to which this usage is related.
        /// Examples include <c>On Demand Instances</c>, <c>Standard Reserved Instances</c>, <c>Spot
        /// Instances</c>, and <c>Savings Plans</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// SERVICE - The Amazon Web Services service such as Amazon DynamoDB.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// USAGE_TYPE - The type of usage. An example is DataTransfer-In-Bytes. The response
        /// for the <c>GetDimensionValues</c> operation includes a unit attribute. Examples include
        /// GB and Hrs.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// USAGE_TYPE_GROUP - The grouping of common usage types. An example is Amazon EC2: CloudWatch
        /// – Alarms. The response for this operation includes a unit attribute.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// RECORD_TYPE - The different types of charges such as RI fees, usage costs, tax refunds,
        /// and credits. Examples include <c>Usage</c>, <c>Credit</c>, <c>Tax</c>, <c>Recurring</c>,
        /// <c>Upfront</c>, and <c>Support</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// RESOURCE_ID - The unique identifier of the resource. ResourceId is an opt-in feature
        /// that is available for the last 14 days. You can opt in by enabling resource-level
        /// data for the services that you want in Cost Management Console preferences.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// If you set the context to <c>RESERVATIONS</c>, you can use the following dimensions
        /// for searching:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// AZ - The Availability Zone. An example is <c>us-east-1a</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// INSTANCE_TYPE - The type of Amazon EC2 instance. An example is <c>m4.xlarge</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// INSTANCE_TYPE_FAMILY - The family of the instance type. An example is <c>m5</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// LINKED_ACCOUNT - The Amazon Web Services ID of the member account. The <c>name</c>
        /// attribute contains the full name of the member account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// PLATFORM - The platform of the reservation. For Amazon EC2, examples are <c>Linux/UNIX</c>,
        /// <c>Windows</c>, and <c>Red Hat Enterprise Linux</c>. For Amazon Relational Database
        /// Service and Amazon ElastiCache, the value is the engine, such as <c>MySQL</c> or <c>Redis</c>.
        /// These values can differ from the <c>COST_AND_USAGE</c> values, for example <c>Windows</c>
        /// instead of <c>Windows (Amazon VPC)</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// REGION - The Amazon Web Services Region.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// SCOPE (Utilization only) - The scope of a Reserved Instance (RI). Values are <c>Region</c>
        /// and <c>Availability Zone</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// SERVICE - The Amazon Web Services service of the reservation, such as Amazon Relational
        /// Database Service.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// TENANCY - The tenancy of the reservation. Values are <c>Shared</c> and <c>Dedicated</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// If you set the context to <c>SAVINGS_PLANS</c>, you can use the following dimensions
        /// for searching:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// SAVINGS_PLANS_TYPE - Type of Savings Plans. Examples are <c>ComputeSavingsPlans</c>,
        /// <c>EC2InstanceSavingsPlans</c>, <c>SageMakerSavingsPlans</c>, and <c>DatabaseSavingsPlans</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// PAYMENT_OPTION - Payment option for the given Savings Plans (for example, All Upfront)
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// REGION - The Amazon Web Services Region.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// INSTANCE_TYPE_FAMILY - The family of instances (For example, <c>m5</c>)
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// LINKED_ACCOUNT - The Amazon Web Services ID of the member account. The <c>name</c>
        /// attribute contains the full name of the member account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// SAVINGS_PLAN_ARN - The unique identifier for your Savings Plan
        /// </para>
        ///  </li> </ul>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<DimensionValuesWithAttributes> DimensionValues { get; set; } = AWSConfigs.InitializeCollections ? new List<DimensionValuesWithAttributes>() : null;

        /// <summary>
        /// Checks to see if the DimensionValues property is set.
        /// </summary>
        internal bool IsSetDimensionValues() => this.DimensionValues != null && (this.DimensionValues.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property NextPageToken. 
        /// <para>
        /// The token for the next set of retrievable results. Amazon Web Services provides the
        /// token when the response from a previous call has more results than the maximum page
        /// size.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 8192)]
        public string NextPageToken { get; set; }

        /// <summary>
        /// Checks to see if the NextPageToken property is set.
        /// </summary>
        internal bool IsSetNextPageToken() => this.NextPageToken != null;

        /// <summary>
        /// Gets and sets the property ReturnSize. 
        /// <para>
        /// The number of results that Amazon Web Services returned at one time.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? ReturnSize { get; set; }

        /// <summary>
        /// Checks to see if the ReturnSize property is set.
        /// </summary>
        internal bool IsSetReturnSize() => this.ReturnSize.HasValue;

        /// <summary>
        /// Gets and sets the property TotalSize. 
        /// <para>
        /// The total number of search results. When you specify <c>SortBy</c>, <c>TotalSize</c>
        /// equals <c>ReturnSize</c>: the number of values that Cost Explorer returns after it
        /// applies the <c>MaxResults</c> limit, not the number of values that match the request.
        /// In the <c>COST_AND_USAGE</c> context without <c>SortBy</c>, <c>TotalSize</c> can be
        /// greater than <c>ReturnSize</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public int? TotalSize { get; set; }

        /// <summary>
        /// Checks to see if the TotalSize property is set.
        /// </summary>
        internal bool IsSetTotalSize() => this.TotalSize.HasValue;
    }
}
