using System;
using TammMobile.Core.Devices;

namespace TammMobile.Core.Devices.Types
{
    public class EnergyTraceSample : EnergyValue
    {
        public TammDeviceFieldModelParam type;
        public LogPhase phase;
        private bool? isValid;

        public EnergyTraceSample()
        {
            this.type = TammDeviceFieldModelParam.Undefined;
            this.phase = null;
            this.isValid = null;

            this.um = UnitMeasure.Undefined;
            this.Value = null;
        }

        public EnergyTraceSample(TammDeviceFieldModelParam type, LogPhase phase, UnitMeasure um, double? value)
        {
            this.type = type;
            this.phase = phase;
            this.isValid = true;

            this.um = um;
            this.Value = value;
        }

        public EnergyTraceSample(TammDeviceFieldModelParam type, LogPhase phase, UnitMeasure um, double? value, bool isValid)
            : base(um, value)
        {
            this.type = type;
            this.phase = phase;
            this.isValid = isValid;
        }

        public TammDeviceFieldModelParam getType()
        {
            return type;
        }

        public void setType(TammDeviceFieldModelParam type)
        {
            this.type = type;
        }

        public LogPhase getPhase()
        {
            return phase;
        }

        public void setPhase(LogPhase phase)
        {
            this.phase = phase;
        }

        public bool? getIsValid()
        {
            return isValid;
        }

        public void setValidity(bool? isValid)
        {
            this.isValid = isValid;
        }

        public new string toString()
        {
            try
            {
                return String.Format("EnergyTraceSample : type=%s; Phase=%s; %s", type, phase, base.toString());

            }
            catch (Exception)
            {
                //intentionally not rethrown
                return this.GetType().Name + " ToString FAILED";
            }
        }
    }
}
