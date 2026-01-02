using System;
using System.Collections.ObjectModel;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnValidatedRadioButtonGroup : TrnValidationView
    {
        private static readonly int _defaultHeight = 50;

        public TrnValidatedRadioButtonGroup()
        {
            InitializeComponent();

            _optionList.ItemAppearing += (sender, args) =>
            {
                _optionList.HeightRequest = _optionList.HeightRequest + RowHeight;
            };
        }

        public static readonly BindableProperty TextColorProperty =
            BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(TrnValidatedRadioButtonGroup), Color.Black);

        public static readonly BindableProperty ItemsSourceProperty =
            BindableProperty.Create(nameof(ItemsSource), typeof(ObservableCollection<TrnCheckableItem>), typeof(TrnValidatedRadioButtonGroup));

        public static readonly BindableProperty SelectedItemProperty =
            BindableProperty.Create(nameof(SelectedItem), typeof(TrnCheckableItem), typeof(TrnValidatedRadioButtonGroup));

        public static readonly BindableProperty RowHeightProperty =
            BindableProperty.Create(nameof(RowHeight), typeof(int), typeof(TrnValidatedCheckboxGroup), _defaultHeight);

        public Color TextColor
        {
            get { return (Color)GetValue(TextColorProperty); }
            set { SetValue(TextColorProperty, value); }
        }

        public ObservableCollection<TrnCheckableItem> ItemsSource
        {
            get { return (ObservableCollection<TrnCheckableItem>)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        public TrnCheckableItem SelectedItem
        {
            get { return (TrnCheckableItem)GetValue(SelectedItemProperty); }
            set { SetValue(SelectedItemProperty, value); }
        }

        public int RowHeight
        {
            get { return (int)GetValue(RowHeightProperty); }
            set { SetValue(RowHeightProperty, value); }
        }

        private void TrnValidationControl_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == IsVisibleProperty.PropertyName)
                _self.ColumnDefinitions[1].Width = ((TrnValidationControl)sender).IsVisible ? 36 : 0;
        }
    }
}