using System;
using System.Net;
using System.Threading.Tasks;
using System.Windows;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Tests.Tool.Testers;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public partial class MdmTesterWindow
    {
        private async void BtnGetCompany_Click(object sender, RoutedEventArgs e)
        {
            string companyId = txtCompanyId.Text;

            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Get Company...");

                if (!companyId.IsNullOrWhiteSpace())
                {
                    Log(LogKind.Log, await CompaniesTester.GetCompany(companyId, options));
                }
                else
                {
                    Log(LogKind.Log, await CompaniesTester.GetCompanies(options));
                }
            }));
        }

        private async void btnGetCompaniesByCompanyProfile_Click(object sender, RoutedEventArgs e)
        {
            string companyProfileId = txtCompanyProfileId.Text;

            await PerformActionAsync(options => Task.Run(async () =>
            {
                if (companyProfileId.IsNullOrWhiteSpace())
                {
                    Log(LogKind.Log, "Please, insert CompanyProfileId");
                    return;
                }

                Log(LogKind.Log, "Get Companies by holding...");
                var outcome = await CompaniesTester.GetCompaniesByCompanyProfile(companyProfileId, options);
                Log(LogKind.Log, outcome);
            }));
        }

        private async void btnGetCompaniesNotInCompanyProfile_Click(object sender, RoutedEventArgs e)
        {
            string companyProfileId = txtCompanyProfileId.Text;

            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Get Companies not in holding...");
                var outcome = await CompaniesTester.GetCompaniesNotInCompanyProfileAsync(companyProfileId, options);
                Log(LogKind.Log, outcome);
            }));
        }

        private async void btnCreateCompany_Click(object sender, RoutedEventArgs e)
        {
            string companyId = txtCompanyId.Text;

            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Insert company...");
                var company = new CompanyV1
                {
                    Id = companyId,
                    DaylightSavingTime = TrnDaylightSavingTime.Europe.Wrap(),
                    Code = "Test Disco",
                    EndOfGasDay = new TimeSpan(2, 0, 0),
                    Language = TrnLanguage.EN.Wrap(),
                    TimeZone = TrnTimeZone.WestEuropeStandardTime.Wrap(),
                    Description = "Demo Company",
                    ExternalId = "0009",
                };

                var outcome = await CompaniesTester.GetCompany(company.Id, options);
                switch (outcome.Response.StatusCode)
                {
                    case HttpStatusCode.NotFound:
                        outcome = await CompaniesTester.CreateCompanyAsync(company, options);
                        Log(LogKind.Log, outcome);
                        break;

                    case HttpStatusCode.OK:
                        Log(LogKind.Log, $"Company with IDN = {company.Id} already exists");
                        break;

                    default:
                        Log(LogKind.Log, outcome);
                        break;
                }
            }));
        }

        private async void btnUpdateCompany_Click(object sender, RoutedEventArgs e)
        {
            string companyId = txtCompanyId.Text;

            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Update company...");
                var company = new CompanyV1
                {
                    Id = companyId,
                    DaylightSavingTime = TrnDaylightSavingTime.Europe.Wrap(),
                    Code = "Test Disco",
                    EndOfGasDay = new TimeSpan(2, 0, 0),
                    EndOfElectricDay = new TimeSpan(8, 0, 0),
                    EndOfWaterDay = new TimeSpan(0, 0, 0),
                    Language = TrnLanguage.EN.Wrap(),
                    TimeZone = TrnTimeZone.WestEuropeStandardTime.Wrap(),
                    Description = "Demo Company 2",
                    ExternalId = "0009",
                };
                var outcome = await CompaniesTester.UpdateCompanyAsync(company, options);
                Log(LogKind.Log, outcome);
            }));
        }

        private async void btnEnqueueCompanyReport_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Enqueue company report...");
                var outcome = await CompaniesTester.EnqueueReportAsync(options);
                Log(LogKind.Log, outcome);
            }));
        }
    }
}
