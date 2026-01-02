using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Views.Devices.Electric.SMPR
{
    public class SMPRPreviousPeriodReadingsPage : SMPRContentPage
    {
        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                PageContent = new SMPRPreviousPeriodReadingsView();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}