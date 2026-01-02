using System.Collections;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TammMobile.Resources;
using TammMobile.Views.Controls.Historical.ItemTemplates;
using Xamarin.Forms;

namespace TammMobile.Views.Controls.Historical
{
    public partial class TMHistoricalList : CollectionView
    {
        public TMHistoricalList()
        {
            InitializeComponent();

            ItemTemplate = new DataTemplate(() =>
            {
                return new LogbookItemTemplate(PathDescription, PathTimeStamp, PathCount);
            });
        }

        public static BindableProperty HistoricalItemTemplateKindProperty = BindableProperty.Create(nameof(TMHistoricalItemTemplateKind), typeof(TMHistoricalItemTemplateKind), typeof(CollectionView), TMHistoricalItemTemplateKind.Totalizer, propertyChanged: HistoricalItemTemplateKindChanged);
        
        private static void HistoricalItemTemplateKindChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ((TMHistoricalList)bindable).UpdateItemTemplate();
        }

        public void UpdateItemTemplate()
        {
            switch (HistoricalItemTemplateKind)
            {
                case TMHistoricalItemTemplateKind.Logbook:
                    ItemTemplate = new DataTemplate(() =>
                    {
                        return new LogbookItemTemplate(PathDescription, PathTimeStamp, PathCount);
                    });
                    break;
                case TMHistoricalItemTemplateKind.Totalizer:
                    ItemTemplate = new DataTemplate(() =>
                    {
                        return new TotalizerItemTemplate(PathDescription, PathTimeStamp);
                    });
                    break;
                case TMHistoricalItemTemplateKind.DataArchive:
                    ItemTemplate = new DataTemplate(() =>
                    {
                        return new DataArchiveItemTemplate(PathDescription, PathTimeStamp, PathCount, CommandDetails, CommandDelete);
                    });
                    break;
            }
        }

        public TMHistoricalItemTemplateKind HistoricalItemTemplateKind
        {
            get { return (TMHistoricalItemTemplateKind)GetValue(HistoricalItemTemplateKindProperty); }
            set { SetValue(HistoricalItemTemplateKindProperty, value); }
        }

        public static readonly BindableProperty CommandDetailsProperty = BindableProperty.Create(nameof(CommandDetails), typeof(ICommand), typeof(TMHistoricalList), propertyChanged: CommandDetailsChanged);
        public ICommand CommandDetails
        {
            get { return (ICommand)GetValue(CommandDetailsProperty); }
            set { SetValue(CommandDetailsProperty, value); }
        }
        private static void CommandDetailsChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ((TMHistoricalList)bindable).UpdateItemTemplate();
        }

        public static readonly BindableProperty CommandDeleteProperty = BindableProperty.Create(nameof(CommandDelete), typeof(ICommand), typeof(TMHistoricalList), propertyChanged: CommandDeleteChanged);
        public ICommand CommandDelete
        {
            get { return (ICommand)GetValue(CommandDeleteProperty); }
            set { SetValue(CommandDeleteProperty, value); }
        }
        private static void CommandDeleteChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ((TMHistoricalList)bindable).UpdateItemTemplate();
        }

        public static readonly BindableProperty PathCountStampProperty = BindableProperty.Create(nameof(PathCount), typeof(string), typeof(TMHistoricalList), propertyChanged: PathCountChanged);
        public string PathCount
        {
            get { return (string)GetValue(PathCountStampProperty); }
            set { SetValue(PathCountStampProperty, value); }
        }

        private static void PathCountChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ((TMHistoricalList)bindable).UpdateItemTemplate();
        }

        public static readonly BindableProperty PathTimeStampProperty = BindableProperty.Create(nameof(PathTimeStamp), typeof(string), typeof(TMHistoricalList), propertyChanged: PathTimeStampChanged);
        public string PathTimeStamp
        {
            get { return (string)GetValue(PathTimeStampProperty); }
            set { SetValue(PathTimeStampProperty, value); }
        }

        private static void PathTimeStampChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ((TMHistoricalList)bindable).UpdateItemTemplate();
        }

        public static readonly BindableProperty HeaderHideProperty = BindableProperty.Create(nameof(HeaderHide), typeof(bool), typeof(TMHistoricalList), false);
        public bool HeaderHide
        {
            get { return (bool)GetValue(HeaderHideProperty); }
            set { SetValue(HeaderHideProperty, value); }
        }

        public static readonly BindableProperty PathDescriptionProperty = BindableProperty.Create(nameof(PathDescription), typeof(string), typeof(TMHistoricalList), propertyChanged: PathDescriptionChanged);
        public string PathDescription
        {
            get { return (string)GetValue(PathDescriptionProperty); }
            set { SetValue(PathDescriptionProperty, value); }
        }

        private static void PathDescriptionChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ((TMHistoricalList)bindable).UpdateItemTemplate();
        }

        protected override void OnPropertyChanging([CallerMemberName] string propertyName = null)
        {
            base.OnPropertyChanging(propertyName);
            switch (propertyName)
            {
                case nameof(ItemsSource):
                    if (ItemsSource is not null && ItemsSource is INotifyCollectionChanged)
                        ((INotifyCollectionChanged)ItemsSource).CollectionChanged -= TrnList_CollectionChanged;
                    break;
            }
        }

        protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            switch (propertyName)
            {
                case nameof(ItemsSource):
                    TrnList_CollectionChanged(null, null);
                    if (ItemsSource is not null && ItemsSource is INotifyCollectionChanged)
                        ((INotifyCollectionChanged)ItemsSource).CollectionChanged += TrnList_CollectionChanged;
                    break;
                case nameof(HeaderHide):
                    if (HeaderHide)
                        Header = null;
                    break;
            }
        }

        private void TrnList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            var count = ItemsSource is null ? 0 : ((IList)ItemsSource).Count;
            lblItemCount.Text = $"{count} {"ElementiLetti".GetClientResource()}";
        }
    }
}