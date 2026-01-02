using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public abstract class IEC21MetersitVolumeAttribute : IEC21TMDeviceField<double>
    {
        protected UnitMeasure _unitMeasure;

        public IEC21MetersitVolumeAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, "1", device, modelParams)
        {
        }

        protected override void OnAcquireValue(string[] value)
        {
            string textValue = value[0];
            int conversionfactor;

            if (textValue.Contains(IEC21Helper.IECFieldsSeparator))
            {
                string[] textValues = textValue.Split(IEC21Helper.IECFieldsSeparator);

                textValue = textValues[0]?.Replace(",", ".");

                string unitMeasure = textValues[1]?.ToLower();

                switch (unitMeasure)
                {
                    case IEC21Helper.UmML:
                        _unitMeasure = UnitMeasure.ML;
                        conversionfactor = IEC21Helper.MLtoMCConversionFactor;
                        break;

                    case IEC21Helper.UmL:
                        _unitMeasure = UnitMeasure.L;
                        conversionfactor = IEC21Helper.LtoMCConversionFactor;
                        break;

                    default:
                        _unitMeasure = UnitMeasure.Mc;
                        conversionfactor = 0;
                        break;
                }
            }
            else
            {
                Match match = Regex.Match(textValue, @"^[0-9]*\.?[0-9]+");

                if (match.Success)
                    textValue = match.Value;

                _unitMeasure = UnitMeasure.Mc;
                conversionfactor = 0;
            }

            double parsedValue = textValue.TryParseAsDouble(CultureInfo.InvariantCulture) ?? 0;
            Value = parsedValue * Math.Pow(10, -(conversionfactor));
        }

        public override double Value { get; protected set; }
    }
}