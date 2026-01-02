using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Security;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Devices;
using TammMobile.Views.Cards;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.ViewModels
{
    public class DeviceConnectorDialogViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public DeviceConnectorDialogViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            DeviceConnectorCard = new DeviceConnectorCardViewModel(navigationService, uowFactory);
            DeviceConnectorCard.RequestClose += OnDeviceConnectorCardCloseRequest;
            DialogCanBeCanceled = true;
        }

        private void OnDeviceConnectorCardCloseRequest(IDialogParameters parameters)
        {
            OnRequestClose(parameters);
        }

        protected override void AddRules()
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            Title = "General_ModelSelection".GetClientResource();

            DeviceConnectorCard.Initialize(parameters);
        }

        private void LoadDemographicsData()
        {
        }

        //TMBL Device Connector
        public override async void OnDialogOpened(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnDialogOpened(parameters);

                IDeviceIdentificationInfo identificationInfo = parameters.TryGetValue<IDeviceIdentificationInfo>(nameof(IDeviceIdentificationInfo));

                await DeviceConnectorCard.BindAsync(identificationInfo);
                DeviceConnectorCard.Validate();

#if DEBUG_TEST_FEATURES
                DeviceConnectorCard.BindDebugPreselectedModel();
#endif
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public DeviceConnectorCardViewModel DeviceConnectorCard { get; protected set; }
    }
}