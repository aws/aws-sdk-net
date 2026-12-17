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

namespace Amazon.ConnectCases.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateCase operation. <note> <para> If you provide
    /// a value for <c>PerformedBy.UserArn</c>, you must also have the <a href="https://docs.aws.amazon.com/connect/latest/APIReference/API_DescribeUser.html">connect:DescribeUser</a>
    /// permission on the user ARN that you provide. </para> </note> <para> Updates the values
    /// of fields on a case. Fields to be updated are received as an array of id/value pairs
    /// identical to the <c>CreateCase</c> input. </para> <para> You can also update the title,
    /// status, and customer profile of the case through the top-level <c>title</c>, <c>status</c>,
    /// and <c>customerId</c> parameters. Don't set the same value both at the top level and
    /// in <c>fields</c>. </para> <para> If the case is the secondary case of a merge that
    /// is running, the request fails with a <c>ConflictException</c>. For more information,
    /// see <a href="https://docs.aws.amazon.com/connect/latest/APIReference/API_connect-cases_StartMergeCases.html">StartMergeCases</a>.
    /// </para> <para> If the action is successful, the service sends back an HTTP 200 response
    /// with an empty HTTP body. </para>
    /// </summary>
    public partial class UpdateCaseRequest : AmazonConnectCasesRequest
    {
        /// <summary>
        /// Gets and sets the property CaseId. 
        /// <para>
        /// A unique identifier of the case.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 500)]
        public string CaseId { get; set; }

        /// <summary>
        /// Checks to see if the CaseId property is set.
        /// </summary>
        internal bool IsSetCaseId() => this.CaseId != null;

        /// <summary>
        /// Gets and sets the property CustomerId. 
        /// <para>
        /// The ARN of the customer profile to associate with the case. You can set it here or
        /// as the <c>customer_id</c> field in <c>fields</c>, but not both.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 500)]
        public string CustomerId { get; set; }

        /// <summary>
        /// Checks to see if the CustomerId property is set.
        /// </summary>
        internal bool IsSetCustomerId() => this.CustomerId != null;

        /// <summary>
        /// Gets and sets the property DomainId. 
        /// <para>
        /// The unique identifier of the Cases domain. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 500)]
        public string DomainId { get; set; }

        /// <summary>
        /// Checks to see if the DomainId property is set.
        /// </summary>
        internal bool IsSetDomainId() => this.DomainId != null;

        /// <summary>
        /// Gets and sets the property Fields. 
        /// <para>
        /// An array of objects with <c>fieldId</c> (matching ListFields/DescribeField) and value
        /// union data, structured identical to <c>CreateCase</c>. You can omit this list when
        /// you update only the top-level <c>title</c>, <c>status</c>, or <c>customerId</c> parameters.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 220)]
        public List<FieldValue> Fields { get; set; } = AWSConfigs.InitializeCollections ? new List<FieldValue>() : null;

        /// <summary>
        /// Checks to see if the Fields property is set.
        /// </summary>
        internal bool IsSetFields() => this.Fields != null && (this.Fields.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IdentifierType. 
        /// <para>
        /// Specifies how to read <c>caseId</c>. To identify the case by its reference ID, set
        /// this to <c>NAME</c>. The default is <c>ID</c>.
        /// </para>
        /// </summary>
        public IdentifierType IdentifierType { get; set; }

        /// <summary>
        /// Checks to see if the IdentifierType property is set.
        /// </summary>
        internal bool IsSetIdentifierType() => this.IdentifierType != null;

        /// <summary>
        /// Gets and sets the property PerformedBy.
        /// </summary>
        public UserUnion PerformedBy { get; set; }

        /// <summary>
        /// Checks to see if the PerformedBy property is set.
        /// </summary>
        internal bool IsSetPerformedBy() => this.PerformedBy != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The new status of the case. You can set the status here or as the <c>status</c> field
        /// in <c>fields</c>, but not both.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public string Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Title. 
        /// <para>
        /// The new title of the case. You can set the title here or as the <c>title</c> field
        /// in <c>fields</c>, but not both.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 500)]
        public string Title { get; set; }

        /// <summary>
        /// Checks to see if the Title property is set.
        /// </summary>
        internal bool IsSetTitle() => this.Title != null;
    }
}
