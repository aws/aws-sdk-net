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
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Amazon.Runtime;
using Amazon.Invoicing.Model;

#pragma warning disable CS1570

namespace Amazon.Invoicing
{
    /// <summary>
    /// <para>Interface for accessing Invoicing</para>
    ///
    /// <b>Amazon Web Services Invoice Configuration</b> 
    /// 
    ///  
    /// <para>
    /// You can use Amazon Web Services Invoice Configuration APIs to programmatically create,
    /// update, delete, get, and list invoice units. You can also programmatically fetch the
    /// information of the invoice receiver. For example, business legal name, address, and
    /// invoicing contacts. 
    /// </para>
    ///  
    /// <para>
    /// You can use Amazon Web Services Invoice Configuration to receive separate Amazon Web
    /// Services invoices based your organizational needs. By using Amazon Web Services Invoice
    /// Configuration, you can configure invoice units that are groups of Amazon Web Services
    /// accounts that represent your business entities, and receive separate invoices for
    /// each business entity. You can also assign a unique member or payer account as the
    /// invoice receiver for each invoice unit. As you create new accounts within your Organizations
    /// using Amazon Web Services Invoice Configuration APIs, you can automate the creation
    /// of new invoice units and subsequently automate the addition of new accounts to your
    /// invoice units.
    /// </para>
    ///  
    /// <para>
    ///  <b>Amazon Web Services Procurement Portal Preferences</b> 
    /// </para>
    ///  
    /// <para>
    /// You can use Amazon Web Services Procurement Portal Preferences APIs to programmatically
    /// create, update, delete, get, and list procurement portal connections and e-invoice
    /// delivery settings. You can also programmatically fetch and modify the status of procurement
    /// portal configurations. For example, SAP Business Network or Coupa connections, configure
    /// e-invoice delivery and purchase order retrieval features.
    /// </para>
    ///  
    /// <para>
    /// You can use Amazon Web Services Procurement Portal Preferences to connect e-invoice
    /// delivery to your procurement portals based on your organizational needs. By using
    /// Amazon Web Services Procurement Portal Preferences, you can configure connections
    /// to SAP Business Network and Coupa procurement portals that retrieve purchase orders
    /// and deliver Amazon Web Services invoices on the same day they are generated. You can
    /// also set up testing environments to validate invoice delivery without affecting live
    /// transactions, and manage contact information for portal setup and support. 
    /// </para>
    ///  
    /// <para>
    /// If you don't use a supported procurement portal, you can create a <c>CUSTOM</c> procurement
    /// portal preference. Amazon Web Services then sends an Amazon EventBridge event to your
    /// account each time it issues a matching e-invoice, so you can build your own e-invoice
    /// integration.
    /// </para>
    ///  
    /// <para>
    /// Administrative users should understand that billing read-only policies will show all
    /// procurement portal connection details. Review your IAM policies to ensure appropriate
    /// access controls are in place for procurement portal preferences.
    /// </para>
    ///  
    /// <para>
    ///  <b>Amazon Web Services Invoice Management</b> 
    /// </para>
    ///  
    /// <para>
    /// You can use Amazon Web Services Invoice Management APIs to programmatically list invoice
    /// summaries and get invoice documents. You can also programmatically fetch invoice documents
    /// with S3 pre-signed URLs.
    /// </para>
    ///  
    /// <para>
    /// You can use Amazon Web Services Invoice Management to access invoice information based
    /// on your organizational needs. By using Amazon Web Services Invoice Management, you
    /// can retrieve paginated lists of invoice summaries that include invoice metadata such
    /// as invoice IDs, amounts, and currencies without downloading documents. You can also
    /// download invoice documents in PDF format using S3 pre-signed URLs with built-in expiration.
    /// As you manage invoices across your organization using Amazon Web Services Invoice
    /// Management APIs, you can create invoice retrieval processes and integrate invoice
    /// data into your financial systems.
    /// </para>
    ///  
    /// <para>
    /// Service endpoint
    /// </para>
    ///  
    /// <para>
    /// You can use the following endpoints for Amazon Web Services Invoice Configuration,
    /// Amazon Web Services Procurement Portal Preferences, and Amazon Web Services Invoice
    /// Management:
    /// </para>
    ///  <ul> <li> 
    /// <para>
    ///  <c>https://invoicing.us-east-1.api.aws</c> 
    /// </para>
    ///  </li> </ul>
    /// </summary>
    public partial interface IAmazonInvoicing : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IInvoicingPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// This gets the invoice profile associated with a set of accounts. The accounts must
        /// be linked accounts under the requester management account organization.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetInvoiceProfile service method.</param>
        /// <returns>The response from the BatchGetInvoiceProfile service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/BatchGetInvoiceProfile">REST API Reference for BatchGetInvoiceProfile Operation</seealso>
        BatchGetInvoiceProfileResponse BatchGetInvoiceProfile(BatchGetInvoiceProfileRequest request);
#endif

        /// <summary>
        /// This gets the invoice profile associated with a set of accounts. The accounts must
        /// be linked accounts under the requester management account organization.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetInvoiceProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetInvoiceProfile service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/BatchGetInvoiceProfile">REST API Reference for BatchGetInvoiceProfile Operation</seealso>
        Task<BatchGetInvoiceProfileResponse> BatchGetInvoiceProfileAsync(BatchGetInvoiceProfileRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// This creates a new invoice unit with the provided definition.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateInvoiceUnit service method.</param>
        /// <returns>The response from the CreateInvoiceUnit service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/CreateInvoiceUnit">REST API Reference for CreateInvoiceUnit Operation</seealso>
        CreateInvoiceUnitResponse CreateInvoiceUnit(CreateInvoiceUnitRequest request);
#endif

        /// <summary>
        /// This creates a new invoice unit with the provided definition.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateInvoiceUnit service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateInvoiceUnit service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/CreateInvoiceUnit">REST API Reference for CreateInvoiceUnit Operation</seealso>
        Task<CreateInvoiceUnitResponse> CreateInvoiceUnitAsync(CreateInvoiceUnitRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Creates a procurement portal preference configuration for e-invoice delivery and purchase
        /// order retrieval. This preference defines how invoices are delivered to a procurement
        /// portal and how purchase orders are retrieved.
        /// </para>
        ///  
        /// <para>
        /// A <c>CUSTOM</c> preference doesn't connect to a procurement portal. When Amazon Web
        /// Services issues an e-invoice that matches the preference, Amazon Web Services sends
        /// an <c>Einvoice Issued</c> event to the default Amazon EventBridge event bus in your
        /// account in the US East (N. Virginia) Region. A <c>CUSTOM</c> preference supports e-invoice
        /// delivery only. Some required members don't apply to <c>CUSTOM</c> and take placeholder
        /// values, as described for each member. A <c>CUSTOM</c> preference doesn't support Marketplace
        /// PunchOut. If you set <c>MarketplacePunchOutEnabled</c> to <c>true</c> or specify <c>MarketplacePunchOutPreference</c>,
        /// the request fails with a <c>ValidationException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProcurementPortalPreference service method.</param>
        /// <returns>The response from the CreateProcurementPortalPreference service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ConflictException">
        /// The request could not be completed due to a conflict with the current state of the
        /// resource. This exception occurs when a concurrent modification is detected during
        /// an update operation, or when attempting to create a resource that already exists.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/CreateProcurementPortalPreference">REST API Reference for CreateProcurementPortalPreference Operation</seealso>
        CreateProcurementPortalPreferenceResponse CreateProcurementPortalPreference(CreateProcurementPortalPreferenceRequest request);
#endif

        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Creates a procurement portal preference configuration for e-invoice delivery and purchase
        /// order retrieval. This preference defines how invoices are delivered to a procurement
        /// portal and how purchase orders are retrieved.
        /// </para>
        ///  
        /// <para>
        /// A <c>CUSTOM</c> preference doesn't connect to a procurement portal. When Amazon Web
        /// Services issues an e-invoice that matches the preference, Amazon Web Services sends
        /// an <c>Einvoice Issued</c> event to the default Amazon EventBridge event bus in your
        /// account in the US East (N. Virginia) Region. A <c>CUSTOM</c> preference supports e-invoice
        /// delivery only. Some required members don't apply to <c>CUSTOM</c> and take placeholder
        /// values, as described for each member. A <c>CUSTOM</c> preference doesn't support Marketplace
        /// PunchOut. If you set <c>MarketplacePunchOutEnabled</c> to <c>true</c> or specify <c>MarketplacePunchOutPreference</c>,
        /// the request fails with a <c>ValidationException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProcurementPortalPreference service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateProcurementPortalPreference service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ConflictException">
        /// The request could not be completed due to a conflict with the current state of the
        /// resource. This exception occurs when a concurrent modification is detected during
        /// an update operation, or when attempting to create a resource that already exists.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/CreateProcurementPortalPreference">REST API Reference for CreateProcurementPortalPreference Operation</seealso>
        Task<CreateProcurementPortalPreferenceResponse> CreateProcurementPortalPreferenceAsync(CreateProcurementPortalPreferenceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// This deletes an invoice unit with the provided invoice unit ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInvoiceUnit service method.</param>
        /// <returns>The response from the DeleteInvoiceUnit service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/DeleteInvoiceUnit">REST API Reference for DeleteInvoiceUnit Operation</seealso>
        DeleteInvoiceUnitResponse DeleteInvoiceUnit(DeleteInvoiceUnitRequest request);
#endif

        /// <summary>
        /// This deletes an invoice unit with the provided invoice unit ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInvoiceUnit service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteInvoiceUnit service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/DeleteInvoiceUnit">REST API Reference for DeleteInvoiceUnit Operation</seealso>
        Task<DeleteInvoiceUnitResponse> DeleteInvoiceUnitAsync(DeleteInvoiceUnitRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Deletes an existing procurement portal preference. This action cannot be undone. Active
        /// e-invoice delivery and PO retrieval configurations will be terminated.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProcurementPortalPreference service method.</param>
        /// <returns>The response from the DeleteProcurementPortalPreference service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ConflictException">
        /// The request could not be completed due to a conflict with the current state of the
        /// resource. This exception occurs when a concurrent modification is detected during
        /// an update operation, or when attempting to create a resource that already exists.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/DeleteProcurementPortalPreference">REST API Reference for DeleteProcurementPortalPreference Operation</seealso>
        DeleteProcurementPortalPreferenceResponse DeleteProcurementPortalPreference(DeleteProcurementPortalPreferenceRequest request);
#endif

        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Deletes an existing procurement portal preference. This action cannot be undone. Active
        /// e-invoice delivery and PO retrieval configurations will be terminated.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProcurementPortalPreference service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteProcurementPortalPreference service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ConflictException">
        /// The request could not be completed due to a conflict with the current state of the
        /// resource. This exception occurs when a concurrent modification is detected during
        /// an update operation, or when attempting to create a resource that already exists.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/DeleteProcurementPortalPreference">REST API Reference for DeleteProcurementPortalPreference Operation</seealso>
        Task<DeleteProcurementPortalPreferenceResponse> DeleteProcurementPortalPreferenceAsync(DeleteProcurementPortalPreferenceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Returns one of your e-invoices as a document in a standard e-invoicing format. You
        /// can import the document into procurement or accounts payable systems that accept Universal
        /// Business Language (UBL) 2.1 or Commerce eXtensible Markup Language (cXML) 1.2. These
        /// systems can then process your Amazon Web Services invoices without manual data entry.
        /// </para>
        ///  
        /// <para>
        /// You can get only the e-invoices that belong to the Amazon Web Services account that
        /// makes the request. If the e-invoice doesn't exist or belongs to another account, you
        /// receive a <c>ResourceNotFoundException</c>. E-invoices for billing periods that start
        /// before January 1, 2024 (UTC) aren't supported, and you receive a <c>ValidationException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEinvoiceDocument service method.</param>
        /// <returns>The response from the GetEinvoiceDocument service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/GetEinvoiceDocument">REST API Reference for GetEinvoiceDocument Operation</seealso>
        GetEinvoiceDocumentResponse GetEinvoiceDocument(GetEinvoiceDocumentRequest request);
#endif

        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Returns one of your e-invoices as a document in a standard e-invoicing format. You
        /// can import the document into procurement or accounts payable systems that accept Universal
        /// Business Language (UBL) 2.1 or Commerce eXtensible Markup Language (cXML) 1.2. These
        /// systems can then process your Amazon Web Services invoices without manual data entry.
        /// </para>
        ///  
        /// <para>
        /// You can get only the e-invoices that belong to the Amazon Web Services account that
        /// makes the request. If the e-invoice doesn't exist or belongs to another account, you
        /// receive a <c>ResourceNotFoundException</c>. E-invoices for billing periods that start
        /// before January 1, 2024 (UTC) aren't supported, and you receive a <c>ValidationException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEinvoiceDocument service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEinvoiceDocument service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/GetEinvoiceDocument">REST API Reference for GetEinvoiceDocument Operation</seealso>
        Task<GetEinvoiceDocumentResponse> GetEinvoiceDocumentAsync(GetEinvoiceDocumentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns a URL to download the invoice document and supplemental documents associated
        /// with an invoice. The URLs are pre-signed and have expiration time. For special cases
        /// like Brazil, where Amazon Web Services generated invoice identifiers and government
        /// provided identifiers do not match, use the Amazon Web Services generated invoice identifier
        /// when making API requests. To grant IAM permission to use this operation, the caller
        /// needs the <c>invoicing:GetInvoicePDF</c> policy action.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInvoicePDF service method.</param>
        /// <returns>The response from the GetInvoicePDF service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/GetInvoicePDF">REST API Reference for GetInvoicePDF Operation</seealso>
        GetInvoicePDFResponse GetInvoicePDF(GetInvoicePDFRequest request);
#endif

        /// <summary>
        /// Returns a URL to download the invoice document and supplemental documents associated
        /// with an invoice. The URLs are pre-signed and have expiration time. For special cases
        /// like Brazil, where Amazon Web Services generated invoice identifiers and government
        /// provided identifiers do not match, use the Amazon Web Services generated invoice identifier
        /// when making API requests. To grant IAM permission to use this operation, the caller
        /// needs the <c>invoicing:GetInvoicePDF</c> policy action.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInvoicePDF service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetInvoicePDF service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/GetInvoicePDF">REST API Reference for GetInvoicePDF Operation</seealso>
        Task<GetInvoicePDFResponse> GetInvoicePDFAsync(GetInvoicePDFRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// This retrieves the invoice unit definition.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInvoiceUnit service method.</param>
        /// <returns>The response from the GetInvoiceUnit service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/GetInvoiceUnit">REST API Reference for GetInvoiceUnit Operation</seealso>
        GetInvoiceUnitResponse GetInvoiceUnit(GetInvoiceUnitRequest request);
#endif

        /// <summary>
        /// This retrieves the invoice unit definition.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInvoiceUnit service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetInvoiceUnit service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/GetInvoiceUnit">REST API Reference for GetInvoiceUnit Operation</seealso>
        Task<GetInvoiceUnitResponse> GetInvoiceUnitAsync(GetInvoiceUnitRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Retrieves the details of a specific procurement portal preference configuration.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProcurementPortalPreference service method.</param>
        /// <returns>The response from the GetProcurementPortalPreference service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ConflictException">
        /// The request could not be completed due to a conflict with the current state of the
        /// resource. This exception occurs when a concurrent modification is detected during
        /// an update operation, or when attempting to create a resource that already exists.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/GetProcurementPortalPreference">REST API Reference for GetProcurementPortalPreference Operation</seealso>
        GetProcurementPortalPreferenceResponse GetProcurementPortalPreference(GetProcurementPortalPreferenceRequest request);
#endif

        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Retrieves the details of a specific procurement portal preference configuration.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProcurementPortalPreference service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetProcurementPortalPreference service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ConflictException">
        /// The request could not be completed due to a conflict with the current state of the
        /// resource. This exception occurs when a concurrent modification is detected during
        /// an update operation, or when attempting to create a resource that already exists.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/GetProcurementPortalPreference">REST API Reference for GetProcurementPortalPreference Operation</seealso>
        Task<GetProcurementPortalPreferenceResponse> GetProcurementPortalPreferenceAsync(GetProcurementPortalPreferenceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves your invoice details programmatically, without line item details.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInvoiceSummaries service method.</param>
        /// <returns>The response from the ListInvoiceSummaries service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/ListInvoiceSummaries">REST API Reference for ListInvoiceSummaries Operation</seealso>
        ListInvoiceSummariesResponse ListInvoiceSummaries(ListInvoiceSummariesRequest request);
#endif

        /// <summary>
        /// Retrieves your invoice details programmatically, without line item details.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInvoiceSummaries service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListInvoiceSummaries service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/ListInvoiceSummaries">REST API Reference for ListInvoiceSummaries Operation</seealso>
        Task<ListInvoiceSummariesResponse> ListInvoiceSummariesAsync(ListInvoiceSummariesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// This fetches a list of all invoice unit definitions for a given account, as of the
        /// provided <c>AsOf</c> date.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInvoiceUnits service method.</param>
        /// <returns>The response from the ListInvoiceUnits service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/ListInvoiceUnits">REST API Reference for ListInvoiceUnits Operation</seealso>
        ListInvoiceUnitsResponse ListInvoiceUnits(ListInvoiceUnitsRequest request);
#endif

        /// <summary>
        /// This fetches a list of all invoice unit definitions for a given account, as of the
        /// provided <c>AsOf</c> date.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInvoiceUnits service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListInvoiceUnits service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/ListInvoiceUnits">REST API Reference for ListInvoiceUnits Operation</seealso>
        Task<ListInvoiceUnitsResponse> ListInvoiceUnitsAsync(ListInvoiceUnitsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Retrieves a list of procurement portal preferences associated with the Amazon Web
        /// Services account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProcurementPortalPreferences service method.</param>
        /// <returns>The response from the ListProcurementPortalPreferences service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ConflictException">
        /// The request could not be completed due to a conflict with the current state of the
        /// resource. This exception occurs when a concurrent modification is detected during
        /// an update operation, or when attempting to create a resource that already exists.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/ListProcurementPortalPreferences">REST API Reference for ListProcurementPortalPreferences Operation</seealso>
        ListProcurementPortalPreferencesResponse ListProcurementPortalPreferences(ListProcurementPortalPreferencesRequest request);
#endif

        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Retrieves a list of procurement portal preferences associated with the Amazon Web
        /// Services account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProcurementPortalPreferences service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListProcurementPortalPreferences service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ConflictException">
        /// The request could not be completed due to a conflict with the current state of the
        /// resource. This exception occurs when a concurrent modification is detected during
        /// an update operation, or when attempting to create a resource that already exists.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/ListProcurementPortalPreferences">REST API Reference for ListProcurementPortalPreferences Operation</seealso>
        Task<ListProcurementPortalPreferencesResponse> ListProcurementPortalPreferencesAsync(ListProcurementPortalPreferencesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the allowlisted suppliers for a specified procurement portal, including supplier
        /// identifiers and associated metadata. Use this operation to select a supplier identifier
        /// for every portal except Coupa. For faster, more reliable responses, use pagination.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProcurementPortalSuppliers service method.</param>
        /// <returns>The response from the ListProcurementPortalSuppliers service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/ListProcurementPortalSuppliers">REST API Reference for ListProcurementPortalSuppliers Operation</seealso>
        ListProcurementPortalSuppliersResponse ListProcurementPortalSuppliers(ListProcurementPortalSuppliersRequest request);
#endif

        /// <summary>
        /// Returns the allowlisted suppliers for a specified procurement portal, including supplier
        /// identifiers and associated metadata. Use this operation to select a supplier identifier
        /// for every portal except Coupa. For faster, more reliable responses, use pagination.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProcurementPortalSuppliers service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListProcurementPortalSuppliers service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/ListProcurementPortalSuppliers">REST API Reference for ListProcurementPortalSuppliers Operation</seealso>
        Task<ListProcurementPortalSuppliersResponse> ListProcurementPortalSuppliersAsync(ListProcurementPortalSuppliersRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the Amazon Web Services-supported procurement portals for e-invoice delivery
        /// and purchase order retrieval. Each entry includes the portal identifier, name, and
        /// default feature configurations, which define the supported document and attachment
        /// types. For faster, more reliable responses, use pagination.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProcurementPortals service method.</param>
        /// <returns>The response from the ListProcurementPortals service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/ListProcurementPortals">REST API Reference for ListProcurementPortals Operation</seealso>
        ListProcurementPortalsResponse ListProcurementPortals(ListProcurementPortalsRequest request);
#endif

        /// <summary>
        /// Returns the Amazon Web Services-supported procurement portals for e-invoice delivery
        /// and purchase order retrieval. Each entry includes the portal identifier, name, and
        /// default feature configurations, which define the supported document and attachment
        /// types. For faster, more reliable responses, use pagination.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProcurementPortals service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListProcurementPortals service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/ListProcurementPortals">REST API Reference for ListProcurementPortals Operation</seealso>
        Task<ListProcurementPortalsResponse> ListProcurementPortalsAsync(ListProcurementPortalsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags for a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request);
#endif

        /// <summary>
        /// Lists the tags for a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Updates an existing procurement portal preference configuration. This operation can
        /// modify settings for e-invoice delivery and purchase order retrieval.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutProcurementPortalPreference service method.</param>
        /// <returns>The response from the PutProcurementPortalPreference service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ConflictException">
        /// The request could not be completed due to a conflict with the current state of the
        /// resource. This exception occurs when a concurrent modification is detected during
        /// an update operation, or when attempting to create a resource that already exists.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/PutProcurementPortalPreference">REST API Reference for PutProcurementPortalPreference Operation</seealso>
        PutProcurementPortalPreferenceResponse PutProcurementPortalPreference(PutProcurementPortalPreferenceRequest request);
#endif

        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Updates an existing procurement portal preference configuration. This operation can
        /// modify settings for e-invoice delivery and purchase order retrieval.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutProcurementPortalPreference service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutProcurementPortalPreference service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ConflictException">
        /// The request could not be completed due to a conflict with the current state of the
        /// resource. This exception occurs when a concurrent modification is detected during
        /// an update operation, or when attempting to create a resource that already exists.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/PutProcurementPortalPreference">REST API Reference for PutProcurementPortalPreference Operation</seealso>
        Task<PutProcurementPortalPreferenceResponse> PutProcurementPortalPreferenceAsync(PutProcurementPortalPreferenceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Sends a validation request for a procurement portal preference. This operation initiates
        /// the validation process by issuing a validation code that confirms ownership and connectivity
        /// of the configured procurement portal endpoint. Use <c>VerifyProcurementPortalValidation</c>
        /// to submit the received code and complete validation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SendProcurementPortalValidation service method.</param>
        /// <returns>The response from the SendProcurementPortalValidation service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/SendProcurementPortalValidation">REST API Reference for SendProcurementPortalValidation Operation</seealso>
        SendProcurementPortalValidationResponse SendProcurementPortalValidation(SendProcurementPortalValidationRequest request);
#endif

        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Sends a validation request for a procurement portal preference. This operation initiates
        /// the validation process by issuing a validation code that confirms ownership and connectivity
        /// of the configured procurement portal endpoint. Use <c>VerifyProcurementPortalValidation</c>
        /// to submit the received code and complete validation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SendProcurementPortalValidation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SendProcurementPortalValidation service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/SendProcurementPortalValidation">REST API Reference for SendProcurementPortalValidation Operation</seealso>
        Task<SendProcurementPortalValidationResponse> SendProcurementPortalValidationAsync(SendProcurementPortalValidationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds a tag to a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/TagResource">REST API Reference for TagResource Operation</seealso>
        TagResourceResponse TagResource(TagResourceRequest request);
#endif

        /// <summary>
        /// Adds a tag to a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/TagResource">REST API Reference for TagResource Operation</seealso>
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes a tag from a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/UntagResource">REST API Reference for UntagResource Operation</seealso>
        UntagResourceResponse UntagResource(UntagResourceRequest request);
#endif

        /// <summary>
        /// Removes a tag from a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/UntagResource">REST API Reference for UntagResource Operation</seealso>
        Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// You can update the invoice unit configuration at any time, and Amazon Web Services
        /// will use the latest configuration at the end of the month.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateInvoiceUnit service method.</param>
        /// <returns>The response from the UpdateInvoiceUnit service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/UpdateInvoiceUnit">REST API Reference for UpdateInvoiceUnit Operation</seealso>
        UpdateInvoiceUnitResponse UpdateInvoiceUnit(UpdateInvoiceUnitRequest request);
#endif

        /// <summary>
        /// You can update the invoice unit configuration at any time, and Amazon Web Services
        /// will use the latest configuration at the end of the month.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateInvoiceUnit service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateInvoiceUnit service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/UpdateInvoiceUnit">REST API Reference for UpdateInvoiceUnit Operation</seealso>
        Task<UpdateInvoiceUnitResponse> UpdateInvoiceUnitAsync(UpdateInvoiceUnitRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Updates the status of a procurement portal preference, including the activation state
        /// of e-invoice delivery and purchase order retrieval features.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProcurementPortalPreferenceStatus service method.</param>
        /// <returns>The response from the UpdateProcurementPortalPreferenceStatus service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ConflictException">
        /// The request could not be completed due to a conflict with the current state of the
        /// resource. This exception occurs when a concurrent modification is detected during
        /// an update operation, or when attempting to create a resource that already exists.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/UpdateProcurementPortalPreferenceStatus">REST API Reference for UpdateProcurementPortalPreferenceStatus Operation</seealso>
        UpdateProcurementPortalPreferenceStatusResponse UpdateProcurementPortalPreferenceStatus(UpdateProcurementPortalPreferenceStatusRequest request);
#endif

        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Updates the status of a procurement portal preference, including the activation state
        /// of e-invoice delivery and purchase order retrieval features.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProcurementPortalPreferenceStatus service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateProcurementPortalPreferenceStatus service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ConflictException">
        /// The request could not be completed due to a conflict with the current state of the
        /// resource. This exception occurs when a concurrent modification is detected during
        /// an update operation, or when attempting to create a resource that already exists.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ServiceQuotaExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account limits. The error message describes the limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/UpdateProcurementPortalPreferenceStatus">REST API Reference for UpdateProcurementPortalPreferenceStatus Operation</seealso>
        Task<UpdateProcurementPortalPreferenceStatusResponse> UpdateProcurementPortalPreferenceStatusAsync(UpdateProcurementPortalPreferenceStatusRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Submits a validation code to complete the validation of a procurement portal preference.
        /// Use this operation after calling <c>SendProcurementPortalValidation</c> to confirm
        /// ownership and connectivity of the configured procurement portal endpoint.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the VerifyProcurementPortalValidation service method.</param>
        /// <returns>The response from the VerifyProcurementPortalValidation service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/VerifyProcurementPortalValidation">REST API Reference for VerifyProcurementPortalValidation Operation</seealso>
        VerifyProcurementPortalValidationResponse VerifyProcurementPortalValidation(VerifyProcurementPortalValidationRequest request);
#endif

        /// <summary>
        /// <i> <b>This feature API is subject to changing at any time. For more information,
        /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
        /// Terms</a> (Betas and Previews).</b> </i> 
        /// 
        ///  
        /// <para>
        /// Submits a validation code to complete the validation of a procurement portal preference.
        /// Use this operation after calling <c>SendProcurementPortalValidation</c> to confirm
        /// ownership and connectivity of the configured procurement portal endpoint.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the VerifyProcurementPortalValidation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the VerifyProcurementPortalValidation service method, as returned by Invoicing.</returns>
        /// <exception cref="Amazon.Invoicing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.InternalServerException">
        /// The processing request failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ResourceNotFoundException">
        /// The resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Invoicing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/invoicing-2024-12-01/VerifyProcurementPortalValidation">REST API Reference for VerifyProcurementPortalValidation Operation</seealso>
        Task<VerifyProcurementPortalValidationResponse> VerifyProcurementPortalValidationAsync(VerifyProcurementPortalValidationRequest request, CancellationToken cancellationToken = default(CancellationToken));

        /// <summary>
        /// Returns the endpoint that will be used for a particular request.
        /// </summary>
        /// <param name="request">Request for the desired service operation.</param>
        /// <returns>The resolved endpoint for the given request.</returns>
        Amazon.Runtime.Endpoints.Endpoint DetermineServiceOperationEndpoint(AmazonWebServiceRequest request);

#if NET8_0_OR_GREATER
        // Warning CA1033 is issued when the child types can not call the method defined in parent types.
        // In this use case the intended caller is only meant to be the interface as a factory
        // method to create the child types. Given the SDK use case the warning can be ignored.
#pragma warning disable CA1033
        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonInvoicingConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonInvoicingConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonInvoicingConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonInvoicingConfig to create AmazonInvoicingClient");
            }

            return awsCredentials == null ?
                    new AmazonInvoicingClient(serviceClientConfig) :
                    new AmazonInvoicingClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
