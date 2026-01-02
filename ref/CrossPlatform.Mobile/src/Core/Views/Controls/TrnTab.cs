using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.App;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    [Preserve(AllMembers = true)]
    [ContentProperty(nameof(Items))]
    public class TrnTab : Grid, IDisposable
    {
        readonly CarouselView _tabContent;
        readonly Grid _itemsHost;

        public TrnTab()
        {
            BatchBegin();

            HorizontalOptions = LayoutOptions.FillAndExpand;
            VerticalOptions = LayoutOptions.FillAndExpand;

            RowSpacing = 0;
            RowDefinitions = new RowDefinitionCollection
            {
                new RowDefinition(){Height=GridLength.Auto},
                new RowDefinition(){Height=GridLength.Star},
            };

            _itemsHost = new Grid
            {
                ColumnSpacing = 0
            };
            Children.Add(_itemsHost);

            _tabContent = new CarouselView
            {
                Loop = false,
                BackgroundColor = Color.Transparent,
                ItemsSource = Items.Where(t => t.Content is not null),
                ItemTemplate = new DataTemplate(() =>
                {
                    var tabViewItemContent = new ContentView();
                    tabViewItemContent.SetBinding(ContentView.ContentProperty, "Content");
                    return tabViewItemContent;
                }),
                HorizontalScrollBarVisibility = ScrollBarVisibility.Never,
                VerticalScrollBarVisibility = ScrollBarVisibility.Never,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.FillAndExpand
            };
            _tabContent.CurrentItemChanged += _tabContent_CurrentItemChanged;

            if (Device.RuntimePlatform == Device.UWP)
                _tabContent.IsScrollAnimated = false;

            Children.Add(_tabContent);
            Grid.SetRow(_tabContent, 1);

            if (Device.RuntimePlatform == Device.iOS)
                _tabContent.Margin = new Thickness(-1, -1, 0, 0);

            if (Items is INotifyCollectionChanged)
                ((INotifyCollectionChanged)Items).CollectionChanged += ItemsCollectionChanged;

            BatchCommit();
        }

        public static readonly BindableProperty SelectedItemProperty = BindableProperty.Create(nameof(SelectedItem), typeof(TrnTabItem), typeof(TrnTab));

        public TrnTabItem SelectedItem
        {
            get { return (TrnTabItem)GetValue(SelectedItemProperty); }
            private set { SetValue(SelectedItemProperty, value); }
        }

        internal void UpdateSelectedTabItem(TrnTabItem selectedTabItem)
        {
            try
            {
                SetValueFromRenderer(SelectedItemProperty, selectedTabItem);

                foreach (TrnTabItem tabItem in Items)
                {
                    if (tabItem.IsSelected && tabItem != selectedTabItem)
                        tabItem.SetIsSelected(false);
                }
                _tabContent.CurrentItem = selectedTabItem;
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }


        protected override void OnParentSet()
        {
            try
            {
                base.OnParentSet();

                if (Parent is not null && SelectedItem is null)
                    Items.FirstOrDefault()?.SetIsSelected(true);
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        private void _tabContent_CurrentItemChanged(object sender, CurrentItemChangedEventArgs e)
        {
            var tabItem = (TrnTabItem)e.CurrentItem;
            if (!tabItem.IsSelected)
                tabItem.IsSelected = true; ;
        }

        public IList<TrnTabItem> Items { get; } = new ObservableCollection<TrnTabItem>();



        private void ItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            try
            {
                e.Apply(
                    insert: (item, index, b) => _itemsHost.Children.AddHorizontal((View)item),
                    removeAt: (item, index) => _itemsHost.Children.RemoveAt(index),
                    reset: () =>
                    {
                        _itemsHost.Children.Clear();
                        _itemsHost.ColumnDefinitions.Clear();

                        _itemsHost.Children.AddHorizontal(Items);
                    });
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        public void Dispose()
        {
            if (_tabContent is not null)
            {
                _tabContent.CurrentItemChanged -= _tabContent_CurrentItemChanged;
            }

            if (Items is INotifyCollectionChanged)
                ((INotifyCollectionChanged)Items).CollectionChanged -= ItemsCollectionChanged;
        }
    }
}
