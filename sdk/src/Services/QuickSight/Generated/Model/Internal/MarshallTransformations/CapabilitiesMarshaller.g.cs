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

using Amazon.QuickSight.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.QuickSight.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Capabilities Marshaller
    /// </summary>
    public partial class CapabilitiesMarshaller : IRequestMarshaller<Capabilities, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(Capabilities requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetACPAgents())
            {
                context.Writer.WritePropertyName("ACPAgents");
                context.Writer.WriteStringValue(requestObject.ACPAgents);
            }

            if (requestObject.IsSetAWSEventsCentralAction())
            {
                context.Writer.WritePropertyName("AWSEventsCentralAction");
                context.Writer.WriteStringValue(requestObject.AWSEventsCentralAction);
            }

            if (requestObject.IsSetAccessAppsNativeDataStore())
            {
                context.Writer.WritePropertyName("AccessAppsNativeDataStore");
                context.Writer.WriteStringValue(requestObject.AccessAppsNativeDataStore);
            }

            if (requestObject.IsSetAction())
            {
                context.Writer.WritePropertyName("Action");
                context.Writer.WriteStringValue(requestObject.Action);
            }

            if (requestObject.IsSetAddOrRunAnomalyDetectionForAnalyses())
            {
                context.Writer.WritePropertyName("AddOrRunAnomalyDetectionForAnalyses");
                context.Writer.WriteStringValue(requestObject.AddOrRunAnomalyDetectionForAnalyses);
            }

            if (requestObject.IsSetAdobeAction())
            {
                context.Writer.WritePropertyName("AdobeAction");
                context.Writer.WriteStringValue(requestObject.AdobeAction);
            }

            if (requestObject.IsSetAdobeAnalyticsDataSource())
            {
                context.Writer.WritePropertyName("AdobeAnalyticsDataSource");
                context.Writer.WriteStringValue(requestObject.AdobeAnalyticsDataSource);
            }

            if (requestObject.IsSetAirtableAction())
            {
                context.Writer.WritePropertyName("AirtableAction");
                context.Writer.WriteStringValue(requestObject.AirtableAction);
            }

            if (requestObject.IsSetAmazonBedrockARSAction())
            {
                context.Writer.WritePropertyName("AmazonBedrockARSAction");
                context.Writer.WriteStringValue(requestObject.AmazonBedrockARSAction);
            }

            if (requestObject.IsSetAmazonBedrockFSAction())
            {
                context.Writer.WritePropertyName("AmazonBedrockFSAction");
                context.Writer.WriteStringValue(requestObject.AmazonBedrockFSAction);
            }

            if (requestObject.IsSetAmazonBedrockKRSAction())
            {
                context.Writer.WritePropertyName("AmazonBedrockKRSAction");
                context.Writer.WriteStringValue(requestObject.AmazonBedrockKRSAction);
            }

            if (requestObject.IsSetAmazonSThreeAction())
            {
                context.Writer.WritePropertyName("AmazonSThreeAction");
                context.Writer.WriteStringValue(requestObject.AmazonSThreeAction);
            }

            if (requestObject.IsSetAmazonSellingPartnerAction())
            {
                context.Writer.WritePropertyName("AmazonSellingPartnerAction");
                context.Writer.WriteStringValue(requestObject.AmazonSellingPartnerAction);
            }

            if (requestObject.IsSetAmplitudeAction())
            {
                context.Writer.WritePropertyName("AmplitudeAction");
                context.Writer.WriteStringValue(requestObject.AmplitudeAction);
            }

            if (requestObject.IsSetAnalysis())
            {
                context.Writer.WritePropertyName("Analysis");
                context.Writer.WriteStringValue(requestObject.Analysis);
            }

            if (requestObject.IsSetApproveFlowShareRequests())
            {
                context.Writer.WritePropertyName("ApproveFlowShareRequests");
                context.Writer.WriteStringValue(requestObject.ApproveFlowShareRequests);
            }

            if (requestObject.IsSetApps())
            {
                context.Writer.WritePropertyName("Apps");
                context.Writer.WriteStringValue(requestObject.Apps);
            }

            if (requestObject.IsSetAsanaAction())
            {
                context.Writer.WritePropertyName("AsanaAction");
                context.Writer.WriteStringValue(requestObject.AsanaAction);
            }

            if (requestObject.IsSetAthenaDataSource())
            {
                context.Writer.WritePropertyName("AthenaDataSource");
                context.Writer.WriteStringValue(requestObject.AthenaDataSource);
            }

            if (requestObject.IsSetAuroraDataSource())
            {
                context.Writer.WritePropertyName("AuroraDataSource");
                context.Writer.WriteStringValue(requestObject.AuroraDataSource);
            }

            if (requestObject.IsSetAutomate())
            {
                context.Writer.WritePropertyName("Automate");
                context.Writer.WriteStringValue(requestObject.Automate);
            }

            if (requestObject.IsSetBambooHRAction())
            {
                context.Writer.WritePropertyName("BambooHRAction");
                context.Writer.WriteStringValue(requestObject.BambooHRAction);
            }

            if (requestObject.IsSetBedrockManagedKnowledgeBase())
            {
                context.Writer.WritePropertyName("BedrockManagedKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.BedrockManagedKnowledgeBase);
            }

            if (requestObject.IsSetBeeAction())
            {
                context.Writer.WritePropertyName("BeeAction");
                context.Writer.WriteStringValue(requestObject.BeeAction);
            }

            if (requestObject.IsSetBoxAgentAction())
            {
                context.Writer.WritePropertyName("BoxAgentAction");
                context.Writer.WriteStringValue(requestObject.BoxAgentAction);
            }

            if (requestObject.IsSetBoxKnowledgeBase())
            {
                context.Writer.WritePropertyName("BoxKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.BoxKnowledgeBase);
            }

            if (requestObject.IsSetBriefing())
            {
                context.Writer.WritePropertyName("Briefing");
                context.Writer.WriteStringValue(requestObject.Briefing);
            }

            if (requestObject.IsSetBrowserAutomation())
            {
                context.Writer.WritePropertyName("BrowserAutomation");
                context.Writer.WriteStringValue(requestObject.BrowserAutomation);
            }

            if (requestObject.IsSetBuildCalculatedFieldWithQ())
            {
                context.Writer.WritePropertyName("BuildCalculatedFieldWithQ");
                context.Writer.WriteStringValue(requestObject.BuildCalculatedFieldWithQ);
            }

            if (requestObject.IsSetCanvaAgentAction())
            {
                context.Writer.WritePropertyName("CanvaAgentAction");
                context.Writer.WriteStringValue(requestObject.CanvaAgentAction);
            }

            if (requestObject.IsSetChatAgent())
            {
                context.Writer.WritePropertyName("ChatAgent");
                context.Writer.WriteStringValue(requestObject.ChatAgent);
            }

            if (requestObject.IsSetChatNotifications())
            {
                context.Writer.WritePropertyName("ChatNotifications");
                context.Writer.WriteStringValue(requestObject.ChatNotifications);
            }

            if (requestObject.IsSetCiscoWebexMeetingsAction())
            {
                context.Writer.WritePropertyName("CiscoWebexMeetingsAction");
                context.Writer.WriteStringValue(requestObject.CiscoWebexMeetingsAction);
            }

            if (requestObject.IsSetCiscoWebexVidcastAction())
            {
                context.Writer.WritePropertyName("CiscoWebexVidcastAction");
                context.Writer.WriteStringValue(requestObject.CiscoWebexVidcastAction);
            }

            if (requestObject.IsSetClioAction())
            {
                context.Writer.WritePropertyName("ClioAction");
                context.Writer.WriteStringValue(requestObject.ClioAction);
            }

            if (requestObject.IsSetCodeExecution())
            {
                context.Writer.WritePropertyName("CodeExecution");
                context.Writer.WriteStringValue(requestObject.CodeExecution);
            }

            if (requestObject.IsSetComprehendAction())
            {
                context.Writer.WritePropertyName("ComprehendAction");
                context.Writer.WriteStringValue(requestObject.ComprehendAction);
            }

            if (requestObject.IsSetComprehendMedicalAction())
            {
                context.Writer.WritePropertyName("ComprehendMedicalAction");
                context.Writer.WriteStringValue(requestObject.ComprehendMedicalAction);
            }

            if (requestObject.IsSetConfluenceAction())
            {
                context.Writer.WritePropertyName("ConfluenceAction");
                context.Writer.WriteStringValue(requestObject.ConfluenceAction);
            }

            if (requestObject.IsSetConfluenceKnowledgeBase())
            {
                context.Writer.WritePropertyName("ConfluenceKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.ConfluenceKnowledgeBase);
            }

            if (requestObject.IsSetCreateAdobeAnalyticsDataSource())
            {
                context.Writer.WritePropertyName("CreateAdobeAnalyticsDataSource");
                context.Writer.WriteStringValue(requestObject.CreateAdobeAnalyticsDataSource);
            }

            if (requestObject.IsSetCreateAndUpdateAWSEventsCentralAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateAWSEventsCentralAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateAWSEventsCentralAction);
            }

            if (requestObject.IsSetCreateAndUpdateAdobeAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateAdobeAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateAdobeAction);
            }

            if (requestObject.IsSetCreateAndUpdateAirtableAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateAirtableAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateAirtableAction);
            }

            if (requestObject.IsSetCreateAndUpdateAmazonBedrockARSAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateAmazonBedrockARSAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateAmazonBedrockARSAction);
            }

            if (requestObject.IsSetCreateAndUpdateAmazonBedrockFSAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateAmazonBedrockFSAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateAmazonBedrockFSAction);
            }

            if (requestObject.IsSetCreateAndUpdateAmazonBedrockKRSAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateAmazonBedrockKRSAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateAmazonBedrockKRSAction);
            }

            if (requestObject.IsSetCreateAndUpdateAmazonSThreeAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateAmazonSThreeAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateAmazonSThreeAction);
            }

            if (requestObject.IsSetCreateAndUpdateAmazonSellingPartnerAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateAmazonSellingPartnerAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateAmazonSellingPartnerAction);
            }

            if (requestObject.IsSetCreateAndUpdateAmplitudeAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateAmplitudeAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateAmplitudeAction);
            }

            if (requestObject.IsSetCreateAndUpdateApps())
            {
                context.Writer.WritePropertyName("CreateAndUpdateApps");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateApps);
            }

            if (requestObject.IsSetCreateAndUpdateAsanaAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateAsanaAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateAsanaAction);
            }

            if (requestObject.IsSetCreateAndUpdateBambooHRAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateBambooHRAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateBambooHRAction);
            }

            if (requestObject.IsSetCreateAndUpdateBedrockManagedKnowledgeBase())
            {
                context.Writer.WritePropertyName("CreateAndUpdateBedrockManagedKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateBedrockManagedKnowledgeBase);
            }

            if (requestObject.IsSetCreateAndUpdateBeeAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateBeeAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateBeeAction);
            }

            if (requestObject.IsSetCreateAndUpdateBoxAgentAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateBoxAgentAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateBoxAgentAction);
            }

            if (requestObject.IsSetCreateAndUpdateBoxKnowledgeBase())
            {
                context.Writer.WritePropertyName("CreateAndUpdateBoxKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateBoxKnowledgeBase);
            }

            if (requestObject.IsSetCreateAndUpdateBrandKit())
            {
                context.Writer.WritePropertyName("CreateAndUpdateBrandKit");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateBrandKit);
            }

            if (requestObject.IsSetCreateAndUpdateCanvaAgentAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateCanvaAgentAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateCanvaAgentAction);
            }

            if (requestObject.IsSetCreateAndUpdateCiscoWebexMeetingsAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateCiscoWebexMeetingsAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateCiscoWebexMeetingsAction);
            }

            if (requestObject.IsSetCreateAndUpdateCiscoWebexVidcastAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateCiscoWebexVidcastAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateCiscoWebexVidcastAction);
            }

            if (requestObject.IsSetCreateAndUpdateClioAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateClioAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateClioAction);
            }

            if (requestObject.IsSetCreateAndUpdateComprehendAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateComprehendAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateComprehendAction);
            }

            if (requestObject.IsSetCreateAndUpdateComprehendMedicalAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateComprehendMedicalAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateComprehendMedicalAction);
            }

            if (requestObject.IsSetCreateAndUpdateConfluenceAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateConfluenceAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateConfluenceAction);
            }

            if (requestObject.IsSetCreateAndUpdateConfluenceKnowledgeBase())
            {
                context.Writer.WritePropertyName("CreateAndUpdateConfluenceKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateConfluenceKnowledgeBase);
            }

            if (requestObject.IsSetCreateAndUpdateDashboardEmailReports())
            {
                context.Writer.WritePropertyName("CreateAndUpdateDashboardEmailReports");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateDashboardEmailReports);
            }

            if (requestObject.IsSetCreateAndUpdateDataSources())
            {
                context.Writer.WritePropertyName("CreateAndUpdateDataSources");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateDataSources);
            }

            if (requestObject.IsSetCreateAndUpdateDatasets())
            {
                context.Writer.WritePropertyName("CreateAndUpdateDatasets");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateDatasets);
            }

            if (requestObject.IsSetCreateAndUpdateDocusignAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateDocusignAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateDocusignAction);
            }

            if (requestObject.IsSetCreateAndUpdateDropboxAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateDropboxAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateDropboxAction);
            }

            if (requestObject.IsSetCreateAndUpdateDunAndBradstreetAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateDunAndBradstreetAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateDunAndBradstreetAction);
            }

            if (requestObject.IsSetCreateAndUpdateEpiqAIAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateEpiqAIAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateEpiqAIAction);
            }

            if (requestObject.IsSetCreateAndUpdateFactSetAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateFactSetAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateFactSetAction);
            }

            if (requestObject.IsSetCreateAndUpdateFigmaAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateFigmaAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateFigmaAction);
            }

            if (requestObject.IsSetCreateAndUpdateGenericHTTPAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGenericHTTPAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGenericHTTPAction);
            }

            if (requestObject.IsSetCreateAndUpdateGithubAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGithubAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGithubAction);
            }

            if (requestObject.IsSetCreateAndUpdateGmailAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGmailAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGmailAction);
            }

            if (requestObject.IsSetCreateAndUpdateGongAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGongAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGongAction);
            }

            if (requestObject.IsSetCreateAndUpdateGoogleAnalyticsAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGoogleAnalyticsAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGoogleAnalyticsAction);
            }

            if (requestObject.IsSetCreateAndUpdateGoogleCalendarAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGoogleCalendarAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGoogleCalendarAction);
            }

            if (requestObject.IsSetCreateAndUpdateGoogleChatAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGoogleChatAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGoogleChatAction);
            }

            if (requestObject.IsSetCreateAndUpdateGoogleDocsAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGoogleDocsAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGoogleDocsAction);
            }

            if (requestObject.IsSetCreateAndUpdateGoogleDriveAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGoogleDriveAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGoogleDriveAction);
            }

            if (requestObject.IsSetCreateAndUpdateGoogleDriveKnowledgeBase())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGoogleDriveKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGoogleDriveKnowledgeBase);
            }

            if (requestObject.IsSetCreateAndUpdateGoogleMeetAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGoogleMeetAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGoogleMeetAction);
            }

            if (requestObject.IsSetCreateAndUpdateGoogleSheetsAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGoogleSheetsAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGoogleSheetsAction);
            }

            if (requestObject.IsSetCreateAndUpdateGoogleSlidesAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateGoogleSlidesAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateGoogleSlidesAction);
            }

            if (requestObject.IsSetCreateAndUpdateHGInsightsAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateHGInsightsAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateHGInsightsAction);
            }

            if (requestObject.IsSetCreateAndUpdateHarveyLegalAIAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateHarveyLegalAIAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateHarveyLegalAIAction);
            }

            if (requestObject.IsSetCreateAndUpdateHubspotAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateHubspotAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateHubspotAction);
            }

            if (requestObject.IsSetCreateAndUpdateHuggingFaceAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateHuggingFaceAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateHuggingFaceAction);
            }

            if (requestObject.IsSetCreateAndUpdateIDCKnowledgeBase())
            {
                context.Writer.WritePropertyName("CreateAndUpdateIDCKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateIDCKnowledgeBase);
            }

            if (requestObject.IsSetCreateAndUpdateInformaticaCatalogDiscoveryAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateInformaticaCatalogDiscoveryAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateInformaticaCatalogDiscoveryAction);
            }

            if (requestObject.IsSetCreateAndUpdateInformaticaDataExplorerAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateInformaticaDataExplorerAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateInformaticaDataExplorerAction);
            }

            if (requestObject.IsSetCreateAndUpdateIntercomAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateIntercomAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateIntercomAction);
            }

            if (requestObject.IsSetCreateAndUpdateJiraAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateJiraAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateJiraAction);
            }

            if (requestObject.IsSetCreateAndUpdateKnowledgeBases())
            {
                context.Writer.WritePropertyName("CreateAndUpdateKnowledgeBases");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateKnowledgeBases);
            }

            if (requestObject.IsSetCreateAndUpdateLegoraAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateLegoraAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateLegoraAction);
            }

            if (requestObject.IsSetCreateAndUpdateLinearAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateLinearAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateLinearAction);
            }

            if (requestObject.IsSetCreateAndUpdateLocalMCPAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateLocalMCPAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateLocalMCPAction);
            }

            if (requestObject.IsSetCreateAndUpdateMCPAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateMCPAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateMCPAction);
            }

            if (requestObject.IsSetCreateAndUpdateMSExchangeAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateMSExchangeAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateMSExchangeAction);
            }

            if (requestObject.IsSetCreateAndUpdateMSTeamsAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateMSTeamsAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateMSTeamsAction);
            }

            if (requestObject.IsSetCreateAndUpdateMetaAdsAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateMetaAdsAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateMetaAdsAction);
            }

            if (requestObject.IsSetCreateAndUpdateMondayAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateMondayAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateMondayAction);
            }

            if (requestObject.IsSetCreateAndUpdateMoodysAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateMoodysAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateMoodysAction);
            }

            if (requestObject.IsSetCreateAndUpdateNetDocumentsAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateNetDocumentsAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateNetDocumentsAction);
            }

            if (requestObject.IsSetCreateAndUpdateNewRelicAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateNewRelicAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateNewRelicAction);
            }

            if (requestObject.IsSetCreateAndUpdateNotionAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateNotionAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateNotionAction);
            }

            if (requestObject.IsSetCreateAndUpdateOneDriveAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateOneDriveAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateOneDriveAction);
            }

            if (requestObject.IsSetCreateAndUpdateOneDriveKnowledgeBase())
            {
                context.Writer.WritePropertyName("CreateAndUpdateOneDriveKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateOneDriveKnowledgeBase);
            }

            if (requestObject.IsSetCreateAndUpdateOneNoteAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateOneNoteAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateOneNoteAction);
            }

            if (requestObject.IsSetCreateAndUpdateOpenAPIAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateOpenAPIAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateOpenAPIAction);
            }

            if (requestObject.IsSetCreateAndUpdatePagerDutyAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdatePagerDutyAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdatePagerDutyAction);
            }

            if (requestObject.IsSetCreateAndUpdatePagerDutyAgentAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdatePagerDutyAgentAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdatePagerDutyAgentAction);
            }

            if (requestObject.IsSetCreateAndUpdateQBusinessKnowledgeBase())
            {
                context.Writer.WritePropertyName("CreateAndUpdateQBusinessKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateQBusinessKnowledgeBase);
            }

            if (requestObject.IsSetCreateAndUpdateQuickBooksAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateQuickBooksAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateQuickBooksAction);
            }

            if (requestObject.IsSetCreateAndUpdateS3KnowledgeBase())
            {
                context.Writer.WritePropertyName("CreateAndUpdateS3KnowledgeBase");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateS3KnowledgeBase);
            }

            if (requestObject.IsSetCreateAndUpdateSAPBillOfMaterialAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSAPBillOfMaterialAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSAPBillOfMaterialAction);
            }

            if (requestObject.IsSetCreateAndUpdateSAPBusinessPartnerAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSAPBusinessPartnerAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSAPBusinessPartnerAction);
            }

            if (requestObject.IsSetCreateAndUpdateSAPMaterialStockAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSAPMaterialStockAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSAPMaterialStockAction);
            }

            if (requestObject.IsSetCreateAndUpdateSAPPhysicalInventoryAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSAPPhysicalInventoryAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSAPPhysicalInventoryAction);
            }

            if (requestObject.IsSetCreateAndUpdateSAPProductMasterDataAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSAPProductMasterDataAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSAPProductMasterDataAction);
            }

            if (requestObject.IsSetCreateAndUpdateSalesforceAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSalesforceAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSalesforceAction);
            }

            if (requestObject.IsSetCreateAndUpdateSandPGMIAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSandPGMIAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSandPGMIAction);
            }

            if (requestObject.IsSetCreateAndUpdateSandPGlobalEnergyAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSandPGlobalEnergyAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSandPGlobalEnergyAction);
            }

            if (requestObject.IsSetCreateAndUpdateServiceNowAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateServiceNowAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateServiceNowAction);
            }

            if (requestObject.IsSetCreateAndUpdateSharePointAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSharePointAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSharePointAction);
            }

            if (requestObject.IsSetCreateAndUpdateSharePointKnowledgeBase())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSharePointKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSharePointKnowledgeBase);
            }

            if (requestObject.IsSetCreateAndUpdateShopifyAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateShopifyAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateShopifyAction);
            }

            if (requestObject.IsSetCreateAndUpdateSlackAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSlackAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSlackAction);
            }

            if (requestObject.IsSetCreateAndUpdateSmartsheetAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSmartsheetAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSmartsheetAction);
            }

            if (requestObject.IsSetCreateAndUpdateSnowFlakeAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateSnowFlakeAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateSnowFlakeAction);
            }

            if (requestObject.IsSetCreateAndUpdateTableauAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateTableauAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateTableauAction);
            }

            if (requestObject.IsSetCreateAndUpdateTextractAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateTextractAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateTextractAction);
            }

            if (requestObject.IsSetCreateAndUpdateThemes())
            {
                context.Writer.WritePropertyName("CreateAndUpdateThemes");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateThemes);
            }

            if (requestObject.IsSetCreateAndUpdateThresholdAlerts())
            {
                context.Writer.WritePropertyName("CreateAndUpdateThresholdAlerts");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateThresholdAlerts);
            }

            if (requestObject.IsSetCreateAndUpdateVeriskAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateVeriskAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateVeriskAction);
            }

            if (requestObject.IsSetCreateAndUpdateVisierAgentAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateVisierAgentAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateVisierAgentAction);
            }

            if (requestObject.IsSetCreateAndUpdateWebCrawlerKnowledgeBase())
            {
                context.Writer.WritePropertyName("CreateAndUpdateWebCrawlerKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateWebCrawlerKnowledgeBase);
            }

            if (requestObject.IsSetCreateAndUpdateWhatsAppAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateWhatsAppAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateWhatsAppAction);
            }

            if (requestObject.IsSetCreateAndUpdateZapierAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateZapierAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateZapierAction);
            }

            if (requestObject.IsSetCreateAndUpdateZendeskAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateZendeskAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateZendeskAction);
            }

            if (requestObject.IsSetCreateAndUpdateZoomAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateZoomAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateZoomAction);
            }

            if (requestObject.IsSetCreateAndUpdateZoomInfoAction())
            {
                context.Writer.WritePropertyName("CreateAndUpdateZoomInfoAction");
                context.Writer.WriteStringValue(requestObject.CreateAndUpdateZoomInfoAction);
            }

            if (requestObject.IsSetCreateAthenaDataSource())
            {
                context.Writer.WritePropertyName("CreateAthenaDataSource");
                context.Writer.WriteStringValue(requestObject.CreateAthenaDataSource);
            }

            if (requestObject.IsSetCreateAuroraDataSource())
            {
                context.Writer.WritePropertyName("CreateAuroraDataSource");
                context.Writer.WriteStringValue(requestObject.CreateAuroraDataSource);
            }

            if (requestObject.IsSetCreateChatAgents())
            {
                context.Writer.WritePropertyName("CreateChatAgents");
                context.Writer.WriteStringValue(requestObject.CreateChatAgents);
            }

            if (requestObject.IsSetCreateDashboardExecutiveSummaryWithQ())
            {
                context.Writer.WritePropertyName("CreateDashboardExecutiveSummaryWithQ");
                context.Writer.WriteStringValue(requestObject.CreateDashboardExecutiveSummaryWithQ);
            }

            if (requestObject.IsSetCreateDatabricksDataSource())
            {
                context.Writer.WritePropertyName("CreateDatabricksDataSource");
                context.Writer.WriteStringValue(requestObject.CreateDatabricksDataSource);
            }

            if (requestObject.IsSetCreateDb2DataSource())
            {
                context.Writer.WritePropertyName("CreateDb2DataSource");
                context.Writer.WriteStringValue(requestObject.CreateDb2DataSource);
            }

            if (requestObject.IsSetCreateDenodoDataSource())
            {
                context.Writer.WritePropertyName("CreateDenodoDataSource");
                context.Writer.WriteStringValue(requestObject.CreateDenodoDataSource);
            }

            if (requestObject.IsSetCreateDocumentDbDataSource())
            {
                context.Writer.WritePropertyName("CreateDocumentDbDataSource");
                context.Writer.WriteStringValue(requestObject.CreateDocumentDbDataSource);
            }

            if (requestObject.IsSetCreateDremioDataSource())
            {
                context.Writer.WritePropertyName("CreateDremioDataSource");
                context.Writer.WriteStringValue(requestObject.CreateDremioDataSource);
            }

            if (requestObject.IsSetCreateDynamoDbDataSource())
            {
                context.Writer.WritePropertyName("CreateDynamoDbDataSource");
                context.Writer.WriteStringValue(requestObject.CreateDynamoDbDataSource);
            }

            if (requestObject.IsSetCreateExasolDataSource())
            {
                context.Writer.WritePropertyName("CreateExasolDataSource");
                context.Writer.WriteStringValue(requestObject.CreateExasolDataSource);
            }

            if (requestObject.IsSetCreateFileDataSource())
            {
                context.Writer.WritePropertyName("CreateFileDataSource");
                context.Writer.WriteStringValue(requestObject.CreateFileDataSource);
            }

            if (requestObject.IsSetCreateGitHubDataSource())
            {
                context.Writer.WritePropertyName("CreateGitHubDataSource");
                context.Writer.WriteStringValue(requestObject.CreateGitHubDataSource);
            }

            if (requestObject.IsSetCreateGoogleAnalyticsDataSource())
            {
                context.Writer.WritePropertyName("CreateGoogleAnalyticsDataSource");
                context.Writer.WriteStringValue(requestObject.CreateGoogleAnalyticsDataSource);
            }

            if (requestObject.IsSetCreateGoogleBigQueryDataSource())
            {
                context.Writer.WritePropertyName("CreateGoogleBigQueryDataSource");
                context.Writer.WriteStringValue(requestObject.CreateGoogleBigQueryDataSource);
            }

            if (requestObject.IsSetCreateGoogleSheetsDataSource())
            {
                context.Writer.WritePropertyName("CreateGoogleSheetsDataSource");
                context.Writer.WriteStringValue(requestObject.CreateGoogleSheetsDataSource);
            }

            if (requestObject.IsSetCreateImpalaDataSource())
            {
                context.Writer.WritePropertyName("CreateImpalaDataSource");
                context.Writer.WriteStringValue(requestObject.CreateImpalaDataSource);
            }

            if (requestObject.IsSetCreateJiraDataSource())
            {
                context.Writer.WritePropertyName("CreateJiraDataSource");
                context.Writer.WriteStringValue(requestObject.CreateJiraDataSource);
            }

            if (requestObject.IsSetCreateMariaDbDataSource())
            {
                context.Writer.WritePropertyName("CreateMariaDbDataSource");
                context.Writer.WriteStringValue(requestObject.CreateMariaDbDataSource);
            }

            if (requestObject.IsSetCreateMongoAtlasDataSource())
            {
                context.Writer.WritePropertyName("CreateMongoAtlasDataSource");
                context.Writer.WriteStringValue(requestObject.CreateMongoAtlasDataSource);
            }

            if (requestObject.IsSetCreateMongoDbDataSource())
            {
                context.Writer.WritePropertyName("CreateMongoDbDataSource");
                context.Writer.WriteStringValue(requestObject.CreateMongoDbDataSource);
            }

            if (requestObject.IsSetCreateMySqlDataSource())
            {
                context.Writer.WritePropertyName("CreateMySqlDataSource");
                context.Writer.WriteStringValue(requestObject.CreateMySqlDataSource);
            }

            if (requestObject.IsSetCreateOpenSearchDataSource())
            {
                context.Writer.WritePropertyName("CreateOpenSearchDataSource");
                context.Writer.WriteStringValue(requestObject.CreateOpenSearchDataSource);
            }

            if (requestObject.IsSetCreateOracleDataSource())
            {
                context.Writer.WritePropertyName("CreateOracleDataSource");
                context.Writer.WriteStringValue(requestObject.CreateOracleDataSource);
            }

            if (requestObject.IsSetCreatePayPalDataSource())
            {
                context.Writer.WritePropertyName("CreatePayPalDataSource");
                context.Writer.WriteStringValue(requestObject.CreatePayPalDataSource);
            }

            if (requestObject.IsSetCreatePostgreSqlDataSource())
            {
                context.Writer.WritePropertyName("CreatePostgreSqlDataSource");
                context.Writer.WriteStringValue(requestObject.CreatePostgreSqlDataSource);
            }

            if (requestObject.IsSetCreatePrestoDataSource())
            {
                context.Writer.WritePropertyName("CreatePrestoDataSource");
                context.Writer.WriteStringValue(requestObject.CreatePrestoDataSource);
            }

            if (requestObject.IsSetCreateRadiantDataSource())
            {
                context.Writer.WritePropertyName("CreateRadiantDataSource");
                context.Writer.WriteStringValue(requestObject.CreateRadiantDataSource);
            }

            if (requestObject.IsSetCreateRdsDataSource())
            {
                context.Writer.WritePropertyName("CreateRdsDataSource");
                context.Writer.WriteStringValue(requestObject.CreateRdsDataSource);
            }

            if (requestObject.IsSetCreateRedshiftAutoDiscoveredDataSource())
            {
                context.Writer.WritePropertyName("CreateRedshiftAutoDiscoveredDataSource");
                context.Writer.WriteStringValue(requestObject.CreateRedshiftAutoDiscoveredDataSource);
            }

            if (requestObject.IsSetCreateRedshiftManualDataSource())
            {
                context.Writer.WritePropertyName("CreateRedshiftManualDataSource");
                context.Writer.WriteStringValue(requestObject.CreateRedshiftManualDataSource);
            }

            if (requestObject.IsSetCreateS3AnalyticsDataSource())
            {
                context.Writer.WritePropertyName("CreateS3AnalyticsDataSource");
                context.Writer.WriteStringValue(requestObject.CreateS3AnalyticsDataSource);
            }

            if (requestObject.IsSetCreateS3DataSource())
            {
                context.Writer.WritePropertyName("CreateS3DataSource");
                context.Writer.WriteStringValue(requestObject.CreateS3DataSource);
            }

            if (requestObject.IsSetCreateS3TablesDataSource())
            {
                context.Writer.WritePropertyName("CreateS3TablesDataSource");
                context.Writer.WriteStringValue(requestObject.CreateS3TablesDataSource);
            }

            if (requestObject.IsSetCreateSPICEDataset())
            {
                context.Writer.WritePropertyName("CreateSPICEDataset");
                context.Writer.WriteStringValue(requestObject.CreateSPICEDataset);
            }

            if (requestObject.IsSetCreateSalesforceDataSource())
            {
                context.Writer.WritePropertyName("CreateSalesforceDataSource");
                context.Writer.WriteStringValue(requestObject.CreateSalesforceDataSource);
            }

            if (requestObject.IsSetCreateSapHanaDataSource())
            {
                context.Writer.WritePropertyName("CreateSapHanaDataSource");
                context.Writer.WriteStringValue(requestObject.CreateSapHanaDataSource);
            }

            if (requestObject.IsSetCreateServiceNowDataSource())
            {
                context.Writer.WritePropertyName("CreateServiceNowDataSource");
                context.Writer.WriteStringValue(requestObject.CreateServiceNowDataSource);
            }

            if (requestObject.IsSetCreateSharedFolders())
            {
                context.Writer.WritePropertyName("CreateSharedFolders");
                context.Writer.WriteStringValue(requestObject.CreateSharedFolders);
            }

            if (requestObject.IsSetCreateSnowflakeDataSource())
            {
                context.Writer.WritePropertyName("CreateSnowflakeDataSource");
                context.Writer.WriteStringValue(requestObject.CreateSnowflakeDataSource);
            }

            if (requestObject.IsSetCreateSpaces())
            {
                context.Writer.WritePropertyName("CreateSpaces");
                context.Writer.WriteStringValue(requestObject.CreateSpaces);
            }

            if (requestObject.IsSetCreateSparkDataSource())
            {
                context.Writer.WritePropertyName("CreateSparkDataSource");
                context.Writer.WriteStringValue(requestObject.CreateSparkDataSource);
            }

            if (requestObject.IsSetCreateSqlServerDataSource())
            {
                context.Writer.WritePropertyName("CreateSqlServerDataSource");
                context.Writer.WriteStringValue(requestObject.CreateSqlServerDataSource);
            }

            if (requestObject.IsSetCreateSquareDataSource())
            {
                context.Writer.WritePropertyName("CreateSquareDataSource");
                context.Writer.WriteStringValue(requestObject.CreateSquareDataSource);
            }

            if (requestObject.IsSetCreateStarburstDataSource())
            {
                context.Writer.WritePropertyName("CreateStarburstDataSource");
                context.Writer.WriteStringValue(requestObject.CreateStarburstDataSource);
            }

            if (requestObject.IsSetCreateTeradataDataSource())
            {
                context.Writer.WritePropertyName("CreateTeradataDataSource");
                context.Writer.WriteStringValue(requestObject.CreateTeradataDataSource);
            }

            if (requestObject.IsSetCreateTimestreamDataSource())
            {
                context.Writer.WritePropertyName("CreateTimestreamDataSource");
                context.Writer.WriteStringValue(requestObject.CreateTimestreamDataSource);
            }

            if (requestObject.IsSetCreateTrinoDataSource())
            {
                context.Writer.WritePropertyName("CreateTrinoDataSource");
                context.Writer.WriteStringValue(requestObject.CreateTrinoDataSource);
            }

            if (requestObject.IsSetCreateTwitterDataSource())
            {
                context.Writer.WritePropertyName("CreateTwitterDataSource");
                context.Writer.WriteStringValue(requestObject.CreateTwitterDataSource);
            }

            if (requestObject.IsSetDashboard())
            {
                context.Writer.WritePropertyName("Dashboard");
                context.Writer.WriteStringValue(requestObject.Dashboard);
            }

            if (requestObject.IsSetDatabricksDataSource())
            {
                context.Writer.WritePropertyName("DatabricksDataSource");
                context.Writer.WriteStringValue(requestObject.DatabricksDataSource);
            }

            if (requestObject.IsSetDb2DataSource())
            {
                context.Writer.WritePropertyName("Db2DataSource");
                context.Writer.WriteStringValue(requestObject.Db2DataSource);
            }

            if (requestObject.IsSetDenodoDataSource())
            {
                context.Writer.WritePropertyName("DenodoDataSource");
                context.Writer.WriteStringValue(requestObject.DenodoDataSource);
            }

            if (requestObject.IsSetDocumentDbDataSource())
            {
                context.Writer.WritePropertyName("DocumentDbDataSource");
                context.Writer.WriteStringValue(requestObject.DocumentDbDataSource);
            }

            if (requestObject.IsSetDocusignAction())
            {
                context.Writer.WritePropertyName("DocusignAction");
                context.Writer.WriteStringValue(requestObject.DocusignAction);
            }

            if (requestObject.IsSetDremioDataSource())
            {
                context.Writer.WritePropertyName("DremioDataSource");
                context.Writer.WriteStringValue(requestObject.DremioDataSource);
            }

            if (requestObject.IsSetDropboxAction())
            {
                context.Writer.WritePropertyName("DropboxAction");
                context.Writer.WriteStringValue(requestObject.DropboxAction);
            }

            if (requestObject.IsSetDunAndBradstreetAction())
            {
                context.Writer.WritePropertyName("DunAndBradstreetAction");
                context.Writer.WriteStringValue(requestObject.DunAndBradstreetAction);
            }

            if (requestObject.IsSetDynamoDbDataSource())
            {
                context.Writer.WritePropertyName("DynamoDbDataSource");
                context.Writer.WriteStringValue(requestObject.DynamoDbDataSource);
            }

            if (requestObject.IsSetEditVisualWithQ())
            {
                context.Writer.WritePropertyName("EditVisualWithQ");
                context.Writer.WriteStringValue(requestObject.EditVisualWithQ);
            }

            if (requestObject.IsSetEngramBuilder())
            {
                context.Writer.WritePropertyName("EngramBuilder");
                context.Writer.WriteStringValue(requestObject.EngramBuilder);
            }

            if (requestObject.IsSetEpiqAIAction())
            {
                context.Writer.WritePropertyName("EpiqAIAction");
                context.Writer.WriteStringValue(requestObject.EpiqAIAction);
            }

            if (requestObject.IsSetExasolDataSource())
            {
                context.Writer.WritePropertyName("ExasolDataSource");
                context.Writer.WriteStringValue(requestObject.ExasolDataSource);
            }

            if (requestObject.IsSetExportToCsv())
            {
                context.Writer.WritePropertyName("ExportToCsv");
                context.Writer.WriteStringValue(requestObject.ExportToCsv);
            }

            if (requestObject.IsSetExportToCsvInScheduledReports())
            {
                context.Writer.WritePropertyName("ExportToCsvInScheduledReports");
                context.Writer.WriteStringValue(requestObject.ExportToCsvInScheduledReports);
            }

            if (requestObject.IsSetExportToExcel())
            {
                context.Writer.WritePropertyName("ExportToExcel");
                context.Writer.WriteStringValue(requestObject.ExportToExcel);
            }

            if (requestObject.IsSetExportToExcelInScheduledReports())
            {
                context.Writer.WritePropertyName("ExportToExcelInScheduledReports");
                context.Writer.WriteStringValue(requestObject.ExportToExcelInScheduledReports);
            }

            if (requestObject.IsSetExportToPdf())
            {
                context.Writer.WritePropertyName("ExportToPdf");
                context.Writer.WriteStringValue(requestObject.ExportToPdf);
            }

            if (requestObject.IsSetExportToPdfInScheduledReports())
            {
                context.Writer.WritePropertyName("ExportToPdfInScheduledReports");
                context.Writer.WriteStringValue(requestObject.ExportToPdfInScheduledReports);
            }

            if (requestObject.IsSetExtension())
            {
                context.Writer.WritePropertyName("Extension");
                context.Writer.WriteStringValue(requestObject.Extension);
            }

            if (requestObject.IsSetFactSetAction())
            {
                context.Writer.WritePropertyName("FactSetAction");
                context.Writer.WriteStringValue(requestObject.FactSetAction);
            }

            if (requestObject.IsSetFigmaAction())
            {
                context.Writer.WritePropertyName("FigmaAction");
                context.Writer.WriteStringValue(requestObject.FigmaAction);
            }

            if (requestObject.IsSetFileDataSource())
            {
                context.Writer.WritePropertyName("FileDataSource");
                context.Writer.WriteStringValue(requestObject.FileDataSource);
            }

            if (requestObject.IsSetFlow())
            {
                context.Writer.WritePropertyName("Flow");
                context.Writer.WriteStringValue(requestObject.Flow);
            }

            if (requestObject.IsSetGenerateAnalyses())
            {
                context.Writer.WritePropertyName("GenerateAnalyses");
                context.Writer.WriteStringValue(requestObject.GenerateAnalyses);
            }

            if (requestObject.IsSetGenericHTTPAction())
            {
                context.Writer.WritePropertyName("GenericHTTPAction");
                context.Writer.WriteStringValue(requestObject.GenericHTTPAction);
            }

            if (requestObject.IsSetGitHubDataSource())
            {
                context.Writer.WritePropertyName("GitHubDataSource");
                context.Writer.WriteStringValue(requestObject.GitHubDataSource);
            }

            if (requestObject.IsSetGithubAction())
            {
                context.Writer.WritePropertyName("GithubAction");
                context.Writer.WriteStringValue(requestObject.GithubAction);
            }

            if (requestObject.IsSetGmailAction())
            {
                context.Writer.WritePropertyName("GmailAction");
                context.Writer.WriteStringValue(requestObject.GmailAction);
            }

            if (requestObject.IsSetGongAction())
            {
                context.Writer.WritePropertyName("GongAction");
                context.Writer.WriteStringValue(requestObject.GongAction);
            }

            if (requestObject.IsSetGoogleAnalyticsAction())
            {
                context.Writer.WritePropertyName("GoogleAnalyticsAction");
                context.Writer.WriteStringValue(requestObject.GoogleAnalyticsAction);
            }

            if (requestObject.IsSetGoogleAnalyticsDataSource())
            {
                context.Writer.WritePropertyName("GoogleAnalyticsDataSource");
                context.Writer.WriteStringValue(requestObject.GoogleAnalyticsDataSource);
            }

            if (requestObject.IsSetGoogleBigQueryDataSource())
            {
                context.Writer.WritePropertyName("GoogleBigQueryDataSource");
                context.Writer.WriteStringValue(requestObject.GoogleBigQueryDataSource);
            }

            if (requestObject.IsSetGoogleCalendarAction())
            {
                context.Writer.WritePropertyName("GoogleCalendarAction");
                context.Writer.WriteStringValue(requestObject.GoogleCalendarAction);
            }

            if (requestObject.IsSetGoogleChatAction())
            {
                context.Writer.WritePropertyName("GoogleChatAction");
                context.Writer.WriteStringValue(requestObject.GoogleChatAction);
            }

            if (requestObject.IsSetGoogleDocsAction())
            {
                context.Writer.WritePropertyName("GoogleDocsAction");
                context.Writer.WriteStringValue(requestObject.GoogleDocsAction);
            }

            if (requestObject.IsSetGoogleDriveAction())
            {
                context.Writer.WritePropertyName("GoogleDriveAction");
                context.Writer.WriteStringValue(requestObject.GoogleDriveAction);
            }

            if (requestObject.IsSetGoogleDriveKnowledgeBase())
            {
                context.Writer.WritePropertyName("GoogleDriveKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.GoogleDriveKnowledgeBase);
            }

            if (requestObject.IsSetGoogleMeetAction())
            {
                context.Writer.WritePropertyName("GoogleMeetAction");
                context.Writer.WriteStringValue(requestObject.GoogleMeetAction);
            }

            if (requestObject.IsSetGoogleSheetsAction())
            {
                context.Writer.WritePropertyName("GoogleSheetsAction");
                context.Writer.WriteStringValue(requestObject.GoogleSheetsAction);
            }

            if (requestObject.IsSetGoogleSheetsDataSource())
            {
                context.Writer.WritePropertyName("GoogleSheetsDataSource");
                context.Writer.WriteStringValue(requestObject.GoogleSheetsDataSource);
            }

            if (requestObject.IsSetGoogleSlidesAction())
            {
                context.Writer.WritePropertyName("GoogleSlidesAction");
                context.Writer.WriteStringValue(requestObject.GoogleSlidesAction);
            }

            if (requestObject.IsSetHGInsightsAction())
            {
                context.Writer.WritePropertyName("HGInsightsAction");
                context.Writer.WriteStringValue(requestObject.HGInsightsAction);
            }

            if (requestObject.IsSetHarveyLegalAIAction())
            {
                context.Writer.WritePropertyName("HarveyLegalAIAction");
                context.Writer.WriteStringValue(requestObject.HarveyLegalAIAction);
            }

            if (requestObject.IsSetHubspotAction())
            {
                context.Writer.WritePropertyName("HubspotAction");
                context.Writer.WriteStringValue(requestObject.HubspotAction);
            }

            if (requestObject.IsSetHuggingFaceAction())
            {
                context.Writer.WritePropertyName("HuggingFaceAction");
                context.Writer.WriteStringValue(requestObject.HuggingFaceAction);
            }

            if (requestObject.IsSetIDCKnowledgeBase())
            {
                context.Writer.WritePropertyName("IDCKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.IDCKnowledgeBase);
            }

            if (requestObject.IsSetImageGeneration())
            {
                context.Writer.WritePropertyName("ImageGeneration");
                context.Writer.WriteStringValue(requestObject.ImageGeneration);
            }

            if (requestObject.IsSetImpalaDataSource())
            {
                context.Writer.WritePropertyName("ImpalaDataSource");
                context.Writer.WriteStringValue(requestObject.ImpalaDataSource);
            }

            if (requestObject.IsSetInboundEmailTrigger())
            {
                context.Writer.WritePropertyName("InboundEmailTrigger");
                context.Writer.WriteStringValue(requestObject.InboundEmailTrigger);
            }

            if (requestObject.IsSetIncludeContentInScheduledReportsEmail())
            {
                context.Writer.WritePropertyName("IncludeContentInScheduledReportsEmail");
                context.Writer.WriteStringValue(requestObject.IncludeContentInScheduledReportsEmail);
            }

            if (requestObject.IsSetInformaticaCatalogDiscoveryAction())
            {
                context.Writer.WritePropertyName("InformaticaCatalogDiscoveryAction");
                context.Writer.WriteStringValue(requestObject.InformaticaCatalogDiscoveryAction);
            }

            if (requestObject.IsSetInformaticaDataExplorerAction())
            {
                context.Writer.WritePropertyName("InformaticaDataExplorerAction");
                context.Writer.WriteStringValue(requestObject.InformaticaDataExplorerAction);
            }

            if (requestObject.IsSetIntercomAction())
            {
                context.Writer.WritePropertyName("IntercomAction");
                context.Writer.WriteStringValue(requestObject.IntercomAction);
            }

            if (requestObject.IsSetInvokeAppsAIInference())
            {
                context.Writer.WritePropertyName("InvokeAppsAIInference");
                context.Writer.WriteStringValue(requestObject.InvokeAppsAIInference);
            }

            if (requestObject.IsSetJiraAction())
            {
                context.Writer.WritePropertyName("JiraAction");
                context.Writer.WriteStringValue(requestObject.JiraAction);
            }

            if (requestObject.IsSetJiraDataSource())
            {
                context.Writer.WritePropertyName("JiraDataSource");
                context.Writer.WriteStringValue(requestObject.JiraDataSource);
            }

            if (requestObject.IsSetKnowledgeBase())
            {
                context.Writer.WritePropertyName("KnowledgeBase");
                context.Writer.WriteStringValue(requestObject.KnowledgeBase);
            }

            if (requestObject.IsSetKnowledgeMemory())
            {
                context.Writer.WritePropertyName("KnowledgeMemory");
                context.Writer.WriteStringValue(requestObject.KnowledgeMemory);
            }

            if (requestObject.IsSetLegoraAction())
            {
                context.Writer.WritePropertyName("LegoraAction");
                context.Writer.WriteStringValue(requestObject.LegoraAction);
            }

            if (requestObject.IsSetLinearAction())
            {
                context.Writer.WritePropertyName("LinearAction");
                context.Writer.WriteStringValue(requestObject.LinearAction);
            }

            if (requestObject.IsSetLocalMCPAction())
            {
                context.Writer.WritePropertyName("LocalMCPAction");
                context.Writer.WriteStringValue(requestObject.LocalMCPAction);
            }

            if (requestObject.IsSetMCPAction())
            {
                context.Writer.WritePropertyName("MCPAction");
                context.Writer.WriteStringValue(requestObject.MCPAction);
            }

            if (requestObject.IsSetMSExchangeAction())
            {
                context.Writer.WritePropertyName("MSExchangeAction");
                context.Writer.WriteStringValue(requestObject.MSExchangeAction);
            }

            if (requestObject.IsSetMSTeamsAction())
            {
                context.Writer.WritePropertyName("MSTeamsAction");
                context.Writer.WriteStringValue(requestObject.MSTeamsAction);
            }

            if (requestObject.IsSetManageSharedFolders())
            {
                context.Writer.WritePropertyName("ManageSharedFolders");
                context.Writer.WriteStringValue(requestObject.ManageSharedFolders);
            }

            if (requestObject.IsSetManageTriggers())
            {
                context.Writer.WritePropertyName("ManageTriggers");
                context.Writer.WriteStringValue(requestObject.ManageTriggers);
            }

            if (requestObject.IsSetMariaDbDataSource())
            {
                context.Writer.WritePropertyName("MariaDbDataSource");
                context.Writer.WriteStringValue(requestObject.MariaDbDataSource);
            }

            if (requestObject.IsSetMetaAdsAction())
            {
                context.Writer.WritePropertyName("MetaAdsAction");
                context.Writer.WriteStringValue(requestObject.MetaAdsAction);
            }

            if (requestObject.IsSetMondayAction())
            {
                context.Writer.WritePropertyName("MondayAction");
                context.Writer.WriteStringValue(requestObject.MondayAction);
            }

            if (requestObject.IsSetMongoAtlasDataSource())
            {
                context.Writer.WritePropertyName("MongoAtlasDataSource");
                context.Writer.WriteStringValue(requestObject.MongoAtlasDataSource);
            }

            if (requestObject.IsSetMongoDbDataSource())
            {
                context.Writer.WritePropertyName("MongoDbDataSource");
                context.Writer.WriteStringValue(requestObject.MongoDbDataSource);
            }

            if (requestObject.IsSetMoodysAction())
            {
                context.Writer.WritePropertyName("MoodysAction");
                context.Writer.WriteStringValue(requestObject.MoodysAction);
            }

            if (requestObject.IsSetMySqlDataSource())
            {
                context.Writer.WritePropertyName("MySqlDataSource");
                context.Writer.WriteStringValue(requestObject.MySqlDataSource);
            }

            if (requestObject.IsSetNetDocumentsAction())
            {
                context.Writer.WritePropertyName("NetDocumentsAction");
                context.Writer.WriteStringValue(requestObject.NetDocumentsAction);
            }

            if (requestObject.IsSetNewRelicAction())
            {
                context.Writer.WritePropertyName("NewRelicAction");
                context.Writer.WriteStringValue(requestObject.NewRelicAction);
            }

            if (requestObject.IsSetNotionAction())
            {
                context.Writer.WritePropertyName("NotionAction");
                context.Writer.WriteStringValue(requestObject.NotionAction);
            }

            if (requestObject.IsSetOneDriveAction())
            {
                context.Writer.WritePropertyName("OneDriveAction");
                context.Writer.WriteStringValue(requestObject.OneDriveAction);
            }

            if (requestObject.IsSetOneDriveKnowledgeBase())
            {
                context.Writer.WritePropertyName("OneDriveKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.OneDriveKnowledgeBase);
            }

            if (requestObject.IsSetOneNoteAction())
            {
                context.Writer.WritePropertyName("OneNoteAction");
                context.Writer.WriteStringValue(requestObject.OneNoteAction);
            }

            if (requestObject.IsSetOpenAPIAction())
            {
                context.Writer.WritePropertyName("OpenAPIAction");
                context.Writer.WriteStringValue(requestObject.OpenAPIAction);
            }

            if (requestObject.IsSetOpenSearchDataSource())
            {
                context.Writer.WritePropertyName("OpenSearchDataSource");
                context.Writer.WriteStringValue(requestObject.OpenSearchDataSource);
            }

            if (requestObject.IsSetOracleDataSource())
            {
                context.Writer.WritePropertyName("OracleDataSource");
                context.Writer.WriteStringValue(requestObject.OracleDataSource);
            }

            if (requestObject.IsSetPagerDutyAction())
            {
                context.Writer.WritePropertyName("PagerDutyAction");
                context.Writer.WriteStringValue(requestObject.PagerDutyAction);
            }

            if (requestObject.IsSetPagerDutyAgentAction())
            {
                context.Writer.WritePropertyName("PagerDutyAgentAction");
                context.Writer.WriteStringValue(requestObject.PagerDutyAgentAction);
            }

            if (requestObject.IsSetPayPalDataSource())
            {
                context.Writer.WritePropertyName("PayPalDataSource");
                context.Writer.WriteStringValue(requestObject.PayPalDataSource);
            }

            if (requestObject.IsSetPerformFlowUiTask())
            {
                context.Writer.WritePropertyName("PerformFlowUiTask");
                context.Writer.WriteStringValue(requestObject.PerformFlowUiTask);
            }

            if (requestObject.IsSetPlugin())
            {
                context.Writer.WritePropertyName("Plugin");
                context.Writer.WriteStringValue(requestObject.Plugin);
            }

            if (requestObject.IsSetPostgreSqlDataSource())
            {
                context.Writer.WritePropertyName("PostgreSqlDataSource");
                context.Writer.WriteStringValue(requestObject.PostgreSqlDataSource);
            }

            if (requestObject.IsSetPrestoDataSource())
            {
                context.Writer.WritePropertyName("PrestoDataSource");
                context.Writer.WriteStringValue(requestObject.PrestoDataSource);
            }

            if (requestObject.IsSetPrintReports())
            {
                context.Writer.WritePropertyName("PrintReports");
                context.Writer.WriteStringValue(requestObject.PrintReports);
            }

            if (requestObject.IsSetPublishWithoutApproval())
            {
                context.Writer.WritePropertyName("PublishWithoutApproval");
                context.Writer.WriteStringValue(requestObject.PublishWithoutApproval);
            }

            if (requestObject.IsSetQBusinessKnowledgeBase())
            {
                context.Writer.WritePropertyName("QBusinessKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.QBusinessKnowledgeBase);
            }

            if (requestObject.IsSetQuickBooksAction())
            {
                context.Writer.WritePropertyName("QuickBooksAction");
                context.Writer.WriteStringValue(requestObject.QuickBooksAction);
            }

            if (requestObject.IsSetQuickDesktop())
            {
                context.Writer.WritePropertyName("QuickDesktop");
                context.Writer.WriteStringValue(requestObject.QuickDesktop);
            }

            if (requestObject.IsSetQuickEventTrigger())
            {
                context.Writer.WritePropertyName("QuickEventTrigger");
                context.Writer.WriteStringValue(requestObject.QuickEventTrigger);
            }

            if (requestObject.IsSetRadiantDataSource())
            {
                context.Writer.WritePropertyName("RadiantDataSource");
                context.Writer.WriteStringValue(requestObject.RadiantDataSource);
            }

            if (requestObject.IsSetRdsDataSource())
            {
                context.Writer.WritePropertyName("RdsDataSource");
                context.Writer.WriteStringValue(requestObject.RdsDataSource);
            }

            if (requestObject.IsSetRedshiftAutoDiscoveredDataSource())
            {
                context.Writer.WritePropertyName("RedshiftAutoDiscoveredDataSource");
                context.Writer.WriteStringValue(requestObject.RedshiftAutoDiscoveredDataSource);
            }

            if (requestObject.IsSetRedshiftManualDataSource())
            {
                context.Writer.WritePropertyName("RedshiftManualDataSource");
                context.Writer.WriteStringValue(requestObject.RedshiftManualDataSource);
            }

            if (requestObject.IsSetRemoteManagedBrowserAutomation())
            {
                context.Writer.WritePropertyName("RemoteManagedBrowserAutomation");
                context.Writer.WriteStringValue(requestObject.RemoteManagedBrowserAutomation);
            }

            if (requestObject.IsSetRenameSharedFolders())
            {
                context.Writer.WritePropertyName("RenameSharedFolders");
                context.Writer.WriteStringValue(requestObject.RenameSharedFolders);
            }

            if (requestObject.IsSetResearch())
            {
                context.Writer.WritePropertyName("Research");
                context.Writer.WriteStringValue(requestObject.Research);
            }

            if (requestObject.IsSetS3AnalyticsDataSource())
            {
                context.Writer.WritePropertyName("S3AnalyticsDataSource");
                context.Writer.WriteStringValue(requestObject.S3AnalyticsDataSource);
            }

            if (requestObject.IsSetS3DataSource())
            {
                context.Writer.WritePropertyName("S3DataSource");
                context.Writer.WriteStringValue(requestObject.S3DataSource);
            }

            if (requestObject.IsSetS3KnowledgeBase())
            {
                context.Writer.WritePropertyName("S3KnowledgeBase");
                context.Writer.WriteStringValue(requestObject.S3KnowledgeBase);
            }

            if (requestObject.IsSetS3TablesDataSource())
            {
                context.Writer.WritePropertyName("S3TablesDataSource");
                context.Writer.WriteStringValue(requestObject.S3TablesDataSource);
            }

            if (requestObject.IsSetSAPBillOfMaterialAction())
            {
                context.Writer.WritePropertyName("SAPBillOfMaterialAction");
                context.Writer.WriteStringValue(requestObject.SAPBillOfMaterialAction);
            }

            if (requestObject.IsSetSAPBusinessPartnerAction())
            {
                context.Writer.WritePropertyName("SAPBusinessPartnerAction");
                context.Writer.WriteStringValue(requestObject.SAPBusinessPartnerAction);
            }

            if (requestObject.IsSetSAPMaterialStockAction())
            {
                context.Writer.WritePropertyName("SAPMaterialStockAction");
                context.Writer.WriteStringValue(requestObject.SAPMaterialStockAction);
            }

            if (requestObject.IsSetSAPPhysicalInventoryAction())
            {
                context.Writer.WritePropertyName("SAPPhysicalInventoryAction");
                context.Writer.WriteStringValue(requestObject.SAPPhysicalInventoryAction);
            }

            if (requestObject.IsSetSAPProductMasterDataAction())
            {
                context.Writer.WritePropertyName("SAPProductMasterDataAction");
                context.Writer.WriteStringValue(requestObject.SAPProductMasterDataAction);
            }

            if (requestObject.IsSetSalesforceAction())
            {
                context.Writer.WritePropertyName("SalesforceAction");
                context.Writer.WriteStringValue(requestObject.SalesforceAction);
            }

            if (requestObject.IsSetSalesforceDataSource())
            {
                context.Writer.WritePropertyName("SalesforceDataSource");
                context.Writer.WriteStringValue(requestObject.SalesforceDataSource);
            }

            if (requestObject.IsSetSandPGMIAction())
            {
                context.Writer.WritePropertyName("SandPGMIAction");
                context.Writer.WriteStringValue(requestObject.SandPGMIAction);
            }

            if (requestObject.IsSetSandPGlobalEnergyAction())
            {
                context.Writer.WritePropertyName("SandPGlobalEnergyAction");
                context.Writer.WriteStringValue(requestObject.SandPGlobalEnergyAction);
            }

            if (requestObject.IsSetSapHanaDataSource())
            {
                context.Writer.WritePropertyName("SapHanaDataSource");
                context.Writer.WriteStringValue(requestObject.SapHanaDataSource);
            }

            if (requestObject.IsSetScenario())
            {
                context.Writer.WritePropertyName("Scenario");
                context.Writer.WriteStringValue(requestObject.Scenario);
            }

            if (requestObject.IsSetScheduleTrigger())
            {
                context.Writer.WritePropertyName("ScheduleTrigger");
                context.Writer.WriteStringValue(requestObject.ScheduleTrigger);
            }

            if (requestObject.IsSetSelfUpgradeUserRole())
            {
                context.Writer.WritePropertyName("SelfUpgradeUserRole");
                context.Writer.WriteStringValue(requestObject.SelfUpgradeUserRole);
            }

            if (requestObject.IsSetServiceNowAction())
            {
                context.Writer.WritePropertyName("ServiceNowAction");
                context.Writer.WriteStringValue(requestObject.ServiceNowAction);
            }

            if (requestObject.IsSetServiceNowDataSource())
            {
                context.Writer.WritePropertyName("ServiceNowDataSource");
                context.Writer.WriteStringValue(requestObject.ServiceNowDataSource);
            }

            if (requestObject.IsSetSetChatAgentDefaultInstall())
            {
                context.Writer.WritePropertyName("SetChatAgentDefaultInstall");
                context.Writer.WriteStringValue(requestObject.SetChatAgentDefaultInstall);
            }

            if (requestObject.IsSetSetSkillDefaultInstall())
            {
                context.Writer.WritePropertyName("SetSkillDefaultInstall");
                context.Writer.WriteStringValue(requestObject.SetSkillDefaultInstall);
            }

            if (requestObject.IsSetSetSkillDefaultInstallForNamespace())
            {
                context.Writer.WritePropertyName("SetSkillDefaultInstallForNamespace");
                context.Writer.WriteStringValue(requestObject.SetSkillDefaultInstallForNamespace);
            }

            if (requestObject.IsSetShareAWSEventsCentralAction())
            {
                context.Writer.WritePropertyName("ShareAWSEventsCentralAction");
                context.Writer.WriteStringValue(requestObject.ShareAWSEventsCentralAction);
            }

            if (requestObject.IsSetShareAdobeAction())
            {
                context.Writer.WritePropertyName("ShareAdobeAction");
                context.Writer.WriteStringValue(requestObject.ShareAdobeAction);
            }

            if (requestObject.IsSetShareAdobeAnalyticsDataSource())
            {
                context.Writer.WritePropertyName("ShareAdobeAnalyticsDataSource");
                context.Writer.WriteStringValue(requestObject.ShareAdobeAnalyticsDataSource);
            }

            if (requestObject.IsSetShareAirtableAction())
            {
                context.Writer.WritePropertyName("ShareAirtableAction");
                context.Writer.WriteStringValue(requestObject.ShareAirtableAction);
            }

            if (requestObject.IsSetShareAmazonBedrockARSAction())
            {
                context.Writer.WritePropertyName("ShareAmazonBedrockARSAction");
                context.Writer.WriteStringValue(requestObject.ShareAmazonBedrockARSAction);
            }

            if (requestObject.IsSetShareAmazonBedrockFSAction())
            {
                context.Writer.WritePropertyName("ShareAmazonBedrockFSAction");
                context.Writer.WriteStringValue(requestObject.ShareAmazonBedrockFSAction);
            }

            if (requestObject.IsSetShareAmazonBedrockKRSAction())
            {
                context.Writer.WritePropertyName("ShareAmazonBedrockKRSAction");
                context.Writer.WriteStringValue(requestObject.ShareAmazonBedrockKRSAction);
            }

            if (requestObject.IsSetShareAmazonSThreeAction())
            {
                context.Writer.WritePropertyName("ShareAmazonSThreeAction");
                context.Writer.WriteStringValue(requestObject.ShareAmazonSThreeAction);
            }

            if (requestObject.IsSetShareAmazonSellingPartnerAction())
            {
                context.Writer.WritePropertyName("ShareAmazonSellingPartnerAction");
                context.Writer.WriteStringValue(requestObject.ShareAmazonSellingPartnerAction);
            }

            if (requestObject.IsSetShareAmplitudeAction())
            {
                context.Writer.WritePropertyName("ShareAmplitudeAction");
                context.Writer.WriteStringValue(requestObject.ShareAmplitudeAction);
            }

            if (requestObject.IsSetShareAnalyses())
            {
                context.Writer.WritePropertyName("ShareAnalyses");
                context.Writer.WriteStringValue(requestObject.ShareAnalyses);
            }

            if (requestObject.IsSetShareApps())
            {
                context.Writer.WritePropertyName("ShareApps");
                context.Writer.WriteStringValue(requestObject.ShareApps);
            }

            if (requestObject.IsSetShareAsanaAction())
            {
                context.Writer.WritePropertyName("ShareAsanaAction");
                context.Writer.WriteStringValue(requestObject.ShareAsanaAction);
            }

            if (requestObject.IsSetShareAthenaDataSource())
            {
                context.Writer.WritePropertyName("ShareAthenaDataSource");
                context.Writer.WriteStringValue(requestObject.ShareAthenaDataSource);
            }

            if (requestObject.IsSetShareAuroraDataSource())
            {
                context.Writer.WritePropertyName("ShareAuroraDataSource");
                context.Writer.WriteStringValue(requestObject.ShareAuroraDataSource);
            }

            if (requestObject.IsSetShareBambooHRAction())
            {
                context.Writer.WritePropertyName("ShareBambooHRAction");
                context.Writer.WriteStringValue(requestObject.ShareBambooHRAction);
            }

            if (requestObject.IsSetShareBedrockManagedKnowledgeBase())
            {
                context.Writer.WritePropertyName("ShareBedrockManagedKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.ShareBedrockManagedKnowledgeBase);
            }

            if (requestObject.IsSetShareBeeAction())
            {
                context.Writer.WritePropertyName("ShareBeeAction");
                context.Writer.WriteStringValue(requestObject.ShareBeeAction);
            }

            if (requestObject.IsSetShareBoxAgentAction())
            {
                context.Writer.WritePropertyName("ShareBoxAgentAction");
                context.Writer.WriteStringValue(requestObject.ShareBoxAgentAction);
            }

            if (requestObject.IsSetShareBoxKnowledgeBase())
            {
                context.Writer.WritePropertyName("ShareBoxKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.ShareBoxKnowledgeBase);
            }

            if (requestObject.IsSetShareCanvaAgentAction())
            {
                context.Writer.WritePropertyName("ShareCanvaAgentAction");
                context.Writer.WriteStringValue(requestObject.ShareCanvaAgentAction);
            }

            if (requestObject.IsSetShareChatAgents())
            {
                context.Writer.WritePropertyName("ShareChatAgents");
                context.Writer.WriteStringValue(requestObject.ShareChatAgents);
            }

            if (requestObject.IsSetShareCiscoWebexMeetingsAction())
            {
                context.Writer.WritePropertyName("ShareCiscoWebexMeetingsAction");
                context.Writer.WriteStringValue(requestObject.ShareCiscoWebexMeetingsAction);
            }

            if (requestObject.IsSetShareCiscoWebexVidcastAction())
            {
                context.Writer.WritePropertyName("ShareCiscoWebexVidcastAction");
                context.Writer.WriteStringValue(requestObject.ShareCiscoWebexVidcastAction);
            }

            if (requestObject.IsSetShareClioAction())
            {
                context.Writer.WritePropertyName("ShareClioAction");
                context.Writer.WriteStringValue(requestObject.ShareClioAction);
            }

            if (requestObject.IsSetShareComprehendAction())
            {
                context.Writer.WritePropertyName("ShareComprehendAction");
                context.Writer.WriteStringValue(requestObject.ShareComprehendAction);
            }

            if (requestObject.IsSetShareComprehendMedicalAction())
            {
                context.Writer.WritePropertyName("ShareComprehendMedicalAction");
                context.Writer.WriteStringValue(requestObject.ShareComprehendMedicalAction);
            }

            if (requestObject.IsSetShareConfluenceAction())
            {
                context.Writer.WritePropertyName("ShareConfluenceAction");
                context.Writer.WriteStringValue(requestObject.ShareConfluenceAction);
            }

            if (requestObject.IsSetShareConfluenceKnowledgeBase())
            {
                context.Writer.WritePropertyName("ShareConfluenceKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.ShareConfluenceKnowledgeBase);
            }

            if (requestObject.IsSetShareDashboards())
            {
                context.Writer.WritePropertyName("ShareDashboards");
                context.Writer.WriteStringValue(requestObject.ShareDashboards);
            }

            if (requestObject.IsSetShareDataSources())
            {
                context.Writer.WritePropertyName("ShareDataSources");
                context.Writer.WriteStringValue(requestObject.ShareDataSources);
            }

            if (requestObject.IsSetShareDatabricksDataSource())
            {
                context.Writer.WritePropertyName("ShareDatabricksDataSource");
                context.Writer.WriteStringValue(requestObject.ShareDatabricksDataSource);
            }

            if (requestObject.IsSetShareDatasets())
            {
                context.Writer.WritePropertyName("ShareDatasets");
                context.Writer.WriteStringValue(requestObject.ShareDatasets);
            }

            if (requestObject.IsSetShareDb2DataSource())
            {
                context.Writer.WritePropertyName("ShareDb2DataSource");
                context.Writer.WriteStringValue(requestObject.ShareDb2DataSource);
            }

            if (requestObject.IsSetShareDenodoDataSource())
            {
                context.Writer.WritePropertyName("ShareDenodoDataSource");
                context.Writer.WriteStringValue(requestObject.ShareDenodoDataSource);
            }

            if (requestObject.IsSetShareDocumentDbDataSource())
            {
                context.Writer.WritePropertyName("ShareDocumentDbDataSource");
                context.Writer.WriteStringValue(requestObject.ShareDocumentDbDataSource);
            }

            if (requestObject.IsSetShareDocusignAction())
            {
                context.Writer.WritePropertyName("ShareDocusignAction");
                context.Writer.WriteStringValue(requestObject.ShareDocusignAction);
            }

            if (requestObject.IsSetShareDremioDataSource())
            {
                context.Writer.WritePropertyName("ShareDremioDataSource");
                context.Writer.WriteStringValue(requestObject.ShareDremioDataSource);
            }

            if (requestObject.IsSetShareDropboxAction())
            {
                context.Writer.WritePropertyName("ShareDropboxAction");
                context.Writer.WriteStringValue(requestObject.ShareDropboxAction);
            }

            if (requestObject.IsSetShareDunAndBradstreetAction())
            {
                context.Writer.WritePropertyName("ShareDunAndBradstreetAction");
                context.Writer.WriteStringValue(requestObject.ShareDunAndBradstreetAction);
            }

            if (requestObject.IsSetShareDynamoDbDataSource())
            {
                context.Writer.WritePropertyName("ShareDynamoDbDataSource");
                context.Writer.WriteStringValue(requestObject.ShareDynamoDbDataSource);
            }

            if (requestObject.IsSetShareEpiqAIAction())
            {
                context.Writer.WritePropertyName("ShareEpiqAIAction");
                context.Writer.WriteStringValue(requestObject.ShareEpiqAIAction);
            }

            if (requestObject.IsSetShareExasolDataSource())
            {
                context.Writer.WritePropertyName("ShareExasolDataSource");
                context.Writer.WriteStringValue(requestObject.ShareExasolDataSource);
            }

            if (requestObject.IsSetShareFactSetAction())
            {
                context.Writer.WritePropertyName("ShareFactSetAction");
                context.Writer.WriteStringValue(requestObject.ShareFactSetAction);
            }

            if (requestObject.IsSetShareFigmaAction())
            {
                context.Writer.WritePropertyName("ShareFigmaAction");
                context.Writer.WriteStringValue(requestObject.ShareFigmaAction);
            }

            if (requestObject.IsSetShareFileDataSource())
            {
                context.Writer.WritePropertyName("ShareFileDataSource");
                context.Writer.WriteStringValue(requestObject.ShareFileDataSource);
            }

            if (requestObject.IsSetShareFlows())
            {
                context.Writer.WritePropertyName("ShareFlows");
                context.Writer.WriteStringValue(requestObject.ShareFlows);
            }

            if (requestObject.IsSetShareFlowsWithNamespace())
            {
                context.Writer.WritePropertyName("ShareFlowsWithNamespace");
                context.Writer.WriteStringValue(requestObject.ShareFlowsWithNamespace);
            }

            if (requestObject.IsSetShareGenericHTTPAction())
            {
                context.Writer.WritePropertyName("ShareGenericHTTPAction");
                context.Writer.WriteStringValue(requestObject.ShareGenericHTTPAction);
            }

            if (requestObject.IsSetShareGitHubDataSource())
            {
                context.Writer.WritePropertyName("ShareGitHubDataSource");
                context.Writer.WriteStringValue(requestObject.ShareGitHubDataSource);
            }

            if (requestObject.IsSetShareGithubAction())
            {
                context.Writer.WritePropertyName("ShareGithubAction");
                context.Writer.WriteStringValue(requestObject.ShareGithubAction);
            }

            if (requestObject.IsSetShareGmailAction())
            {
                context.Writer.WritePropertyName("ShareGmailAction");
                context.Writer.WriteStringValue(requestObject.ShareGmailAction);
            }

            if (requestObject.IsSetShareGongAction())
            {
                context.Writer.WritePropertyName("ShareGongAction");
                context.Writer.WriteStringValue(requestObject.ShareGongAction);
            }

            if (requestObject.IsSetShareGoogleAnalyticsAction())
            {
                context.Writer.WritePropertyName("ShareGoogleAnalyticsAction");
                context.Writer.WriteStringValue(requestObject.ShareGoogleAnalyticsAction);
            }

            if (requestObject.IsSetShareGoogleAnalyticsDataSource())
            {
                context.Writer.WritePropertyName("ShareGoogleAnalyticsDataSource");
                context.Writer.WriteStringValue(requestObject.ShareGoogleAnalyticsDataSource);
            }

            if (requestObject.IsSetShareGoogleBigQueryDataSource())
            {
                context.Writer.WritePropertyName("ShareGoogleBigQueryDataSource");
                context.Writer.WriteStringValue(requestObject.ShareGoogleBigQueryDataSource);
            }

            if (requestObject.IsSetShareGoogleCalendarAction())
            {
                context.Writer.WritePropertyName("ShareGoogleCalendarAction");
                context.Writer.WriteStringValue(requestObject.ShareGoogleCalendarAction);
            }

            if (requestObject.IsSetShareGoogleChatAction())
            {
                context.Writer.WritePropertyName("ShareGoogleChatAction");
                context.Writer.WriteStringValue(requestObject.ShareGoogleChatAction);
            }

            if (requestObject.IsSetShareGoogleDocsAction())
            {
                context.Writer.WritePropertyName("ShareGoogleDocsAction");
                context.Writer.WriteStringValue(requestObject.ShareGoogleDocsAction);
            }

            if (requestObject.IsSetShareGoogleDriveAction())
            {
                context.Writer.WritePropertyName("ShareGoogleDriveAction");
                context.Writer.WriteStringValue(requestObject.ShareGoogleDriveAction);
            }

            if (requestObject.IsSetShareGoogleDriveKnowledgeBase())
            {
                context.Writer.WritePropertyName("ShareGoogleDriveKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.ShareGoogleDriveKnowledgeBase);
            }

            if (requestObject.IsSetShareGoogleMeetAction())
            {
                context.Writer.WritePropertyName("ShareGoogleMeetAction");
                context.Writer.WriteStringValue(requestObject.ShareGoogleMeetAction);
            }

            if (requestObject.IsSetShareGoogleSheetsAction())
            {
                context.Writer.WritePropertyName("ShareGoogleSheetsAction");
                context.Writer.WriteStringValue(requestObject.ShareGoogleSheetsAction);
            }

            if (requestObject.IsSetShareGoogleSheetsDataSource())
            {
                context.Writer.WritePropertyName("ShareGoogleSheetsDataSource");
                context.Writer.WriteStringValue(requestObject.ShareGoogleSheetsDataSource);
            }

            if (requestObject.IsSetShareGoogleSlidesAction())
            {
                context.Writer.WritePropertyName("ShareGoogleSlidesAction");
                context.Writer.WriteStringValue(requestObject.ShareGoogleSlidesAction);
            }

            if (requestObject.IsSetShareHGInsightsAction())
            {
                context.Writer.WritePropertyName("ShareHGInsightsAction");
                context.Writer.WriteStringValue(requestObject.ShareHGInsightsAction);
            }

            if (requestObject.IsSetShareHarveyLegalAIAction())
            {
                context.Writer.WritePropertyName("ShareHarveyLegalAIAction");
                context.Writer.WriteStringValue(requestObject.ShareHarveyLegalAIAction);
            }

            if (requestObject.IsSetShareHubspotAction())
            {
                context.Writer.WritePropertyName("ShareHubspotAction");
                context.Writer.WriteStringValue(requestObject.ShareHubspotAction);
            }

            if (requestObject.IsSetShareHuggingFaceAction())
            {
                context.Writer.WritePropertyName("ShareHuggingFaceAction");
                context.Writer.WriteStringValue(requestObject.ShareHuggingFaceAction);
            }

            if (requestObject.IsSetShareIDCKnowledgeBase())
            {
                context.Writer.WritePropertyName("ShareIDCKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.ShareIDCKnowledgeBase);
            }

            if (requestObject.IsSetShareImpalaDataSource())
            {
                context.Writer.WritePropertyName("ShareImpalaDataSource");
                context.Writer.WriteStringValue(requestObject.ShareImpalaDataSource);
            }

            if (requestObject.IsSetShareInformaticaCatalogDiscoveryAction())
            {
                context.Writer.WritePropertyName("ShareInformaticaCatalogDiscoveryAction");
                context.Writer.WriteStringValue(requestObject.ShareInformaticaCatalogDiscoveryAction);
            }

            if (requestObject.IsSetShareInformaticaDataExplorerAction())
            {
                context.Writer.WritePropertyName("ShareInformaticaDataExplorerAction");
                context.Writer.WriteStringValue(requestObject.ShareInformaticaDataExplorerAction);
            }

            if (requestObject.IsSetShareIntercomAction())
            {
                context.Writer.WritePropertyName("ShareIntercomAction");
                context.Writer.WriteStringValue(requestObject.ShareIntercomAction);
            }

            if (requestObject.IsSetShareJiraAction())
            {
                context.Writer.WritePropertyName("ShareJiraAction");
                context.Writer.WriteStringValue(requestObject.ShareJiraAction);
            }

            if (requestObject.IsSetShareJiraDataSource())
            {
                context.Writer.WritePropertyName("ShareJiraDataSource");
                context.Writer.WriteStringValue(requestObject.ShareJiraDataSource);
            }

            if (requestObject.IsSetShareKnowledgeBases())
            {
                context.Writer.WritePropertyName("ShareKnowledgeBases");
                context.Writer.WriteStringValue(requestObject.ShareKnowledgeBases);
            }

            if (requestObject.IsSetShareLegoraAction())
            {
                context.Writer.WritePropertyName("ShareLegoraAction");
                context.Writer.WriteStringValue(requestObject.ShareLegoraAction);
            }

            if (requestObject.IsSetShareLinearAction())
            {
                context.Writer.WritePropertyName("ShareLinearAction");
                context.Writer.WriteStringValue(requestObject.ShareLinearAction);
            }

            if (requestObject.IsSetShareMCPAction())
            {
                context.Writer.WritePropertyName("ShareMCPAction");
                context.Writer.WriteStringValue(requestObject.ShareMCPAction);
            }

            if (requestObject.IsSetShareMSExchangeAction())
            {
                context.Writer.WritePropertyName("ShareMSExchangeAction");
                context.Writer.WriteStringValue(requestObject.ShareMSExchangeAction);
            }

            if (requestObject.IsSetShareMSTeamsAction())
            {
                context.Writer.WritePropertyName("ShareMSTeamsAction");
                context.Writer.WriteStringValue(requestObject.ShareMSTeamsAction);
            }

            if (requestObject.IsSetShareMariaDbDataSource())
            {
                context.Writer.WritePropertyName("ShareMariaDbDataSource");
                context.Writer.WriteStringValue(requestObject.ShareMariaDbDataSource);
            }

            if (requestObject.IsSetShareMetaAdsAction())
            {
                context.Writer.WritePropertyName("ShareMetaAdsAction");
                context.Writer.WriteStringValue(requestObject.ShareMetaAdsAction);
            }

            if (requestObject.IsSetShareMondayAction())
            {
                context.Writer.WritePropertyName("ShareMondayAction");
                context.Writer.WriteStringValue(requestObject.ShareMondayAction);
            }

            if (requestObject.IsSetShareMongoAtlasDataSource())
            {
                context.Writer.WritePropertyName("ShareMongoAtlasDataSource");
                context.Writer.WriteStringValue(requestObject.ShareMongoAtlasDataSource);
            }

            if (requestObject.IsSetShareMongoDbDataSource())
            {
                context.Writer.WritePropertyName("ShareMongoDbDataSource");
                context.Writer.WriteStringValue(requestObject.ShareMongoDbDataSource);
            }

            if (requestObject.IsSetShareMoodysAction())
            {
                context.Writer.WritePropertyName("ShareMoodysAction");
                context.Writer.WriteStringValue(requestObject.ShareMoodysAction);
            }

            if (requestObject.IsSetShareMySqlDataSource())
            {
                context.Writer.WritePropertyName("ShareMySqlDataSource");
                context.Writer.WriteStringValue(requestObject.ShareMySqlDataSource);
            }

            if (requestObject.IsSetShareNetDocumentsAction())
            {
                context.Writer.WritePropertyName("ShareNetDocumentsAction");
                context.Writer.WriteStringValue(requestObject.ShareNetDocumentsAction);
            }

            if (requestObject.IsSetShareNewRelicAction())
            {
                context.Writer.WritePropertyName("ShareNewRelicAction");
                context.Writer.WriteStringValue(requestObject.ShareNewRelicAction);
            }

            if (requestObject.IsSetShareNotionAction())
            {
                context.Writer.WritePropertyName("ShareNotionAction");
                context.Writer.WriteStringValue(requestObject.ShareNotionAction);
            }

            if (requestObject.IsSetShareOneDriveAction())
            {
                context.Writer.WritePropertyName("ShareOneDriveAction");
                context.Writer.WriteStringValue(requestObject.ShareOneDriveAction);
            }

            if (requestObject.IsSetShareOneDriveKnowledgeBase())
            {
                context.Writer.WritePropertyName("ShareOneDriveKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.ShareOneDriveKnowledgeBase);
            }

            if (requestObject.IsSetShareOneNoteAction())
            {
                context.Writer.WritePropertyName("ShareOneNoteAction");
                context.Writer.WriteStringValue(requestObject.ShareOneNoteAction);
            }

            if (requestObject.IsSetShareOpenAPIAction())
            {
                context.Writer.WritePropertyName("ShareOpenAPIAction");
                context.Writer.WriteStringValue(requestObject.ShareOpenAPIAction);
            }

            if (requestObject.IsSetShareOpenSearchDataSource())
            {
                context.Writer.WritePropertyName("ShareOpenSearchDataSource");
                context.Writer.WriteStringValue(requestObject.ShareOpenSearchDataSource);
            }

            if (requestObject.IsSetShareOracleDataSource())
            {
                context.Writer.WritePropertyName("ShareOracleDataSource");
                context.Writer.WriteStringValue(requestObject.ShareOracleDataSource);
            }

            if (requestObject.IsSetSharePagerDutyAction())
            {
                context.Writer.WritePropertyName("SharePagerDutyAction");
                context.Writer.WriteStringValue(requestObject.SharePagerDutyAction);
            }

            if (requestObject.IsSetSharePagerDutyAgentAction())
            {
                context.Writer.WritePropertyName("SharePagerDutyAgentAction");
                context.Writer.WriteStringValue(requestObject.SharePagerDutyAgentAction);
            }

            if (requestObject.IsSetSharePayPalDataSource())
            {
                context.Writer.WritePropertyName("SharePayPalDataSource");
                context.Writer.WriteStringValue(requestObject.SharePayPalDataSource);
            }

            if (requestObject.IsSetSharePlugin())
            {
                context.Writer.WritePropertyName("SharePlugin");
                context.Writer.WriteStringValue(requestObject.SharePlugin);
            }

            if (requestObject.IsSetSharePointAction())
            {
                context.Writer.WritePropertyName("SharePointAction");
                context.Writer.WriteStringValue(requestObject.SharePointAction);
            }

            if (requestObject.IsSetSharePointKnowledgeBase())
            {
                context.Writer.WritePropertyName("SharePointKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.SharePointKnowledgeBase);
            }

            if (requestObject.IsSetSharePostgreSqlDataSource())
            {
                context.Writer.WritePropertyName("SharePostgreSqlDataSource");
                context.Writer.WriteStringValue(requestObject.SharePostgreSqlDataSource);
            }

            if (requestObject.IsSetSharePrestoDataSource())
            {
                context.Writer.WritePropertyName("SharePrestoDataSource");
                context.Writer.WriteStringValue(requestObject.SharePrestoDataSource);
            }

            if (requestObject.IsSetShareQBusinessKnowledgeBase())
            {
                context.Writer.WritePropertyName("ShareQBusinessKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.ShareQBusinessKnowledgeBase);
            }

            if (requestObject.IsSetShareQuickBooksAction())
            {
                context.Writer.WritePropertyName("ShareQuickBooksAction");
                context.Writer.WriteStringValue(requestObject.ShareQuickBooksAction);
            }

            if (requestObject.IsSetShareRadiantDataSource())
            {
                context.Writer.WritePropertyName("ShareRadiantDataSource");
                context.Writer.WriteStringValue(requestObject.ShareRadiantDataSource);
            }

            if (requestObject.IsSetShareRdsDataSource())
            {
                context.Writer.WritePropertyName("ShareRdsDataSource");
                context.Writer.WriteStringValue(requestObject.ShareRdsDataSource);
            }

            if (requestObject.IsSetShareRedshiftAutoDiscoveredDataSource())
            {
                context.Writer.WritePropertyName("ShareRedshiftAutoDiscoveredDataSource");
                context.Writer.WriteStringValue(requestObject.ShareRedshiftAutoDiscoveredDataSource);
            }

            if (requestObject.IsSetShareRedshiftManualDataSource())
            {
                context.Writer.WritePropertyName("ShareRedshiftManualDataSource");
                context.Writer.WriteStringValue(requestObject.ShareRedshiftManualDataSource);
            }

            if (requestObject.IsSetShareS3AnalyticsDataSource())
            {
                context.Writer.WritePropertyName("ShareS3AnalyticsDataSource");
                context.Writer.WriteStringValue(requestObject.ShareS3AnalyticsDataSource);
            }

            if (requestObject.IsSetShareS3DataSource())
            {
                context.Writer.WritePropertyName("ShareS3DataSource");
                context.Writer.WriteStringValue(requestObject.ShareS3DataSource);
            }

            if (requestObject.IsSetShareS3KnowledgeBase())
            {
                context.Writer.WritePropertyName("ShareS3KnowledgeBase");
                context.Writer.WriteStringValue(requestObject.ShareS3KnowledgeBase);
            }

            if (requestObject.IsSetShareS3TablesDataSource())
            {
                context.Writer.WritePropertyName("ShareS3TablesDataSource");
                context.Writer.WriteStringValue(requestObject.ShareS3TablesDataSource);
            }

            if (requestObject.IsSetShareSAPBillOfMaterialAction())
            {
                context.Writer.WritePropertyName("ShareSAPBillOfMaterialAction");
                context.Writer.WriteStringValue(requestObject.ShareSAPBillOfMaterialAction);
            }

            if (requestObject.IsSetShareSAPBusinessPartnerAction())
            {
                context.Writer.WritePropertyName("ShareSAPBusinessPartnerAction");
                context.Writer.WriteStringValue(requestObject.ShareSAPBusinessPartnerAction);
            }

            if (requestObject.IsSetShareSAPMaterialStockAction())
            {
                context.Writer.WritePropertyName("ShareSAPMaterialStockAction");
                context.Writer.WriteStringValue(requestObject.ShareSAPMaterialStockAction);
            }

            if (requestObject.IsSetShareSAPPhysicalInventoryAction())
            {
                context.Writer.WritePropertyName("ShareSAPPhysicalInventoryAction");
                context.Writer.WriteStringValue(requestObject.ShareSAPPhysicalInventoryAction);
            }

            if (requestObject.IsSetShareSAPProductMasterDataAction())
            {
                context.Writer.WritePropertyName("ShareSAPProductMasterDataAction");
                context.Writer.WriteStringValue(requestObject.ShareSAPProductMasterDataAction);
            }

            if (requestObject.IsSetShareSalesforceAction())
            {
                context.Writer.WritePropertyName("ShareSalesforceAction");
                context.Writer.WriteStringValue(requestObject.ShareSalesforceAction);
            }

            if (requestObject.IsSetShareSalesforceDataSource())
            {
                context.Writer.WritePropertyName("ShareSalesforceDataSource");
                context.Writer.WriteStringValue(requestObject.ShareSalesforceDataSource);
            }

            if (requestObject.IsSetShareSandPGMIAction())
            {
                context.Writer.WritePropertyName("ShareSandPGMIAction");
                context.Writer.WriteStringValue(requestObject.ShareSandPGMIAction);
            }

            if (requestObject.IsSetShareSandPGlobalEnergyAction())
            {
                context.Writer.WritePropertyName("ShareSandPGlobalEnergyAction");
                context.Writer.WriteStringValue(requestObject.ShareSandPGlobalEnergyAction);
            }

            if (requestObject.IsSetShareSapHanaDataSource())
            {
                context.Writer.WritePropertyName("ShareSapHanaDataSource");
                context.Writer.WriteStringValue(requestObject.ShareSapHanaDataSource);
            }

            if (requestObject.IsSetShareServiceNowAction())
            {
                context.Writer.WritePropertyName("ShareServiceNowAction");
                context.Writer.WriteStringValue(requestObject.ShareServiceNowAction);
            }

            if (requestObject.IsSetShareServiceNowDataSource())
            {
                context.Writer.WritePropertyName("ShareServiceNowDataSource");
                context.Writer.WriteStringValue(requestObject.ShareServiceNowDataSource);
            }

            if (requestObject.IsSetShareSharePointAction())
            {
                context.Writer.WritePropertyName("ShareSharePointAction");
                context.Writer.WriteStringValue(requestObject.ShareSharePointAction);
            }

            if (requestObject.IsSetShareSharePointKnowledgeBase())
            {
                context.Writer.WritePropertyName("ShareSharePointKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.ShareSharePointKnowledgeBase);
            }

            if (requestObject.IsSetShareShopifyAction())
            {
                context.Writer.WritePropertyName("ShareShopifyAction");
                context.Writer.WriteStringValue(requestObject.ShareShopifyAction);
            }

            if (requestObject.IsSetShareSkill())
            {
                context.Writer.WritePropertyName("ShareSkill");
                context.Writer.WriteStringValue(requestObject.ShareSkill);
            }

            if (requestObject.IsSetShareSkillWithNamespace())
            {
                context.Writer.WritePropertyName("ShareSkillWithNamespace");
                context.Writer.WriteStringValue(requestObject.ShareSkillWithNamespace);
            }

            if (requestObject.IsSetShareSlackAction())
            {
                context.Writer.WritePropertyName("ShareSlackAction");
                context.Writer.WriteStringValue(requestObject.ShareSlackAction);
            }

            if (requestObject.IsSetShareSmartsheetAction())
            {
                context.Writer.WritePropertyName("ShareSmartsheetAction");
                context.Writer.WriteStringValue(requestObject.ShareSmartsheetAction);
            }

            if (requestObject.IsSetShareSnowFlakeAction())
            {
                context.Writer.WritePropertyName("ShareSnowFlakeAction");
                context.Writer.WriteStringValue(requestObject.ShareSnowFlakeAction);
            }

            if (requestObject.IsSetShareSnowflakeDataSource())
            {
                context.Writer.WritePropertyName("ShareSnowflakeDataSource");
                context.Writer.WriteStringValue(requestObject.ShareSnowflakeDataSource);
            }

            if (requestObject.IsSetShareSpaces())
            {
                context.Writer.WritePropertyName("ShareSpaces");
                context.Writer.WriteStringValue(requestObject.ShareSpaces);
            }

            if (requestObject.IsSetShareSparkDataSource())
            {
                context.Writer.WritePropertyName("ShareSparkDataSource");
                context.Writer.WriteStringValue(requestObject.ShareSparkDataSource);
            }

            if (requestObject.IsSetShareSqlServerDataSource())
            {
                context.Writer.WritePropertyName("ShareSqlServerDataSource");
                context.Writer.WriteStringValue(requestObject.ShareSqlServerDataSource);
            }

            if (requestObject.IsSetShareSquareDataSource())
            {
                context.Writer.WritePropertyName("ShareSquareDataSource");
                context.Writer.WriteStringValue(requestObject.ShareSquareDataSource);
            }

            if (requestObject.IsSetShareStarburstDataSource())
            {
                context.Writer.WritePropertyName("ShareStarburstDataSource");
                context.Writer.WriteStringValue(requestObject.ShareStarburstDataSource);
            }

            if (requestObject.IsSetShareTableauAction())
            {
                context.Writer.WritePropertyName("ShareTableauAction");
                context.Writer.WriteStringValue(requestObject.ShareTableauAction);
            }

            if (requestObject.IsSetShareTeradataDataSource())
            {
                context.Writer.WritePropertyName("ShareTeradataDataSource");
                context.Writer.WriteStringValue(requestObject.ShareTeradataDataSource);
            }

            if (requestObject.IsSetShareTextractAction())
            {
                context.Writer.WritePropertyName("ShareTextractAction");
                context.Writer.WriteStringValue(requestObject.ShareTextractAction);
            }

            if (requestObject.IsSetShareTimestreamDataSource())
            {
                context.Writer.WritePropertyName("ShareTimestreamDataSource");
                context.Writer.WriteStringValue(requestObject.ShareTimestreamDataSource);
            }

            if (requestObject.IsSetShareTrinoDataSource())
            {
                context.Writer.WritePropertyName("ShareTrinoDataSource");
                context.Writer.WriteStringValue(requestObject.ShareTrinoDataSource);
            }

            if (requestObject.IsSetShareTwitterDataSource())
            {
                context.Writer.WritePropertyName("ShareTwitterDataSource");
                context.Writer.WriteStringValue(requestObject.ShareTwitterDataSource);
            }

            if (requestObject.IsSetShareVeriskAction())
            {
                context.Writer.WritePropertyName("ShareVeriskAction");
                context.Writer.WriteStringValue(requestObject.ShareVeriskAction);
            }

            if (requestObject.IsSetShareVisierAgentAction())
            {
                context.Writer.WritePropertyName("ShareVisierAgentAction");
                context.Writer.WriteStringValue(requestObject.ShareVisierAgentAction);
            }

            if (requestObject.IsSetShareWebCrawlerKnowledgeBase())
            {
                context.Writer.WritePropertyName("ShareWebCrawlerKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.ShareWebCrawlerKnowledgeBase);
            }

            if (requestObject.IsSetShareWhatsAppAction())
            {
                context.Writer.WritePropertyName("ShareWhatsAppAction");
                context.Writer.WriteStringValue(requestObject.ShareWhatsAppAction);
            }

            if (requestObject.IsSetShareZapierAction())
            {
                context.Writer.WritePropertyName("ShareZapierAction");
                context.Writer.WriteStringValue(requestObject.ShareZapierAction);
            }

            if (requestObject.IsSetShareZendeskAction())
            {
                context.Writer.WritePropertyName("ShareZendeskAction");
                context.Writer.WriteStringValue(requestObject.ShareZendeskAction);
            }

            if (requestObject.IsSetShareZoomAction())
            {
                context.Writer.WritePropertyName("ShareZoomAction");
                context.Writer.WriteStringValue(requestObject.ShareZoomAction);
            }

            if (requestObject.IsSetShareZoomInfoAction())
            {
                context.Writer.WritePropertyName("ShareZoomInfoAction");
                context.Writer.WriteStringValue(requestObject.ShareZoomInfoAction);
            }

            if (requestObject.IsSetShopifyAction())
            {
                context.Writer.WritePropertyName("ShopifyAction");
                context.Writer.WriteStringValue(requestObject.ShopifyAction);
            }

            if (requestObject.IsSetSkill())
            {
                context.Writer.WritePropertyName("Skill");
                context.Writer.WriteStringValue(requestObject.Skill);
            }

            if (requestObject.IsSetSlackAction())
            {
                context.Writer.WritePropertyName("SlackAction");
                context.Writer.WriteStringValue(requestObject.SlackAction);
            }

            if (requestObject.IsSetSmartsheetAction())
            {
                context.Writer.WritePropertyName("SmartsheetAction");
                context.Writer.WriteStringValue(requestObject.SmartsheetAction);
            }

            if (requestObject.IsSetSnowFlakeAction())
            {
                context.Writer.WritePropertyName("SnowFlakeAction");
                context.Writer.WriteStringValue(requestObject.SnowFlakeAction);
            }

            if (requestObject.IsSetSnowflakeDataSource())
            {
                context.Writer.WritePropertyName("SnowflakeDataSource");
                context.Writer.WriteStringValue(requestObject.SnowflakeDataSource);
            }

            if (requestObject.IsSetSpace())
            {
                context.Writer.WritePropertyName("Space");
                context.Writer.WriteStringValue(requestObject.Space);
            }

            if (requestObject.IsSetSparkDataSource())
            {
                context.Writer.WritePropertyName("SparkDataSource");
                context.Writer.WriteStringValue(requestObject.SparkDataSource);
            }

            if (requestObject.IsSetSqlServerDataSource())
            {
                context.Writer.WritePropertyName("SqlServerDataSource");
                context.Writer.WriteStringValue(requestObject.SqlServerDataSource);
            }

            if (requestObject.IsSetSquareDataSource())
            {
                context.Writer.WritePropertyName("SquareDataSource");
                context.Writer.WriteStringValue(requestObject.SquareDataSource);
            }

            if (requestObject.IsSetStarburstDataSource())
            {
                context.Writer.WritePropertyName("StarburstDataSource");
                context.Writer.WriteStringValue(requestObject.StarburstDataSource);
            }

            if (requestObject.IsSetStory())
            {
                context.Writer.WritePropertyName("Story");
                context.Writer.WriteStringValue(requestObject.Story);
            }

            if (requestObject.IsSetSubscribeDashboardEmailReports())
            {
                context.Writer.WritePropertyName("SubscribeDashboardEmailReports");
                context.Writer.WriteStringValue(requestObject.SubscribeDashboardEmailReports);
            }

            if (requestObject.IsSetTableauAction())
            {
                context.Writer.WritePropertyName("TableauAction");
                context.Writer.WriteStringValue(requestObject.TableauAction);
            }

            if (requestObject.IsSetTaskManagement())
            {
                context.Writer.WritePropertyName("TaskManagement");
                context.Writer.WriteStringValue(requestObject.TaskManagement);
            }

            if (requestObject.IsSetTeradataDataSource())
            {
                context.Writer.WritePropertyName("TeradataDataSource");
                context.Writer.WriteStringValue(requestObject.TeradataDataSource);
            }

            if (requestObject.IsSetTextractAction())
            {
                context.Writer.WritePropertyName("TextractAction");
                context.Writer.WriteStringValue(requestObject.TextractAction);
            }

            if (requestObject.IsSetTimestreamDataSource())
            {
                context.Writer.WritePropertyName("TimestreamDataSource");
                context.Writer.WriteStringValue(requestObject.TimestreamDataSource);
            }

            if (requestObject.IsSetTopic())
            {
                context.Writer.WritePropertyName("Topic");
                context.Writer.WriteStringValue(requestObject.Topic);
            }

            if (requestObject.IsSetTrigger())
            {
                context.Writer.WritePropertyName("Trigger");
                context.Writer.WriteStringValue(requestObject.Trigger);
            }

            if (requestObject.IsSetTrinoDataSource())
            {
                context.Writer.WritePropertyName("TrinoDataSource");
                context.Writer.WriteStringValue(requestObject.TrinoDataSource);
            }

            if (requestObject.IsSetTwitterDataSource())
            {
                context.Writer.WritePropertyName("TwitterDataSource");
                context.Writer.WriteStringValue(requestObject.TwitterDataSource);
            }

            if (requestObject.IsSetUpdateAdobeAnalyticsDataSource())
            {
                context.Writer.WritePropertyName("UpdateAdobeAnalyticsDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateAdobeAnalyticsDataSource);
            }

            if (requestObject.IsSetUpdateAthenaDataSource())
            {
                context.Writer.WritePropertyName("UpdateAthenaDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateAthenaDataSource);
            }

            if (requestObject.IsSetUpdateAuroraDataSource())
            {
                context.Writer.WritePropertyName("UpdateAuroraDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateAuroraDataSource);
            }

            if (requestObject.IsSetUpdateDatabricksDataSource())
            {
                context.Writer.WritePropertyName("UpdateDatabricksDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateDatabricksDataSource);
            }

            if (requestObject.IsSetUpdateDb2DataSource())
            {
                context.Writer.WritePropertyName("UpdateDb2DataSource");
                context.Writer.WriteStringValue(requestObject.UpdateDb2DataSource);
            }

            if (requestObject.IsSetUpdateDenodoDataSource())
            {
                context.Writer.WritePropertyName("UpdateDenodoDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateDenodoDataSource);
            }

            if (requestObject.IsSetUpdateDocumentDbDataSource())
            {
                context.Writer.WritePropertyName("UpdateDocumentDbDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateDocumentDbDataSource);
            }

            if (requestObject.IsSetUpdateDremioDataSource())
            {
                context.Writer.WritePropertyName("UpdateDremioDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateDremioDataSource);
            }

            if (requestObject.IsSetUpdateDynamoDbDataSource())
            {
                context.Writer.WritePropertyName("UpdateDynamoDbDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateDynamoDbDataSource);
            }

            if (requestObject.IsSetUpdateExasolDataSource())
            {
                context.Writer.WritePropertyName("UpdateExasolDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateExasolDataSource);
            }

            if (requestObject.IsSetUpdateFileDataSource())
            {
                context.Writer.WritePropertyName("UpdateFileDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateFileDataSource);
            }

            if (requestObject.IsSetUpdateGitHubDataSource())
            {
                context.Writer.WritePropertyName("UpdateGitHubDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateGitHubDataSource);
            }

            if (requestObject.IsSetUpdateGoogleAnalyticsDataSource())
            {
                context.Writer.WritePropertyName("UpdateGoogleAnalyticsDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateGoogleAnalyticsDataSource);
            }

            if (requestObject.IsSetUpdateGoogleBigQueryDataSource())
            {
                context.Writer.WritePropertyName("UpdateGoogleBigQueryDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateGoogleBigQueryDataSource);
            }

            if (requestObject.IsSetUpdateGoogleSheetsDataSource())
            {
                context.Writer.WritePropertyName("UpdateGoogleSheetsDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateGoogleSheetsDataSource);
            }

            if (requestObject.IsSetUpdateImpalaDataSource())
            {
                context.Writer.WritePropertyName("UpdateImpalaDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateImpalaDataSource);
            }

            if (requestObject.IsSetUpdateJiraDataSource())
            {
                context.Writer.WritePropertyName("UpdateJiraDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateJiraDataSource);
            }

            if (requestObject.IsSetUpdateMariaDbDataSource())
            {
                context.Writer.WritePropertyName("UpdateMariaDbDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateMariaDbDataSource);
            }

            if (requestObject.IsSetUpdateMongoAtlasDataSource())
            {
                context.Writer.WritePropertyName("UpdateMongoAtlasDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateMongoAtlasDataSource);
            }

            if (requestObject.IsSetUpdateMongoDbDataSource())
            {
                context.Writer.WritePropertyName("UpdateMongoDbDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateMongoDbDataSource);
            }

            if (requestObject.IsSetUpdateMySqlDataSource())
            {
                context.Writer.WritePropertyName("UpdateMySqlDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateMySqlDataSource);
            }

            if (requestObject.IsSetUpdateOpenSearchDataSource())
            {
                context.Writer.WritePropertyName("UpdateOpenSearchDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateOpenSearchDataSource);
            }

            if (requestObject.IsSetUpdateOracleDataSource())
            {
                context.Writer.WritePropertyName("UpdateOracleDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateOracleDataSource);
            }

            if (requestObject.IsSetUpdatePayPalDataSource())
            {
                context.Writer.WritePropertyName("UpdatePayPalDataSource");
                context.Writer.WriteStringValue(requestObject.UpdatePayPalDataSource);
            }

            if (requestObject.IsSetUpdatePostgreSqlDataSource())
            {
                context.Writer.WritePropertyName("UpdatePostgreSqlDataSource");
                context.Writer.WriteStringValue(requestObject.UpdatePostgreSqlDataSource);
            }

            if (requestObject.IsSetUpdatePrestoDataSource())
            {
                context.Writer.WritePropertyName("UpdatePrestoDataSource");
                context.Writer.WriteStringValue(requestObject.UpdatePrestoDataSource);
            }

            if (requestObject.IsSetUpdateRadiantDataSource())
            {
                context.Writer.WritePropertyName("UpdateRadiantDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateRadiantDataSource);
            }

            if (requestObject.IsSetUpdateRdsDataSource())
            {
                context.Writer.WritePropertyName("UpdateRdsDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateRdsDataSource);
            }

            if (requestObject.IsSetUpdateRedshiftAutoDiscoveredDataSource())
            {
                context.Writer.WritePropertyName("UpdateRedshiftAutoDiscoveredDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateRedshiftAutoDiscoveredDataSource);
            }

            if (requestObject.IsSetUpdateRedshiftManualDataSource())
            {
                context.Writer.WritePropertyName("UpdateRedshiftManualDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateRedshiftManualDataSource);
            }

            if (requestObject.IsSetUpdateS3AnalyticsDataSource())
            {
                context.Writer.WritePropertyName("UpdateS3AnalyticsDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateS3AnalyticsDataSource);
            }

            if (requestObject.IsSetUpdateS3DataSource())
            {
                context.Writer.WritePropertyName("UpdateS3DataSource");
                context.Writer.WriteStringValue(requestObject.UpdateS3DataSource);
            }

            if (requestObject.IsSetUpdateS3TablesDataSource())
            {
                context.Writer.WritePropertyName("UpdateS3TablesDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateS3TablesDataSource);
            }

            if (requestObject.IsSetUpdateSalesforceDataSource())
            {
                context.Writer.WritePropertyName("UpdateSalesforceDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateSalesforceDataSource);
            }

            if (requestObject.IsSetUpdateSapHanaDataSource())
            {
                context.Writer.WritePropertyName("UpdateSapHanaDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateSapHanaDataSource);
            }

            if (requestObject.IsSetUpdateServiceNowDataSource())
            {
                context.Writer.WritePropertyName("UpdateServiceNowDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateServiceNowDataSource);
            }

            if (requestObject.IsSetUpdateSnowflakeDataSource())
            {
                context.Writer.WritePropertyName("UpdateSnowflakeDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateSnowflakeDataSource);
            }

            if (requestObject.IsSetUpdateSparkDataSource())
            {
                context.Writer.WritePropertyName("UpdateSparkDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateSparkDataSource);
            }

            if (requestObject.IsSetUpdateSqlServerDataSource())
            {
                context.Writer.WritePropertyName("UpdateSqlServerDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateSqlServerDataSource);
            }

            if (requestObject.IsSetUpdateSquareDataSource())
            {
                context.Writer.WritePropertyName("UpdateSquareDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateSquareDataSource);
            }

            if (requestObject.IsSetUpdateStarburstDataSource())
            {
                context.Writer.WritePropertyName("UpdateStarburstDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateStarburstDataSource);
            }

            if (requestObject.IsSetUpdateTeradataDataSource())
            {
                context.Writer.WritePropertyName("UpdateTeradataDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateTeradataDataSource);
            }

            if (requestObject.IsSetUpdateTimestreamDataSource())
            {
                context.Writer.WritePropertyName("UpdateTimestreamDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateTimestreamDataSource);
            }

            if (requestObject.IsSetUpdateTrinoDataSource())
            {
                context.Writer.WritePropertyName("UpdateTrinoDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateTrinoDataSource);
            }

            if (requestObject.IsSetUpdateTwitterDataSource())
            {
                context.Writer.WritePropertyName("UpdateTwitterDataSource");
                context.Writer.WriteStringValue(requestObject.UpdateTwitterDataSource);
            }

            if (requestObject.IsSetUseAWSEventsCentralAction())
            {
                context.Writer.WritePropertyName("UseAWSEventsCentralAction");
                context.Writer.WriteStringValue(requestObject.UseAWSEventsCentralAction);
            }

            if (requestObject.IsSetUseAdobeAction())
            {
                context.Writer.WritePropertyName("UseAdobeAction");
                context.Writer.WriteStringValue(requestObject.UseAdobeAction);
            }

            if (requestObject.IsSetUseAgentWebSearch())
            {
                context.Writer.WritePropertyName("UseAgentWebSearch");
                context.Writer.WriteStringValue(requestObject.UseAgentWebSearch);
            }

            if (requestObject.IsSetUseAirtableAction())
            {
                context.Writer.WritePropertyName("UseAirtableAction");
                context.Writer.WriteStringValue(requestObject.UseAirtableAction);
            }

            if (requestObject.IsSetUseAmazonBedrockARSAction())
            {
                context.Writer.WritePropertyName("UseAmazonBedrockARSAction");
                context.Writer.WriteStringValue(requestObject.UseAmazonBedrockARSAction);
            }

            if (requestObject.IsSetUseAmazonBedrockFSAction())
            {
                context.Writer.WritePropertyName("UseAmazonBedrockFSAction");
                context.Writer.WriteStringValue(requestObject.UseAmazonBedrockFSAction);
            }

            if (requestObject.IsSetUseAmazonBedrockKRSAction())
            {
                context.Writer.WritePropertyName("UseAmazonBedrockKRSAction");
                context.Writer.WriteStringValue(requestObject.UseAmazonBedrockKRSAction);
            }

            if (requestObject.IsSetUseAmazonSThreeAction())
            {
                context.Writer.WritePropertyName("UseAmazonSThreeAction");
                context.Writer.WriteStringValue(requestObject.UseAmazonSThreeAction);
            }

            if (requestObject.IsSetUseAmazonSellingPartnerAction())
            {
                context.Writer.WritePropertyName("UseAmazonSellingPartnerAction");
                context.Writer.WriteStringValue(requestObject.UseAmazonSellingPartnerAction);
            }

            if (requestObject.IsSetUseAmplitudeAction())
            {
                context.Writer.WritePropertyName("UseAmplitudeAction");
                context.Writer.WriteStringValue(requestObject.UseAmplitudeAction);
            }

            if (requestObject.IsSetUseAsanaAction())
            {
                context.Writer.WritePropertyName("UseAsanaAction");
                context.Writer.WriteStringValue(requestObject.UseAsanaAction);
            }

            if (requestObject.IsSetUseBambooHRAction())
            {
                context.Writer.WritePropertyName("UseBambooHRAction");
                context.Writer.WriteStringValue(requestObject.UseBambooHRAction);
            }

            if (requestObject.IsSetUseBedrockManagedKnowledgeBase())
            {
                context.Writer.WritePropertyName("UseBedrockManagedKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.UseBedrockManagedKnowledgeBase);
            }

            if (requestObject.IsSetUseBedrockModels())
            {
                context.Writer.WritePropertyName("UseBedrockModels");
                context.Writer.WriteStringValue(requestObject.UseBedrockModels);
            }

            if (requestObject.IsSetUseBeeAction())
            {
                context.Writer.WritePropertyName("UseBeeAction");
                context.Writer.WriteStringValue(requestObject.UseBeeAction);
            }

            if (requestObject.IsSetUseBoxAgentAction())
            {
                context.Writer.WritePropertyName("UseBoxAgentAction");
                context.Writer.WriteStringValue(requestObject.UseBoxAgentAction);
            }

            if (requestObject.IsSetUseBoxKnowledgeBase())
            {
                context.Writer.WritePropertyName("UseBoxKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.UseBoxKnowledgeBase);
            }

            if (requestObject.IsSetUseBrowserExtension())
            {
                context.Writer.WritePropertyName("UseBrowserExtension");
                context.Writer.WriteStringValue(requestObject.UseBrowserExtension);
            }

            if (requestObject.IsSetUseCanvaAgentAction())
            {
                context.Writer.WritePropertyName("UseCanvaAgentAction");
                context.Writer.WriteStringValue(requestObject.UseCanvaAgentAction);
            }

            if (requestObject.IsSetUseCiscoWebexMeetingsAction())
            {
                context.Writer.WritePropertyName("UseCiscoWebexMeetingsAction");
                context.Writer.WriteStringValue(requestObject.UseCiscoWebexMeetingsAction);
            }

            if (requestObject.IsSetUseCiscoWebexVidcastAction())
            {
                context.Writer.WritePropertyName("UseCiscoWebexVidcastAction");
                context.Writer.WriteStringValue(requestObject.UseCiscoWebexVidcastAction);
            }

            if (requestObject.IsSetUseClioAction())
            {
                context.Writer.WritePropertyName("UseClioAction");
                context.Writer.WriteStringValue(requestObject.UseClioAction);
            }

            if (requestObject.IsSetUseComprehendAction())
            {
                context.Writer.WritePropertyName("UseComprehendAction");
                context.Writer.WriteStringValue(requestObject.UseComprehendAction);
            }

            if (requestObject.IsSetUseComprehendMedicalAction())
            {
                context.Writer.WritePropertyName("UseComprehendMedicalAction");
                context.Writer.WriteStringValue(requestObject.UseComprehendMedicalAction);
            }

            if (requestObject.IsSetUseConfluenceAction())
            {
                context.Writer.WritePropertyName("UseConfluenceAction");
                context.Writer.WriteStringValue(requestObject.UseConfluenceAction);
            }

            if (requestObject.IsSetUseConfluenceKnowledgeBase())
            {
                context.Writer.WritePropertyName("UseConfluenceKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.UseConfluenceKnowledgeBase);
            }

            if (requestObject.IsSetUseDocusignAction())
            {
                context.Writer.WritePropertyName("UseDocusignAction");
                context.Writer.WriteStringValue(requestObject.UseDocusignAction);
            }

            if (requestObject.IsSetUseDropboxAction())
            {
                context.Writer.WritePropertyName("UseDropboxAction");
                context.Writer.WriteStringValue(requestObject.UseDropboxAction);
            }

            if (requestObject.IsSetUseDunAndBradstreetAction())
            {
                context.Writer.WritePropertyName("UseDunAndBradstreetAction");
                context.Writer.WriteStringValue(requestObject.UseDunAndBradstreetAction);
            }

            if (requestObject.IsSetUseEpiqAIAction())
            {
                context.Writer.WritePropertyName("UseEpiqAIAction");
                context.Writer.WriteStringValue(requestObject.UseEpiqAIAction);
            }

            if (requestObject.IsSetUseExcelAddInExtension())
            {
                context.Writer.WritePropertyName("UseExcelAddInExtension");
                context.Writer.WriteStringValue(requestObject.UseExcelAddInExtension);
            }

            if (requestObject.IsSetUseFactSetAction())
            {
                context.Writer.WritePropertyName("UseFactSetAction");
                context.Writer.WriteStringValue(requestObject.UseFactSetAction);
            }

            if (requestObject.IsSetUseFigmaAction())
            {
                context.Writer.WritePropertyName("UseFigmaAction");
                context.Writer.WriteStringValue(requestObject.UseFigmaAction);
            }

            if (requestObject.IsSetUseGenericHTTPAction())
            {
                context.Writer.WritePropertyName("UseGenericHTTPAction");
                context.Writer.WriteStringValue(requestObject.UseGenericHTTPAction);
            }

            if (requestObject.IsSetUseGithubAction())
            {
                context.Writer.WritePropertyName("UseGithubAction");
                context.Writer.WriteStringValue(requestObject.UseGithubAction);
            }

            if (requestObject.IsSetUseGmailAction())
            {
                context.Writer.WritePropertyName("UseGmailAction");
                context.Writer.WriteStringValue(requestObject.UseGmailAction);
            }

            if (requestObject.IsSetUseGongAction())
            {
                context.Writer.WritePropertyName("UseGongAction");
                context.Writer.WriteStringValue(requestObject.UseGongAction);
            }

            if (requestObject.IsSetUseGoogleAnalyticsAction())
            {
                context.Writer.WritePropertyName("UseGoogleAnalyticsAction");
                context.Writer.WriteStringValue(requestObject.UseGoogleAnalyticsAction);
            }

            if (requestObject.IsSetUseGoogleCalendarAction())
            {
                context.Writer.WritePropertyName("UseGoogleCalendarAction");
                context.Writer.WriteStringValue(requestObject.UseGoogleCalendarAction);
            }

            if (requestObject.IsSetUseGoogleChatAction())
            {
                context.Writer.WritePropertyName("UseGoogleChatAction");
                context.Writer.WriteStringValue(requestObject.UseGoogleChatAction);
            }

            if (requestObject.IsSetUseGoogleDocsAction())
            {
                context.Writer.WritePropertyName("UseGoogleDocsAction");
                context.Writer.WriteStringValue(requestObject.UseGoogleDocsAction);
            }

            if (requestObject.IsSetUseGoogleDriveAction())
            {
                context.Writer.WritePropertyName("UseGoogleDriveAction");
                context.Writer.WriteStringValue(requestObject.UseGoogleDriveAction);
            }

            if (requestObject.IsSetUseGoogleDriveKnowledgeBase())
            {
                context.Writer.WritePropertyName("UseGoogleDriveKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.UseGoogleDriveKnowledgeBase);
            }

            if (requestObject.IsSetUseGoogleMeetAction())
            {
                context.Writer.WritePropertyName("UseGoogleMeetAction");
                context.Writer.WriteStringValue(requestObject.UseGoogleMeetAction);
            }

            if (requestObject.IsSetUseGoogleSheetsAction())
            {
                context.Writer.WritePropertyName("UseGoogleSheetsAction");
                context.Writer.WriteStringValue(requestObject.UseGoogleSheetsAction);
            }

            if (requestObject.IsSetUseGoogleSlidesAction())
            {
                context.Writer.WritePropertyName("UseGoogleSlidesAction");
                context.Writer.WriteStringValue(requestObject.UseGoogleSlidesAction);
            }

            if (requestObject.IsSetUseHGInsightsAction())
            {
                context.Writer.WritePropertyName("UseHGInsightsAction");
                context.Writer.WriteStringValue(requestObject.UseHGInsightsAction);
            }

            if (requestObject.IsSetUseHarveyLegalAIAction())
            {
                context.Writer.WritePropertyName("UseHarveyLegalAIAction");
                context.Writer.WriteStringValue(requestObject.UseHarveyLegalAIAction);
            }

            if (requestObject.IsSetUseHubspotAction())
            {
                context.Writer.WritePropertyName("UseHubspotAction");
                context.Writer.WriteStringValue(requestObject.UseHubspotAction);
            }

            if (requestObject.IsSetUseHuggingFaceAction())
            {
                context.Writer.WritePropertyName("UseHuggingFaceAction");
                context.Writer.WriteStringValue(requestObject.UseHuggingFaceAction);
            }

            if (requestObject.IsSetUseIDCKnowledgeBase())
            {
                context.Writer.WritePropertyName("UseIDCKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.UseIDCKnowledgeBase);
            }

            if (requestObject.IsSetUseInformaticaCatalogDiscoveryAction())
            {
                context.Writer.WritePropertyName("UseInformaticaCatalogDiscoveryAction");
                context.Writer.WriteStringValue(requestObject.UseInformaticaCatalogDiscoveryAction);
            }

            if (requestObject.IsSetUseInformaticaDataExplorerAction())
            {
                context.Writer.WritePropertyName("UseInformaticaDataExplorerAction");
                context.Writer.WriteStringValue(requestObject.UseInformaticaDataExplorerAction);
            }

            if (requestObject.IsSetUseIntercomAction())
            {
                context.Writer.WritePropertyName("UseIntercomAction");
                context.Writer.WriteStringValue(requestObject.UseIntercomAction);
            }

            if (requestObject.IsSetUseJiraAction())
            {
                context.Writer.WritePropertyName("UseJiraAction");
                context.Writer.WriteStringValue(requestObject.UseJiraAction);
            }

            if (requestObject.IsSetUseLegoraAction())
            {
                context.Writer.WritePropertyName("UseLegoraAction");
                context.Writer.WriteStringValue(requestObject.UseLegoraAction);
            }

            if (requestObject.IsSetUseLinearAction())
            {
                context.Writer.WritePropertyName("UseLinearAction");
                context.Writer.WriteStringValue(requestObject.UseLinearAction);
            }

            if (requestObject.IsSetUseLocalMCPAction())
            {
                context.Writer.WritePropertyName("UseLocalMCPAction");
                context.Writer.WriteStringValue(requestObject.UseLocalMCPAction);
            }

            if (requestObject.IsSetUseMCPAction())
            {
                context.Writer.WritePropertyName("UseMCPAction");
                context.Writer.WriteStringValue(requestObject.UseMCPAction);
            }

            if (requestObject.IsSetUseMSExchangeAction())
            {
                context.Writer.WritePropertyName("UseMSExchangeAction");
                context.Writer.WriteStringValue(requestObject.UseMSExchangeAction);
            }

            if (requestObject.IsSetUseMSTeamsAction())
            {
                context.Writer.WritePropertyName("UseMSTeamsAction");
                context.Writer.WriteStringValue(requestObject.UseMSTeamsAction);
            }

            if (requestObject.IsSetUseMetaAdsAction())
            {
                context.Writer.WritePropertyName("UseMetaAdsAction");
                context.Writer.WriteStringValue(requestObject.UseMetaAdsAction);
            }

            if (requestObject.IsSetUseMondayAction())
            {
                context.Writer.WritePropertyName("UseMondayAction");
                context.Writer.WriteStringValue(requestObject.UseMondayAction);
            }

            if (requestObject.IsSetUseMoodysAction())
            {
                context.Writer.WritePropertyName("UseMoodysAction");
                context.Writer.WriteStringValue(requestObject.UseMoodysAction);
            }

            if (requestObject.IsSetUseNetDocumentsAction())
            {
                context.Writer.WritePropertyName("UseNetDocumentsAction");
                context.Writer.WriteStringValue(requestObject.UseNetDocumentsAction);
            }

            if (requestObject.IsSetUseNewRelicAction())
            {
                context.Writer.WritePropertyName("UseNewRelicAction");
                context.Writer.WriteStringValue(requestObject.UseNewRelicAction);
            }

            if (requestObject.IsSetUseNotionAction())
            {
                context.Writer.WritePropertyName("UseNotionAction");
                context.Writer.WriteStringValue(requestObject.UseNotionAction);
            }

            if (requestObject.IsSetUseOneDriveAction())
            {
                context.Writer.WritePropertyName("UseOneDriveAction");
                context.Writer.WriteStringValue(requestObject.UseOneDriveAction);
            }

            if (requestObject.IsSetUseOneDriveKnowledgeBase())
            {
                context.Writer.WritePropertyName("UseOneDriveKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.UseOneDriveKnowledgeBase);
            }

            if (requestObject.IsSetUseOneNoteAction())
            {
                context.Writer.WritePropertyName("UseOneNoteAction");
                context.Writer.WriteStringValue(requestObject.UseOneNoteAction);
            }

            if (requestObject.IsSetUseOpenAPIAction())
            {
                context.Writer.WritePropertyName("UseOpenAPIAction");
                context.Writer.WriteStringValue(requestObject.UseOpenAPIAction);
            }

            if (requestObject.IsSetUseOutlookAddInExtension())
            {
                context.Writer.WritePropertyName("UseOutlookAddInExtension");
                context.Writer.WriteStringValue(requestObject.UseOutlookAddInExtension);
            }

            if (requestObject.IsSetUsePagerDutyAction())
            {
                context.Writer.WritePropertyName("UsePagerDutyAction");
                context.Writer.WriteStringValue(requestObject.UsePagerDutyAction);
            }

            if (requestObject.IsSetUsePagerDutyAgentAction())
            {
                context.Writer.WritePropertyName("UsePagerDutyAgentAction");
                context.Writer.WriteStringValue(requestObject.UsePagerDutyAgentAction);
            }

            if (requestObject.IsSetUsePowerpointAddInExtension())
            {
                context.Writer.WritePropertyName("UsePowerpointAddInExtension");
                context.Writer.WriteStringValue(requestObject.UsePowerpointAddInExtension);
            }

            if (requestObject.IsSetUseQBusinessKnowledgeBase())
            {
                context.Writer.WritePropertyName("UseQBusinessKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.UseQBusinessKnowledgeBase);
            }

            if (requestObject.IsSetUseQuickBooksAction())
            {
                context.Writer.WritePropertyName("UseQuickBooksAction");
                context.Writer.WriteStringValue(requestObject.UseQuickBooksAction);
            }

            if (requestObject.IsSetUseS3KnowledgeBase())
            {
                context.Writer.WritePropertyName("UseS3KnowledgeBase");
                context.Writer.WriteStringValue(requestObject.UseS3KnowledgeBase);
            }

            if (requestObject.IsSetUseSAPBillOfMaterialAction())
            {
                context.Writer.WritePropertyName("UseSAPBillOfMaterialAction");
                context.Writer.WriteStringValue(requestObject.UseSAPBillOfMaterialAction);
            }

            if (requestObject.IsSetUseSAPBusinessPartnerAction())
            {
                context.Writer.WritePropertyName("UseSAPBusinessPartnerAction");
                context.Writer.WriteStringValue(requestObject.UseSAPBusinessPartnerAction);
            }

            if (requestObject.IsSetUseSAPMaterialStockAction())
            {
                context.Writer.WritePropertyName("UseSAPMaterialStockAction");
                context.Writer.WriteStringValue(requestObject.UseSAPMaterialStockAction);
            }

            if (requestObject.IsSetUseSAPPhysicalInventoryAction())
            {
                context.Writer.WritePropertyName("UseSAPPhysicalInventoryAction");
                context.Writer.WriteStringValue(requestObject.UseSAPPhysicalInventoryAction);
            }

            if (requestObject.IsSetUseSAPProductMasterDataAction())
            {
                context.Writer.WritePropertyName("UseSAPProductMasterDataAction");
                context.Writer.WriteStringValue(requestObject.UseSAPProductMasterDataAction);
            }

            if (requestObject.IsSetUseSalesforceAction())
            {
                context.Writer.WritePropertyName("UseSalesforceAction");
                context.Writer.WriteStringValue(requestObject.UseSalesforceAction);
            }

            if (requestObject.IsSetUseSandPGMIAction())
            {
                context.Writer.WritePropertyName("UseSandPGMIAction");
                context.Writer.WriteStringValue(requestObject.UseSandPGMIAction);
            }

            if (requestObject.IsSetUseSandPGlobalEnergyAction())
            {
                context.Writer.WritePropertyName("UseSandPGlobalEnergyAction");
                context.Writer.WriteStringValue(requestObject.UseSandPGlobalEnergyAction);
            }

            if (requestObject.IsSetUseServiceNowAction())
            {
                context.Writer.WritePropertyName("UseServiceNowAction");
                context.Writer.WriteStringValue(requestObject.UseServiceNowAction);
            }

            if (requestObject.IsSetUseSharePointAction())
            {
                context.Writer.WritePropertyName("UseSharePointAction");
                context.Writer.WriteStringValue(requestObject.UseSharePointAction);
            }

            if (requestObject.IsSetUseSharePointKnowledgeBase())
            {
                context.Writer.WritePropertyName("UseSharePointKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.UseSharePointKnowledgeBase);
            }

            if (requestObject.IsSetUseShopifyAction())
            {
                context.Writer.WritePropertyName("UseShopifyAction");
                context.Writer.WriteStringValue(requestObject.UseShopifyAction);
            }

            if (requestObject.IsSetUseSlackAction())
            {
                context.Writer.WritePropertyName("UseSlackAction");
                context.Writer.WriteStringValue(requestObject.UseSlackAction);
            }

            if (requestObject.IsSetUseSmartApprovals())
            {
                context.Writer.WritePropertyName("UseSmartApprovals");
                context.Writer.WriteStringValue(requestObject.UseSmartApprovals);
            }

            if (requestObject.IsSetUseSmartsheetAction())
            {
                context.Writer.WritePropertyName("UseSmartsheetAction");
                context.Writer.WriteStringValue(requestObject.UseSmartsheetAction);
            }

            if (requestObject.IsSetUseSnowFlakeAction())
            {
                context.Writer.WritePropertyName("UseSnowFlakeAction");
                context.Writer.WriteStringValue(requestObject.UseSnowFlakeAction);
            }

            if (requestObject.IsSetUseTableauAction())
            {
                context.Writer.WritePropertyName("UseTableauAction");
                context.Writer.WriteStringValue(requestObject.UseTableauAction);
            }

            if (requestObject.IsSetUseTextractAction())
            {
                context.Writer.WritePropertyName("UseTextractAction");
                context.Writer.WriteStringValue(requestObject.UseTextractAction);
            }

            if (requestObject.IsSetUseVeriskAction())
            {
                context.Writer.WritePropertyName("UseVeriskAction");
                context.Writer.WriteStringValue(requestObject.UseVeriskAction);
            }

            if (requestObject.IsSetUseVisierAgentAction())
            {
                context.Writer.WritePropertyName("UseVisierAgentAction");
                context.Writer.WriteStringValue(requestObject.UseVisierAgentAction);
            }

            if (requestObject.IsSetUseVoiceMode())
            {
                context.Writer.WritePropertyName("UseVoiceMode");
                context.Writer.WriteStringValue(requestObject.UseVoiceMode);
            }

            if (requestObject.IsSetUseWebCrawlerKnowledgeBase())
            {
                context.Writer.WritePropertyName("UseWebCrawlerKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.UseWebCrawlerKnowledgeBase);
            }

            if (requestObject.IsSetUseWhatsAppAction())
            {
                context.Writer.WritePropertyName("UseWhatsAppAction");
                context.Writer.WriteStringValue(requestObject.UseWhatsAppAction);
            }

            if (requestObject.IsSetUseWordAddInExtension())
            {
                context.Writer.WritePropertyName("UseWordAddInExtension");
                context.Writer.WriteStringValue(requestObject.UseWordAddInExtension);
            }

            if (requestObject.IsSetUseZapierAction())
            {
                context.Writer.WritePropertyName("UseZapierAction");
                context.Writer.WriteStringValue(requestObject.UseZapierAction);
            }

            if (requestObject.IsSetUseZendeskAction())
            {
                context.Writer.WritePropertyName("UseZendeskAction");
                context.Writer.WriteStringValue(requestObject.UseZendeskAction);
            }

            if (requestObject.IsSetUseZoomAction())
            {
                context.Writer.WritePropertyName("UseZoomAction");
                context.Writer.WriteStringValue(requestObject.UseZoomAction);
            }

            if (requestObject.IsSetUseZoomInfoAction())
            {
                context.Writer.WritePropertyName("UseZoomInfoAction");
                context.Writer.WriteStringValue(requestObject.UseZoomInfoAction);
            }

            if (requestObject.IsSetVeriskAction())
            {
                context.Writer.WritePropertyName("VeriskAction");
                context.Writer.WriteStringValue(requestObject.VeriskAction);
            }

            if (requestObject.IsSetViewAccountSPICECapacity())
            {
                context.Writer.WritePropertyName("ViewAccountSPICECapacity");
                context.Writer.WriteStringValue(requestObject.ViewAccountSPICECapacity);
            }

            if (requestObject.IsSetVisierAgentAction())
            {
                context.Writer.WritePropertyName("VisierAgentAction");
                context.Writer.WriteStringValue(requestObject.VisierAgentAction);
            }

            if (requestObject.IsSetWebCrawlerKnowledgeBase())
            {
                context.Writer.WritePropertyName("WebCrawlerKnowledgeBase");
                context.Writer.WriteStringValue(requestObject.WebCrawlerKnowledgeBase);
            }

            if (requestObject.IsSetWhatsAppAction())
            {
                context.Writer.WritePropertyName("WhatsAppAction");
                context.Writer.WriteStringValue(requestObject.WhatsAppAction);
            }

            if (requestObject.IsSetZapierAction())
            {
                context.Writer.WritePropertyName("ZapierAction");
                context.Writer.WriteStringValue(requestObject.ZapierAction);
            }

            if (requestObject.IsSetZendeskAction())
            {
                context.Writer.WritePropertyName("ZendeskAction");
                context.Writer.WriteStringValue(requestObject.ZendeskAction);
            }

            if (requestObject.IsSetZoomAction())
            {
                context.Writer.WritePropertyName("ZoomAction");
                context.Writer.WriteStringValue(requestObject.ZoomAction);
            }

            if (requestObject.IsSetZoomInfoAction())
            {
                context.Writer.WritePropertyName("ZoomInfoAction");
                context.Writer.WriteStringValue(requestObject.ZoomInfoAction);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static CapabilitiesMarshaller Instance = new CapabilitiesMarshaller();
    }
}
