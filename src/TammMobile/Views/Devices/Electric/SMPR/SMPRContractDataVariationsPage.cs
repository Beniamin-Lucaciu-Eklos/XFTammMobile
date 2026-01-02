using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Views.Devices.Electric.SMPR
{
    public class SMPRContractDataVariationsPage : SMPRContentPage
    {
        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                PageContent = new SMPRContractDataVariationsView();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}