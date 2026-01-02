using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Methods
{
    public abstract class BatteryChangeMethod : CtrDeviceField<BatteryChangeSettings>
    {
        protected int BATTERY_NOT_IMPLEMENTED = 0;

        public BatteryChangeMethod(CtrObj objID, ITMDevice device, MicroOperationParam microoperation, TammDeviceFieldModelParam[] supportedModelParams)
            : base(objID, device, microoperation, supportedModelParams)
        {
        }

        protected abstract int M1Type { get; }

        protected abstract int M2Type { get; }

        protected abstract int M3Type { get; }

        protected abstract int M4Type { get; }

        protected abstract int M1Number { get; }

        protected abstract int M2Number { get; }

        protected abstract int M3Number { get; }

        protected abstract int M4Number { get; }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            //nothing to do here
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (valuesForWriting.BatteryChangeSettings != null && valuesForWriting.BatteryChangeSettings.Value != null)
                SetValue(valuesForWriting.BatteryChangeSettings.Value);
            else
                SetValue(new BatteryChangeSettings());
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = string.Empty;
            return descriptiveValue;
        }

        public override BatteryChangeSettings Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            List<InfoSosBat> batteries = new List<InfoSosBat>();

            List<(int, int)> supportedBatteries = new List<(int, int)>
            {
                {new (M1Type, M1Number) },
                {new (M2Type, M2Number) },
                {new (M3Type, M3Number) },
                {new (M4Type, M4Number) },
            }
            .ToList();

            foreach (var supportedBattery in supportedBatteries)
            {
                var battery = new InfoSosBat((byte)supportedBattery.Item1, (byte)(supportedBattery.Item2));
                batteries.Add(battery);
            }

            return batteries.ToArray();
        }
    }
}