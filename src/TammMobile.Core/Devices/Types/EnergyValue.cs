using System;

namespace TammMobile.Core.Devices.Types
{
    public class EnergyValue
    {
        public UnitMeasure um;
        public double? Value;

        public EnergyValue()
        {
            um = UnitMeasure.Undefined;
            Value = null;
        }

        public EnergyValue(UnitMeasure um, double? value)
        {
            this.um = um;
            this.Value = Value is not null ? Value : null;
        }

        public UnitMeasure getUm()
        {
            return um;
        }

        public void setUm(UnitMeasure um)
        {
            this.um = um;
        }

        public double? getValue()
        {
            return Value;
        }

        public void setValue(double? value)
        {
            this.Value = Value is not null ? Value : null;
        }

        public string toString()
        {
            try
            {
                return String.Format("EnergyValue: um=%s, value=%s", um, Value);

            }
            catch (Exception)
            {
                //intentionally not rethrown
                return this.GetType().Name + " ToString FAILED";
            }
        }
    }
}
