using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnMessageBoxDialog
    {
        public TrnMessageBoxDialog()
        {
            InitializeComponent();
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            var vm = BindingContext as ViewModels.TrnMessageBoxViewModel;

            if (BindingContext is not null && BindingContext is ViewModels.TrnMessageBoxViewModel)
                vm.PropertyChanged += Vm_PropertyChanged;
        }

        private void Vm_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(TrnMessagBoxKind):
                    var vm = BindingContext as TrnMessageBoxViewModel;
                    vm.PropertyChanged -= Vm_PropertyChanged;
                    switch (vm.TrnMessagBoxKind)
                    {
                        case TrnMessagBoxKind.OK:
                            Button1.SetBinding(Button.TextProperty, nameof(vm.Button1Text));
                            Button1.Command = vm.CloseCommand;
                            Button1.CommandParameter = "Button1";
                            Button1.IsVisible = true;
                            break;

                        case TrnMessagBoxKind.OKCancel:
                        case TrnMessagBoxKind.YesNo:
                            grdButtons.ColumnDefinitions = new ColumnDefinitionCollection
                            {
                                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                              new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
                            };

                            Button1.SetBinding(Button.TextProperty, nameof(vm.Button1Text));
                            Button1.Command = vm.CloseCommand;
                            Button1.CommandParameter = "Button1";

                            Button2.SetBinding(Button.TextProperty, nameof(vm.Button2Text));
                            Button2.Command = vm.CloseCommand;
                            Button2.CommandParameter = "Button2";
                            Grid.SetColumn(Button2, 1);
                            Button1.IsVisible = true;
                            Button2.IsVisible = true;
                            break;

                        case TrnMessagBoxKind.YesNoCancel:
                            grdButtons.RowDefinitions = new RowDefinitionCollection
                        {
                            new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) },
                              new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) },
                                 new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) }
                        };
                            Button1.SetBinding(Button.TextProperty, nameof(vm.Button1Text));
                            Button1.Command = vm.CloseCommand;
                            Button1.CommandParameter = "Button1";

                            Button2.SetBinding(Button.TextProperty, nameof(vm.Button2Text));
                            Button2.Command = vm.CloseCommand;
                            Button2.CommandParameter = "Button2";
                            Grid.SetRow(Button2, 1);

                            Button3.SetBinding(Button.TextProperty, nameof(vm.Button3Text));
                            Button3.Command = vm.CloseCommand;
                            Button3.CommandParameter = "Button3";
                            Grid.SetRow(Button3, 2);
                            Button1.IsVisible = true;
                            Button2.IsVisible = true;
                            Button3.IsVisible = true;
                            break;
                    }
                    break;
            }
        }
    }
}