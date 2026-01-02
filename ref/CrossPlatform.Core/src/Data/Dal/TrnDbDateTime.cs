using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data
{
    [ExcludeFromCodeCoverage]
    public class TrnDbDateTime
    {
        private DateTime? _dateTimeValue;

        public TrnDbDateTime(StringDateMode dateMode)
        {
            DateMode = dateMode;
        }

        public StringDateMode DateMode { get; }

        public string TextValue
        {
            get => _dateTimeValue is not null ? _dateTimeValue.Value.GetDbValue(DateMode) : DateMode.GetMaxValue();
            set
            {
                if (!value.IsNullOrWhiteSpace() && value != DateMode.GetMaxValue() && value != DateMode.GetRetiMaxValue())
                {
                    _dateTimeValue = value.ParseDbValue(DateMode);
                }
                else
                {
                    _dateTimeValue = null;
                }
            }
        }

        public DateTime? DateTimeValue
        {
            get => _dateTimeValue;
            set
            {
                if (value.IsValid())
                {
                    _dateTimeValue = value;
                }
                else
                {
                    _dateTimeValue = null;
                }
            }
        }
    }
}