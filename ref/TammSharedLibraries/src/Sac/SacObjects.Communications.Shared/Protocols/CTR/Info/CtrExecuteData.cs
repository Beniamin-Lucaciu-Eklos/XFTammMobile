namespace SACObjects.Communications.Protocols
{
    //Qui una dimensione non combacia
    public class CtrV8ExecuteData : GeneralPacket
    {
        public CtrV8ExecuteData() : base(128)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }
        public byte[] byDV { /* get { return getByteArray(6, 3); } */ set { SetByteArray(value, 6, 3); } }

        public byte byWDB { get { return GetByte(9); } set { SetByte(value, 9); } }

        public ushort wIdObj { get { return GetUshort(10); } set { SetUshort(value, 10); } }

        public void SetFData(byte[] fdata)
        {
            SetByteArray(fdata, 12, fdata.Length);
        }
    }

    public class CtrV2ExecuteData : GeneralPacket
    {
        public CtrV2ExecuteData() : base(130)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }

        public byte byPSES { get { return GetByte(6); } set { SetByte(value, 6); } }

        public ushort wIdObj { get { return GetUshort(7); } set { SetUshort(value, 7); } }

        public byte[] byDV { set => throw new System.NotImplementedException(); }
        public byte byWDB { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

        public void SetFData(byte[] fdata)
        {
            SetByteArray(fdata, 9, fdata.Length);
        }
    }

    public class CtrSmsExecuteData : GeneralPacket
    {
        public CtrSmsExecuteData() : base(128)
        {
        }

        public byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }

        public byte byPSES { get { return GetByte(6); } set { SetByte(value, 6); } }

        public ushort wIdObj { get { return GetUshort(7); } set { SetUshort(value, 7); } }

        public byte[] byDV { set => throw new System.NotImplementedException(); }
        public byte byWDB { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

        public void SetFData(byte[] fdata)
        {
            SetByteArray(fdata, 9, fdata.Length);
        }
    }
}
