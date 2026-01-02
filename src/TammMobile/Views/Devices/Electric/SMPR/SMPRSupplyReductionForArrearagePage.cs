using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Views.Devices.Electric.SMPR
{
    public class SMPRSupplyReductionForArrearagePage : SMPRContentPage
    {
        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                PageContent = new SMPRSupplyReductionForArrearageView();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}