using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.Startups;
using Amazon.Startups.Model;

namespace AWSSDKDocSamples.Amazon.Startups.Generated
{
    class StartupsSamples : ISample
    {
        public void StartupsGetSpendSummary()
        {
            #region GetSpendSummary-1

            var client = new AmazonStartupsClient();
            var response = client.GetSpendSummary(new GetSpendSummaryRequest
            {
            });

            string asOfDate = response.AsOfDate;
            SpendSummaryCost cost = response.Cost;
            SpendSummaryCredits credits = response.Credits;
            CurrencyUnit currencyUnit = response.CurrencyUnit;
            SpendSummaryForecast forecast = response.Forecast;

            #endregion
        }

        public void StartupsGetSpendSummary()
        {
            #region GetSpendSummary-2

            var client = new AmazonStartupsClient();
            var response = client.GetSpendSummary(new GetSpendSummaryRequest
            {
            });

            string asOfDate = response.AsOfDate;
            SpendSummaryCost cost = response.Cost;
            SpendSummaryCredits credits = response.Credits;
            CurrencyUnit currencyUnit = response.CurrencyUnit;
            SpendSummaryForecast forecast = response.Forecast;

            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
