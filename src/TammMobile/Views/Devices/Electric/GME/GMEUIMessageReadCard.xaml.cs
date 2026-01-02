using System;
using System.Windows.Input;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Devices.Electric.GME
{
    public partial class GMEUIMessageReadCard : TrnCard
    {
        public GMEUIMessageReadCard()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty TitleProperty =
            BindableProperty.Create(nameof(Title), typeof(string), typeof(GMEUIMessageReadCard), default(string));

        public static readonly BindableProperty MessageProperty =
            BindableProperty.Create(nameof(Message), typeof(string), typeof(GMEUIMessageReadCard), default(string));

        public static readonly BindableProperty CommandProperty =
            BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(GMEUIMessageReadCard), default(ICommand));

        public static readonly BindableProperty ContentBackgroundColorProperty =
            BindableProperty.Create(nameof(ContentBackgroundColor), typeof(Color), typeof(GMEUIMessageReadCard), Color.Transparent);

        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        public string Message
        {
            get { return (string)GetValue(MessageProperty); }
            set { SetValue(MessageProperty, value); }
        }

        public ICommand Command
        {
            get { return (ICommand)GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }

        public Color ContentBackgroundColor
        {
            get { return (Color)GetValue(ContentBackgroundColorProperty); }
            set { SetValue(ContentBackgroundColorProperty, value); }
        }
    }
}