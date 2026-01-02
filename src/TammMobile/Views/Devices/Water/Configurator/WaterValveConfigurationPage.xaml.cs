using System;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using TammMobile.Views.Controls;
using Terranova.CrossPlatform.Mobile.Core;
using Xamarin.Forms;

namespace TammMobile.Views.Devices.Water.Configurator
{
    public partial class WaterValveConfigurationPage : DeviceContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnClearControls()
        {
            base.OnClearControls();

            content.Items.Clear();
            innerCommands.Children.Clear();
        }

        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                IsProceedVisible = false;

                var model = UnitOfWork.Context.Stage.Device.Model;
                var companyId = UnitOfWork.Context.User.CompanyId;
                var svcSoftwareSettings = UnitOfWork.Context.Application.SoftwareOptions;

                if (Cards.Water.Write.WaterValveConfigurationCard.Supports(model))
                {
                    content.Items.Add(new Cards.Water.Write.WaterValveConfigurationCard(UnitOfWork.Context));
                    IsProceedVisible = true;
                }

                if (UIDeviceRules.IsOpenValveOutputStateWriteSupported(model, companyId, svcSoftwareSettings))
                {
                    var btnOpenvalveOutput = new CommandBarButtonView
                    {
                        Text = "OpenValveAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.LockOpenRight,
                    };
                    btnOpenvalveOutput.SetBinding(CommandBarButtonView.CommandProperty, "OpenValveCommand");
                    innerCommands.Children.Add(btnOpenvalveOutput);
                }

                if (UIDeviceRules.IsCloseValveOutputStateWriteSupported(model, companyId, svcSoftwareSettings))
                {
                    CommandBarButtonView btmClosedValveOutput = new CommandBarButtonView
                    {
                        Text = "CloseValveAbbreviation".GetClientResource(),
                        FontIconUnicode = TrnIconFont.Lock,
                    };
                    btmClosedValveOutput.SetBinding(CommandBarButtonView.CommandProperty, "CloseValveCommand");
                    innerCommands.Children.Add(btmClosedValveOutput);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}