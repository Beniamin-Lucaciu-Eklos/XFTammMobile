using PersistentStore;
using SACObjects.Communications.Devices;
using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public interface IBaseProtocol
    {
        void DisposeDevice();

        bool bInitMsg { get; }
        int ByeSentCounter { get; }
        int ByteReceivedCounter { get; }
        StrategyMode cmod { get; set; }
        ConnectionType ConnectionType { get; }
        string IDTLT { get; set; }
        string LocalAddress { get; }
        int MessageReceivedCounter { get; }
        int MessageSentCounter { get; }
        Protocolli protoc { get; }
        string RemoteAddress { get; }
        string RemoteID { get; }

        StrategyRegistryEnhanced Anagrafica { get; set; }

        bool AnagraficaDefault(out StrategyRegistryEnhanced anagrafica);

        MeterCommunicationResult Identification(out IdentifyData identifData);

        void CloseCommunication();
        void EndSession(bool waitForAnswer);
        string HexFormat(byte[] data);
        void IncrementMessageReceivedCounter(int nBytes);
        void IncrementMessageSentCounter(int nBytes);
        MeterCommunicationResult SecureIdentification(out IdentifyData identifData);
        void SetsHeaderLog(string idtlt);
    }
}