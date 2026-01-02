using System;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries
{
    public partial class Fonts : ResourceDictionary
    {
        private static readonly Lazy<Fonts> _instance = new Lazy<Fonts>(() => new Fonts());
        public static Fonts Instance => _instance.Value;

        public const string IconsFontFamilyKey = "IconsFontFamily";

        private Fonts()
        {
            InitializeComponent();
        }

        public string IconsFontFamily
        {
            get => (string)this[IconsFontFamilyKey];
            set => this.SetItem(IconsFontFamilyKey, value);
        }
    }
}