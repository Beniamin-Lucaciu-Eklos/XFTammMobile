using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Web.UI.WebControls;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Controls.Server;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab1 : UserControlBase
    {
        public override void Inizialize()
        {
            try
            {
                LoadDropdownCompanies(ddlCompanies);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        private void LoadDropdownCompanies(EIPDropDownList ddl)
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

            using (var uowCompany = DependencyResolverV1.GetCompanyV1UnitOfWork(context))
            {
                List<CompanyV1> companyItems = uowCompany.CompanyV1Service.Search(false, new CompanyV1Filters(), new TrnSearchSettingsV1());

                ddl.Items.Clear();
                ddl.DataTextField = "Description";
                ddl.DataValueField = "Id";
                ddl.DataSource = companyItems;
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("Seleziona", string.Empty));
                ddl.SelectedIndex = 0;
            }
        }

        private void LoadData()
        {
            string selectedCompanyId = ddlCompanies.SelectedItem.Value;

            if (selectedCompanyId.IsNullOrWhiteSpace())
                return;

            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

            using (var uowSw = DependencyResolverV1.GetSwSettingV1UnitOfWork(context))
            {
                SwSettingV1 settingItem;

                // EIP Mode for Metrics
                settingItem = uowSw.SwSettingV1Service.SearchByParam(selectedCompanyId, MdmSwSettingConstants.ParamCodeForMetricsEipMode).FirstOrDefault();

                if (settingItem != null)
                    txtMetricsMode.Text = settingItem.Value;

                //MMAU
                settingItem = uowSw.SwSettingV1Service.SearchByParam(selectedCompanyId, MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl).FirstOrDefault();

                if (settingItem != null)
                    txtMMAU.Text = settingItem.Value;

                //MMMD
                settingItem = uowSw.SwSettingV1Service.SearchByParam(selectedCompanyId, MdmSwSettingConstants.ParamCodeForTerranovaReadingsEipMode).FirstOrDefault();

                if (settingItem != null)
                    txtMMMD.Text = settingItem.Value;

                //MWAU
                settingItem = uowSw.SwSettingV1Service.SearchByParam(selectedCompanyId, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl).FirstOrDefault();

                if (settingItem != null)
                    txtMWAU.Text = settingItem.Value;

                //MWMD
                settingItem = uowSw.SwSettingV1Service.SearchByParam(selectedCompanyId, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode).FirstOrDefault();

                if (settingItem != null)
                    txtMWMD.Text = settingItem.Value;

                //SRAU
                settingItem = uowSw.SwSettingV1Service.SearchByParam(selectedCompanyId, MdmSwSettingConstants.ParamCodeForTerranovaRetiSupportApiUrl).FirstOrDefault();

                if (settingItem != null)
                    txtSRAU.Text = settingItem.Value;

                //SRMD
                settingItem = uowSw.SwSettingV1Service.SearchByParam(selectedCompanyId, MdmSwSettingConstants.ParamCodeForTerranovaRetiSupportEipMode).FirstOrDefault();

                if (settingItem != null)
                    txtSRMD.Text = settingItem.Value;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedCompanyId = ddlCompanies.SelectedItem.Value;

                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

                using (var uowSw = DependencyResolverV1.GetSwSettingV1UnitOfWork(context))
                {
                    // EIP Mode for Metrics
                    uowSw.SwSettingV1Service.CreateOrUpdate(selectedCompanyId, MdmSwSettingConstants.ParamCodeForMetricsEipMode, txtMetricsMode.Text);

                    //MMAU
                    uowSw.SwSettingV1Service.CreateOrUpdate(selectedCompanyId, MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl, txtMMAU.Text);

                    //MMMD
                    uowSw.SwSettingV1Service.CreateOrUpdate(selectedCompanyId, MdmSwSettingConstants.ParamCodeForTerranovaReadingsEipMode, txtMMMD.Text);

                    //MWAU
                    uowSw.SwSettingV1Service.CreateOrUpdate(selectedCompanyId, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, txtMWAU.Text);

                    //MMMD
                    uowSw.SwSettingV1Service.CreateOrUpdate(selectedCompanyId, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode, txtMWMD.Text);

                    //SRAU
                    uowSw.SwSettingV1Service.CreateOrUpdate(selectedCompanyId, MdmSwSettingConstants.ParamCodeForTerranovaRetiSupportApiUrl, txtSRAU.Text);

                    //SRMD
                    uowSw.SwSettingV1Service.CreateOrUpdate(selectedCompanyId, MdmSwSettingConstants.ParamCodeForTerranovaRetiSupportEipMode, txtSRMD.Text);
                }

                APS.MBox.ShowValid(PluginSettings.TAMMPluginCode, "Data successfully saved");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void ddlCompanies_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                CleanupValues();
                LoadData();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        private void CleanupValues()
        {
            txtMetricsMode.Text = 
            txtMMAU.Text = txtMMMD.Text =
            txtMWAU.Text = txtMWMD.Text =
            txtSRAU.Text = txtSRMD.Text =
            null;
        }
    }
}