using System.Runtime.CompilerServices;
using System.Windows.Input;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Electric.GME.Read
{
    public partial class GMECurrentSessionDownloadedDataCardViewFrame : Frame
    {
        public GMECurrentSessionDownloadedDataCardViewFrame()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty TitleProperty =
          BindableProperty.Create(nameof(Title), typeof(string), typeof(GMECurrentSessionDownloadedDataCardViewFrame), default(string));

        public static readonly BindableProperty SubTitleProperty =
            BindableProperty.Create(nameof(SubTitle), typeof(string), typeof(GMECurrentSessionDownloadedDataCardViewFrame), default(string));

        public static readonly BindableProperty DateTimeAsStringProperty =
            BindableProperty.Create(nameof(DateTimeAsString), typeof(string), typeof(GMECurrentSessionDownloadedDataCardViewFrame), default(string));

        public static readonly BindableProperty CommandSearchProperty =
          BindableProperty.Create(nameof(CommandSearch), typeof(ICommand), typeof(GMECurrentSessionDownloadedDataCardViewFrame), default(ICommand));

        public static readonly BindableProperty CommandDownloadProperty =
        BindableProperty.Create(nameof(CommandDownload), typeof(ICommand), typeof(GMECurrentSessionDownloadedDataCardViewFrame), default(ICommand));

        public static readonly BindableProperty CounterBackgroundColorProperty =
         BindableProperty.Create(nameof(CounterBackgroundColor), typeof(Color), typeof(GMECurrentSessionDownloadedDataCardViewFrame), default(Color));

        public Color CounterBackgroundColor
        {
            get { return (Color)GetValue(CounterBackgroundColorProperty); }
            set { SetValue(CounterBackgroundColorProperty, value); }
        }

        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        public string SubTitle
        {
            get { return (string)GetValue(SubTitleProperty); }
            set { SetValue(SubTitleProperty, value); }
        }

        public string DateTimeAsString
        {
            get { return (string)GetValue(DateTimeAsStringProperty); }
            set { SetValue(DateTimeAsStringProperty, value); }
        }

        public ICommand CommandSearch
        {
            get { return (ICommand)GetValue(CommandSearchProperty); }
            set { SetValue(CommandSearchProperty, value); }
        }

        public ICommand CommandDownload
        {
            get { return (ICommand)GetValue(CommandDownloadProperty); }
            set { SetValue(CommandDownloadProperty, value); }
        }

        int _counter=0;
        public bool IsSearchVisible { get => _counter > 0; }
        public bool IsDownloadVisible { get => _counter <= 0; }

        protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            if (propertyName== nameof(Title))
            {
                int.TryParse(Title, out _counter);
                OnPropertyChanged(nameof(IsSearchVisible));
                OnPropertyChanged(nameof(IsDownloadVisible));
            }
        }
    }
}