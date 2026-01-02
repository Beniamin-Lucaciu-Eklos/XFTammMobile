using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using System;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Methods
{
    public class ValveStateDeviceFieldMethod : CtrDeviceField<bool>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT };

        public ValveStateDeviceFieldMethod(ITMDevice device)
            : base(CtrObj.ValveCommand, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveStateDeviceFieldMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.ValveState.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), ValueException);
        }

        public override bool Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            //"CC;GF;202206270000;202206300000;false;666666"		
            DateTime currTime = DateTime.Now;
            string separator = ";";

            string com = Value ? "AR" : "CC";
            string motivo = Value ? "ND" : "SI";
            string trySwitch = "false";
            string pssw = "666666";

            string AA_s = currTime.Year.ToString();
            string MM_s = "01";
            string GG_s = "01";
            string hh_s = currTime.Hour.ToString().PadLeft(2, '0');
            string mm_s = (currTime.Minute + 1).ToString().PadLeft(2, '0'); 

            string dataStart = AA_s + MM_s + GG_s + hh_s + mm_s;

            string AA_e = currTime.Year.ToString();
            string MM_e = (currTime.Month + 1).ToString().PadLeft(2, '0');
            string GG_e = currTime.Day.ToString().PadLeft(2, '0');
            string hh_e = currTime.Hour.ToString().PadLeft(2, '0');
            string mm_e = (currTime.Minute + 5).ToString().PadLeft(2, '0');

            string dataEnd = AA_e + MM_e + GG_e + hh_e + mm_e;

            ICtrBaseStrategy strategy = layer.GetStrategy();
            string stringValue = com + separator + motivo + separator + dataStart + separator + dataEnd + separator + trySwitch + separator + pssw;
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, stringValue);
            return ctrValue;
        }
    }
}