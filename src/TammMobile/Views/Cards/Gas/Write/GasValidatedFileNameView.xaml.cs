using System.Windows.Input;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    //TMBL Binding performance
    public partial class GasValidatedFileNameView : TrnValidationView
    {
        public GasValidatedFileNameView()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty BrowseFileCommandProperty =
            BindableProperty.Create(nameof(BrowseFileCommand), typeof(ICommand), typeof(TrnValidationView), default(ICommand));

        public static readonly BindableProperty FileNameProperty =
            BindableProperty.Create(nameof(FileName), typeof(string), typeof(TrnValidationView), default(string));

        public ICommand BrowseFileCommand
        {
            get { return (ICommand)GetValue(BrowseFileCommandProperty); }
            set { SetValue(BrowseFileCommandProperty, value); }
        }

        public string FileName
        {
            get { return (string)GetValue(FileNameProperty); }
            set { SetValue(FileNameProperty, value); }
        }
    }
}