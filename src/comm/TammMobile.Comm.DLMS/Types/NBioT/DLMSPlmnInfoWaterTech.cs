using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.NBioT
{
    public class DLMSPlmnInfoWatertech
    {
        public uint Plmn { get; set; }

        public string PDP { get; set; }

        public ushort Earfcn { get; set; }

        public byte EDRx { get; set; }

        public ushort T3412 { get; set; }

        public ushort T3324 { get; set; }

        public byte Ptw { get; set; }

        public byte EnergyStrategy { get; set; }

        public bool IsPlmnQualityValid => Plmn == 0 || (20201 < Plmn && Plmn < 732123);

        private static object[] _originalRawValue;
        private static object[] _changeRawValue = new object[8];

        private DLMSPlmnInfoWatertech(object rawValue)
        {
            _originalRawValue = (object[])rawValue;
        }

        public static DLMSPlmnInfoWatertech FromRawValue(object rawValue)
        {
            DLMSPlmnInfoWatertech value = new DLMSPlmnInfoWatertech(rawValue);
            value.Plmn = ((DlmsDoubleLongUnsigned)_originalRawValue[0]).Value;
            value.PDP = ((DlmsVisibleString)_originalRawValue[1]).Value;
            value.Earfcn = ((DlmsLongUnsigned)_originalRawValue[2]).Value;
            value.EDRx = ((DlmsUnsigned)_originalRawValue[3]).Value;
            value.T3412 = ((DlmsLongUnsigned)_originalRawValue[4]).Value;
            value.T3324 = ((DlmsLongUnsigned)_originalRawValue[5]).Value;
            value.Ptw = ((DlmsUnsigned)_originalRawValue[6]).Value;
            value.EnergyStrategy = ((DlmsUnsigned)_originalRawValue[7]).Value;

            return value;
        }

        public static DLMSPlmnInfoWatertech ToNewRawValue(uint plmn)
        {
            _changeRawValue[0] = new DlmsDoubleLongUnsigned(plmn);
            _changeRawValue[1] = _originalRawValue[1];
            _changeRawValue[2] = _originalRawValue[2];
            _changeRawValue[3] = _originalRawValue[3];
            _changeRawValue[4] = _originalRawValue[4];
            _changeRawValue[5] = _originalRawValue[5];
            _changeRawValue[6] = _originalRawValue[6];
            _changeRawValue[7] = _originalRawValue[7];

            return new DLMSPlmnInfoWatertech(_changeRawValue);
        }

        public DlmsData ToDLMSStructure()
        {
            return new DlmsStruct((DlmsData)_changeRawValue[0],
                                  (DlmsData)_changeRawValue[1],
                                  (DlmsData)_changeRawValue[2],
                                  (DlmsData)_changeRawValue[3],
                                  (DlmsData)_changeRawValue[4],
                                  (DlmsData)_changeRawValue[5],
                                  (DlmsData)_changeRawValue[6],
                                  (DlmsData)_changeRawValue[7]);
        }

        public object ToRawValue()
        {
            object[] rawDataParts = (object[])_originalRawValue;
            return _originalRawValue;
        }

        public TammDeviceValueException PlmnQualityException { get { return TammCriticalDeviceValueException.CreateOrNull(!this.IsPlmnQualityValid, Plmn.GetPlmnQualityDescription()); } }
    }
}
