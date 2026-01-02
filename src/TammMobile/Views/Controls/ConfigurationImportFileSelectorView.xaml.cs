using System.Windows.Input;
using Xamarin.Forms;

namespace TammMobile.Views.Controls
{
    public partial class ConfigurationImportFileSelectorView : StackLayout
    {
        public ConfigurationImportFileSelectorView()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty XmlFileNameProperty =
          BindableProperty.Create(nameof(XmlFileName), typeof(string), typeof(ConfigurationImportFileSelectorView), default(string), defaultBindingMode: BindingMode.TwoWay);

        public static readonly BindableProperty AcquireFileCommandProperty =
            BindableProperty.Create(nameof(AcquireFileCommand), typeof(ICommand), typeof(ConfigurationImportFileSelectorView), default(ICommand));

        public static readonly BindableProperty LoadFileIsVisibleProperty =
            BindableProperty.Create(nameof(LoadFileIsVisible), typeof(bool), typeof(ConfigurationImportFileSelectorView), true, defaultBindingMode: BindingMode.TwoWay);

        public static readonly BindableProperty LoadFileTextProperty =
            BindableProperty.Create(nameof(LoadFileText), typeof(string), typeof(ConfigurationImportFileSelectorView), default(string), defaultBindingMode: BindingMode.TwoWay);

        public static readonly BindableProperty LoadFileCommandProperty =
            BindableProperty.Create(nameof(LoadFileCommand), typeof(ICommand), typeof(ConfigurationImportFileSelectorView), default(ICommand));

        public static readonly BindableProperty IsLoadFileEnabledCommandProperty =
            BindableProperty.Create(nameof(IsLoadFileEnabledCommand), typeof(bool), typeof(ConfigurationImportFileSelectorView), true, defaultBindingMode: BindingMode.TwoWay);

        public string XmlFileName
        {
            get { return (string)GetValue(XmlFileNameProperty); }
            set { SetValue(XmlFileNameProperty, value); }
        }

        public ICommand AcquireFileCommand
        {
            get { return (ICommand)GetValue(AcquireFileCommandProperty); }
            set { SetValue(AcquireFileCommandProperty, value); }
        }

        public bool LoadFileIsVisible
        {
            get { return (bool)GetValue(LoadFileIsVisibleProperty); }
            set { SetValue(LoadFileIsVisibleProperty, value); }
        }

        public string LoadFileText
        {
            get { return (string)GetValue(LoadFileTextProperty); }
            set { SetValue(LoadFileTextProperty, value); }
        }

        public ICommand LoadFileCommand
        {
            get { return (ICommand)GetValue(LoadFileCommandProperty); }
            set { SetValue(LoadFileCommandProperty, value); }
        }

        public bool IsLoadFileEnabledCommand
        {
            get { return (bool)GetValue(IsLoadFileEnabledCommandProperty); }
            set { SetValue(IsLoadFileEnabledCommandProperty, value); }
        }
    }
}