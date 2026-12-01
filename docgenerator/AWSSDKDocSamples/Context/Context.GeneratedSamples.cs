using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.Context;
using Amazon.Context.Model;

namespace AWSSDKDocSamples.Amazon.Context.Generated
{
    class ContextSamples : ISample
    {
        public void ContextAcceptCurationProposal()
        {
            #region AcceptCurationProposal-1

            var client = new AmazonContextClient();
            var response = client.AcceptCurationProposal(new AcceptCurationProposalRequest
            {
                AgentContextId = "ac-4f2a9c1e7b3d4a6f8e0c2b5d7a9f1e3c",
                ClientToken = "5e2b8d14-6c3a-4f7e-9b1d-0a4c6e8f2b3d",
                CurationProposalId = "cp-dc0af01d4ca5847e27d63a3e30a0c9c6",
                RevisionId = "7f3c2a1e-9b4d-4e6f-8a0c-2d5e7b9f1a3c"
            });

            AccessControl accessControl = response.AccessControl;
            string agentContextId = response.AgentContextId;
            string changeSetId = response.ChangeSetId;
            DateTime? createdAt = response.CreatedAt;
            Activity generatedBy = response.GeneratedBy;
            string id = response.Id;
            string revisionId = response.RevisionId;
            CurationProposalStatus status = response.Status;
            string title = response.Title;
            List<TriggeringPolicy> triggeringPolicies = response.TriggeringPolicies;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextAcceptCurationProposal()
        {
            #region AcceptCurationProposal-2

            var client = new AmazonContextClient();
            var response = client.AcceptCurationProposal(new AcceptCurationProposalRequest
            {
                AgentContextId = "ac-4f2a9c1e7b3d4a6f8e0c2b5d7a9f1e3c",
                CurationProposalId = "cp-dc0af01d4ca5847e27d63a3e30a0c9c6",
                RevisionId = "0b2d4f6a-8c1e-4b3d-a5f7-9c1e3a5b7d9f"
            });


            #endregion
        }

        public void ContextAgenticRetrieve()
        {
            #region AgenticRetrieve-1

            var client = new AmazonContextClient();
            var response = client.AgenticRetrieve(new AgenticRetrieveRequest
            {
                AgentContextId = "ac-0123456789abcdef0123456789abcdef",
                Messages = new List<Message> {
                    new Message {
                        Content = "Which table holds customer order data?",
                        Role = "USER"
                    }
                },
                RetrievalConfiguration = new RetrievalConfiguration { MaxIterations = 10 },
                SessionId = "sales-analytics-chat-0001"
            });

            List<RetrievedContext> retrievedContext = response.RetrievedContext;

            #endregion
        }

        public void ContextAgenticRetrieveStream()
        {
            #region AgenticRetrieveStream-1

            var client = new AmazonContextClient();
            var response = client.AgenticRetrieveStream(new AgenticRetrieveStreamRequest
            {
                AgentContextId = "ac-0123456789abcdef0123456789abcdef",
                Messages = new List<Message> {
                    new Message {
                        Content = "Which table holds customer order data?",
                        Role = "USER"
                    }
                },
                RetrievalConfiguration = new StreamRetrievalConfiguration { MaxIterations = 10 },
                SessionId = "sales-analytics-chat-0001"
            });

            AgenticRetrieveStreamOutput stream = response.Stream;

            #endregion
        }

        public void ContextAssociateCurationPolicy()
        {
            #region AssociateCurationPolicy-1

            var client = new AmazonContextClient();
            var response = client.AssociateCurationPolicy(new AssociateCurationPolicyRequest
            {
                AgentContextId = "ac-a1b2c3d4e5f64a7b8c9d0e1f2a3b4c5d",
                CurationPolicyId = "pol-3e7a9c1b5d2f4a6e8b0c2d4f6a8b1c3e"
            });

            string agentContextId = response.AgentContextId;
            string curationPolicyId = response.CurationPolicyId;

            #endregion
        }

        public void ContextCancelOntologyInduction()
        {
            #region CancelOntologyInduction-1

            var client = new AmazonContextClient();
            var response = client.CancelOntologyInduction(new CancelOntologyInductionRequest
            {
                OntologyInductionId = "oi-9e8d7c6b5a4f4e3d8c2b1a0f9e8d7c6b"
            });

            string arn = response.Arn;
            string id = response.Id;
            OntologyInductionStatus status = response.Status;

            #endregion
        }

        public void ContextCancelTask()
        {
            #region CancelTask-1

            var client = new AmazonContextClient();
            var response = client.CancelTask(new CancelTaskRequest
            {
                AgentContextId = "ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53",
                TaskId = "task-2c7f5e9a1d3b4a68b4e2f0c9d8a7e153"
            });

            string agentContextId = response.AgentContextId;
            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;
            string description = response.Description;
            string id = response.Id;
            TaskInputConfigurationSummary inputConfiguration = response.InputConfiguration;
            TaskStatistics statistics = response.Statistics;
            TaskStatus status = response.Status;
            TaskType type = response.Type;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextCancelTask()
        {
            #region CancelTask-2

            var client = new AmazonContextClient();
            var response = client.CancelTask(new CancelTaskRequest
            {
                AgentContextId = "ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53",
                TaskId = "task-6e2b9f1c4a7d4e38b5c0a9f2d7e1b364"
            });


            #endregion
        }

        public void ContextCreateAgentContext()
        {
            #region CreateAgentContext-1

            var client = new AmazonContextClient();
            var response = client.CreateAgentContext(new CreateAgentContextRequest
            {
                ClientToken = "a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                ConnectionMappings = new List<ConnectionMapping> {
                    new ConnectionMapping {
                        ConnectionId = "conn-7b1e4d9a2c6f4b08a3e5d1c9f2a6b4e7",
                        OntologyMappings = new List<OntologyMapping> {
                            new OntologyMapping { OntologyId = "arn:aws:context:us-east-1::ontology/data" }
                        },
                        PathSegments = new List<PathSegment> {
                            new PathSegment {
                                Id = "sales",
                                Level = "glueDatabase"
                            }
                        }
                    }
                },
                Description = "Sales pipeline and revenue tables for the analytics agents.",
                Name = "sales-analytics",
                Tags = new Dictionary<string, string> {
                    { "team", "sales-analytics" }
                }
            });

            string arn = response.Arn;
            List<ConnectionMapping> connectionMappings = response.ConnectionMappings;
            DateTime? createdAt = response.CreatedAt;
            string description = response.Description;
            EncryptionConfig encryptionConfig = response.EncryptionConfig;
            EntityResolutionConfig entityResolutionConfig = response.EntityResolutionConfig;
            string id = response.Id;
            string name = response.Name;
            AgentContextStatus status = response.Status;
            TraceAnalysisConfig traceAnalysisConfig = response.TraceAnalysisConfig;
            DateTime? updatedAt = response.UpdatedAt;
            WorkforceSignInConfig workforceSignInConfig = response.WorkforceSignInConfig;

            #endregion
        }

        public void ContextCreateChangeSet()
        {
            #region CreateChangeSet-1

            var client = new AmazonContextClient();
            var response = client.CreateChangeSet(new CreateChangeSetRequest
            {
                AgentContextId = "ac-4f2a9c1e7b3d4a6f8e0c2b5d7a9f1e3c",
                ClientToken = "3d5f7a9c-1e2b-4d6f-8a0c-4e6b8d0f2a5c",
                Operations = new List<ChangeSetOperation> {
                    new ChangeSetOperation { Update = new UpdateOperation {
                        Entity = new Entity { NodeId = "https://ontology.context.aws.dev/retrievalInstruction:default" },
                        Properties = new Dictionary<string, AnyValue> {
                            { "nodeType", new AnyValue { StringValue = "AWS::CONTEXT::RETRIEVAL_INSTRUCTION" } },
                            { "retrievalInstructionId", new AnyValue { StringValue = "default" } },
                            { "retrievalInstructionText", new AnyValue { StringValue = "# Rules for every query\n- If two sources disagree, use the most recent one." } }
                        }
                    } }
                }
            });

            AccessControl accessControl = response.AccessControl;
            string id = response.Id;
            ChangeSetStatus status = response.Status;

            #endregion
        }

        public void ContextCreateChangeSet()
        {
            #region CreateChangeSet-2

            var client = new AmazonContextClient();
            var response = client.CreateChangeSet(new CreateChangeSetRequest
            {
                AccessControlConfig = new AccessControlConfig { AccessControlList = new List<AccessControlEntry> {
                    new AccessControlEntry {
                        Access = "ALLOW",
                        PrincipalId = "94a8f4e8-60d1-70a4-b2c3-1f5e9d7c3a20",
                        PrincipalType = "GROUP"
                    }
                } },
                AgentContextId = "ac-4f2a9c1e7b3d4a6f8e0c2b5d7a9f1e3c",
                ClientToken = "6f8b0d2a-4c6e-4a8b-9d1f-5b7d9f1a3c6e",
                Operations = new List<ChangeSetOperation> {
                    new ChangeSetOperation { Put = new PutOperation {
                        Entity = new Entity { EdgeId = new EdgeIdentifier {
                            From = "concept:forecast-margin",
                            To = "concept:gross-margin"
                        } },
                        Properties = new Dictionary<string, AnyValue> {
                            { "edgeType", new AnyValue { StringValue = "AWS::CONTEXT::RELATED_TO" } }
                        }
                    } }
                }
            });

            AccessControl accessControl = response.AccessControl;
            string id = response.Id;
            ChangeSetStatus status = response.Status;

            #endregion
        }

        public void ContextCreateConnection()
        {
            #region CreateConnection-1

            var client = new AmazonContextClient();
            var response = client.CreateConnection(new CreateConnectionRequest
            {
                AccessConfig = new AccessConfig { IamRole = new IamRoleAccess { RoleArn = "arn:aws:iam::111122223333:role/ContextGlueReadRole" } },
                DataSource = new DataSourceReference {
                    Location = new DataSourceLocation { Arn = "arn:aws:glue:us-east-1:111122223333:catalog" },
                    Type = "GLUE_DATA_CATALOG"
                },
                IngestionConfig = new IngestionConfig { RoleArn = "arn:aws:iam::111122223333:role/ContextIngestionRole" },
                Name = "sales-analytics",
                Scope = new DataSourceScope { Selectors = new List<ResourceSelector> {
                    new ResourceSelector { Path = new List<PathSegment> {
                        new PathSegment {
                            Id = "arn:aws:glue:us-east-1:111122223333:catalog",
                            Level = "glueCatalog"
                        },
                        new PathSegment {
                            Id = "sales_db",
                            Level = "glueDatabase"
                        }
                    } }
                } },
                Tags = new Dictionary<string, string> {
                    { "team", "sales-analytics" }
                }
            });

            AccessConfig accessConfig = response.AccessConfig;
            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;
            DataSourceReference dataSource = response.DataSource;
            string id = response.Id;
            IngestionConfig ingestionConfig = response.IngestionConfig;
            string name = response.Name;
            DataSourceScope scope = response.Scope;
            ConnectionStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextCreateCurationPolicy()
        {
            #region CreateCurationPolicy-1

            var client = new AmazonContextClient();
            var response = client.CreateCurationPolicy(new CreateCurationPolicyRequest
            {
                AutoRejectAfterSeconds = 604800,
                Description = "Holds changes that trace analysis generates for review before they are applied.",
                Name = "hold-trace-analysis-changes",
                PolicyDocument = "forbid (\n    principal,\n    action == AWS::Context::Action::\"PublishChangeSet\",\n    resource is AWS::Context::ChangeSet\n)\nwhen { resource has generatedBy && resource.generatedBy == AWS::Context::Activity::\"TRACE_ANALYSIS\" };",
                Tags = new Dictionary<string, string> {
                    { "team", "sales-analytics" }
                }
            });

            string arn = response.Arn;
            long? autoRejectAfterSeconds = response.AutoRejectAfterSeconds;
            DateTime? createdAt = response.CreatedAt;
            string description = response.Description;
            string id = response.Id;
            string name = response.Name;
            string policyDocument = response.PolicyDocument;
            string revisionId = response.RevisionId;
            CurationPolicyStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextCreateCurationPolicyVersion()
        {
            #region CreateCurationPolicyVersion-1

            var client = new AmazonContextClient();
            var response = client.CreateCurationPolicyVersion(new CreateCurationPolicyVersionRequest
            {
                CurationPolicyId = "pol-3e7a9c1b5d2f4a6e8b0c2d4f6a8b1c3e",
                RevisionId = "8f14e45f-ceea-4e7a-9b1d-2c3a4b5c6d7e"
            });

            string arn = response.Arn;
            long? autoRejectAfterSeconds = response.AutoRejectAfterSeconds;
            DateTime? createdAt = response.CreatedAt;
            string description = response.Description;
            string id = response.Id;
            string lastPublishedVersion = response.LastPublishedVersion;
            string name = response.Name;
            string policyDocument = response.PolicyDocument;
            string revisionId = response.RevisionId;
            CurationPolicyStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextCreateOntology()
        {
            #region CreateOntology-1

            var client = new AmazonContextClient();
            var response = client.CreateOntology(new CreateOntologyRequest
            {
                ClientToken = "3f1c9a2e-5b7d-4e8f-9a0b-1c2d3e4f5a6b",
                Description = "Customers and the orders they place.",
                Name = "sales-analytics",
                Source = "@prefix ex: <http://example.com/sales#> .\n@prefix owl: <http://www.w3.org/2002/07/owl#> .\n@prefix rdfs: <http://www.w3.org/2000/01/rdf-schema#> .\n@prefix xsd: <http://www.w3.org/2001/XMLSchema#> .\n\n<http://example.com/sales> a owl:Ontology .\n\nex:Customer a owl:Class ;\n  rdfs:label \"Customer\" ;\n  rdfs:comment \"A person or company that places orders.\" .\n\nex:Order a owl:Class ;\n  rdfs:label \"Order\" ;\n  rdfs:comment \"A purchase that a customer places.\" .\n\nex:customerId a owl:DatatypeProperty ;\n  rdfs:domain ex:Customer ;\n  rdfs:range xsd:string .\n\nex:orderId a owl:DatatypeProperty ;\n  rdfs:domain ex:Order ;\n  rdfs:range xsd:string .\n\nex:placedOrder a owl:ObjectProperty ;\n  rdfs:label \"placed order\" ;\n  rdfs:domain ex:Customer ;\n  rdfs:range ex:Order .\n",
                SourceFormat = "TURTLE",
                Tags = new Dictionary<string, string> {
                    { "team", "analytics" }
                }
            });

            string arn = response.Arn;
            string description = response.Description;
            string id = response.Id;
            string name = response.Name;
            DateTime? updatedAt = response.UpdatedAt;
            string version = response.Version;

            #endregion
        }

        public void ContextDeleteAgentContext()
        {
            #region DeleteAgentContext-1

            var client = new AmazonContextClient();
            var response = client.DeleteAgentContext(new DeleteAgentContextRequest
            {
                AgentContextId = "ac-8d2b6f1e4a9c4e37b5d0a2c8f6e1b394"
            });


            #endregion
        }

        public void ContextDeleteConnection()
        {
            #region DeleteConnection-1

            var client = new AmazonContextClient();
            var response = client.DeleteConnection(new DeleteConnectionRequest
            {
                ConnectionId = "conn-e5f6a7b8c9d04e1f8a2b3c4d5e6f7a8b"
            });


            #endregion
        }

        public void ContextDeleteCurationPolicy()
        {
            #region DeleteCurationPolicy-1

            var client = new AmazonContextClient();
            var response = client.DeleteCurationPolicy(new DeleteCurationPolicyRequest
            {
                CurationPolicyId = "pol-9b2d4f6a8c0e4b1d3f5a7c9e1b3d5f7a"
            });


            #endregion
        }

        public void ContextDeleteCurationPolicy()
        {
            #region DeleteCurationPolicy-2

            var client = new AmazonContextClient();
            var response = client.DeleteCurationPolicy(new DeleteCurationPolicyRequest
            {
                CurationPolicyId = "pol-3e7a9c1b5d2f4a6e8b0c2d4f6a8b1c3e"
            });


            #endregion
        }

        public void ContextDeleteOntology()
        {
            #region DeleteOntology-1

            var client = new AmazonContextClient();
            var response = client.DeleteOntology(new DeleteOntologyRequest
            {
                OntologyId = "ont-7d3e9a1c5b2f4e8a9c0d1e2f3a4b5c6d"
            });


            #endregion
        }

        public void ContextDeleteOntology()
        {
            #region DeleteOntology-2

            var client = new AmazonContextClient();
            var response = client.DeleteOntology(new DeleteOntologyRequest
            {
                OntologyId = "ont-7d3e9a1c5b2f4e8a9c0d1e2f3a4b5c6d"
            });


            #endregion
        }

        public void ContextDeleteOntologyInduction()
        {
            #region DeleteOntologyInduction-1

            var client = new AmazonContextClient();
            var response = client.DeleteOntologyInduction(new DeleteOntologyInductionRequest
            {
                OntologyInductionId = "oi-9e8d7c6b5a4f4e3d8c2b1a0f9e8d7c6b"
            });


            #endregion
        }

        public void ContextDeleteOntologyInduction()
        {
            #region DeleteOntologyInduction-2

            var client = new AmazonContextClient();
            var response = client.DeleteOntologyInduction(new DeleteOntologyInductionRequest
            {
                OntologyInductionId = "oi-4f2a9c7e1b3d4e6f8a0b2c4d6e8f0a1b"
            });


            #endregion
        }

        public void ContextDeleteResourcePolicy()
        {
            #region DeleteResourcePolicy-1

            var client = new AmazonContextClient();
            var response = client.DeleteResourcePolicy(new DeleteResourcePolicyRequest
            {
                ExpectedRevisionId = "9a4f2c6e-1d8b-4b3a-a7e5-0c2d6f8b1e49",
                ResourceArn = "arn:aws:context:us-east-1:111122223333:agent-context/ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53"
            });


            #endregion
        }

        public void ContextDisassociateCurationPolicy()
        {
            #region DisassociateCurationPolicy-1

            var client = new AmazonContextClient();
            var response = client.DisassociateCurationPolicy(new DisassociateCurationPolicyRequest
            {
                AgentContextId = "ac-a1b2c3d4e5f64a7b8c9d0e1f2a3b4c5d",
                CurationPolicyId = "pol-3e7a9c1b5d2f4a6e8b0c2d4f6a8b1c3e"
            });


            #endregion
        }

        public void ContextExecuteSql()
        {
            #region ExecuteSql-1

            var client = new AmazonContextClient();
            var response = client.ExecuteSql(new ExecuteSqlRequest
            {
                AgentContextId = "ac-0123456789abcdef0123456789abcdef",
                ConnectionId = "conn-0123456789abcdef0123456789abcdef",
                Query = new SqlDataQuery { Sql = new SqlQuery {
                    Statement = "SELECT \"sales_region\", SUM(\"order_total\") AS \"total_sales\" FROM \"arn:aws:glue:us-east-1:111122223333:table/sales_analytics/orders\" GROUP BY \"sales_region\" ORDER BY \"total_sales\" DESC LIMIT 3",
                    Tables = new List<SqlTableReference> {
                        new SqlTableReference { GlueTableArn = "arn:aws:glue:us-east-1:111122223333:table/sales_analytics/orders" }
                    }
                } }
            });

            List<SqlColumnMetadata> columnMetadata = response.ColumnMetadata;
            List<SqlRow> rows = response.Rows;

            #endregion
        }

        public void ContextExecuteSql()
        {
            #region ExecuteSql-2

            var client = new AmazonContextClient();
            var response = client.ExecuteSql(new ExecuteSqlRequest
            {
                AgentContextId = "ac-0123456789abcdef0123456789abcdef",
                ConnectionId = "conn-fedcba9876543210fedcba9876543210",
                Query = new SqlDataQuery { Sql = new SqlQuery {
                    Statement = "SELECT \"order_id\" FROM \"arn:aws:glue:us-east-1:111122223333:table/sales_analytics/orders\" LIMIT 10",
                    Tables = new List<SqlTableReference> {
                        new SqlTableReference { GlueTableArn = "arn:aws:glue:us-east-1:111122223333:table/sales_analytics/orders" }
                    }
                } }
            });


            #endregion
        }

        public void ContextGetAgentContext()
        {
            #region GetAgentContext-1

            var client = new AmazonContextClient();
            var response = client.GetAgentContext(new GetAgentContextRequest
            {
                AgentContextId = "ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53"
            });

            string arn = response.Arn;
            List<ConnectionMapping> connectionMappings = response.ConnectionMappings;
            DateTime? createdAt = response.CreatedAt;
            string description = response.Description;
            EncryptionConfig encryptionConfig = response.EncryptionConfig;
            EntityResolutionConfig entityResolutionConfig = response.EntityResolutionConfig;
            string id = response.Id;
            string name = response.Name;
            AgentContextStatus status = response.Status;
            TraceAnalysisConfig traceAnalysisConfig = response.TraceAnalysisConfig;
            DateTime? updatedAt = response.UpdatedAt;
            WorkforceSignInConfig workforceSignInConfig = response.WorkforceSignInConfig;

            #endregion
        }

        public void ContextGetChangeSet()
        {
            #region GetChangeSet-1

            var client = new AmazonContextClient();
            var response = client.GetChangeSet(new GetChangeSetRequest
            {
                AgentContextId = "ac-4f2a9c1e7b3d4a6f8e0c2b5d7a9f1e3c",
                ChangeSetId = "cs-6d8f0b2c4e1a4c7d9f3b5e7a9c1d3f5b"
            });

            AccessControl accessControl = response.AccessControl;
            string agentContextId = response.AgentContextId;
            int? changeSetVersion = response.ChangeSetVersion;
            DateTime? createdAt = response.CreatedAt;
            Activity generatedBy = response.GeneratedBy;
            string id = response.Id;
            ChangeSetStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextGetConnection()
        {
            #region GetConnection-1

            var client = new AmazonContextClient();
            var response = client.GetConnection(new GetConnectionRequest
            {
                ConnectionId = "conn-e5f6a7b8c9d04e1f8a2b3c4d5e6f7a8b"
            });

            AccessConfig accessConfig = response.AccessConfig;
            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;
            DataSourceReference dataSource = response.DataSource;
            string id = response.Id;
            IngestionConfig ingestionConfig = response.IngestionConfig;
            string name = response.Name;
            DataSourceScope scope = response.Scope;
            ConnectionStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextGetCurationPolicy()
        {
            #region GetCurationPolicy-1

            var client = new AmazonContextClient();
            var response = client.GetCurationPolicy(new GetCurationPolicyRequest
            {
                CurationPolicyId = "pol-3e7a9c1b5d2f4a6e8b0c2d4f6a8b1c3e",
                Version = "1"
            });

            string arn = response.Arn;
            long? autoRejectAfterSeconds = response.AutoRejectAfterSeconds;
            DateTime? createdAt = response.CreatedAt;
            string description = response.Description;
            string id = response.Id;
            string lastPublishedVersion = response.LastPublishedVersion;
            string name = response.Name;
            string policyDocument = response.PolicyDocument;
            string revisionId = response.RevisionId;
            CurationPolicyStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextGetCurationProposal()
        {
            #region GetCurationProposal-1

            var client = new AmazonContextClient();
            var response = client.GetCurationProposal(new GetCurationProposalRequest
            {
                AgentContextId = "ac-4f2a9c1e7b3d4a6f8e0c2b5d7a9f1e3c",
                CurationProposalId = "cp-dc0af01d4ca5847e27d63a3e30a0c9c6"
            });

            AccessControl accessControl = response.AccessControl;
            string agentContextId = response.AgentContextId;
            string changeSetId = response.ChangeSetId;
            DateTime? createdAt = response.CreatedAt;
            DateTime? expiresAt = response.ExpiresAt;
            Activity generatedBy = response.GeneratedBy;
            string id = response.Id;
            string revisionId = response.RevisionId;
            CurationProposalStatus status = response.Status;
            string title = response.Title;
            List<TriggeringPolicy> triggeringPolicies = response.TriggeringPolicies;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextGetOntology()
        {
            #region GetOntology-1

            var client = new AmazonContextClient();
            var response = client.GetOntology(new GetOntologyRequest
            {
                OntologyId = "ont-7d3e9a1c5b2f4e8a9c0d1e2f3a4b5c6d",
                SourceFormat = "TURTLE"
            });

            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;
            string derivationVersion = response.DerivationVersion;
            string description = response.Description;
            string id = response.Id;
            string name = response.Name;
            DateTime? publishedAt = response.PublishedAt;
            string source = response.Source;
            OntologySourceFormat sourceFormat = response.SourceFormat;
            OntologyStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;
            string version = response.Version;

            #endregion
        }

        public void ContextGetOntologyInduction()
        {
            #region GetOntologyInduction-1

            var client = new AmazonContextClient();
            var response = client.GetOntologyInduction(new GetOntologyInductionRequest
            {
                OntologyInductionId = "oi-4f2a9c7e1b3d4e6f8a0b2c4d6e8f0a1b"
            });

            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;
            string id = response.Id;
            OntologyInductionInputConfigSummary inputConfig = response.InputConfig;
            string ontologyArn = response.OntologyArn;
            string ontologyDescription = response.OntologyDescription;
            string ontologyId = response.OntologyId;
            string ontologyName = response.OntologyName;
            string prompt = response.Prompt;
            OntologyInductionStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextGetResourcePolicy()
        {
            #region GetResourcePolicy-1

            var client = new AmazonContextClient();
            var response = client.GetResourcePolicy(new GetResourcePolicyRequest
            {
                ResourceArn = "arn:aws:context:us-east-1:111122223333:agent-context/ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53"
            });

            string policy = response.Policy;
            string resourceArn = response.ResourceArn;
            string revisionId = response.RevisionId;

            #endregion
        }

        public void ContextGetResourcePolicy()
        {
            #region GetResourcePolicy-2

            var client = new AmazonContextClient();
            var response = client.GetResourcePolicy(new GetResourcePolicyRequest
            {
                ResourceArn = "arn:aws:context:us-east-1:111122223333:agent-context/ac-8d2b6f1e4a9c4e37b5d0a2c8f6e1b394"
            });


            #endregion
        }

        public void ContextGetTask()
        {
            #region GetTask-1

            var client = new AmazonContextClient();
            var response = client.GetTask(new GetTaskRequest
            {
                AgentContextId = "ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53",
                TaskId = "task-6e2b9f1c4a7d4e38b5c0a9f2d7e1b364"
            });

            string agentContextId = response.AgentContextId;
            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;
            string description = response.Description;
            string id = response.Id;
            TaskInputConfigurationSummary inputConfiguration = response.InputConfiguration;
            List<TaskOutput> outputs = response.Outputs;
            TaskStatistics statistics = response.Statistics;
            TaskStatus status = response.Status;
            TaskType type = response.Type;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextListAgentContexts()
        {
            #region ListAgentContexts-1

            var client = new AmazonContextClient();
            var response = client.ListAgentContexts(new ListAgentContextsRequest
            {
                MaxResults = 10
            });

            List<AgentContextSummary> items = response.Items;

            #endregion
        }

        public void ContextListChangeSetOperations()
        {
            #region ListChangeSetOperations-1

            var client = new AmazonContextClient();
            var response = client.ListChangeSetOperations(new ListChangeSetOperationsRequest
            {
                AgentContextId = "ac-4f2a9c1e7b3d4a6f8e0c2b5d7a9f1e3c",
                ChangeSetId = "cs-6d8f0b2c4e1a4c7d9f3b5e7a9c1d3f5b",
                MaxResults = 25
            });

            List<ChangeSetOperation> items = response.Items;

            #endregion
        }

        public void ContextListChangeSets()
        {
            #region ListChangeSets-1

            var client = new AmazonContextClient();
            var response = client.ListChangeSets(new ListChangeSetsRequest
            {
                AgentContextId = "ac-4f2a9c1e7b3d4a6f8e0c2b5d7a9f1e3c",
                MaxResults = 2,
                Status = "PUBLISHED"
            });

            List<ChangeSetSummary> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void ContextListConnections()
        {
            #region ListConnections-1

            var client = new AmazonContextClient();
            var response = client.ListConnections(new ListConnectionsRequest
            {
                MaxResults = 10
            });

            List<ConnectionSummary> items = response.Items;

            #endregion
        }

        public void ContextListCurationPolicies()
        {
            #region ListCurationPolicies-1

            var client = new AmazonContextClient();
            var response = client.ListCurationPolicies(new ListCurationPoliciesRequest
            {
                MaxResults = 10
            });

            List<CurationPolicySummary> items = response.Items;

            #endregion
        }

        public void ContextListCurationProposals()
        {
            #region ListCurationProposals-1

            var client = new AmazonContextClient();
            var response = client.ListCurationProposals(new ListCurationProposalsRequest
            {
                AgentContextId = "ac-4f2a9c1e7b3d4a6f8e0c2b5d7a9f1e3c",
                MaxResults = 25,
                Status = "PENDING_REVIEW"
            });

            List<CurationProposalSummary> items = response.Items;

            #endregion
        }

        public void ContextListOntologies()
        {
            #region ListOntologies-1

            var client = new AmazonContextClient();
            var response = client.ListOntologies(new ListOntologiesRequest
            {
                MaxResults = 50
            });

            List<OntologySummary> items = response.Items;

            #endregion
        }

        public void ContextListOntologyInductions()
        {
            #region ListOntologyInductions-1

            var client = new AmazonContextClient();
            var response = client.ListOntologyInductions(new ListOntologyInductionsRequest
            {
                MaxResults = 50
            });

            List<OntologyInductionSummary> items = response.Items;

            #endregion
        }

        public void ContextListTagsForResource()
        {
            #region ListTagsForResource-1

            var client = new AmazonContextClient();
            var response = client.ListTagsForResource(new ListTagsForResourceRequest
            {
                ResourceArn = "arn:aws:context:us-east-1:111122223333:agent-context/ac-a1b2c3d4e5f64a7b8c9d0e1f2a3b4c5d"
            });

            Dictionary<string, string> tags = response.Tags;

            #endregion
        }

        public void ContextListTasks()
        {
            #region ListTasks-1

            var client = new AmazonContextClient();
            var response = client.ListTasks(new ListTasksRequest
            {
                AgentContextId = "ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53",
                MaxResults = 10
            });

            List<TaskSummary> items = response.Items;

            #endregion
        }

        public void ContextPutResourcePolicy()
        {
            #region PutResourcePolicy-1

            var client = new AmazonContextClient();
            var response = client.PutResourcePolicy(new PutResourcePolicyRequest
            {
                ExpectedRevisionId = "3c7e1a9f-2b4d-4e6a-8f0c-5d9b1e3a7c2f",
                Policy = "{\"Version\":\"2012-10-17\",\"Statement\":[{\"Sid\":\"AllowAnalyticsAccountRead\",\"Effect\":\"Allow\",\"Principal\":{\"AWS\":\"arn:aws:iam::444455556666:root\"},\"Action\":[\"context:GetAgentContext\",\"context:SearchAgentContext\",\"context:TraverseAgentContext\"],\"Resource\":\"arn:aws:context:us-east-1:111122223333:agent-context/ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53\"}]}",
                ResourceArn = "arn:aws:context:us-east-1:111122223333:agent-context/ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53"
            });

            string resourceArn = response.ResourceArn;
            string revisionId = response.RevisionId;

            #endregion
        }

        public void ContextPutResourcePolicy()
        {
            #region PutResourcePolicy-2

            var client = new AmazonContextClient();
            var response = client.PutResourcePolicy(new PutResourcePolicyRequest
            {
                ExpectedRevisionId = "3c7e1a9f-2b4d-4e6a-8f0c-5d9b1e3a7c2f",
                Policy = "{\"Version\":\"2012-10-17\",\"Statement\":[{\"Sid\":\"AllowAnalyticsAccountRead\",\"Effect\":\"Allow\",\"Principal\":{\"AWS\":\"arn:aws:iam::444455556666:root\"},\"Action\":[\"context:SearchAgentContext\",\"context:TraverseAgentContext\"],\"Resource\":\"arn:aws:context:us-east-1:111122223333:agent-context/ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53\"}]}",
                ResourceArn = "arn:aws:context:us-east-1:111122223333:agent-context/ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53"
            });


            #endregion
        }

        public void ContextPutTrace()
        {
            #region PutTrace-1

            var client = new AmazonContextClient();
            var response = client.PutTrace(new PutTraceRequest
            {
                AccessControlConfig = new AccessControlConfig { AccessControlList = new List<AccessControlEntry> {
                    new AccessControlEntry {
                        Access = "ALLOW",
                        PrincipalId = "*"
                    }
                } },
                AgentContextArns = new List<string> {
                    "arn:aws:context:us-east-1:111122223333:agent-context/ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53"
                },
                ClientToken = "9e4b2d7c-1a5f-4c38-b6e0-2f8d3a7c1b95",
                Format = "BEDROCK_CONVERSE",
                SessionId = "sales-analytics-session-0142",
                TraceDocuments = new List<MemoryStream> {
                    new MemoryStream(eyJyb2xlIjoidXNlciIsImNvbnRlbnQiOlt7InRleHQiOiJXaGF0IHdlcmUgdG90YWwgc2FsZXMgaW4gdGhlIFdlc3QgcmVnaW9uIGxhc3QgcXVhcnRlcj8ifV19),
                    new MemoryStream(eyJyb2xlIjoiYXNzaXN0YW50IiwiY29udGVudCI6W3sidGV4dCI6IlRvdGFsIHNhbGVzIGluIHRoZSBXZXN0IHJlZ2lvbiBmb3IgUTMgMjAyNiB3ZXJlIDQuMiBtaWxsaW9uIFVTRCwgZnJvbSBzYWxlcy5vcmRlcnMgZmlsdGVyZWQgb24gcmVnaW9uX2NvZGUgV0UuIn1dfQ==)
                },
                TraceMetadata = new Dictionary<string, string> {
                    { "agentName", "sales-analytics-agent" },
                    { "agentVersion", "1.4.0" }
                }
            });

            string sessionId = response.SessionId;

            #endregion
        }

        public void ContextRejectCurationProposal()
        {
            #region RejectCurationProposal-1

            var client = new AmazonContextClient();
            var response = client.RejectCurationProposal(new RejectCurationProposalRequest
            {
                AgentContextId = "ac-4f2a9c1e7b3d4a6f8e0c2b5d7a9f1e3c",
                ClientToken = "8a1c3e5b-7d9f-4b2d-a6c8-0e2f4a6b8d1c",
                CurationProposalId = "cp-1331654b3cbad6b265e09a4588a4e32f",
                RevisionId = "c4e6a8b0-2d1f-4a3c-9e5b-7d9f1b3a5c7e"
            });

            AccessControl accessControl = response.AccessControl;
            string agentContextId = response.AgentContextId;
            string changeSetId = response.ChangeSetId;
            DateTime? createdAt = response.CreatedAt;
            Activity generatedBy = response.GeneratedBy;
            string id = response.Id;
            string revisionId = response.RevisionId;
            CurationProposalStatus status = response.Status;
            string title = response.Title;
            List<TriggeringPolicy> triggeringPolicies = response.TriggeringPolicies;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextSearchAgentContext()
        {
            #region SearchAgentContext-1

            var client = new AmazonContextClient();
            var response = client.SearchAgentContext(new SearchAgentContextRequest
            {
                AgentContextId = "ac-0123456789abcdef0123456789abcdef",
                MaxResults = 5,
                Query = "customer orders",
                SearchType = "SEMANTIC"
            });

            List<SearchAgentContextResultEntity> items = response.Items;

            #endregion
        }

        public void ContextStartOntologyInduction()
        {
            #region StartOntologyInduction-1

            var client = new AmazonContextClient();
            var response = client.StartOntologyInduction(new StartOntologyInductionRequest
            {
                ClientToken = "8b0e6d4c-2a1f-4c3e-9d7b-5a6f7e8d9c0b",
                InputConfig = new OntologyInductionInputConfig { Documents = new List<OntologyInductionDocument> {
                    new OntologyInductionDocument {
                        Content = new MemoryStream(IyBMaWJyYXJ5IGNhdGFsb2cKCkVhY2ggYm9vayBoYXMgYW4gSVNCTiwgYSB0aXRsZSwgYW5kIG9uZSBvciBtb3JlIGF1dGhvcnMuIE1lbWJlcnMgYm9ycm93IGNvcGllcyBvZiBib29rcyB0aHJvdWdoIGxvYW5zIHRoYXQgaGF2ZSBhIGR1ZSBkYXRlLgo=),
                        ContentType = "MARKDOWN",
                        Name = "catalog-overview.md"
                    }
                } },
                OntologyDescription = "Books, authors, members, and loans for a lending library.",
                OntologyName = "library-catalog",
                Prompt = "Model books, authors, library members, and loans. Give every type a stable identifier."
            });

            string arn = response.Arn;
            string id = response.Id;
            OntologyInductionStatus status = response.Status;

            #endregion
        }

        public void ContextStartTask()
        {
            #region StartTask-1

            var client = new AmazonContextClient();
            var response = client.StartTask(new StartTaskRequest
            {
                AgentContextId = "ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53",
                ClientToken = "3c8f1a2e-6b4d-4f9a-8e2c-1d7b5a9f0e64",
                Description = "Import the sales data dictionary",
                InputConfiguration = new TaskInputConfiguration { ImportDataDictionary = new ImportDataDictionaryTaskConfiguration { Documents = new List<InputDocument> {
                    new InputDocument {
                        Content = new MemoryStream(Y29sdW1uLHRhYmxlLGRlc2NyaXB0aW9uCm9yZGVyX3RvdGFsLHNhbGVzLm9yZGVycyxPcmRlciBhbW91bnQgaW4gVVNEIGFmdGVyIGRpc2NvdW50cwpyZWdpb25fY29kZSxzYWxlcy5vcmRlcnMsVHdvLWxldHRlciBzYWxlcyByZWdpb24gY29kZQo=),
                        ContentType = "CSV",
                        Name = "sales-columns.csv"
                    }
                } } }
            });

            string agentContextId = response.AgentContextId;
            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;
            string description = response.Description;
            string id = response.Id;
            TaskInputConfigurationSummary inputConfiguration = response.InputConfiguration;
            TaskStatus status = response.Status;
            TaskType type = response.Type;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextStartTask()
        {
            #region StartTask-2

            var client = new AmazonContextClient();
            var response = client.StartTask(new StartTaskRequest
            {
                AccessControlConfig = new AccessControlConfig { AccessControlList = new List<AccessControlEntry> {
                    new AccessControlEntry {
                        Access = "ALLOW",
                        PrincipalId = "*"
                    }
                } },
                AgentContextId = "ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53",
                InputConfiguration = new TaskInputConfiguration { ImportOntology = new ImportOntologyTaskConfiguration { Ontologies = new List<OntologyReference> {
                    new OntologyReference {
                        OntologyId = "ont-5b8e1f4a9c2d4e7fb3a6c0d9e8f1a274",
                        OntologyVersion = "1.2.0"
                    }
                } } }
            });

            string agentContextId = response.AgentContextId;
            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;
            string id = response.Id;
            TaskInputConfigurationSummary inputConfiguration = response.InputConfiguration;
            TaskStatus status = response.Status;
            TaskType type = response.Type;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextTagResource()
        {
            #region TagResource-1

            var client = new AmazonContextClient();
            var response = client.TagResource(new TagResourceRequest
            {
                ResourceArn = "arn:aws:context:us-east-1:111122223333:agent-context/ac-a1b2c3d4e5f64a7b8c9d0e1f2a3b4c5d",
                Tags = new Dictionary<string, string> {
                    { "environment", "production" },
                    { "team", "sales-analytics" }
                }
            });


            #endregion
        }

        public void ContextTraverseAgentContext()
        {
            #region TraverseAgentContext-1

            var client = new AmazonContextClient();
            var response = client.TraverseAgentContext(new TraverseAgentContextRequest
            {
                AgentContextId = "ac-0123456789abcdef0123456789abcdef",
                MaxResults = 2,
                NodeId = "glueTable:arn%3Aaws%3Aglue%3Aus-east-1%3A111122223333%3Atable%2Fsales_analytics%2Forders",
                TraversalStrategy = new TraversalStrategy {
                    Direction = "OUTGOING",
                    EdgeTypes = new List<string> {
                        "AWS::CONTEXT::HAS_COLUMN"
                    },
                    MaxDepth = 1
                }
            });

            List<NeighborNode> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void ContextUntagResource()
        {
            #region UntagResource-1

            var client = new AmazonContextClient();
            var response = client.UntagResource(new UntagResourceRequest
            {
                ResourceArn = "arn:aws:context:us-east-1:111122223333:connection/conn-e5f6a7b8c9d04e1f8a2b3c4d5e6f7a8b",
                TagKeys = new List<string> {
                    "team"
                }
            });


            #endregion
        }

        public void ContextUpdateAgentContext()
        {
            #region UpdateAgentContext-1

            var client = new AmazonContextClient();
            var response = client.UpdateAgentContext(new UpdateAgentContextRequest
            {
                AgentContextId = "ac-3f9c2e7a1b8d4c56a0e4f7b29d1c8e53",
                Description = "Sales pipeline, revenue, and forecast tables for the analytics agents.",
                TraceAnalysisConfig = new TraceAnalysisConfig {
                    Status = "ENABLED",
                    TraceAnalysisRole = "arn:aws:iam::111122223333:role/ContextTraceAnalysisRole"
                }
            });

            string arn = response.Arn;
            List<ConnectionMapping> connectionMappings = response.ConnectionMappings;
            DateTime? createdAt = response.CreatedAt;
            string description = response.Description;
            EncryptionConfig encryptionConfig = response.EncryptionConfig;
            EntityResolutionConfig entityResolutionConfig = response.EntityResolutionConfig;
            string id = response.Id;
            string name = response.Name;
            AgentContextStatus status = response.Status;
            TraceAnalysisConfig traceAnalysisConfig = response.TraceAnalysisConfig;
            DateTime? updatedAt = response.UpdatedAt;
            WorkforceSignInConfig workforceSignInConfig = response.WorkforceSignInConfig;

            #endregion
        }

        public void ContextUpdateChangeSet()
        {
            #region UpdateChangeSet-1

            var client = new AmazonContextClient();
            var response = client.UpdateChangeSet(new UpdateChangeSetRequest
            {
                AgentContextId = "ac-4f2a9c1e7b3d4a6f8e0c2b5d7a9f1e3c",
                ChangeSetId = "cs-6d8f0b2c4e1a4c7d9f3b5e7a9c1d3f5b",
                ChangeSetVersion = 1,
                ClientToken = "2c4e6a8b-0d1f-4c3e-a5b7-9d1f3b5d7f0a",
                OperationsToRemove = new List<ChangeSetOperation> {
                    new ChangeSetOperation { Put = new PutOperation {
                        Entity = new Entity { EdgeId = new EdgeIdentifier {
                            From = "glueColumn:glueTable%3Aarn%253Aaws%253Aglue%253Aus-east-1%253A111122223333%253Atable%252Fsales_db%252Forders:region_code",
                            To = "iri:https://example.com/ontology/sales%23salesRegion"
                        } },
                        Properties = new Dictionary<string, AnyValue> {
                            { "edgeType", new AnyValue { StringValue = "MAPPED_TO" } }
                        }
                    } }
                }
            });

            AccessControl accessControl = response.AccessControl;
            string agentContextId = response.AgentContextId;
            int? changeSetVersion = response.ChangeSetVersion;
            DateTime? createdAt = response.CreatedAt;
            Activity generatedBy = response.GeneratedBy;
            string id = response.Id;
            ChangeSetStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextUpdateChangeSet()
        {
            #region UpdateChangeSet-2

            var client = new AmazonContextClient();
            var response = client.UpdateChangeSet(new UpdateChangeSetRequest
            {
                AgentContextId = "ac-4f2a9c1e7b3d4a6f8e0c2b5d7a9f1e3c",
                ChangeSetId = "cs-6d8f0b2c4e1a4c7d9f3b5e7a9c1d3f5b",
                ChangeSetVersion = 1,
                OperationsToRemove = new List<ChangeSetOperation> {
                    new ChangeSetOperation { Put = new PutOperation {
                        Entity = new Entity { EdgeId = new EdgeIdentifier {
                            From = "glueColumn:glueTable%3Aarn%253Aaws%253Aglue%253Aus-east-1%253A111122223333%253Atable%252Fsales_db%252Forders:order_total",
                            To = "iri:https://example.com/ontology/sales%23orderTotal"
                        } },
                        Properties = new Dictionary<string, AnyValue> {
                            { "edgeType", new AnyValue { StringValue = "MAPPED_TO" } }
                        }
                    } }
                }
            });


            #endregion
        }

        public void ContextUpdateConnection()
        {
            #region UpdateConnection-1

            var client = new AmazonContextClient();
            var response = client.UpdateConnection(new UpdateConnectionRequest
            {
                ConnectionId = "conn-e5f6a7b8c9d04e1f8a2b3c4d5e6f7a8b",
                IngestionConfig = new IngestionConfig { RoleArn = "arn:aws:iam::111122223333:role/ContextIngestionRole" },
                Scope = new DataSourceScope { Selectors = new List<ResourceSelector> {
                    new ResourceSelector { Path = new List<PathSegment> {
                        new PathSegment {
                            Id = "arn:aws:glue:us-east-1:111122223333:catalog",
                            Level = "glueCatalog"
                        },
                        new PathSegment {
                            Id = "sales_db",
                            Level = "glueDatabase"
                        }
                    } },
                    new ResourceSelector { Path = new List<PathSegment> {
                        new PathSegment {
                            Id = "arn:aws:glue:us-east-1:111122223333:catalog",
                            Level = "glueCatalog"
                        },
                        new PathSegment {
                            Id = "marketing_db",
                            Level = "glueDatabase"
                        }
                    } }
                } }
            });

            AccessConfig accessConfig = response.AccessConfig;
            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;
            DataSourceReference dataSource = response.DataSource;
            string id = response.Id;
            IngestionConfig ingestionConfig = response.IngestionConfig;
            string name = response.Name;
            DataSourceScope scope = response.Scope;
            ConnectionStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextUpdateCurationPolicy()
        {
            #region UpdateCurationPolicy-1

            var client = new AmazonContextClient();
            var response = client.UpdateCurationPolicy(new UpdateCurationPolicyRequest
            {
                AutoRejectAfterSeconds = 1209600,
                CurationPolicyId = "pol-3e7a9c1b5d2f4a6e8b0c2d4f6a8b1c3e",
                PolicyDocument = "forbid (\n    principal,\n    action == AWS::Context::Action::\"PublishChangeSet\",\n    resource is AWS::Context::ChangeSet\n)\nwhen { resource has generatedBy && (resource.generatedBy == AWS::Context::Activity::\"TRACE_ANALYSIS\" || resource.generatedBy == AWS::Context::Activity::\"ONTOLOGY_GROUNDING\") };",
                RevisionId = "e3a5c7b9-1d4f-4b6a-8c2e-9f0b1d3a5c7e"
            });

            string arn = response.Arn;
            long? autoRejectAfterSeconds = response.AutoRejectAfterSeconds;
            DateTime? createdAt = response.CreatedAt;
            string description = response.Description;
            string id = response.Id;
            string lastPublishedVersion = response.LastPublishedVersion;
            string name = response.Name;
            string policyDocument = response.PolicyDocument;
            string revisionId = response.RevisionId;
            CurationPolicyStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void ContextUpdateCurationPolicy()
        {
            #region UpdateCurationPolicy-2

            var client = new AmazonContextClient();
            var response = client.UpdateCurationPolicy(new UpdateCurationPolicyRequest
            {
                CurationPolicyId = "pol-3e7a9c1b5d2f4a6e8b0c2d4f6a8b1c3e",
                Description = "Holds trace analysis and ontology grounding changes for review.",
                RevisionId = "8f14e45f-ceea-4e7a-9b1d-2c3a4b5c6d7e"
            });


            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
