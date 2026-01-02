using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.App;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    [ContentProperty(nameof(Items))]
    public partial class TrnCardStack : TemplatedView
    {
        private StackLayout ItemsHost => Children[0].FindByName<StackLayout>("_itemsHost");

        public TrnCardStack()
        {
            InitializeComponent();

            ((INotifyCollectionChanged)Items).CollectionChanged += ItemsCollectionChanged;
        }

        private void ItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            try
            {
                e.Apply(
                    insert: (item, index, b) => ItemsHost.Children.Add((View)item),
                    removeAt: (item, index) => ItemsHost.Children.RemoveAt(index),
                    reset: () =>
                    {
                        ItemsHost.Children.Clear();
                        foreach (TrnCard itemView in Items)
                            ItemsHost.Children.Add(itemView);
                    });
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        public IList<TrnCard> Items { get; } = new ObservableCollection<TrnCard>();
    }
}