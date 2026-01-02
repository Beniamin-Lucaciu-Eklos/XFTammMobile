using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Views.Devices.Electric.SMPR
{
    public class SMPRTariffReprogrammingPage : SMPRContentPage
    {
        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                PageContent = new SMPRTariffReprogrammingView();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
