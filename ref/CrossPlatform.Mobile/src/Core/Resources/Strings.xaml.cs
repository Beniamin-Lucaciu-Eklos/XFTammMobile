using System;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries
{
    public partial class Strings : ResourceDictionary
    {
        private static readonly Lazy<Strings> _instance = new Lazy<Strings>(() => new Strings());
        public static Strings Instance => _instance.Value;

        public const string CancelStringKey = "CancelString";
        public const string OKStringKey = "OKString";
        public const string YesStringKey = "YesString";
        public const string NoStringKey = "NoString";
        public const string ClearStringKey = "ClearString";

        private Strings()
        {
            InitializeComponent();
        }

        public string CancelString
        {
            get => (string)this[CancelStringKey];
            set => this.SetItem(CancelStringKey, value);
        }

        public string OKString
        {
            get => (string)this[OKStringKey];
            set => this.SetItem(OKStringKey, value);
        }

        public string YesString
        {
            get => (string)this[YesStringKey];
            set => this.SetItem(YesStringKey, value);
        }

        public string NoString
        {
            get => (string)this[NoStringKey];
            set => this.SetItem(NoStringKey, value);
        }

        public string ClearString
        {
            get => (string)this[ClearStringKey];
            set => this.SetItem(ClearStringKey, value);
        }
    }
}