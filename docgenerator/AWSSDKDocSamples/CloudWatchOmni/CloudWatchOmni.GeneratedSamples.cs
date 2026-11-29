using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.CloudWatchOmni;
using Amazon.CloudWatchOmni.Model;

namespace AWSSDKDocSamples.Amazon.CloudWatchOmni.Generated
{
    class CloudWatchOmniSamples : ISample
    {
        public void CloudWatchOmniBatchGetOmniSloReport()
        {
            #region BatchGetOmniSloReport-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.BatchGetOmniSloReport(new BatchGetOmniSloReportRequest
            {
                BurnRate = new SloReportBurnRateInput { WindowMinutes = 60 },
                SloIds = new List<string> {
                    "9f8e7d6c5b4a49382716051a2b3c4d5e",
                    "5e4d3c2b1a0f49e8d7c6b5a4f3e2d1c0",
                    "0123456789abcdef0123456789abcdef"
                },
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            List<SloReportError> errors = response.Errors;
            List<SloReport> reports = response.Reports;

            #endregion
        }

        public void CloudWatchOmniCompleteExperimentRun()
        {
            #region CompleteExperimentRun-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CompleteExperimentRun(new CompleteExperimentRunRequest
            {
                ExperimentId = "exp-01JD8K3M5N7P9Q2R4S6T8V0W1X",
                RunId = "ci-build-4821"
            });

            ExperimentRunDetails run = response.Run;

            #endregion
        }

        public void CloudWatchOmniCreateAccessGrant()
        {
            #region CreateAccessGrant-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateAccessGrant(new CreateAccessGrantRequest
            {
                ClientToken = "3f2a9c1e-7b04-4d8a-9e15-6c2b8d0f4a73",
                DomainId = "d-1a2b3c4d5e",
                Name = "analyst-read-access",
                Permission = "CUSTOM",
                Principal = new AccessGrantPrincipal {
                    PrincipalId = "94b6c7d8-1a2b-4c3d-9e4f-5a6b7c8d9e0f",
                    PrincipalType = "IDC_USER"
                },
                ScopedActions = new List<ScopedActions> {
                    new ScopedActions {
                        Actions = new List<string> {
                            "cloudwatch:GetOmniDashboard",
                            "cloudwatch:UpdateOmniDashboard"
                        },
                        Resources = new List<ResourceScope> {
                            new ResourceScope {
                                ResourceArns = new List<string> {
                                    "arn:aws:cloudwatch:us-east-1:123456789012:omni-dashboard/c3d4e5f6-7a8b-4c9d-8e0f-1a2b3c4d5e6f"
                                },
                                ResourceType = "OmniDashboard"
                            }
                        }
                    }
                },
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d",
                Tags = new Dictionary<string, string> {
                    { "Team", "observability" }
                }
            });

            AccessGrant accessGrant = response.AccessGrant;

            #endregion
        }

        public void CloudWatchOmniCreateAccessProfile()
        {
            #region CreateAccessProfile-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateAccessProfile(new CreateAccessProfileRequest
            {
                ClientToken = "3f2a9c1e-7b04-4d8a-9e15-6c2b8d0f4a73",
                Description = "Read-only access for analysts.",
                Name = "Analyst read-only profile",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d",
                Tags = new Dictionary<string, string> {
                    { "Team", "observability" }
                }
            });

            AccessProfile accessProfile = response.AccessProfile;

            #endregion
        }

        public void CloudWatchOmniCreateAlert()
        {
            #region CreateAlert-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateAlert(new CreateAlertRequest
            {
                ClientToken = "3f2a9c1e-7b04-4d8a-9e15-6c2b8d0f4a73",
                Description = "Alerts when a service logs more errors than its accepted rate.",
                Name = "service-error-count-elevated",
                NotificationRules = new List<NotificationRule> {
                    new NotificationRule {
                        Target = new NotificationTarget {
                            Arn = "arn:aws:cloudwatch:us-east-1:123456789012:integration/a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d",
                            Metadata = new Dictionary<string, string> {
                                { "channel", "oncall-alerts" }
                            },
                            Type = "slack"
                        },
                        Trigger = new NotificationTrigger { StateValues = new List<string> {
                            "CRITICAL"
                        } }
                    }
                },
                NotificationsEnabled = true,
                ProfileId = "analyst-readonly",
                Rule = new Rule { TelemetryRule = new TelemetryRule {
                    Condition = new AlertCondition {
                        Comparator = "GT",
                        CriticalThreshold = 200,
                        ThresholdField = "error_count",
                        ThresholdMode = "FIELD_VALUE",
                        WarningThreshold = 50
                    },
                    Evaluation = new AlertEvaluation {
                        IntervalSeconds = 300,
                        PendingDurationSeconds = 600,
                        RecoveryDurationSeconds = 300
                    },
                    NoData = new NoData { TreatAs = "NODATA" },
                    Query = new AlertRuleQuery {
                        Expression = "SELECT resource['attributes']['service.name'] AS service, COUNT(*) AS error_count FROM \"logs.default\" WHERE severityText = 'ERROR' GROUP BY service",
                        Language = "SQL"
                    }
                } },
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d",
                Tags = new Dictionary<string, string> {
                    { "Team", "observability" }
                }
            });

            Alert alert = response.Alert;

            #endregion
        }

        public void CloudWatchOmniCreateAlert()
        {
            #region CreateAlert-2

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateAlert(new CreateAlertRequest
            {
                Description = "Counts checkout responses that returned a server error.",
                Name = "service-checkout-5xx-responses",
                NotificationsEnabled = false,
                ProfileId = "analyst-readonly",
                Rule = new Rule { TelemetryRule = new TelemetryRule {
                    Condition = new AlertCondition {
                        Comparator = "GT",
                        CriticalThreshold = 50,
                        ThresholdMode = "COUNT_OF_RESULTS",
                        WarningThreshold = 10
                    },
                    Evaluation = new AlertEvaluation {
                        IntervalSeconds = 60,
                        PendingDurationSeconds = 120
                    },
                    NoData = new NoData { TreatAs = "OK" },
                    Query = new AlertRuleQuery {
                        Expression = "SELECT * FROM \"logs.default\" WHERE resource['attributes']['service.name'] = 'checkout' AND attributes['http.response.status_code'] >= 500",
                        Language = "SQL"
                    }
                } },
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            Alert alert = response.Alert;

            #endregion
        }

        public void CloudWatchOmniCreateAlert()
        {
            #region CreateAlert-3

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateAlert(new CreateAlertRequest
            {
                Description = "Alerts on the checkout server error rate over a five-minute window.",
                Name = "checkout-error-rate-promql",
                NotificationRules = new List<NotificationRule> {
                    new NotificationRule {
                        Target = new NotificationTarget {
                            Arn = "arn:aws:sns:us-east-1:123456789012:checkout-oncall",
                            Type = "sns"
                        },
                        Trigger = new NotificationTrigger { StateValues = new List<string> {
                            "WARNING",
                            "CRITICAL"
                        } }
                    }
                },
                ProfileId = "analyst-readonly",
                Rule = new Rule { TelemetryRule = new TelemetryRule {
                    Condition = new AlertCondition {
                        Comparator = "GT",
                        CriticalThreshold = 0.1,
                        ThresholdField = "value",
                        ThresholdMode = "FIELD_VALUE",
                        WarningThreshold = 0.05
                    },
                    Evaluation = new AlertEvaluation {
                        IntervalSeconds = 300,
                        PendingDurationSeconds = 300
                    },
                    NoData = new NoData { TreatAs = "NODATA" },
                    Query = new AlertRuleQuery {
                        Expression = "sum by (service_name) (rate(http_server_errors_total{service_name=\"checkout\"}[5m]))",
                        Language = "PROMQL"
                    }
                } },
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            Alert alert = response.Alert;

            #endregion
        }

        public void CloudWatchOmniCreateDomain()
        {
            #region CreateDomain-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateDomain(new CreateDomainRequest
            {
                ClientToken = "3f2a9c1e-7b04-4d8a-9e15-6c2b8d0f4a73",
                IdentityProviderConfiguration = new IdentityProviderConfiguration { IdentityCenterConfiguration = new IdentityCenterConfiguration { IdentityCenterInstanceArn = "arn:aws:sso:::instance/ssoins-1234567890abcdef" } },
                IdentityProviders = new List<string> {
                    "IDC"
                },
                Name = "prod-observability",
                Tags = new Dictionary<string, string> {
                    { "Team", "observability" }
                }
            });

            Domain domain = response.Domain;

            #endregion
        }

        public void CloudWatchOmniCreateDomainAccessGrantForOrganization()
        {
            #region CreateDomainAccessGrantForOrganization-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateDomainAccessGrantForOrganization(new CreateDomainAccessGrantForOrganizationRequest
            {
                ClientToken = "3f2a9c1e-7b04-4d8a-9e15-6c2b8d0f4a73",
                DomainId = "d-1a2b3c4d5e",
                Name = "org-domain-admin",
                Permission = "ADMIN",
                Principal = new OrganizationAccessGrantPrincipal {
                    PrincipalId = "94b6c7d8-1a2b-4c3d-9e4f-5a6b7c8d9e0f",
                    PrincipalType = "IDC_USER"
                },
                Tags = new Dictionary<string, string> {
                    { "Team", "observability" }
                }
            });

            OrganizationAccessGrant accessGrant = response.AccessGrant;

            #endregion
        }

        public void CloudWatchOmniCreateDomainForOrganization()
        {
            #region CreateDomainForOrganization-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateDomainForOrganization(new CreateDomainForOrganizationRequest
            {
                ClientToken = "3f2a9c1e-7b04-4d8a-9e15-6c2b8d0f4a73",
                DomainAccessRoleArn = "arn:aws:iam::123456789012:role/CloudWatchOrganizationDomainAccessRole",
                IdentityProviderConfiguration = new IdentityProviderConfiguration { IdentityCenterConfiguration = new IdentityCenterConfiguration { IdentityCenterInstanceArn = "arn:aws:sso:::instance/ssoins-1234567890abcdef" } },
                IdentityProviders = new List<string> {
                    "IDC"
                },
                Name = "prod-observability-org",
                Tags = new Dictionary<string, string> {
                    { "Team", "observability" }
                }
            });

            OrganizationDomain organizationDomain = response.OrganizationDomain;

            #endregion
        }

        public void CloudWatchOmniCreateExperiment()
        {
            #region CreateExperiment-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateExperiment(new CreateExperimentRequest
            {
                ClientToken = "3f1b2c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d",
                Description = "Checks booking accuracy before each release.",
                ExperimentConfig = new ExperimentConfig { Dataset = new DatasetExperimentConfig {
                    ExecutionRoleArn = "arn:aws:iam::123456789012:role/ExperimentExecutionRole",
                    ResultsLogGroup = "/experiments/travel-agent/results"
                } },
                ExperimentType = "DATASET",
                Name = "Travel agent regression suite",
                Tags = new Dictionary<string, string> {
                    { "team", "travel" }
                },
                Target = new ExperimentTarget {
                    Definition = new TargetDefinition { AgentCoreRuntime = new AgentCoreRuntimeDefinition { RuntimeArn = "arn:aws:bedrock-agentcore:us-east-1:123456789012:runtime/travel_agent-a1B2c3D4e5" } },
                    Environment = "staging",
                    Name = "Travel agent",
                    ServiceName = "travel-agent"
                }
            });

            ExperimentDetails experiment = response.Experiment;

            #endregion
        }

        public void CloudWatchOmniCreateIntegration()
        {
            #region CreateIntegration-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateIntegration(new CreateIntegrationRequest
            {
                ClientToken = "b3f8c7d6-5b4a-4c3d-9e2f-1a0b2c3d4e5f",
                IntegrationType = "AWS_INTEGRATION",
                Name = "my-aws-integration",
                RoleArn = "arn:aws:iam::123456789012:role/service-role/CloudWatchIntegrationRole"
            });

            Integration integration = response.Integration;

            #endregion
        }

        public void CloudWatchOmniCreateLookup()
        {
            #region CreateLookup-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateLookup(new CreateLookupRequest
            {
                Body = "service,team\ncheckout,payments\nsearch,discovery\n",
                ClientToken = "3f2a9c1e-7b04-4d8a-9e15-6c2b8d0f4a73",
                Description = "Owning team per service",
                Name = "service_owners",
                Tags = new Dictionary<string, string> {
                    { "Team", "observability" }
                }
            });

            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;

            #endregion
        }

        public void CloudWatchOmniCreateOmniDashboard()
        {
            #region CreateOmniDashboard-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateOmniDashboard(new CreateOmniDashboardRequest
            {
                Body = "{\"panels\":[{\"type\":\"markdown\",\"title\":\"Overview\",\"layout\":{\"x\":0,\"y\":0,\"w\":60,\"h\":120},\"config\":{\"content\":\"Service health for OrderProcessor.\"}},{\"type\":\"explore\",\"title\":\"Lambda errors\",\"layout\":{\"x\":0,\"y\":120,\"w\":60,\"h\":400},\"config\":{\"queries\":[{\"queryId\":\"A\",\"queryLanguage\":\"promql\",\"queryString\":\"sum(rate(aws_lambda_errors_sum{function_name=\\\"OrderProcessor\\\"}[5m]))\"}],\"visualization\":\"line\"}}]}",
                ClientToken = "3f2a9c1e-7b04-4d8a-9e15-6c2b8d0f4a73",
                Description = "Overview of service health metrics.",
                Name = "service-health-overview",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d",
                Tags = new Dictionary<string, string> {
                    { "Team", "observability" }
                }
            });

            OmniDashboard omniDashboard = response.OmniDashboard;

            #endregion
        }

        public void CloudWatchOmniCreateOmniSlo()
        {
            #region CreateOmniSlo-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateOmniSlo(new CreateOmniSloRequest
            {
                ClientToken = "3f1c9a2e-7b4d-4e8a-9c6f-1d2e3f4a5b6c",
                Description = "99.9 percent of checkout API requests succeed over a rolling 30 days.",
                Name = "checkout-api-availability",
                Objective = new SloObjective {
                    Target = 99.9,
                    TimeWindow = new SloTimeWindow { Rolling = new SloRollingWindow { Days = 30 } },
                    WarningBudgetConsumedRatio = 0.75
                },
                ServiceAttributes = new SloServiceAttributes {
                    CloudAccountId = "123456789012",
                    CloudProvider = "aws",
                    CloudRegion = "us-east-1",
                    DeploymentEnvironmentName = "prod",
                    ServiceName = "checkout-api",
                    ServiceNamespace = "retail"
                },
                Sli = new Sli { Events = new SliEvents {
                    Good = new AlertRuleQuery {
                        Expression = "sum(increase({\"http.server.request.duration_count\", \"service.name\"=\"checkout-api\", \"http.response.status_code\"!~\"5..\"}[$__interval]))",
                        Language = "PROMQL"
                    },
                    Total = new AlertRuleQuery {
                        Expression = "sum(increase({\"http.server.request.duration_count\", \"service.name\"=\"checkout-api\"}[$__interval]))",
                        Language = "PROMQL"
                    }
                } },
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d",
                Tags = new Dictionary<string, string> {
                    { "team", "payments" }
                }
            });

            OmniSlo slo = response.Slo;

            #endregion
        }

        public void CloudWatchOmniCreateOmniSlo()
        {
            #region CreateOmniSlo-2

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateOmniSlo(new CreateOmniSloRequest
            {
                Name = "checkout-api-latency-p99",
                Objective = new SloObjective {
                    Target = 99.9,
                    TimeWindow = new SloTimeWindow { Calendar = new SloCalendarWindow {
                        TimeZone = "America/New_York",
                        Unit = "WEEK",
                        WeekStartDay = "MONDAY"
                    } }
                },
                ServiceAttributes = new SloServiceAttributes {
                    DeploymentEnvironmentName = "prod",
                    ServiceName = "checkout-api"
                },
                Sli = new Sli { Periods = new SliPeriods {
                    Good = new SliPeriodCondition {
                        Comparator = "LTE",
                        Threshold = 0.3
                    },
                    PeriodMinutes = 1,
                    Query = new AlertRuleQuery {
                        Expression = "histogram_quantile(0.99, sum by (le) (rate({\"http.server.request.duration_bucket\", \"service.name\"=\"checkout-api\"}[$__interval])))",
                        Language = "PROMQL"
                    }
                } },
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            OmniSlo slo = response.Slo;

            #endregion
        }

        public void CloudWatchOmniCreateOneTimeDeepLinkCode()
        {
            #region CreateOneTimeDeepLinkCode-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateOneTimeDeepLinkCode(new CreateOneTimeDeepLinkCodeRequest
            {
                DomainId = "d-1a2b3c4d5e",
                RedirectUrl = "https://d-1a2b3c4d5e.cloudwatch-omni.global.app.aws/auth/callback",
                TtlSeconds = 300
            });

            string code = response.Code;
            string deepLinkUrl = response.DeepLinkUrl;
            DateTime? expiresAt = response.ExpiresAt;

            #endregion
        }

        public void CloudWatchOmniCreateProvisioningRolesForOrganization()
        {
            #region CreateProvisioningRolesForOrganization-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateProvisioningRolesForOrganization(new CreateProvisioningRolesForOrganizationRequest
            {
                AgentCoreEvaluationRoleConfiguration = new AgentCoreEvaluationRoleConfiguration {  },
                DomainId = "d-1a2b3c4d5e",
                SpaceDataAccessRoleConfiguration = new SpaceDataAccessRoleConfiguration { IncludePolicies = new List<string> {
                    "MODEL_INFERENCE",
                    "DEVOPS_AGENT",
                    "AWS_INTEGRATION"
                } },
                TargetAccountId = "123456789012"
            });

            AgentCoreEvaluationRole agentCoreEvaluationRole = response.AgentCoreEvaluationRole;
            DatasetIntegrationRole datasetIntegrationRole = response.DatasetIntegrationRole;
            ProvisioningRole provisioningRole = response.ProvisioningRole;
            SpaceDataAccessRole spaceDataAccessRole = response.SpaceDataAccessRole;

            #endregion
        }

        public void CloudWatchOmniCreateSpace()
        {
            #region CreateSpace-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateSpace(new CreateSpaceRequest
            {
                AgentCoreEvaluationRoleArn = "arn:aws:iam::123456789012:role/CloudWatchAgentCoreEvaluationRole",
                ClientToken = "3f2a9c1e-7b04-4d8a-9e15-6c2b8d0f4a73",
                DataAccessRoleArn = "arn:aws:iam::123456789012:role/CloudWatchSpaceDataAccessRole",
                DomainId = "d-1a2b3c4d5e",
                EncryptionConfiguration = new EncryptionConfiguration {
                    EncryptionStrategy = "CUSTOMER_MANAGED",
                    KmsKeyArn = "arn:aws:kms:us-east-1:123456789012:key/1a2b3c4d-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
                },
                Name = "prod-observability",
                Tags = new Dictionary<string, string> {
                    { "Team", "observability" }
                }
            });

            Space space = response.Space;

            #endregion
        }

        public void CloudWatchOmniCreateView()
        {
            #region CreateView-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.CreateView(new CreateViewRequest
            {
                ClientToken = "3f2a9c1e-7b04-4d8a-9e15-6c2b8d0f4a73",
                Definition = "SELECT resource['attributes']['service.name'] AS service, COUNT(*) AS error_count FROM \"logs.default\" WHERE severityText = 'ERROR' GROUP BY service",
                Description = "Error counts by service",
                Name = "view.service_errors",
                Tags = new Dictionary<string, string> {
                    { "Team", "observability" }
                }
            });

            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;
            string definition = response.Definition;
            string description = response.Description;
            string name = response.Name;
            ViewType type = response.Type;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void CloudWatchOmniDeleteAccessGrant()
        {
            #region DeleteAccessGrant-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteAccessGrant(new DeleteAccessGrantRequest
            {
                GrantId = "7f3e9d21-4c8b-4f6a-b1d2-3e4f5a6b7c8d"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteAccessProfile()
        {
            #region DeleteAccessProfile-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteAccessProfile(new DeleteAccessProfileRequest
            {
                ProfileId = "analyst-readonly",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteAlert()
        {
            #region DeleteAlert-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteAlert(new DeleteAlertRequest
            {
                AlertId = "c3d4e5f67a8b4c9d8e0f1a2b3c4d5e6f",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteDomain()
        {
            #region DeleteDomain-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteDomain(new DeleteDomainRequest
            {
                DomainId = "d-1a2b3c4d5e"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteDomainAccessGrantForOrganization()
        {
            #region DeleteDomainAccessGrantForOrganization-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteDomainAccessGrantForOrganization(new DeleteDomainAccessGrantForOrganizationRequest
            {
                GrantId = "7f3e9d21-4c8b-4f6a-b1d2-3e4f5a6b7c8d"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteDomainForOrganization()
        {
            #region DeleteDomainForOrganization-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteDomainForOrganization(new DeleteDomainForOrganizationRequest
            {
                DomainId = "d-9z8y7x6w5v"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteExperiment()
        {
            #region DeleteExperiment-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteExperiment(new DeleteExperimentRequest
            {
                ExperimentId = "exp-01JC8Z5V7Q3M9K2T4R6W8Y0ABC"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteExperimentRun()
        {
            #region DeleteExperimentRun-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteExperimentRun(new DeleteExperimentRunRequest
            {
                ExperimentId = "exp-01JD8K3M5N7P9Q2R4S6T8V0W1X",
                RunId = "ci-build-4821"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteIntegration()
        {
            #region DeleteIntegration-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteIntegration(new DeleteIntegrationRequest
            {
                Identifier = new IntegrationIdentifier { IntegrationId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d" }
            });


            #endregion
        }

        public void CloudWatchOmniDeleteLookup()
        {
            #region DeleteLookup-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteLookup(new DeleteLookupRequest
            {
                Identifier = "3k7f2m9qx4pd8w1n6v0b5j2tz"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteOmniDashboard()
        {
            #region DeleteOmniDashboard-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteOmniDashboard(new DeleteOmniDashboardRequest
            {
                DashboardId = "c3d4e5f6-7a8b-4c9d-8e0f-1a2b3c4d5e6f",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteOmniSlo()
        {
            #region DeleteOmniSlo-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteOmniSlo(new DeleteOmniSloRequest
            {
                SloId = "9f8e7d6c5b4a49382716051a2b3c4d5e",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteOmniSlo()
        {
            #region DeleteOmniSlo-2

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteOmniSlo(new DeleteOmniSloRequest
            {
                Force = true,
                SloId = "7a6b5c4d3e2f41a0b9c8d7e6f5a4b3c2",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteSpace()
        {
            #region DeleteSpace-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteSpace(new DeleteSpaceRequest
            {
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });


            #endregion
        }

        public void CloudWatchOmniDeleteView()
        {
            #region DeleteView-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.DeleteView(new DeleteViewRequest
            {
                Name = "view.service_errors"
            });


            #endregion
        }

        public void CloudWatchOmniGetAccessGrant()
        {
            #region GetAccessGrant-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetAccessGrant(new GetAccessGrantRequest
            {
                GrantId = "7f3e9d21-4c8b-4f6a-b1d2-3e4f5a6b7c8d"
            });

            AccessGrant accessGrant = response.AccessGrant;

            #endregion
        }

        public void CloudWatchOmniGetAccessProfile()
        {
            #region GetAccessProfile-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetAccessProfile(new GetAccessProfileRequest
            {
                ProfileId = "analyst-readonly",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            AccessProfile accessProfile = response.AccessProfile;

            #endregion
        }

        public void CloudWatchOmniGetAlert()
        {
            #region GetAlert-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetAlert(new GetAlertRequest
            {
                AlertId = "c3d4e5f67a8b4c9d8e0f1a2b3c4d5e6f",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            Alert alert = response.Alert;

            #endregion
        }

        public void CloudWatchOmniGetContextGraph()
        {
            #region GetContextGraph-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetContextGraph(new GetContextGraphRequest
            {
                Depth = 1,
                EndTime = new DateTime(2026, 9, 16, 1, 0, 0, DateTimeKind.Utc),
                IncludeMetadata = false,
                MaxResults = 100,
                NodeFilters = new NodeFilters {
                    Namespace = new List<string> {
                        "ecommerce"
                    },
                    NodeType = "SERVICE"
                },
                StartTime = new DateTime(2026, 9, 16, 0, 0, 0, DateTimeKind.Utc)
            });

            string nextToken = response.NextToken;
            List<Node> nodes = response.Nodes;

            #endregion
        }

        public void CloudWatchOmniGetContextGraph()
        {
            #region GetContextGraph-2

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetContextGraph(new GetContextGraphRequest
            {
                Depth = 0,
                EndTime = new DateTime(2026, 9, 16, 1, 0, 0, DateTimeKind.Utc),
                IncludeMetadata = true,
                MaxResults = 1,
                NodeFilters = new NodeFilters { NodeId = "svc:checkout-service" },
                StartTime = new DateTime(2026, 9, 16, 0, 0, 0, DateTimeKind.Utc)
            });

            List<Node> nodes = response.Nodes;

            #endregion
        }

        public void CloudWatchOmniGetDomain()
        {
            #region GetDomain-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetDomain(new GetDomainRequest
            {
                DomainId = "d-1a2b3c4d5e"
            });

            Domain domain = response.Domain;

            #endregion
        }

        public void CloudWatchOmniGetDomainAccessGrantForOrganization()
        {
            #region GetDomainAccessGrantForOrganization-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetDomainAccessGrantForOrganization(new GetDomainAccessGrantForOrganizationRequest
            {
                GrantId = "7f3e9d21-4c8b-4f6a-b1d2-3e4f5a6b7c8d"
            });

            OrganizationAccessGrant accessGrant = response.AccessGrant;

            #endregion
        }

        public void CloudWatchOmniGetDomainForOrganization()
        {
            #region GetDomainForOrganization-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetDomainForOrganization(new GetDomainForOrganizationRequest
            {
                DomainId = "d-9z8y7x6w5v"
            });

            OrganizationDomain organizationDomain = response.OrganizationDomain;

            #endregion
        }

        public void CloudWatchOmniGetExperiment()
        {
            #region GetExperiment-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetExperiment(new GetExperimentRequest
            {
                ExperimentId = "exp-01JC8Z5V7Q3M9K2T4R6W8Y0ABC"
            });

            ExperimentDetails experiment = response.Experiment;

            #endregion
        }

        public void CloudWatchOmniGetExperimentRun()
        {
            #region GetExperimentRun-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetExperimentRun(new GetExperimentRunRequest
            {
                ExperimentId = "exp-01JD8K3M5N7P9Q2R4S6T8V0W1X",
                RunId = "run-01JD8M2A4C6E8G0J2K4M6P8R0T"
            });

            ExperimentRunDetails run = response.Run;

            #endregion
        }

        public void CloudWatchOmniGetIntegration()
        {
            #region GetIntegration-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetIntegration(new GetIntegrationRequest
            {
                Identifier = new IntegrationIdentifier { IntegrationId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d" }
            });

            Integration integration = response.Integration;

            #endregion
        }

        public void CloudWatchOmniGetIntelligenceConfiguration()
        {
            #region GetIntelligenceConfiguration-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetIntelligenceConfiguration(new GetIntelligenceConfigurationRequest
            {
            });

            string accountId = response.AccountId;
            List<AutoInvestigationEntry> autoInvestigations = response.AutoInvestigations;
            DateTime? createdAt = response.CreatedAt;
            bool? intelligenceEnabled = response.IntelligenceEnabled;
            string kmsKeyArn = response.KmsKeyArn;
            List<IntelligenceNotificationTargetEntry> notificationTargets = response.NotificationTargets;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void CloudWatchOmniGetLookup()
        {
            #region GetLookup-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetLookup(new GetLookupRequest
            {
                Identifier = "3k7f2m9qx4pd8w1n6v0b5j2tz"
            });

            string arn = response.Arn;
            List<string> columns = response.Columns;
            DateTime? createdAt = response.CreatedAt;
            string description = response.Description;
            string name = response.Name;
            long? rowCount = response.RowCount;
            long? sizeBytes = response.SizeBytes;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void CloudWatchOmniGetLookupData()
        {
            #region GetLookupData-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetLookupData(new GetLookupDataRequest
            {
                Identifier = "3k7f2m9qx4pd8w1n6v0b5j2tz"
            });

            string rows = response.Rows;

            #endregion
        }

        public void CloudWatchOmniGetOmniDashboard()
        {
            #region GetOmniDashboard-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetOmniDashboard(new GetOmniDashboardRequest
            {
                DashboardId = "c3d4e5f6-7a8b-4c9d-8e0f-1a2b3c4d5e6f",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            OmniDashboard omniDashboard = response.OmniDashboard;

            #endregion
        }

        public void CloudWatchOmniGetOmniSlo()
        {
            #region GetOmniSlo-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetOmniSlo(new GetOmniSloRequest
            {
                SloId = "9f8e7d6c5b4a49382716051a2b3c4d5e",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            OmniSlo slo = response.Slo;

            #endregion
        }

        public void CloudWatchOmniGetSpace()
        {
            #region GetSpace-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetSpace(new GetSpaceRequest
            {
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            Space space = response.Space;

            #endregion
        }

        public void CloudWatchOmniGetSpaceCredentialsForOrganization()
        {
            #region GetSpaceCredentialsForOrganization-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetSpaceCredentialsForOrganization(new GetSpaceCredentialsForOrganizationRequest
            {
                Context = new SpaceCredentialRequestContext { SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d" },
                CredentialType = "SPACE_OPERATION"
            });

            AwsCredentials credentials = response.Credentials;

            #endregion
        }

        public void CloudWatchOmniGetSpaceDataAccess()
        {
            #region GetSpaceDataAccess-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetSpaceDataAccess(new GetSpaceDataAccessRequest
            {
                AuditContext = new Dictionary<string, string> {
                    { "source", "logs-console" }
                },
                DurationSeconds = 3600,
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d",
                TargetScopes = new List<DataAccessTarget> {
                    new DataAccessTarget { Actions = new List<string> {
                        "logs:StartQuery",
                        "logs:GetQueryResults"
                    } },
                    new DataAccessTarget { Actions = new List<string> {
                        "cloudwatch:GetMetricData"
                    } }
                }
            });

            AwsCredentials credentials = response.Credentials;

            #endregion
        }

        public void CloudWatchOmniGetTelemetryQueryResults()
        {
            #region GetTelemetryQueryResults-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetTelemetryQueryResults(new GetTelemetryQueryResultsRequest
            {
                MaxResults = 100,
                QueryId = "3b2a1c0d-7e6f-4a5b-8c9d-0e1f2a3b4c5d"
            });

            List<Dictionary<string, string>> rows = response.Rows;
            QueryStatistics statistics = response.Statistics;
            QueryStatus status = response.Status;

            #endregion
        }

        public void CloudWatchOmniGetView()
        {
            #region GetView-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.GetView(new GetViewRequest
            {
                Name = "view.service_errors"
            });

            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;
            string definition = response.Definition;
            string description = response.Description;
            string name = response.Name;
            ViewType type = response.Type;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void CloudWatchOmniListAccessGrants()
        {
            #region ListAccessGrants-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListAccessGrants(new ListAccessGrantsRequest
            {
                DomainId = "d-1a2b3c4d5e",
                MaxResults = 50,
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            List<AccessGrantSummary> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniListAccessProfiles()
        {
            #region ListAccessProfiles-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListAccessProfiles(new ListAccessProfilesRequest
            {
                MaxResults = 50,
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            List<AccessProfileSummary> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniListAlerts()
        {
            #region ListAlerts-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListAlerts(new ListAlertsRequest
            {
                FilterCriteria = new AlertFilterCriteria {
                    NamePrefix = "service-",
                    StateValue = new List<string> {
                        "WARNING",
                        "CRITICAL"
                    }
                },
                MaxResults = 50,
                SortBy = "STATE",
                SortOrder = "DESC",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            List<AlertSummary> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniListAnomalies()
        {
            #region ListAnomalies-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListAnomalies(new ListAnomaliesRequest
            {
                MaxResults = 25,
                Services = new List<string> {
                    "checkout-service"
                },
                Severity = "high",
                SignalTypes = new List<string> {
                    "logs"
                },
                TimeRange = new IntelligenceTimeRange {
                    End = new DateTime(2026, 9, 16, 1, 0, 0, DateTimeKind.Utc),
                    Start = new DateTime(2026, 9, 16, 0, 0, 0, DateTimeKind.Utc)
                }
            });

            List<Anomaly> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniListAnomalies()
        {
            #region ListAnomalies-2

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListAnomalies(new ListAnomaliesRequest
            {
                AnomalyIds = new List<string> {
                    "3f6c1a4b8e0d2f5a7c9e1b3d5f7a9c0e2b4d6f8a0c2e4a6b8d0f2a4c6e8b0d2f",
                    "7b2e4d6f8a0c1e3a5c7e9b1d3f5a7c9e0b2d4f6a8c0e2a4c6e8b0d2f4a6c8e0b"
                }
            });

            List<Anomaly> items = response.Items;

            #endregion
        }

        public void CloudWatchOmniListAnomalies()
        {
            #region ListAnomalies-3

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListAnomalies(new ListAnomaliesRequest
            {
                MaxResults = 25,
                Services = new List<string> {
                    "payments-service"
                },
                SignalTypes = new List<string> {
                    "traces"
                },
                TimeRange = new IntelligenceTimeRange {
                    End = new DateTime(2026, 9, 16, 1, 0, 0, DateTimeKind.Utc),
                    Start = new DateTime(2026, 9, 16, 0, 0, 0, DateTimeKind.Utc)
                }
            });

            List<Anomaly> items = response.Items;

            #endregion
        }

        public void CloudWatchOmniListAnomalies()
        {
            #region ListAnomalies-4

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListAnomalies(new ListAnomaliesRequest
            {
                MaxResults = 25,
                SignalTypes = new List<string> {
                    "metrics"
                },
                TimeRange = new IntelligenceTimeRange {
                    End = new DateTime(2026, 9, 16, 1, 0, 0, DateTimeKind.Utc),
                    Start = new DateTime(2026, 9, 16, 0, 0, 0, DateTimeKind.Utc)
                }
            });

            List<Anomaly> items = response.Items;

            #endregion
        }

        public void CloudWatchOmniListDomainAccessGrantsForOrganization()
        {
            #region ListDomainAccessGrantsForOrganization-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListDomainAccessGrantsForOrganization(new ListDomainAccessGrantsForOrganizationRequest
            {
                DomainId = "d-1a2b3c4d5e",
                MaxResults = 50
            });

            List<OrganizationAccessGrantSummary> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniListDomains()
        {
            #region ListDomains-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListDomains(new ListDomainsRequest
            {
            });

            List<DomainSummary> items = response.Items;

            #endregion
        }

        public void CloudWatchOmniListExperimentRuns()
        {
            #region ListExperimentRuns-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListExperimentRuns(new ListExperimentRunsRequest
            {
                ExperimentId = "exp-01JD8K3M5N7P9Q2R4S6T8V0W1X",
                MaxResults = 10
            });

            List<ExperimentRunSummary> items = response.Items;

            #endregion
        }

        public void CloudWatchOmniListExperiments()
        {
            #region ListExperiments-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListExperiments(new ListExperimentsRequest
            {
                ExperimentType = "DATASET",
                MaxResults = 10
            });

            List<ExperimentSummary> items = response.Items;

            #endregion
        }

        public void CloudWatchOmniListIntegrations()
        {
            #region ListIntegrations-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListIntegrations(new ListIntegrationsRequest
            {
                IntegrationType = "AWS_INTEGRATION",
                MaxResults = 20
            });

            List<Integration> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniListLookups()
        {
            #region ListLookups-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListLookups(new ListLookupsRequest
            {
                MaxResults = 10
            });

            List<LookupSummary> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniListObservations()
        {
            #region ListObservations-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListObservations(new ListObservationsRequest
            {
                Filters = new ObservationFilters {
                    Severity = new List<string> {
                        "HIGH"
                    },
                    Status = new List<string> {
                        "ACTIVE"
                    }
                },
                MaxResults = 50
            });

            List<Observation> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniListOmniDashboards()
        {
            #region ListOmniDashboards-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListOmniDashboards(new ListOmniDashboardsRequest
            {
                MaxResults = 50,
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            List<OmniDashboardSummary> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniListOmniSlos()
        {
            #region ListOmniSlos-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListOmniSlos(new ListOmniSlosRequest
            {
                FilterCriteria = new SloFilterCriteria { StateValue = new List<string> {
                    "WARNING",
                    "CRITICAL"
                } },
                MaxResults = 2,
                SortBy = "STATE",
                SortOrder = "DESC",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            List<OmniSloSummary> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniListSpaces()
        {
            #region ListSpaces-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListSpaces(new ListSpacesRequest
            {
                DomainId = "d-1a2b3c4d5e",
                MaxResults = 50
            });

            List<SpaceSummary> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniListSpacesForOrganization()
        {
            #region ListSpacesForOrganization-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListSpacesForOrganization(new ListSpacesForOrganizationRequest
            {
                MaxResults = 50
            });

            List<SpaceSummary> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniListTelemetryFields()
        {
            #region ListTelemetryFields-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListTelemetryFields(new ListTelemetryFieldsRequest
            {
                DataSetName = "default",
                TelemetryType = "LOGS"
            });

            List<Field> fields = response.Fields;

            #endregion
        }

        public void CloudWatchOmniListTelemetryQuerySessions()
        {
            #region ListTelemetryQuerySessions-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListTelemetryQuerySessions(new ListTelemetryQuerySessionsRequest
            {
                MaxResults = 10
            });

            string nextToken = response.NextToken;
            List<SessionSummary> sessions = response.Sessions;

            #endregion
        }

        public void CloudWatchOmniListViews()
        {
            #region ListViews-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.ListViews(new ListViewsRequest
            {
                MaxResults = 10,
                Type = "USER"
            });

            List<ViewSummary> items = response.Items;
            string nextToken = response.NextToken;

            #endregion
        }

        public void CloudWatchOmniPutExperimentRunResults()
        {
            #region PutExperimentRunResults-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.PutExperimentRunResults(new PutExperimentRunResultsRequest
            {
                ClientToken = "ci-build-4821-batch-1",
                ExperimentId = "exp-01JD8K3M5N7P9Q2R4S6T8V0W1X",
                Results = new List<ExperimentCaseResult> {
                    new ExperimentCaseResult {
                        CaseId = "faq-001",
                        Evaluators = new List<CaseEvaluatorResult> {
                            new CaseEvaluatorResult {
                                EvaluatorId = "Builtin.Helpfulness",
                                Score = 0.86
                            }
                        },
                        ExecutionStatus = "COMPLETED",
                        SessionId = "ci-build-4821-faq-001",
                        Turns = new List<CaseTurn> {
                            new CaseTurn {
                                Input = "How do I reset my password?",
                                Output = "Choose Forgot password on the sign-in page and follow the link that we email you.",
                                TraceId = "6f1c2a9e4b7d3f08a5c1e9b2d4f6a8c0"
                            }
                        }
                    },
                    new ExperimentCaseResult {
                        CaseId = "faq-002",
                        ExecutionStatus = "TARGET_ERROR",
                        StatusReason = "TARGET_INVOKE_ERROR",
                        Turns = new List<CaseTurn> {
                            new CaseTurn { Input = "Can I change the email on my account?" }
                        }
                    }
                },
                Run = new ReportedRunInfo {
                    Dataset = new ExperimentRunDataset {
                        CaseCount = 50,
                        Name = "support-faq.jsonl",
                        Source = "FILE"
                    },
                    Evaluators = new List<ExperimentEvaluator> {
                        new ExperimentEvaluator {
                            EvaluatorId = "Builtin.Helpfulness",
                            RatingScale = "NUMERIC"
                        }
                    },
                    Metadata = new Dictionary<string, string> {
                        { "gitCommit", "4f9c2e1" }
                    },
                    Producer = new ExperimentProducer {
                        ExternalId = "4821",
                        Kind = "CUSTOM",
                        Name = "release-eval-harness",
                        Version = "1.4.0"
                    },
                    Rule = new ExperimentRule {
                        CaseCriteria = new List<CaseCriterion> {
                            new CaseCriterion { Evaluator = new EvaluatorCriterion {
                                EvaluatorId = "Builtin.Helpfulness",
                                Threshold = new RuleThreshold { MinScore = 0.7 }
                            } }
                        },
                        Gates = new List<RunGate> {
                            new RunGate {
                                Bound = new GateBound { Min = 0.9 },
                                Metric = new RunMetric { PassRate = new Unit {  } }
                            }
                        },
                        Name = "release-gate",
                        Source = "FILE"
                    },
                    StartedAt = new DateTime(2026, 11, 10, 15, 1, 58, DateTimeKind.Utc),
                    Target = new TargetConfig { AgentCoreRuntime = new AgentCoreRuntimeTarget {
                        EndpointArn = "arn:aws:bedrock-agentcore:us-east-1:123456789012:runtime/support_agent-a1B2c3D4e5/runtime-endpoint/production",
                        Version = "7"
                    } }
                },
                RunId = "ci-build-4821"
            });

            List<CaseWriteResult> caseWrites = response.CaseWrites;
            string experimentId = response.ExperimentId;
            bool? runCreated = response.RunCreated;
            string runId = response.RunId;

            #endregion
        }

        public void CloudWatchOmniPutIntelligenceConfiguration()
        {
            #region PutIntelligenceConfiguration-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.PutIntelligenceConfiguration(new PutIntelligenceConfigurationRequest
            {
                ClientToken = "b3f8c7d6-5b4a-4c3d-9e2f-1a0b2c3d4e5f",
                KmsKeyArn = "arn:aws:kms:us-east-1:123456789012:key/1a2b3c4d-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            string accountId = response.AccountId;
            DateTime? createdAt = response.CreatedAt;
            bool? intelligenceEnabled = response.IntelligenceEnabled;
            string kmsKeyArn = response.KmsKeyArn;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void CloudWatchOmniPutIntelligenceConfiguration()
        {
            #region PutIntelligenceConfiguration-2

            var client = new AmazonCloudWatchOmniClient();
            var response = client.PutIntelligenceConfiguration(new PutIntelligenceConfigurationRequest
            {
                AutoInvestigations = new List<AutoInvestigationEntry> {
                    new AutoInvestigationEntry {
                        IntegrationArn = "arn:aws:cloudwatch:us-east-1:123456789012:integration/f0e1d2c3-b4a5-4968-8776-655443322110",
                        MinimumSeverity = "HIGH"
                    }
                },
                ClientToken = "c4a9d8e7-6c5b-4d4e-8f3a-2b1c0d9e8f7a",
                NotificationTargets = new List<IntelligenceNotificationTargetEntry> {
                    new IntelligenceNotificationTargetEntry {
                        Filter = new IntelligenceNotificationFilter {
                            MinimumSeverity = "HIGH",
                            Services = new List<string> {
                                "checkout-service"
                            }
                        },
                        Target = new IntelligenceNotificationTarget {
                            Arn = "arn:aws:cloudwatch:us-east-1:123456789012:integration/a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d",
                            Metadata = new Dictionary<string, string> {
                                { "channel", "checkout-oncall" }
                            },
                            Type = "slack"
                        }
                    },
                    new IntelligenceNotificationTargetEntry { Target = new IntelligenceNotificationTarget {
                        Arn = "arn:aws:sns:us-east-1:123456789012:checkout-oncall",
                        Type = "sns"
                    } }
                }
            });

            string accountId = response.AccountId;
            List<AutoInvestigationEntry> autoInvestigations = response.AutoInvestigations;
            DateTime? createdAt = response.CreatedAt;
            bool? intelligenceEnabled = response.IntelligenceEnabled;
            string kmsKeyArn = response.KmsKeyArn;
            List<IntelligenceNotificationTargetEntry> notificationTargets = response.NotificationTargets;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void CloudWatchOmniSearchPrincipals()
        {
            #region SearchPrincipals-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.SearchPrincipals(new SearchPrincipalsRequest
            {
                DomainId = "d-1a2b3c4d5e",
                SearchQuery = "jane"
            });

            List<PrincipalSearchResult> results = response.Results;

            #endregion
        }

        public void CloudWatchOmniStartExperimentRun()
        {
            #region StartExperimentRun-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.StartExperimentRun(new StartExperimentRunRequest
            {
                ClientToken = "release-2026-11-10-hosted",
                Dataset = new ExperimentRunDataset {
                    Id = "support-faq-dataset",
                    Source = "AGENTCORE",
                    Version = "3"
                },
                Description = "Release candidate with the v3 support prompt",
                Evaluators = new List<ExperimentEvaluator> {
                    new ExperimentEvaluator {
                        EvaluatorId = "Builtin.Helpfulness",
                        RatingScale = "NUMERIC"
                    }
                },
                ExperimentId = "exp-01JD8K3M5N7P9Q2R4S6T8V0W1X",
                Metadata = new Dictionary<string, string> {
                    { "modelId", "anthropic.claude-sonnet" },
                    { "promptVersion", "v3" }
                },
                Rule = new ExperimentRule {
                    CaseCriteria = new List<CaseCriterion> {
                        new CaseCriterion { Evaluator = new EvaluatorCriterion {
                            EvaluatorId = "Builtin.Helpfulness",
                            Threshold = new RuleThreshold { MinScore = 0.7 }
                        } }
                    },
                    Gates = new List<RunGate> {
                        new RunGate {
                            Bound = new GateBound { Min = 0.9 },
                            Metric = new RunMetric { PassRate = new Unit {  } }
                        }
                    },
                    Name = "release-gate",
                    Source = "INLINE"
                },
                Target = new TargetConfig { AgentCoreRuntime = new AgentCoreRuntimeTarget { EndpointArn = "arn:aws:bedrock-agentcore:us-east-1:123456789012:runtime/support_agent-a1B2c3D4e5/runtime-endpoint/production" } }
            });

            ExperimentRunDetails run = response.Run;

            #endregion
        }

        public void CloudWatchOmniStartTelemetryQuery()
        {
            #region StartTelemetryQuery-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.StartTelemetryQuery(new StartTelemetryQueryRequest
            {
                QueryString = "SELECT `@timestamp`, `@message` FROM \"logs.default\" WHERE `@timestamp` BETWEEN NOW() - INTERVAL '1 HOUR' AND NOW() ORDER BY `@timestamp` DESC LIMIT 100",
                SessionId = "9f8c7d6e-5b4a-4c3d-9e2f-1a0b2c3d4e5f"
            });

            string queryId = response.QueryId;
            string sessionId = response.SessionId;

            #endregion
        }

        public void CloudWatchOmniStartTelemetryQuerySession()
        {
            #region StartTelemetryQuerySession-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.StartTelemetryQuerySession(new StartTelemetryQuerySessionRequest
            {
                SessionName = "prod-latency-investigation"
            });

            string sessionId = response.SessionId;

            #endregion
        }

        public void CloudWatchOmniStopExperimentRun()
        {
            #region StopExperimentRun-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.StopExperimentRun(new StopExperimentRunRequest
            {
                Detail = "agent unreachable after 5 consecutive errors",
                ExperimentId = "exp-01JD8K3M5N7P9Q2R4S6T8V0W1X",
                RunId = "ci-build-4821"
            });

            ExperimentRunDetails run = response.Run;

            #endregion
        }

        public void CloudWatchOmniStopTelemetryQuery()
        {
            #region StopTelemetryQuery-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.StopTelemetryQuery(new StopTelemetryQueryRequest
            {
                QueryId = "3b2a1c0d-7e6f-4a5b-8c9d-0e1f2a3b4c5d"
            });


            #endregion
        }

        public void CloudWatchOmniStopTelemetryQuerySession()
        {
            #region StopTelemetryQuerySession-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.StopTelemetryQuerySession(new StopTelemetryQuerySessionRequest
            {
                SessionId = "9f8c7d6e-5b4a-4c3d-9e2f-1a0b2c3d4e5f"
            });


            #endregion
        }

        public void CloudWatchOmniSubmitFeedback()
        {
            #region SubmitFeedback-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.SubmitFeedback(new SubmitFeedbackRequest
            {
                Text = "The observation for the checkout service identified the wrong root cause."
            });


            #endregion
        }

        public void CloudWatchOmniUpdateAccessProfile()
        {
            #region UpdateAccessProfile-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.UpdateAccessProfile(new UpdateAccessProfileRequest
            {
                Description = "Read-only access for analysts and on-call responders.",
                ProfileId = "analyst-readonly",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            AccessProfile accessProfile = response.AccessProfile;

            #endregion
        }

        public void CloudWatchOmniUpdateAlert()
        {
            #region UpdateAlert-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.UpdateAlert(new UpdateAlertRequest
            {
                AlertId = "c3d4e5f67a8b4c9d8e0f1a2b3c4d5e6f",
                Rule = new Rule { TelemetryRule = new TelemetryRule { Condition = new AlertCondition {
                    Comparator = "GT",
                    CriticalThreshold = 400,
                    ThresholdField = "error_count",
                    ThresholdMode = "FIELD_VALUE",
                    WarningThreshold = 100
                } } },
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });


            #endregion
        }

        public void CloudWatchOmniUpdateDomain()
        {
            #region UpdateDomain-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.UpdateDomain(new UpdateDomainRequest
            {
                DomainId = "d-1a2b3c4d5e",
                Name = "prod-observability-metrics"
            });

            Domain domain = response.Domain;

            #endregion
        }

        public void CloudWatchOmniUpdateDomainForOrganization()
        {
            #region UpdateDomainForOrganization-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.UpdateDomainForOrganization(new UpdateDomainForOrganizationRequest
            {
                DomainId = "d-9z8y7x6w5v",
                Name = "prod-observability-org-metrics"
            });

            OrganizationDomain organizationDomain = response.OrganizationDomain;

            #endregion
        }

        public void CloudWatchOmniUpdateExperiment()
        {
            #region UpdateExperiment-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.UpdateExperiment(new UpdateExperimentRequest
            {
                BaselineRunId = "ci-build-4790",
                Description = "Checks booking accuracy before each release. Baseline is the November release.",
                ExperimentId = "exp-01JC8Z5V7Q3M9K2T4R6W8Y0ABC"
            });

            ExperimentDetails experiment = response.Experiment;

            #endregion
        }

        public void CloudWatchOmniUpdateIntegration()
        {
            #region UpdateIntegration-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.UpdateIntegration(new UpdateIntegrationRequest
            {
                Identifier = new IntegrationIdentifier { IntegrationId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d" },
                IntegrationAttributes = new Dictionary<string, string> {
                    { "notificationChannel", "ops-oncall" }
                }
            });

            Integration integration = response.Integration;

            #endregion
        }

        public void CloudWatchOmniUpdateLookup()
        {
            #region UpdateLookup-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.UpdateLookup(new UpdateLookupRequest
            {
                Body = "service,team\ncheckout,payments\nsearch,discovery\ncatalog,retail\n",
                Identifier = "3k7f2m9qx4pd8w1n6v0b5j2tz"
            });

            string arn = response.Arn;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void CloudWatchOmniUpdateOmniDashboard()
        {
            #region UpdateOmniDashboard-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.UpdateOmniDashboard(new UpdateOmniDashboardRequest
            {
                Body = "{\"panels\":[{\"type\":\"markdown\",\"title\":\"Overview\",\"layout\":{\"x\":0,\"y\":0,\"w\":60,\"h\":120},\"config\":{\"content\":\"Service health for OrderProcessor.\"}},{\"type\":\"divider\",\"title\":\"Errors\",\"layout\":{\"x\":0,\"y\":120,\"w\":60,\"h\":40}},{\"type\":\"explore\",\"title\":\"Lambda errors (5-minute rate)\",\"layout\":{\"x\":0,\"y\":160,\"w\":60,\"h\":400},\"config\":{\"queries\":[{\"queryId\":\"A\",\"queryLanguage\":\"promql\",\"queryString\":\"sum(rate(aws_lambda_errors_sum{function_name=\\\"OrderProcessor\\\"}[5m]))\"}],\"visualization\":\"line\"}}]}",
                DashboardId = "c3d4e5f6-7a8b-4c9d-8e0f-1a2b3c4d5e6f",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            OmniDashboard omniDashboard = response.OmniDashboard;

            #endregion
        }

        public void CloudWatchOmniUpdateOmniSlo()
        {
            #region UpdateOmniSlo-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.UpdateOmniSlo(new UpdateOmniSloRequest
            {
                Objective = new SloObjective {
                    Target = 99.5,
                    TimeWindow = new SloTimeWindow { Rolling = new SloRollingWindow { Days = 30 } },
                    WarningBudgetConsumedRatio = 0.75
                },
                SloId = "9f8e7d6c5b4a49382716051a2b3c4d5e",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });


            #endregion
        }

        public void CloudWatchOmniUpdateOmniSlo()
        {
            #region UpdateOmniSlo-2

            var client = new AmazonCloudWatchOmniClient();
            var response = client.UpdateOmniSlo(new UpdateOmniSloRequest
            {
                Sli = new Sli { Periods = new SliPeriods {
                    Good = new SliPeriodCondition {
                        Comparator = "LTE",
                        Threshold = 0.25
                    },
                    PeriodMinutes = 1,
                    Query = new AlertRuleQuery {
                        Expression = "histogram_quantile(0.99, sum by (le) (rate({\"http.server.request.duration_bucket\", \"service.name\"=\"checkout-api\"}[$__interval])))",
                        Language = "PROMQL"
                    }
                } },
                SloId = "7a6b5c4d3e2f41a0b9c8d7e6f5a4b3c2",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });


            #endregion
        }

        public void CloudWatchOmniUpdateSpace()
        {
            #region UpdateSpace-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.UpdateSpace(new UpdateSpaceRequest
            {
                Name = "prod-observability-team",
                SpaceId = "a1b2c3d4-5e6f-4a3b-8c9d-0e1f2a3b4c5d"
            });

            Space space = response.Space;

            #endregion
        }

        public void CloudWatchOmniUpdateView()
        {
            #region UpdateView-1

            var client = new AmazonCloudWatchOmniClient();
            var response = client.UpdateView(new UpdateViewRequest
            {
                Definition = "SELECT resource['attributes']['service.name'] AS service, COUNT(*) AS error_count FROM \"logs.default\" WHERE status['code'] IN ('2', 'ERROR') GROUP BY service",
                Name = "view.service_errors"
            });

            string arn = response.Arn;
            DateTime? createdAt = response.CreatedAt;
            string definition = response.Definition;
            string description = response.Description;
            string name = response.Name;
            ViewType type = response.Type;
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
