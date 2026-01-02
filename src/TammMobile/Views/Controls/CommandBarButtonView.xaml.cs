using System.Windows.Input;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Xamarin.Forms;

namespace TammMobile.Views.Controls
{
    public partial class CommandBarButtonView : StackLayout
    {
        public CommandBarButtonView()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty FontIconUnicodeProperty = BindableProperty.Create(nameof(FontIconUnicode), typeof(string), typeof(CommandBarButtonView), default(string));

        public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(CommandBarButtonView), default(string));

        public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(CommandBarButtonView), default(ICommand));

        public static readonly BindableProperty ButtonBackgroundColorProperty = BindableProperty.Create(nameof(ButtonBackgroundColor), typeof(Color), typeof(CommandBarButtonView), Application.Current.Resources[Colors.SecondaryColorKey]);

        public static readonly BindableProperty ButtonTextColorProperty = BindableProperty.Create(nameof(ButtonTextColor), typeof(Color), typeof(CommandBarButtonView), Color.White);

        public Color ButtonBackgroundColor
        {
            get { return (Color)GetValue(ButtonBackgroundColorProperty); }
            set { SetValue(ButtonBackgroundColorProperty, value); }
        }

        public Color ButtonTextColor
        {
            get { return (Color)GetValue(ButtonTextColorProperty); }
            set { SetValue(ButtonTextColorProperty, value); }
        }

        public string FontIconUnicode
        {
            get { return (string)GetValue(FontIconUnicodeProperty); }
            set { SetValue(FontIconUnicodeProperty, value); }
        }

        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        public ICommand Command
        {
            get { return (ICommand)GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }

        public void SetBindingIsEnabledFromButtonCommand()
        {
            SetBinding(IsEnabledProperty, new Binding(source: button, path: Button.IsEnabledProperty.PropertyName));
        }
    }
}