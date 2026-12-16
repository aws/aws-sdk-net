using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.PartnerCentralAccount;
using Amazon.PartnerCentralAccount.Model;

namespace AWSSDKDocSamples.Amazon.PartnerCentralAccount.Generated
{
    class PartnerCentralAccountSamples : ISample
    {
        public void PartnerCentralAccountAssociateBusinessPlan()
        {
            #region AssociateBusinessPlan-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.AssociateBusinessPlan(new AssociateBusinessPlanRequest
            {
                AssociationResourceIdentifier = "arn:aws:partnercentral:us-east-1:123456789012:catalog/AWS/opportunity/O1234567890",
                Catalog = "AWS",
                PlanIdentifier = "bp-7fkq2mxd4hzna",
                PlanItemId = "bpitem-5abcd3ef6gh7k"
            });


            #endregion
        }

        public void PartnerCentralAccountCancelBusinessPlan()
        {
            #region CancelBusinessPlan-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.CancelBusinessPlan(new CancelBusinessPlanRequest
            {
                Catalog = "AWS",
                ClientToken = "cancel-bp-2026-emea-v1",
                Identifier = "bp-3jwr6tbe5pcly"
            });

            string analysisDocument = response.AnalysisDocument;
            string arn = response.Arn;
            string catalog = response.Catalog;
            DateTime? createdAt = response.CreatedAt;
            DateTime? endedAt = response.EndedAt;
            string id = response.Id;
            BusinessPlanLocation location = response.Location;
            string name = response.Name;
            BusinessPlanStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void PartnerCentralAccountCancelBusinessPlanSubmissionTask()
        {
            #region CancelBusinessPlanSubmissionTask-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.CancelBusinessPlanSubmissionTask(new CancelBusinessPlanSubmissionTaskRequest
            {
                Catalog = "AWS",
                ClientToken = "cancel-submit-bp-2026-v1",
                PlanIdentifier = "bp-7fkq2mxd4hzna",
                TaskId = "bptask-2a3b4c5d6e7fh"
            });

            string arn = response.Arn;
            string catalog = response.Catalog;
            DateTime? endedAt = response.EndedAt;
            string id = response.Id;
            DateTime? startedAt = response.StartedAt;
            BusinessPlanSubmissionTaskStatus status = response.Status;
            string taskId = response.TaskId;

            #endregion
        }

        public void PartnerCentralAccountCreateBusinessPlan()
        {
            #region CreateBusinessPlan-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.CreateBusinessPlan(new CreateBusinessPlanRequest
            {
                Catalog = "AWS",
                ClientToken = "create-bp-2026-anycompany-growth",
                EndedAt = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                Location = "US",
                Name = "AnyCompany FY2026 Growth Plan",
                Tags = new List<Tag> {
                    new Tag {
                        Key = "team",
                        Value = "partner-growth"
                    },
                    new Tag {
                        Key = "fiscal-year",
                        Value = "2026"
                    }
                }
            });

            string analysisDocument = response.AnalysisDocument;
            string arn = response.Arn;
            string catalog = response.Catalog;
            DateTime? createdAt = response.CreatedAt;
            DateTime? endedAt = response.EndedAt;
            string id = response.Id;
            BusinessPlanLocation location = response.Location;
            string name = response.Name;
            BusinessPlanStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void PartnerCentralAccountCreateBusinessPlanItem()
        {
            #region CreateBusinessPlanItem-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.CreateBusinessPlanItem(new CreateBusinessPlanItemRequest
            {
                Catalog = "AWS",
                ClientToken = "create-item-2026-anycompany-activity-1",
                ContributesToItemIds = new List<string> {
                    "bpitem-5abcd3ef6gh7k",
                    "bpitem-3fgk7mn2pq4rs"
                },
                Detail = new global::Amazon.Runtime.Documents.Document {
                    { "ActivityType", "WEBINAR_VIRTUAL_EVENT" },
                    { "Description", "Run a joint webinar with the NAMER field team." },
                    { "EventName", "AWS Summit NAMER" },
                    { "Name", "NAMER co-sell launch webinar" },
                    { "StartedAt", "2026-11-02T00:00:00Z" }
                },
                DueAt = new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc),
                Keywords = new List<string> {
                    "co-sell",
                    "namer"
                },
                Location = "US",
                Name = "NAMER co-sell launch webinar",
                Owner = "Partner Marketing Manager",
                ParentItemId = "bpitem-4ac2bhd3ef5gq",
                PlanIdentifier = "bp-7fkq2mxd4hzna",
                Stage = "MARKET",
                Status = "NOT_STARTED",
                Type = "ACTIVITY"
            });

            string catalog = response.Catalog;
            List<string> contributesToItemIds = response.ContributesToItemIds;
            DateTime? createdAt = response.CreatedAt;
            global::Amazon.Runtime.Documents.Document detail = response.Detail;
            DateTime? dueAt = response.DueAt;
            List<string> keywords = response.Keywords;
            BusinessPlanLocation location = response.Location;
            string name = response.Name;
            string owner = response.Owner;
            string parentItemId = response.ParentItemId;
            string planArn = response.PlanArn;
            string planId = response.PlanId;
            string planItemId = response.PlanItemId;
            BusinessPlanItemStage stage = response.Stage;
            BusinessPlanItemStatus status = response.Status;
            BusinessPlanItemType type = response.Type;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void PartnerCentralAccountDeleteBusinessPlanAttachment()
        {
            #region DeleteBusinessPlanAttachment-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.DeleteBusinessPlanAttachment(new DeleteBusinessPlanAttachmentRequest
            {
                Catalog = "AWS",
                ClientToken = "delete-q3-evidence-v1",
                FileName = "q3-evidence.pdf",
                PlanIdentifier = "bp-7fkq2mxd4hzna"
            });

            string arn = response.Arn;
            AttachmentSummary attachment = response.Attachment;
            string catalog = response.Catalog;
            string id = response.Id;

            #endregion
        }

        public void PartnerCentralAccountDeleteBusinessPlanItem()
        {
            #region DeleteBusinessPlanItem-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.DeleteBusinessPlanItem(new DeleteBusinessPlanItemRequest
            {
                Catalog = "AWS",
                PlanIdentifier = "bp-7fkq2mxd4hzna",
                PlanItemId = "bpitem-2wnhs5ktvy3ma"
            });


            #endregion
        }

        public void PartnerCentralAccountDisassociateBusinessPlan()
        {
            #region DisassociateBusinessPlan-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.DisassociateBusinessPlan(new DisassociateBusinessPlanRequest
            {
                AssociationResourceIdentifier = "arn:aws:partnercentral:us-east-1:123456789012:catalog/AWS/opportunity/O1234567890",
                Catalog = "AWS",
                PlanIdentifier = "bp-7fkq2mxd4hzna",
                PlanItemId = "bpitem-5abcd3ef6gh7k"
            });


            #endregion
        }

        public void PartnerCentralAccountGetBusinessPlan()
        {
            #region GetBusinessPlan-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.GetBusinessPlan(new GetBusinessPlanRequest
            {
                Catalog = "AWS",
                Identifier = "bp-7fkq2mxd4hzna"
            });

            string analysisDocument = response.AnalysisDocument;
            string arn = response.Arn;
            string catalog = response.Catalog;
            DateTime? createdAt = response.CreatedAt;
            DateTime? endedAt = response.EndedAt;
            string id = response.Id;
            BusinessPlanLocation location = response.Location;
            string name = response.Name;
            BusinessPlanStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void PartnerCentralAccountGetBusinessPlanAttachment()
        {
            #region GetBusinessPlanAttachment-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.GetBusinessPlanAttachment(new GetBusinessPlanAttachmentRequest
            {
                Catalog = "AWS",
                FileName = "q3-evidence.pdf",
                PlanIdentifier = "bp-7fkq2mxd4hzna"
            });

            string arn = response.Arn;
            AttachmentDetail attachment = response.Attachment;
            string catalog = response.Catalog;
            string downloadUrl = response.DownloadUrl;
            string id = response.Id;

            #endregion
        }

        public void PartnerCentralAccountGetBusinessPlanAttachmentImportTask()
        {
            #region GetBusinessPlanAttachmentImportTask-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.GetBusinessPlanAttachmentImportTask(new GetBusinessPlanAttachmentImportTaskRequest
            {
                Catalog = "AWS",
                PlanIdentifier = "bp-7fkq2mxd4hzna",
                TaskId = "bptask-3kr7mq6xz2abc"
            });

            string arn = response.Arn;
            string catalog = response.Catalog;
            DateTime? endedAt = response.EndedAt;
            string fileName = response.FileName;
            string id = response.Id;
            DateTime? startedAt = response.StartedAt;
            BusinessPlanAttachmentImportTaskStatus status = response.Status;
            string taskId = response.TaskId;

            #endregion
        }

        public void PartnerCentralAccountGetBusinessPlanItem()
        {
            #region GetBusinessPlanItem-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.GetBusinessPlanItem(new GetBusinessPlanItemRequest
            {
                Catalog = "AWS",
                PlanIdentifier = "bp-7fkq2mxd4hzna",
                PlanItemId = "bpitem-4ac2bhd3ef5gq"
            });

            string catalog = response.Catalog;
            List<string> contributesToItemIds = response.ContributesToItemIds;
            DateTime? createdAt = response.CreatedAt;
            global::Amazon.Runtime.Documents.Document detail = response.Detail;
            DateTime? dueAt = response.DueAt;
            List<string> keywords = response.Keywords;
            BusinessPlanLocation location = response.Location;
            string owner = response.Owner;
            string planArn = response.PlanArn;
            string planId = response.PlanId;
            string planItemId = response.PlanItemId;
            BusinessPlanItemStage stage = response.Stage;
            BusinessPlanItemStatus status = response.Status;
            BusinessPlanItemType type = response.Type;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void PartnerCentralAccountGetBusinessPlanItemSchema()
        {
            #region GetBusinessPlanItemSchema-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.GetBusinessPlanItemSchema(new GetBusinessPlanItemSchemaRequest
            {
                Catalog = "AWS",
                PlanIdentifier = "bp-7fkq2mxd4hzna"
            });

            string catalog = response.Catalog;
            string planArn = response.PlanArn;
            string planId = response.PlanId;
            global::Amazon.Runtime.Documents.Document schema = response.Schema;

            #endregion
        }

        public void PartnerCentralAccountGetBusinessPlanSettings()
        {
            #region GetBusinessPlanSettings-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.GetBusinessPlanSettings(new GetBusinessPlanSettingsRequest
            {
                Catalog = "AWS"
            });

            AwsEngagement allowAwsEngagement = response.AllowAwsEngagement;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void PartnerCentralAccountGetBusinessPlanSubmissionTask()
        {
            #region GetBusinessPlanSubmissionTask-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.GetBusinessPlanSubmissionTask(new GetBusinessPlanSubmissionTaskRequest
            {
                Catalog = "AWS",
                PlanIdentifier = "bp-7fkq2mxd4hzna",
                TaskId = "bptask-7a6b5c4d3e2fg"
            });

            string arn = response.Arn;
            string catalog = response.Catalog;
            DateTime? endedAt = response.EndedAt;
            List<BusinessPlanErrorDetail> errorDetailList = response.ErrorDetailList;
            string id = response.Id;
            DateTime? startedAt = response.StartedAt;
            BusinessPlanSubmissionTaskStatus status = response.Status;
            string taskId = response.TaskId;

            #endregion
        }

        public void PartnerCentralAccountListBusinessPlanAssociations()
        {
            #region ListBusinessPlanAssociations-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.ListBusinessPlanAssociations(new ListBusinessPlanAssociationsRequest
            {
                Catalog = "AWS",
                MaxResults = 10,
                PlanIdentifier = "bp-7fkq2mxd4hzna"
            });

            List<AssociationSummary> associations = response.Associations;

            #endregion
        }

        public void PartnerCentralAccountListBusinessPlanAttachmentImportTasks()
        {
            #region ListBusinessPlanAttachmentImportTasks-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.ListBusinessPlanAttachmentImportTasks(new ListBusinessPlanAttachmentImportTasksRequest
            {
                Catalog = "AWS",
                MaxResults = 25,
                PlanIdentifier = "bp-7fkq2mxd4hzna"
            });

            List<BusinessPlanAttachmentImportTask> tasks = response.Tasks;

            #endregion
        }

        public void PartnerCentralAccountListBusinessPlanAttachments()
        {
            #region ListBusinessPlanAttachments-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.ListBusinessPlanAttachments(new ListBusinessPlanAttachmentsRequest
            {
                Catalog = "AWS",
                MaxResults = 10,
                PlanIdentifier = "bp-7fkq2mxd4hzna"
            });

            List<AttachmentSummary> attachmentSummaryList = response.AttachmentSummaryList;

            #endregion
        }

        public void PartnerCentralAccountListBusinessPlanHistory()
        {
            #region ListBusinessPlanHistory-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.ListBusinessPlanHistory(new ListBusinessPlanHistoryRequest
            {
                Catalog = "AWS",
                MaxResults = 10,
                PlanIdentifier = "bp-7fkq2mxd4hzna",
                Scope = "PLAN"
            });

            List<BusinessPlanHistoryEntry> entries = response.Entries;

            #endregion
        }

        public void PartnerCentralAccountListBusinessPlanItems()
        {
            #region ListBusinessPlanItems-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.ListBusinessPlanItems(new ListBusinessPlanItemsRequest
            {
                Catalog = "AWS",
                MaxResults = 10,
                PlanIdentifier = "bp-7fkq2mxd4hzna",
                Status = "ON_TRACK"
            });

            List<BusinessPlanItemSummary> businessPlanItemSummaryList = response.BusinessPlanItemSummaryList;

            #endregion
        }

        public void PartnerCentralAccountListBusinessPlans()
        {
            #region ListBusinessPlans-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.ListBusinessPlans(new ListBusinessPlansRequest
            {
                Catalog = "AWS",
                Location = "NORTH_AMERICA",
                MaxResults = 2,
                Status = "DRAFT"
            });

            List<BusinessPlanSummary> businessPlanSummaryList = response.BusinessPlanSummaryList;
            string nextToken = response.NextToken;

            #endregion
        }

        public void PartnerCentralAccountListBusinessPlanSubmissionTasks()
        {
            #region ListBusinessPlanSubmissionTasks-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.ListBusinessPlanSubmissionTasks(new ListBusinessPlanSubmissionTasksRequest
            {
                Catalog = "AWS",
                MaxResults = 10,
                PlanIdentifier = "bp-7fkq2mxd4hzna"
            });

            List<BusinessPlanSubmissionTask> tasks = response.Tasks;

            #endregion
        }

        public void PartnerCentralAccountPutBusinessPlanSettings()
        {
            #region PutBusinessPlanSettings-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.PutBusinessPlanSettings(new PutBusinessPlanSettingsRequest
            {
                AllowAwsEngagement = "ENABLED",
                Catalog = "AWS",
                ClientToken = "enable-aws-engagement-v1"
            });

            AwsEngagement allowAwsEngagement = response.AllowAwsEngagement;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void PartnerCentralAccountStartBusinessPlanAttachmentImportTask()
        {
            #region StartBusinessPlanAttachmentImportTask-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.StartBusinessPlanAttachmentImportTask(new StartBusinessPlanAttachmentImportTaskRequest
            {
                Catalog = "AWS",
                ClientToken = "import-q3-evidence-v1",
                FileUrl = "arn:aws:s3:::amzn-s3-demo-bucket/123456789012/q3-evidence.pdf?versionId=EXAMPLEK4x9",
                PlanIdentifier = "bp-7fkq2mxd4hzna"
            });

            string arn = response.Arn;
            string catalog = response.Catalog;
            string fileName = response.FileName;
            string id = response.Id;
            DateTime? startedAt = response.StartedAt;
            BusinessPlanAttachmentImportTaskStatus status = response.Status;
            string taskId = response.TaskId;

            #endregion
        }

        public void PartnerCentralAccountStartBusinessPlanSubmissionTask()
        {
            #region StartBusinessPlanSubmissionTask-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.StartBusinessPlanSubmissionTask(new StartBusinessPlanSubmissionTaskRequest
            {
                Catalog = "AWS",
                ClientToken = "submit-bp-2026-v2",
                PlanIdentifier = "bp-7fkq2mxd4hzna"
            });

            string arn = response.Arn;
            string catalog = response.Catalog;
            string id = response.Id;
            DateTime? startedAt = response.StartedAt;
            BusinessPlanSubmissionTaskStatus status = response.Status;
            string taskId = response.TaskId;

            #endregion
        }

        public void PartnerCentralAccountUpdateBusinessPlan()
        {
            #region UpdateBusinessPlan-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.UpdateBusinessPlan(new UpdateBusinessPlanRequest
            {
                Catalog = "AWS",
                Identifier = "bp-7fkq2mxd4hzna",
                Location = "NORTH_AMERICA",
                Name = "AnyCompany FY2026 Growth Plan (Revised)"
            });

            string analysisDocument = response.AnalysisDocument;
            string arn = response.Arn;
            string catalog = response.Catalog;
            DateTime? createdAt = response.CreatedAt;
            DateTime? endedAt = response.EndedAt;
            string id = response.Id;
            BusinessPlanLocation location = response.Location;
            string name = response.Name;
            BusinessPlanStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void PartnerCentralAccountUpdateBusinessPlanItem()
        {
            #region UpdateBusinessPlanItem-1

            var client = new AmazonPartnerCentralAccountClient();
            var response = client.UpdateBusinessPlanItem(new UpdateBusinessPlanItemRequest
            {
                Catalog = "AWS",
                Detail = new global::Amazon.Runtime.Documents.Document {
                    { "ActivityType", "WEBINAR_VIRTUAL_EVENT" },
                    { "Description", "Run a joint webinar with the NAMER and LATAM field teams." },
                    { "EventName", "AWS Summit NAMER" },
                    { "Name", "NAMER co-sell launch webinar" },
                    { "StartedAt", "2026-11-02T00:00:00Z" }
                },
                Name = "NAMER co-sell launch webinar",
                PlanIdentifier = "bp-7fkq2mxd4hzna",
                PlanItemId = "bpitem-6cudeq4fza7bk",
                Status = "ON_TRACK"
            });

            string catalog = response.Catalog;
            List<string> contributesToItemIds = response.ContributesToItemIds;
            DateTime? createdAt = response.CreatedAt;
            global::Amazon.Runtime.Documents.Document detail = response.Detail;
            DateTime? dueAt = response.DueAt;
            List<string> keywords = response.Keywords;
            BusinessPlanLocation location = response.Location;
            string name = response.Name;
            string owner = response.Owner;
            string parentItemId = response.ParentItemId;
            string planArn = response.PlanArn;
            string planId = response.PlanId;
            string planItemId = response.PlanItemId;
            BusinessPlanItemStage stage = response.Stage;
            BusinessPlanItemStatus status = response.Status;
            BusinessPlanItemType type = response.Type;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
