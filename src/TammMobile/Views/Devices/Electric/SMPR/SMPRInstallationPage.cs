using System;
using TammMobile.Views.Cards.Electric.SMPR;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Devices.Electric.SMPR
{
    public class SMPRInstallationPage : SMPRContentPage
    {
        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                var cardStack = new TrnCardStack();

                cardStack.Items.Add(new SMPRTrnWorkOrderCard());

                cardStack.Items[0].SetBinding(IsVisibleProperty, "HasWorkOrder");

                cardStack.Items.Add(new SMPRTrnDeviceCard());

                cardStack.Items.Add(new SMPRTrnConfigurationParametersCard());

                cardStack.Items.Add(new SMPRTrnTariffConfigurationsCard());

                PageContent = cardStack;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}