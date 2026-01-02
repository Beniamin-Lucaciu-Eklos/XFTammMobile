using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using System.Linq;
using TammMobile.Comm.Dlms.Attributes.DlmsBase;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Helper;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris
{
    public class DemandActiveEnergyImportScalerForActaris : ScalerUnitAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DEMAND_ACTIVE_ENERGY_IMPORT_SCALER };

        public DemandActiveEnergyImportScalerForActaris(ITMDevice device)
            : base(new byte[] { 0, 0, 99, 128, 1, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DemandActiveEnergyImportScalerForActaris), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {

            sbyte scaler = GetAskScaler(value);

            SetValue(new DLMSScalerUnit(scaler, DLMSUnit.None));
        }

        private sbyte GetAskScaler(object value)
        {
            string[] OBISAspected = new string[] { "0101011B00FF", "0101051B00FF", "0101081B00FF", "0101021B00FF", "0101061B00FF", "0101071B00FF", "0101031B00FF", "0101041B00FF" };


            DlmsData[] dlmsDataArray = (DlmsData[])value;

            DlmsReceivedData vector = DlmsConversions.CreateDlmsReceivedData(DlmsDataType.Array, dlmsDataArray);
            var oVector = vector.dlmsValueAndType.GetAllChildren();
            //DlmsValueAndType[] oVector1 = (DlmsValueAndType[])bo[0].value;
            // return 0;
            if (oVector.Length == 1)
            {
                DlmsValueAndType[] oVector1 = (DlmsValueAndType[])oVector[0].value;
                byte[] ObisGet = (byte[])oVector1[0].value;
                string OBISFromMeter = StringByteHelper.ByteArrayToString(ObisGet);

                if (!OBISAspected.Contains(OBISFromMeter))
                {
                    throw new System.FormatException();
                }

                DlmsValueAndType[] oScalerUnit = (DlmsValueAndType[])oVector1[1].value;
                sbyte scaler = (sbyte)oScalerUnit[0].value;
                return scaler;
            }
            else
            {

                throw new System.FormatException();
            }
        }


        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.DemandActiveEnergyImportScaler.SetValue(Value.Scaler, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.DemandActiveEnergyImportScaler.Invalidate(exInvalidate);
        }
    }
}