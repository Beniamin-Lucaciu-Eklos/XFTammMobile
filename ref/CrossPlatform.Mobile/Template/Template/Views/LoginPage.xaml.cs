using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace Terranova.CrossPlatform.Mobile.Template.Views
{
    public partial class LoginPage : TrnContentPage
    {
        public LoginPage()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {                
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }
    }
}