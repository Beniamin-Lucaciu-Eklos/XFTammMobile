using System.Windows.Input;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Read
{
    //TMBL Binding performance
    public partial class GasBatteryRemainingForItronCorusView : TrnValidationView
    {
        public GasBatteryRemainingForItronCorusView()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty BatteryRemaingCommandProperty =
            BindableProperty.Create(nameof(BatteryRemaingItronCorusCommand), typeof(ICommand), typeof(TrnValidationView), default(ICommand));

        public static readonly BindableProperty TextButtonProperty =
            BindableProperty.Create(nameof(TextButton), typeof(string), typeof(TrnValidationView), default(string));

        public ICommand BatteryRemaingItronCorusCommand
        {
            get { return (ICommand)GetValue(BatteryRemaingCommandProperty); }
            set { SetValue(BatteryRemaingCommandProperty, value); }
        }

        public string TextButton
        {
            get { return (string)GetValue(TextButtonProperty); }
            set { SetValue(TextButtonProperty, value); }
        }

    }
}