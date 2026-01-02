using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Controls.Server;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1;
using Terranova.EIP.Plugin.MDM.App;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab3 : UserControlBase
    {
        private EipAuthenticationConfigurationV1 _eipAuthParams = null;

        public override void Inizialize()
        {
            try
            {
                Cleanup();
                LoadAuthenticationParameters();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        private void Cleanup()
        {
            txtAuthPassword.Text = string.Empty;
            txtAuthPasswordConfirm.Text = string.Empty;
        }

        private void LoadAuthenticationParameters()
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
            using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
            {
                _eipAuthParams = uow.Framework.LoadEipAuthenticationParameters(true);
            }

            if (_eipAuthParams != null)
            {
                txtAuthUsername.Text = _eipAuthParams.Username;
                txtAuthPassword.Text = _eipAuthParams.Password;
                txtAuthPasswordConfirm.Text = _eipAuthParams.Password;
            }
            LoadDropdownEIPAuthenticationType(ddlEipAuthType);
        }

        private void LoadDropdownEIPAuthenticationType(EIPDropDownList ddl)
        {
            ddl.Items.Clear();
            ddl.DataTextField = "DataText";
            ddl.DataValueField = "DataValue";
            ddl.DataSource = new List<EipAuthenticationKindDropdownItem>() {
                new EipAuthenticationKindDropdownItem("Form", TrnAuthenticationKind.Form.GetDbValue()),
                new EipAuthenticationKindDropdownItem("Active Directory", TrnAuthenticationKind.ActiveDirectory.GetDbValue()) };
            ddl.DataBind();

            switch (_eipAuthParams?.AuthenticationKind)
            {
                case TrnAuthenticationKind.Form:
                    ddl.SelectedIndex = 0;
                    break;
                case TrnAuthenticationKind.ActiveDirectory:
                    ddl.SelectedIndex = 1;
                    break;
                default:
                    ddl.SelectedIndex = 0;
                    break;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                string selectedAuthenticationType = ddlEipAuthType.SelectedItem.Value;

                Validate(context, selectedAuthenticationType);

                CreateEipAuthenticationSetting(context);

                APS.MBox.ShowValid(PluginSettings.TAMMPluginCode, "Data successfully saved");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        protected void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                string selectedAuthenticationType = ddlEipAuthType.SelectedItem.Value;

                Validate(context, selectedAuthenticationType);

                TrnAuthenticationKind authKind;
                switch (selectedAuthenticationType)
                {
                    case "Form":
                        authKind = TrnAuthenticationKind.Form;
                        break;
                    case "ActiveDirectory":
                        authKind = TrnAuthenticationKind.ActiveDirectory;
                        break;
                    default:
                        throw new Exception("Unexpected authentication kind");
                }

                using (var uow = DependencyResolverV1.GetAuthV1UnitOfWork(context))
                {
                    var testParams = new EipAuthenticationConfigurationV1()
                    {
                        Username = txtAuthUsername.Text,
                        Password = txtAuthPassword.Text,
                        AuthenticationKind = authKind,
                        IsPasswordEncrypted = false
                    };

                    var token = uow.AuthV1Service.GetEipAuthToken(testParams);
                    if (token.IsNullOrEmpty())
                    {
                        throw new Exception("Cannot get a valid token");
                    }
                }

                APS.MBox.ShowValid(PluginSettings.TAMMPluginCode, "Successfully authenticated to EIP");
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

        private void CreateEipAuthenticationSetting(IMdmContext context)
        {
            using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
            {
                string selectedAuthenticationType = ddlEipAuthType.SelectedItem.Value;

                var eipAuthParams = new EipAuthenticationConfigurationV1()
                {
                    Username = txtAuthUsername.Text,
                    Password = txtAuthPassword.Text,
                    IsPasswordEncrypted = false,
                    AuthenticationKind = selectedAuthenticationType.ParseDbValue<TrnAuthenticationKind>()
                };

                uow.Framework.SaveEipAuthenticationParameters(eipAuthParams);
            }
        }

        private void Validate(IMdmContext context, string selectedAuthenticationType)
        {
            if (selectedAuthenticationType.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(context.Resources, MdmProperty.AllowedAuthenticationKinds);
            if (txtAuthUsername.Text.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(context.Resources, MdmProperty.UserName);
            if (txtAuthPassword.Text.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(context.Resources, MdmProperty.Password);
            if (txtAuthPasswordConfirm.Text != txtAuthPassword.Text)
                throw new TrnValidationException("Passwords do not match");
        }

        private EipAuthenticationConfigurationV1 LoadAuthParams()
        {
            EipAuthenticationConfigurationV1 result = null;
            IMdmContext context = null;
            try
            {
                context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

                using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
                {
                    result = uow.Framework.LoadEipAuthenticationParameters(true);
                }
            }
            catch (Exception ex)
            {
                context?.Logger.WriteError(ex);
                result = null;
            }

            return result;
        }
    }

    public class EipAuthenticationKindDropdownItem
    {
        public EipAuthenticationKindDropdownItem(string text, string value)
        {
            _dataText = text;
            _dataValue = value;
        }
        public string DataText => _dataText;
        public string DataValue => _dataValue;

        private string _dataText;
        private string _dataValue;
    }
}