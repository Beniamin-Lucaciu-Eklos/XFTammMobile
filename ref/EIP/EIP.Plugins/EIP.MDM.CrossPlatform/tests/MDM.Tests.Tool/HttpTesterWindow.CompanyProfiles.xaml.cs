using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Windows;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Tests.Tool.Testers;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public partial class MdmTesterWindow
    {
        private async void BtnGetCompanyProfile_Click(object sender, RoutedEventArgs e)
        {
            string companyProfileId = txtCompanyProfileId.Text;

            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Get company profiles...");
                var outcome = await CompanyProfilesTester.GetCompanyProfilesByIdAsync(companyProfileId, options);
                Log(LogKind.Log, outcome);
            }));
        }

        private async void btnInsertCompanyProfile_Click(object sender, RoutedEventArgs e)
        {
            string companyProfileId = txtCompanyProfileId.Text;

            await PerformActionAsync(options => Task.Run(async () =>
             {
                 Log(LogKind.Log, "Insert company profile...");

                 var companyProfile = new CompanyProfileV1
                 {
                     Id = companyProfileId,
                     Kind = MdmCompanyProfileKind.Company.Wrap(),
                     Description = $"Test {companyProfileId}",
                     LinkedCompaniesSize = 100,
                 };

                 var cpOutcome = await CompanyProfilesTester.GetCompanyProfilesByIdAsync(companyProfile.Id, options);
                 switch (cpOutcome.Response.StatusCode)
                 {
                     case HttpStatusCode.NotFound:
                         var insertOutcome = await CompanyProfilesTester.InsertCompanyProfileAsync(companyProfile, options);
                         Log(LogKind.Log, insertOutcome);
                         break;

                     case HttpStatusCode.OK:
                         Log(LogKind.Log, $"Company profile with Id = {companyProfile.Id} already exists");
                         break;

                     default:
                         Log(LogKind.Log, cpOutcome);
                         break;
                 }
             }));
        }

        private async void btnUpdateCompanyProfile_Click(object sender, RoutedEventArgs e)
        {
            string companyProfileId = txtCompanyProfileId.Text;

            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Update company profile...");

                var companyProfile = new CompanyProfileV1
                {
                    Id = companyProfileId,
                    Kind = MdmCompanyProfileKind.Holding.Wrap(),
                    Description = $"Test {companyProfileId}",
                    LinkedCompaniesSize = 100,
                    LinkedCompanies = new List<CompanyV1>()
                };
                var outcome = await CompanyProfilesTester.UpdateCompanyProfileAsync(companyProfile, options);
                Log(LogKind.Log, outcome);
            }));
        }

        private async void btnEnqueueCompanyProfileReport_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Enqueue company profile report...");
                var outcome = await CompanyProfilesTester.EnqueueReportAsync(options);
                Log(LogKind.Log, outcome);
            }));
        }
    }
}
