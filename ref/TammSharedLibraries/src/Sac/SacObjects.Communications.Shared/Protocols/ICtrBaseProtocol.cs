using PersistentStore;
using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public interface ICtrBaseProtocol : IBaseProtocol
    {
        byte[] CalcolaCPA(CtrPacket packetInfo);

        byte[] CalcolaVIS(byte[] puk, byte[] key);

        CtrPacket CreateCtrPacket(uint address, byte byProfi, byte byChan, GeneralPacket genPkt);

        Costruttore? GetCostruttoreByIdentificationAnswer(byte[] allPA);

        byte GetNextSessionWriteDataBlock();

        bool IsATemporaryNack(CtrAckNackCodes nackCode);

        MeterCommunicationResult MapReceiveError(int nRx, bool forIdentification = false);

        void PackSend(CtrPacket packetInfo, bool bCrittografiaOn);

        void PackSendTramaLunga(CtrPacket packetInfo, bool bCrittografiaOn);

        int ReceiveUnpack(out CtrPacket packetInfo, int timeOut);

        MeterCommunicationResult SendReceivePacket(CtrPacket packet, out StatoPacchetto pktStatus);

        void SetEncryptionKey(byte[] key);

        StatoPacchetto ValidaPacchettoRx(CtrPacket answPack, CtrFunctions codFnc, CtrStructs codStruct);

        StatoPacchetto ValidaPacchettoRx(CtrPacket answPack, CtrFunctions[] codFnc, CtrStructs codStruct);

        CtrBaseWriteRegisterData PrepareWriteRegisterData(byte messageNumber = 0);
    }
}