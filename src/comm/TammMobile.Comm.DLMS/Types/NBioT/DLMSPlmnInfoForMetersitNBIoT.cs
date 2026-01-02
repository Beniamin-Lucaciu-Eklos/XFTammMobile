namespace TammMobile.Comm.Dlms.Types.NBioT
{
    public class DLMSPlmnInfoForMetersitNBIoT
    {
        public uint Plmn { get; set; }

        public string PDP { get; set; }

        public ushort Earfcn { get; set; }

        public byte EDRx { get; set; }

        public uint T3412 { get; set; }

        public ushort T3324 { get; set; }

        public byte Ptw { get; set; }

        public byte EnergyStrategy { get; set; }

        public bool IsPlmnQualityValid => Plmn == 0 || (20201 < Plmn && Plmn < 732123);

        private static object[] _originalRawValue;
        private static object[] _changeRawValue = new object[8];

        private DLMSPlmnInfoForMetersitNBIoT(object rawValue)
        {
            _originalRawValue = (object[])rawValue;
        }

        public static DLMSPlmnInfoForMetersitNBIoT FromRawValue(object rawValue)
        {
            DLMSPlmnInfoForMetersitNBIoT value = new DLMSPlmnInfoForMetersitNBIoT(rawValue);
            value.Plmn = ((Tsm.Dlms.Type.DlmsDoubleLongUnsigned)_originalRawValue[0]).Value;
            value.PDP = ((Tsm.Dlms.Type.DlmsVisibleString)_originalRawValue[1]).Value.ToString();
            value.Earfcn = ((Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[2]).Value;
            value.EDRx = ((Tsm.Dlms.Type.DlmsEnum)_originalRawValue[3]).Value;
            value.T3412 = ((Tsm.Dlms.Type.DlmsDoubleLongUnsigned)_originalRawValue[4]).Value;
            value.T3324 = ((Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[5]).Value;
            value.Ptw = ((Tsm.Dlms.Type.DlmsEnum)_originalRawValue[6]).Value;
            value.EnergyStrategy = ((Tsm.Dlms.Type.DlmsEnum)_originalRawValue[7]).Value;

            return value;
        }

        public static DLMSPlmnInfoForMetersitNBIoT ToNewRawValue(uint plmn)
        {
            _changeRawValue[0] = plmn;
            _changeRawValue[1] = ((Tsm.Dlms.Type.DlmsVisibleString)_originalRawValue[1]).Value.ToString();
            _changeRawValue[2] = ((Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[2]).Value;
            _changeRawValue[3] = ((Tsm.Dlms.Type.DlmsEnum)_originalRawValue[3]).Value;
            _changeRawValue[4] = ((Tsm.Dlms.Type.DlmsDoubleLongUnsigned)_originalRawValue[4]).Value;
            _changeRawValue[5] = ((Tsm.Dlms.Type.DlmsLongUnsigned)_originalRawValue[5]).Value;
            _changeRawValue[6] = ((Tsm.Dlms.Type.DlmsEnum)_originalRawValue[6]).Value;
            _changeRawValue[7] = ((Tsm.Dlms.Type.DlmsEnum)_originalRawValue[7]).Value;

            return new DLMSPlmnInfoForMetersitNBIoT(_changeRawValue);
        }

        public Tsm.Dlms.Type.DlmsData ToDLMSStructure()
        {
            object[] rawValue = new object[8];

            rawValue[0] = new Tsm.Dlms.Type.DlmsDoubleLongUnsigned((uint)_changeRawValue[0]);
            rawValue[1] = new Tsm.Dlms.Type.DlmsVisibleString(_originalRawValue[1].ToString());
            rawValue[2] = new Tsm.Dlms.Type.DlmsLongUnsigned((ushort)_originalRawValue[2]);
            rawValue[3] = new Tsm.Dlms.Type.DlmsEnum((byte)_originalRawValue[3]);
            rawValue[4] = new Tsm.Dlms.Type.DlmsDoubleLongUnsigned((uint)_originalRawValue[4]);
            rawValue[5] = new Tsm.Dlms.Type.DlmsLongUnsigned((ushort)_originalRawValue[5]);
            rawValue[6] = new Tsm.Dlms.Type.DlmsEnum((byte)_originalRawValue[6]);
            rawValue[7] = new Tsm.Dlms.Type.DlmsEnum((byte)_originalRawValue[7]);

            return new Tsm.Dlms.Type.DlmsStruct((Tsm.Dlms.Type.DlmsData)rawValue[0],
                                                (Tsm.Dlms.Type.DlmsData)rawValue[1],
                                                (Tsm.Dlms.Type.DlmsData)rawValue[2],
                                                (Tsm.Dlms.Type.DlmsData)rawValue[3],
                                                (Tsm.Dlms.Type.DlmsData)rawValue[4],
                                                (Tsm.Dlms.Type.DlmsData)rawValue[5],
                                                (Tsm.Dlms.Type.DlmsData)rawValue[6],
                                                (Tsm.Dlms.Type.DlmsData)rawValue[7]);
        }

        public object ToRawValue()
        {
            object[] rawDataParts = (object[])_originalRawValue;
            return _originalRawValue;
        }
    }
}
