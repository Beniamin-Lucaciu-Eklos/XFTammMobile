using TammMobile.Core.UnitsOfWork;
using TammMobile.Core.ViewModels;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Xamarin.Forms;

namespace TammMobile.Views
{
    public abstract class TMContentPage : TrnContentPage
    {
        protected TMContentPage()
        {
        }

        protected override void OnCreateControls()
        {
            base.OnCreateControls();

            BuildSecondaryActivityToolbar();
        }

        public void BuildSecondaryActivityToolbar()
        {
#if DEBUG_TEST_FEATURES
            if (this.GetType().Name != nameof(DebugAppConfigurationPage))
            {
                AddToolbarItem("MenuItemDebugAppConfiguration".GetClientResource(), "NavigateToDebugAppConfigurationPageCommand");
            }
#endif
            AddSettingsToolbarItemIfNeeded();
            AddToolbarItem("General_Version".GetClientResource(), "ShowVersionCommand");
            AddLogoutToolbarItemIfNeeded();
        }

        private void AddSettingsToolbarItemIfNeeded()
        {
            if (this.GetType().Name != nameof(SettingsPage))
            {
                string settingsToolbarItem = "General_Settings".GetClientResource();
                AddToolbarItem(settingsToolbarItem, "NavigateToSettingsCommand");
            }
        }

        private void AddLogoutToolbarItemIfNeeded()
        {
            //TMBL [App2App]
            //var contextFactory = TMApplication.Services.GetRequiredService<ITMContextFactory>();
            //var context = contextFactory.Create();

            //var context = TrnMobileApplication.Current.Services.GetRequiredService<ITMContext>();
            var canLogout = (!UnitOfWork?.Context?.Application?.IsAppToApp ?? false)
                            && (UnitOfWork?.Context?.User?.IsLoggedIn ?? false);

            if (canLogout)
                AddToolbarItem("General_Logout".GetClientResource(), "LogoutCommand");
        }

        public void AddToolbarItem(string text, string cmdPath)
        {
            var toolbarItem = new ToolbarItem()
            {
                Text = text,
                Order = ToolbarItemOrder.Secondary,
            };

            toolbarItem.SetBinding(ToolbarItem.CommandProperty, new Binding(cmdPath));
            ToolbarItems.Add(toolbarItem);
        }

        public new ITMViewModel BindingContext
        {
            get => ((ITMViewModel)base.BindingContext);
            set => base.BindingContext = value;
        }

        public new ITMUnitOfWork UnitOfWork => BindingContext?.UnitOfWork as ITMUnitOfWork;
    }
}