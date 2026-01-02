using Terranova.CrossPlatform.Mobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views
{
    public abstract class TrnContentView : ContentView
    {
        public TrnContentView()
        {
            OnInitializeComponent();

            OnCreateControls();
        }

        protected abstract void OnInitializeComponent();

        protected virtual void OnClearControls()
        {
        }

        protected virtual void OnCreateControls()
        {
        }

        public new ITrnViewModel BindingContext
        {
            get => ((ITrnViewModel)base.BindingContext);
            set => base.BindingContext = value;
        }

        public ITrnMobileUnitOfWork UnitOfWork => BindingContext?.UnitOfWork;
    }
}
