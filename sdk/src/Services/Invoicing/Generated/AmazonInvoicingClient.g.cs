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
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net;
using Amazon.Invoicing.Model;
using Amazon.Invoicing.Model.Internal.MarshallTransformations;
using Amazon.Invoicing.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.Invoicing
{
    /// <summary>
    /// <para>Implementation for accessing Invoicing</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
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
    public partial class AmazonInvoicingClient : AmazonServiceClient, IAmazonInvoicing
    {
        private static IServiceMetadata serviceMetadata = new AmazonInvoicingMetadata();
        private IInvoicingPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IInvoicingPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new InvoicingPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonInvoicingClient with the credentials loaded from the application's
        /// default configuration, and if unsuccessful from the Instance Profile service on an EC2 instance.
        /// 
        /// Example App.config with credentials set. 
        /// <code>
        /// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
        /// &lt;configuration&gt;
        ///     &lt;appSettings&gt;
        ///         &lt;add key="AWSProfileName" value="AWS Default"/&gt;
        ///     &lt;/appSettings&gt;
        /// &lt;/configuration&gt;
        /// </code>
        /// 
        /// </summary>
        public AmazonInvoicingClient() : base(new AmazonInvoicingConfig()) { }

        /// <summary>
        /// Constructs AmazonInvoicingClient with the credentials loaded from the application's
        /// default configuration, and if unsuccessful from the Instance Profile service on an EC2 instance.
        /// 
        /// Example App.config with credentials set. 
        /// <code>
        /// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
        /// &lt;configuration&gt;
        ///     &lt;appSettings&gt;
        ///         &lt;add key="AWSProfileName" value="AWS Default"/&gt;
        ///     &lt;/appSettings&gt;
        /// &lt;/configuration&gt;
        /// </code>
        /// 
        /// </summary>
        /// <param name="region">The region to connect.</param>
        public AmazonInvoicingClient(RegionEndpoint region) : base(new AmazonInvoicingConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonInvoicingClient with the credentials loaded from the application's
        /// default configuration, and if unsuccessful from the Instance Profile service on an EC2 instance.
        /// 
        /// Example App.config with credentials set. 
        /// <code>
        /// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
        /// &lt;configuration&gt;
        ///     &lt;appSettings&gt;
        ///         &lt;add key="AWSProfileName" value="AWS Default"/&gt;
        ///     &lt;/appSettings&gt;
        /// &lt;/configuration&gt;
        /// </code>
        /// 
        /// </summary>
        /// <param name="config">The AmazonInvoicingClient Configuration Object</param>
        public AmazonInvoicingClient(AmazonInvoicingConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonInvoicingClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonInvoicingClient(AWSCredentials credentials)
            : this(credentials, new AmazonInvoicingConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonInvoicingClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonInvoicingClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonInvoicingConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonInvoicingClient with AWS Credentials and an
        /// AmazonInvoicingClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonInvoicingClient Configuration Object</param>
        public AmazonInvoicingClient(AWSCredentials credentials, AmazonInvoicingConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonInvoicingClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonInvoicingClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonInvoicingConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonInvoicingClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonInvoicingClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonInvoicingConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonInvoicingClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonInvoicingClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonInvoicingClient Configuration Object</param>
        public AmazonInvoicingClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonInvoicingConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonInvoicingClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonInvoicingClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonInvoicingConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonInvoicingClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonInvoicingClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonInvoicingConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonInvoicingClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonInvoicingClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonInvoicingClient Configuration Object</param>
        public AmazonInvoicingClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonInvoicingConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, clientConfig)
        {
        }

        /// <summary>
        /// Customizes the runtime pipeline.
        /// </summary>
        /// <param name="pipeline">Runtime pipeline for the current client.</param>
        protected override void CustomizeRuntimePipeline(RuntimePipeline pipeline)
        {
            pipeline.RemoveHandler<Amazon.Runtime.Internal.EndpointResolver>();
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonInvoicingEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonInvoicingAuthSchemeHandler());
        }

        /// <summary>
        /// Capture metadata for the service.
        /// </summary>
        protected override IServiceMetadata ServiceMetadata
        {
            get
            {
                return serviceMetadata;
            }
        }

        /// <summary>
        /// Disposes the service client.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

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
        public virtual BatchGetInvoiceProfileResponse BatchGetInvoiceProfile(BatchGetInvoiceProfileRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetInvoiceProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetInvoiceProfileResponseUnmarshaller.Instance;

            return Invoke<BatchGetInvoiceProfileResponse>(request, options);
        }
#else
        internal virtual BatchGetInvoiceProfileResponse BatchGetInvoiceProfile(BatchGetInvoiceProfileRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetInvoiceProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetInvoiceProfileResponseUnmarshaller.Instance;

            return Invoke<BatchGetInvoiceProfileResponse>(request, options);
        }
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
        public virtual Task<BatchGetInvoiceProfileResponse> BatchGetInvoiceProfileAsync(BatchGetInvoiceProfileRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetInvoiceProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetInvoiceProfileResponseUnmarshaller.Instance;

            return InvokeAsync<BatchGetInvoiceProfileResponse>(request, options, cancellationToken);
        }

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
        public virtual CreateInvoiceUnitResponse CreateInvoiceUnit(CreateInvoiceUnitRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateInvoiceUnitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateInvoiceUnitResponseUnmarshaller.Instance;

            return Invoke<CreateInvoiceUnitResponse>(request, options);
        }
#else
        internal virtual CreateInvoiceUnitResponse CreateInvoiceUnit(CreateInvoiceUnitRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateInvoiceUnitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateInvoiceUnitResponseUnmarshaller.Instance;

            return Invoke<CreateInvoiceUnitResponse>(request, options);
        }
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
        public virtual Task<CreateInvoiceUnitResponse> CreateInvoiceUnitAsync(CreateInvoiceUnitRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateInvoiceUnitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateInvoiceUnitResponseUnmarshaller.Instance;

            return InvokeAsync<CreateInvoiceUnitResponse>(request, options, cancellationToken);
        }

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
        public virtual CreateProcurementPortalPreferenceResponse CreateProcurementPortalPreference(CreateProcurementPortalPreferenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProcurementPortalPreferenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProcurementPortalPreferenceResponseUnmarshaller.Instance;

            return Invoke<CreateProcurementPortalPreferenceResponse>(request, options);
        }
#else
        internal virtual CreateProcurementPortalPreferenceResponse CreateProcurementPortalPreference(CreateProcurementPortalPreferenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProcurementPortalPreferenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProcurementPortalPreferenceResponseUnmarshaller.Instance;

            return Invoke<CreateProcurementPortalPreferenceResponse>(request, options);
        }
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
        public virtual Task<CreateProcurementPortalPreferenceResponse> CreateProcurementPortalPreferenceAsync(CreateProcurementPortalPreferenceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProcurementPortalPreferenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProcurementPortalPreferenceResponseUnmarshaller.Instance;

            return InvokeAsync<CreateProcurementPortalPreferenceResponse>(request, options, cancellationToken);
        }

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
        public virtual DeleteInvoiceUnitResponse DeleteInvoiceUnit(DeleteInvoiceUnitRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInvoiceUnitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInvoiceUnitResponseUnmarshaller.Instance;

            return Invoke<DeleteInvoiceUnitResponse>(request, options);
        }
#else
        internal virtual DeleteInvoiceUnitResponse DeleteInvoiceUnit(DeleteInvoiceUnitRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInvoiceUnitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInvoiceUnitResponseUnmarshaller.Instance;

            return Invoke<DeleteInvoiceUnitResponse>(request, options);
        }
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
        public virtual Task<DeleteInvoiceUnitResponse> DeleteInvoiceUnitAsync(DeleteInvoiceUnitRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInvoiceUnitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInvoiceUnitResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteInvoiceUnitResponse>(request, options, cancellationToken);
        }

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
        public virtual DeleteProcurementPortalPreferenceResponse DeleteProcurementPortalPreference(DeleteProcurementPortalPreferenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProcurementPortalPreferenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProcurementPortalPreferenceResponseUnmarshaller.Instance;

            return Invoke<DeleteProcurementPortalPreferenceResponse>(request, options);
        }
#else
        internal virtual DeleteProcurementPortalPreferenceResponse DeleteProcurementPortalPreference(DeleteProcurementPortalPreferenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProcurementPortalPreferenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProcurementPortalPreferenceResponseUnmarshaller.Instance;

            return Invoke<DeleteProcurementPortalPreferenceResponse>(request, options);
        }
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
        public virtual Task<DeleteProcurementPortalPreferenceResponse> DeleteProcurementPortalPreferenceAsync(DeleteProcurementPortalPreferenceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProcurementPortalPreferenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProcurementPortalPreferenceResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteProcurementPortalPreferenceResponse>(request, options, cancellationToken);
        }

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
        public virtual GetEinvoiceDocumentResponse GetEinvoiceDocument(GetEinvoiceDocumentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEinvoiceDocumentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEinvoiceDocumentResponseUnmarshaller.Instance;

            return Invoke<GetEinvoiceDocumentResponse>(request, options);
        }
#else
        internal virtual GetEinvoiceDocumentResponse GetEinvoiceDocument(GetEinvoiceDocumentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEinvoiceDocumentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEinvoiceDocumentResponseUnmarshaller.Instance;

            return Invoke<GetEinvoiceDocumentResponse>(request, options);
        }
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
        public virtual Task<GetEinvoiceDocumentResponse> GetEinvoiceDocumentAsync(GetEinvoiceDocumentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEinvoiceDocumentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEinvoiceDocumentResponseUnmarshaller.Instance;

            return InvokeAsync<GetEinvoiceDocumentResponse>(request, options, cancellationToken);
        }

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
        public virtual GetInvoicePDFResponse GetInvoicePDF(GetInvoicePDFRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInvoicePDFRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInvoicePDFResponseUnmarshaller.Instance;

            return Invoke<GetInvoicePDFResponse>(request, options);
        }
#else
        internal virtual GetInvoicePDFResponse GetInvoicePDF(GetInvoicePDFRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInvoicePDFRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInvoicePDFResponseUnmarshaller.Instance;

            return Invoke<GetInvoicePDFResponse>(request, options);
        }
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
        public virtual Task<GetInvoicePDFResponse> GetInvoicePDFAsync(GetInvoicePDFRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInvoicePDFRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInvoicePDFResponseUnmarshaller.Instance;

            return InvokeAsync<GetInvoicePDFResponse>(request, options, cancellationToken);
        }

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
        public virtual GetInvoiceUnitResponse GetInvoiceUnit(GetInvoiceUnitRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInvoiceUnitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInvoiceUnitResponseUnmarshaller.Instance;

            return Invoke<GetInvoiceUnitResponse>(request, options);
        }
#else
        internal virtual GetInvoiceUnitResponse GetInvoiceUnit(GetInvoiceUnitRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInvoiceUnitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInvoiceUnitResponseUnmarshaller.Instance;

            return Invoke<GetInvoiceUnitResponse>(request, options);
        }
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
        public virtual Task<GetInvoiceUnitResponse> GetInvoiceUnitAsync(GetInvoiceUnitRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInvoiceUnitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInvoiceUnitResponseUnmarshaller.Instance;

            return InvokeAsync<GetInvoiceUnitResponse>(request, options, cancellationToken);
        }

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
        public virtual GetProcurementPortalPreferenceResponse GetProcurementPortalPreference(GetProcurementPortalPreferenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProcurementPortalPreferenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProcurementPortalPreferenceResponseUnmarshaller.Instance;

            return Invoke<GetProcurementPortalPreferenceResponse>(request, options);
        }
#else
        internal virtual GetProcurementPortalPreferenceResponse GetProcurementPortalPreference(GetProcurementPortalPreferenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProcurementPortalPreferenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProcurementPortalPreferenceResponseUnmarshaller.Instance;

            return Invoke<GetProcurementPortalPreferenceResponse>(request, options);
        }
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
        public virtual Task<GetProcurementPortalPreferenceResponse> GetProcurementPortalPreferenceAsync(GetProcurementPortalPreferenceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProcurementPortalPreferenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProcurementPortalPreferenceResponseUnmarshaller.Instance;

            return InvokeAsync<GetProcurementPortalPreferenceResponse>(request, options, cancellationToken);
        }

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
        public virtual ListInvoiceSummariesResponse ListInvoiceSummaries(ListInvoiceSummariesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInvoiceSummariesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInvoiceSummariesResponseUnmarshaller.Instance;

            return Invoke<ListInvoiceSummariesResponse>(request, options);
        }
#else
        internal virtual ListInvoiceSummariesResponse ListInvoiceSummaries(ListInvoiceSummariesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInvoiceSummariesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInvoiceSummariesResponseUnmarshaller.Instance;

            return Invoke<ListInvoiceSummariesResponse>(request, options);
        }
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
        public virtual Task<ListInvoiceSummariesResponse> ListInvoiceSummariesAsync(ListInvoiceSummariesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInvoiceSummariesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInvoiceSummariesResponseUnmarshaller.Instance;

            return InvokeAsync<ListInvoiceSummariesResponse>(request, options, cancellationToken);
        }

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
        public virtual ListInvoiceUnitsResponse ListInvoiceUnits(ListInvoiceUnitsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInvoiceUnitsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInvoiceUnitsResponseUnmarshaller.Instance;

            return Invoke<ListInvoiceUnitsResponse>(request, options);
        }
#else
        internal virtual ListInvoiceUnitsResponse ListInvoiceUnits(ListInvoiceUnitsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInvoiceUnitsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInvoiceUnitsResponseUnmarshaller.Instance;

            return Invoke<ListInvoiceUnitsResponse>(request, options);
        }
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
        public virtual Task<ListInvoiceUnitsResponse> ListInvoiceUnitsAsync(ListInvoiceUnitsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInvoiceUnitsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInvoiceUnitsResponseUnmarshaller.Instance;

            return InvokeAsync<ListInvoiceUnitsResponse>(request, options, cancellationToken);
        }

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
        public virtual ListProcurementPortalPreferencesResponse ListProcurementPortalPreferences(ListProcurementPortalPreferencesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProcurementPortalPreferencesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProcurementPortalPreferencesResponseUnmarshaller.Instance;

            return Invoke<ListProcurementPortalPreferencesResponse>(request, options);
        }
#else
        internal virtual ListProcurementPortalPreferencesResponse ListProcurementPortalPreferences(ListProcurementPortalPreferencesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProcurementPortalPreferencesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProcurementPortalPreferencesResponseUnmarshaller.Instance;

            return Invoke<ListProcurementPortalPreferencesResponse>(request, options);
        }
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
        public virtual Task<ListProcurementPortalPreferencesResponse> ListProcurementPortalPreferencesAsync(ListProcurementPortalPreferencesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProcurementPortalPreferencesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProcurementPortalPreferencesResponseUnmarshaller.Instance;

            return InvokeAsync<ListProcurementPortalPreferencesResponse>(request, options, cancellationToken);
        }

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
        public virtual ListProcurementPortalSuppliersResponse ListProcurementPortalSuppliers(ListProcurementPortalSuppliersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProcurementPortalSuppliersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProcurementPortalSuppliersResponseUnmarshaller.Instance;

            return Invoke<ListProcurementPortalSuppliersResponse>(request, options);
        }
#else
        internal virtual ListProcurementPortalSuppliersResponse ListProcurementPortalSuppliers(ListProcurementPortalSuppliersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProcurementPortalSuppliersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProcurementPortalSuppliersResponseUnmarshaller.Instance;

            return Invoke<ListProcurementPortalSuppliersResponse>(request, options);
        }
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
        public virtual Task<ListProcurementPortalSuppliersResponse> ListProcurementPortalSuppliersAsync(ListProcurementPortalSuppliersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProcurementPortalSuppliersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProcurementPortalSuppliersResponseUnmarshaller.Instance;

            return InvokeAsync<ListProcurementPortalSuppliersResponse>(request, options, cancellationToken);
        }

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
        public virtual ListProcurementPortalsResponse ListProcurementPortals(ListProcurementPortalsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProcurementPortalsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProcurementPortalsResponseUnmarshaller.Instance;

            return Invoke<ListProcurementPortalsResponse>(request, options);
        }
#else
        internal virtual ListProcurementPortalsResponse ListProcurementPortals(ListProcurementPortalsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProcurementPortalsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProcurementPortalsResponseUnmarshaller.Instance;

            return Invoke<ListProcurementPortalsResponse>(request, options);
        }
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
        public virtual Task<ListProcurementPortalsResponse> ListProcurementPortalsAsync(ListProcurementPortalsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProcurementPortalsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProcurementPortalsResponseUnmarshaller.Instance;

            return InvokeAsync<ListProcurementPortalsResponse>(request, options, cancellationToken);
        }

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
        public virtual ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return Invoke<ListTagsForResourceResponse>(request, options);
        }
#else
        internal virtual ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return Invoke<ListTagsForResourceResponse>(request, options);
        }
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
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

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
        public virtual PutProcurementPortalPreferenceResponse PutProcurementPortalPreference(PutProcurementPortalPreferenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutProcurementPortalPreferenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutProcurementPortalPreferenceResponseUnmarshaller.Instance;

            return Invoke<PutProcurementPortalPreferenceResponse>(request, options);
        }
#else
        internal virtual PutProcurementPortalPreferenceResponse PutProcurementPortalPreference(PutProcurementPortalPreferenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutProcurementPortalPreferenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutProcurementPortalPreferenceResponseUnmarshaller.Instance;

            return Invoke<PutProcurementPortalPreferenceResponse>(request, options);
        }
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
        public virtual Task<PutProcurementPortalPreferenceResponse> PutProcurementPortalPreferenceAsync(PutProcurementPortalPreferenceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutProcurementPortalPreferenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutProcurementPortalPreferenceResponseUnmarshaller.Instance;

            return InvokeAsync<PutProcurementPortalPreferenceResponse>(request, options, cancellationToken);
        }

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
        public virtual SendProcurementPortalValidationResponse SendProcurementPortalValidation(SendProcurementPortalValidationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SendProcurementPortalValidationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SendProcurementPortalValidationResponseUnmarshaller.Instance;

            return Invoke<SendProcurementPortalValidationResponse>(request, options);
        }
#else
        internal virtual SendProcurementPortalValidationResponse SendProcurementPortalValidation(SendProcurementPortalValidationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SendProcurementPortalValidationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SendProcurementPortalValidationResponseUnmarshaller.Instance;

            return Invoke<SendProcurementPortalValidationResponse>(request, options);
        }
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
        public virtual Task<SendProcurementPortalValidationResponse> SendProcurementPortalValidationAsync(SendProcurementPortalValidationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SendProcurementPortalValidationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SendProcurementPortalValidationResponseUnmarshaller.Instance;

            return InvokeAsync<SendProcurementPortalValidationResponse>(request, options, cancellationToken);
        }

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
        public virtual TagResourceResponse TagResource(TagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return Invoke<TagResourceResponse>(request, options);
        }
#else
        internal virtual TagResourceResponse TagResource(TagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return Invoke<TagResourceResponse>(request, options);
        }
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
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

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
        public virtual UntagResourceResponse UntagResource(UntagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return Invoke<UntagResourceResponse>(request, options);
        }
#else
        internal virtual UntagResourceResponse UntagResource(UntagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return Invoke<UntagResourceResponse>(request, options);
        }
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
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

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
        public virtual UpdateInvoiceUnitResponse UpdateInvoiceUnit(UpdateInvoiceUnitRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateInvoiceUnitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateInvoiceUnitResponseUnmarshaller.Instance;

            return Invoke<UpdateInvoiceUnitResponse>(request, options);
        }
#else
        internal virtual UpdateInvoiceUnitResponse UpdateInvoiceUnit(UpdateInvoiceUnitRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateInvoiceUnitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateInvoiceUnitResponseUnmarshaller.Instance;

            return Invoke<UpdateInvoiceUnitResponse>(request, options);
        }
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
        public virtual Task<UpdateInvoiceUnitResponse> UpdateInvoiceUnitAsync(UpdateInvoiceUnitRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateInvoiceUnitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateInvoiceUnitResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateInvoiceUnitResponse>(request, options, cancellationToken);
        }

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
        public virtual UpdateProcurementPortalPreferenceStatusResponse UpdateProcurementPortalPreferenceStatus(UpdateProcurementPortalPreferenceStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProcurementPortalPreferenceStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProcurementPortalPreferenceStatusResponseUnmarshaller.Instance;

            return Invoke<UpdateProcurementPortalPreferenceStatusResponse>(request, options);
        }
#else
        internal virtual UpdateProcurementPortalPreferenceStatusResponse UpdateProcurementPortalPreferenceStatus(UpdateProcurementPortalPreferenceStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProcurementPortalPreferenceStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProcurementPortalPreferenceStatusResponseUnmarshaller.Instance;

            return Invoke<UpdateProcurementPortalPreferenceStatusResponse>(request, options);
        }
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
        public virtual Task<UpdateProcurementPortalPreferenceStatusResponse> UpdateProcurementPortalPreferenceStatusAsync(UpdateProcurementPortalPreferenceStatusRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProcurementPortalPreferenceStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProcurementPortalPreferenceStatusResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateProcurementPortalPreferenceStatusResponse>(request, options, cancellationToken);
        }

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
        public virtual VerifyProcurementPortalValidationResponse VerifyProcurementPortalValidation(VerifyProcurementPortalValidationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = VerifyProcurementPortalValidationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = VerifyProcurementPortalValidationResponseUnmarshaller.Instance;

            return Invoke<VerifyProcurementPortalValidationResponse>(request, options);
        }
#else
        internal virtual VerifyProcurementPortalValidationResponse VerifyProcurementPortalValidation(VerifyProcurementPortalValidationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = VerifyProcurementPortalValidationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = VerifyProcurementPortalValidationResponseUnmarshaller.Instance;

            return Invoke<VerifyProcurementPortalValidationResponse>(request, options);
        }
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
        public virtual Task<VerifyProcurementPortalValidationResponse> VerifyProcurementPortalValidationAsync(VerifyProcurementPortalValidationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = VerifyProcurementPortalValidationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = VerifyProcurementPortalValidationResponseUnmarshaller.Instance;

            return InvokeAsync<VerifyProcurementPortalValidationResponse>(request, options, cancellationToken);
        }

        /// <summary>
        /// Returns the endpoint that will be used for a particular request.
        /// </summary>
        /// <param name="request">Request for the desired service operation.</param>
        /// <returns>The resolved endpoint for the given request.</returns>
        public Amazon.Runtime.Endpoints.Endpoint DetermineServiceOperationEndpoint(AmazonWebServiceRequest request)
        {
            var parameters = new ServiceOperationEndpointParameters(request);
            return Config.DetermineServiceOperationEndpoint(parameters);
        }
    }
}
