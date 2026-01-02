using System;
using Terranova.CrossPlatform.Mobile.Core.Converters;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries
{
    public partial class Converters : ResourceDictionary
    {
        private static readonly Lazy<Converters> _instance = new Lazy<Converters>(() => new Converters());
        public static Converters Instance => _instance.Value;

        public const string ValidationResultToVisibleConverterKey = "ValidationResultToVisibleConverter";
        public const string ValidationResultToColorConverterKey = "ValidationResultToColorConverter";
        public const string ValidationResultToLabelConverterKey = "ValidationResultToLabelConverter";
        public const string ObjectToBoolConverterKey = "ObjectToBoolConverter";
        public const string InverseBoolConverterKey = "InverseBoolConverter";
        public const string StringToIsVisibleConverterKey = "StringToIsVisibleConverter";
        public const string DummyConverterKey = "DummyConverter";

        private Converters()
        {
            InitializeComponent();
        }

        public TrnValidationResultToVisibleConverter ValidationResultToVisibleConverter
        {
            get => (TrnValidationResultToVisibleConverter)this[ValidationResultToVisibleConverterKey];
            set => this.SetItem(ValidationResultToVisibleConverterKey, value);
        }

        public TrnValidationResultToColorConverter ValidationResultToColorConverter
        {
            get => (TrnValidationResultToColorConverter)this[ValidationResultToColorConverterKey];
            set => this.SetItem(ValidationResultToColorConverterKey, value);
        }

        public TrnValidationResultToLabelConverter ValidationResultToLabelConverter
        {
            get => (TrnValidationResultToLabelConverter)this[ValidationResultToLabelConverterKey];
            set => this.SetItem(ValidationResultToLabelConverterKey, value);
        }

        public TrnObjectToBoolConverter ObjectToBoolConverter
        {
            get => (TrnObjectToBoolConverter)this[ObjectToBoolConverterKey];
            set => this.SetItem(ObjectToBoolConverterKey, value);
        }

        public TrnInverseBoolConverter InverseBoolConverter
        {
            get => (TrnInverseBoolConverter)this[InverseBoolConverterKey];
            set => this.SetItem(InverseBoolConverterKey, value);
        }

        public TrnStringToIsVisibleConverter StringToIsVisibleConverter
        {
            get => (TrnStringToIsVisibleConverter)this[StringToIsVisibleConverterKey];
            set => this.SetItem(StringToIsVisibleConverterKey, value);
        }

        public DummyConverter DummyConverter
        {
            get => (DummyConverter)this[DummyConverterKey];
            set => this.SetItem(DummyConverterKey, value);
        }
    }
}