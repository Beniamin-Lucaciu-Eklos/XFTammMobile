using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Types.NBioT
{
    public class DLMSPlmnInfo
    {
        public uint Plmn { get; set; }

        public string PDP { get; set; }

        public ushort Earfcn { get; set; }

        public byte EDRx { get; set; }

        public ushort T3412 { get; set; }

        public ushort T3324 { get; set; }

        public byte Ptw { get; set; }

        public byte EnergyStrategy { get; set; }

        public byte Band { get; set; }

        public bool IsPlmnQualityValid => Plmn == 0 || (Plmn >= 20201 && Plmn <= 732123);

        private static object[] _originalRawValue;
        private static object[] _changeRawValue;

        private DLMSPlmnInfo(object rawValue)
        {
            _originalRawValue = (object[])rawValue;

            Plmn = ((Tsm.Dlms.Type.DlmsDoubleLongUnsigned)_originalRawValue[0]).Value;
            PDP = ((Tsm.Dlms.Type.DlmsVisibleString)_originalRawValue[1]).Value;
            Earfcn = ((Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[2]).Value;
            EDRx = ((Tsm.Dlms.Type.DlmsEnum)_originalRawValue[3]).Value;
            T3412 = ((Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[4]).Value;
            T3324 = ((Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[5]).Value;
            Ptw = ((Tsm.Dlms.Type.DlmsEnum)_originalRawValue[6]).Value;
            EnergyStrategy = ((Tsm.Dlms.Type.DlmsEnum)_originalRawValue[7]).Value;

            if (_originalRawValue.Length > 8)
                Band = ((Tsm.Dlms.Type.DlmsEnum)_originalRawValue[8]).Value;
        }

        public static DLMSPlmnInfo FromRawValue(object rawValue)
        {
            DLMSPlmnInfo value = new DLMSPlmnInfo(rawValue);
            return value;
        }

        public static DLMSPlmnInfo ToNewRawValue(uint plmn)
        {
            _changeRawValue = new object[_originalRawValue.Length];

            _changeRawValue[0] = new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(plmn);
            _changeRawValue[1] = _originalRawValue[1];
            _changeRawValue[2] = _originalRawValue[2];
            _changeRawValue[3] = _originalRawValue[3];
            _changeRawValue[4] = _originalRawValue[4];
            _changeRawValue[5] = _originalRawValue[5];
            _changeRawValue[6] = _originalRawValue[6];
            _changeRawValue[7] = _originalRawValue[7];
            if (_originalRawValue.Length > 8)
                _changeRawValue[8] = _originalRawValue[8];

            return new DLMSPlmnInfo(_changeRawValue);
        }

        public Tsm.Dlms.Type.DlmsStruct ToDLMSStructure()
        {
            return new Tsm.Dlms.Type.DlmsStruct
            (
                (Tsm.Dlms.Type.DlmsDoubleLongUnsigned)_changeRawValue[0],
                new Tsm.Dlms.Type.DlmsVisibleString(((Tsm.Dlms.Type.DlmsVisibleString)_originalRawValue[1]).Value.RemoveNullTerminator()),
                (Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[2],
                (Tsm.Dlms.Type.DlmsEnum)_originalRawValue[3],
                (Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[4],
                (Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[5],
                (Tsm.Dlms.Type.DlmsEnum)_originalRawValue[6],
                (Tsm.Dlms.Type.DlmsEnum)_originalRawValue[7]
            );
        }

        public Tsm.Dlms.Type.DlmsStruct ToDLMSUniTS13Structure()
        {
            return new Tsm.Dlms.Type.DlmsStruct
            (
                (Tsm.Dlms.Type.DlmsDoubleLongUnsigned)_changeRawValue[0],
                new Tsm.Dlms.Type.DlmsVisibleString(((Tsm.Dlms.Type.DlmsVisibleString)_originalRawValue[1]).Value.RemoveNullTerminator()),
                (Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[2],
                (Tsm.Dlms.Type.DlmsEnum)_originalRawValue[3],
                (Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[4],
                (Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[5],
                (Tsm.Dlms.Type.DlmsEnum)_originalRawValue[6],
                (Tsm.Dlms.Type.DlmsEnum)_originalRawValue[7],
                (Tsm.Dlms.Type.DlmsEnum)_originalRawValue[8]
            );
        }

        public TammDeviceValueException PlmnQualityException { get { return TammCriticalDeviceValueException.CreateOrNull(!this.IsPlmnQualityValid, Plmn.GetPlmnQualityDescription()); } }
    }
}
