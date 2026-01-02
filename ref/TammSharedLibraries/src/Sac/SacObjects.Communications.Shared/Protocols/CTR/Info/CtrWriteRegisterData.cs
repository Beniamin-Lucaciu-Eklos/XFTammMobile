namespace SACObjects.Communications.Protocols;

public abstract class CtrBaseWriteRegisterData : GeneralPacket
{
    protected CtrBaseWriteRegisterData(int arrayLength)
        : base(arrayLength)
    {
    }

    public abstract byte byNrObj { get; set; }
    public abstract byte[] byPASSW { set; }
    public abstract byte byPSES { get; set; }
    public abstract byte byTypeAttw { get; set; }
    public abstract byte byWDB { get; set; }
    public abstract byte[] byDV { set; }

    public abstract int GetWObjectsLength();
    public abstract void SetWData(byte[] wdata, int indexInWObjectsArray);
    public abstract void SetWObjectsElementAtIndex(byte value, int indexInWObjectsArray);
}

public class CtrV2WriteRegisterData : CtrBaseWriteRegisterData
{
    public CtrV2WriteRegisterData()
        : base(130)
    {
    }

    public override byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }

    public override byte[] byDV { set => _ = value; }

    public override byte byPSES { get { return GetByte(6); } set { SetByte(value, 6); } }
    public override byte byNrObj { get { return GetByte(7); } set { SetByte(value, 7); } }
    public override byte byTypeAttw { get { return GetByte(8); } set { SetByte(value, 8); } }

    public override byte byWDB { get; set; }

    //public byte[] wObjects { /* get { return getByteArray(9, 120); } */ set { setByteArray(value, 9, 120); } }
    //public byte byAWCKS { get { return getByte(129); } set { setByte(value, 129); } }

    public override int GetWObjectsLength()
    {
        return 120;
    }

    public override void SetWObjectsElementAtIndex(byte value, int indexInWObjectsArray)
    {
        SetByte(value, 9 + indexInWObjectsArray);
    }

    public override void SetWData(byte[] wdata, int indexInWObjectsArray)
    {
        SetByteArray(wdata, 9 + indexInWObjectsArray, wdata.Length);
    }
}

public class CtrV8WriteRegisterData : CtrBaseWriteRegisterData
{
    public CtrV8WriteRegisterData()
        : base(128)
    {
    }

    public override byte[] byPASSW { /* get { return getByteArray(0, 6); } */ set { SetByteArray(value, 0, 6); } }
    public override byte[] byDV { /* get { return getByteArray(6, 3); } */ set { SetByteArray(value, 6, 3); } }

    public override byte byWDB { get { return GetByte(9); } set { SetByte(value, 9); } }
    public override byte byPSES { get { return GetByte(10); } set { SetByte(value, 10); } }
    public override byte byNrObj { get { return GetByte(11); } set { SetByte(value, 11); } }
    public override byte byTypeAttw { get { return GetByte(12); } set { SetByte(value, 12); } }

    //public byte[] wObjects { /* get { return getByteArray(13, 115); } */ set { setByteArray(value, 13, 115); } }

    public override int GetWObjectsLength()
    {
        return 115;
    }

    public override void SetWObjectsElementAtIndex(byte value, int indexInWObjectsArray)
    {
        SetByte(value, 13 + indexInWObjectsArray);
    }

    public override void SetWData(byte[] wdata, int indexInWObjectsArray)
    {
        SetByteArray(wdata, 13 + indexInWObjectsArray, wdata.Length);
    }
}
