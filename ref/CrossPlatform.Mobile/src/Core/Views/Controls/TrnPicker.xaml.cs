using System.Collections;

using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnPicker : StackLayout
    {
        public TrnPicker()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty HeaderProperty = BindableProperty.Create(nameof(Header), typeof(string), typeof(TrnPicker), default(string));

        public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(nameof(ItemsSource), typeof(IList), typeof(TrnPicker), default(IEnumerable));

        public static readonly BindableProperty SelectedItemProperty = BindableProperty.Create(nameof(SelectedItem), typeof(object), typeof(TrnPicker), default(object), BindingMode.TwoWay);

        public static readonly BindableProperty DisplaySelectedItemPathProperty = BindableProperty.Create(nameof(DisplaySelectedItemPath), typeof(BindingBase), typeof(TrnPicker),
            default(BindingBase));
        public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(TrnPicker), Color.Black);

        public string Header
        {
            get { return (string)GetValue(HeaderProperty); }
            set { SetValue(HeaderProperty, value); }
        }

        public object SelectedItem
        {
            get { return GetValue(SelectedItemProperty); }
            set { SetValue(SelectedItemProperty, value); }
        }

        public IEnumerable ItemsSource
        {
            get { return (IEnumerable)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        public BindingBase DisplaySelectedItemPath
        {
            get { return (BindingBase)GetValue(DisplaySelectedItemPathProperty); }
            set { SetValue(DisplaySelectedItemPathProperty, value); }
        }

        public Color TextColor
        {
            get { return (Color)GetValue(TextColorProperty); }
            set { SetValue(TextColorProperty, value); }
        }
    }
}