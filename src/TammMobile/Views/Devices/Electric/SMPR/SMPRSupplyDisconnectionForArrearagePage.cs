using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Views.Devices.Electric.SMPR
{
    public class SMPRSupplyDisconnectionForArrearagePage : SMPRContentPage
    {
        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                PageContent = new SMPRSupplyDisconnectionForArrearageView();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}