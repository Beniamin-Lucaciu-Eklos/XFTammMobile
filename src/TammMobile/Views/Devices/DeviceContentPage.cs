using System;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Xamarin.Forms;

namespace TammMobile.Views.Devices
{
    public abstract class DeviceContentPage : TMContentPage
    {
        //TMBL !!!! Events 
        protected void OnNotificationBehavior_OnReceived(object sender, EventArgs args)
        {
            OnCreateControls();
        }

        public ITMDevice Device => Context.Stage.Device;

        public ITMContext Context => UnitOfWork.Context;

        public new IDeviceUnitOfWork UnitOfWork => BindingContext.UnitOfWork as IDeviceUnitOfWork;

        public static readonly BindableProperty IsProceedVisibleProperty = BindableProperty.Create(nameof(IsProceedVisible), typeof(bool),
            typeof(TrnContentPage), false, defaultBindingMode: BindingMode.TwoWay);

        public bool IsProceedVisible
        {
            get => (bool)GetValue(IsProceedVisibleProperty);
            set => SetValue(IsProceedVisibleProperty, value);
        }
    }
}