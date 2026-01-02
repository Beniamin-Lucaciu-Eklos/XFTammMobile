namespace SACObjects.Communications.Protocols
{
    public interface IPacketIdentifier
    {
        bool IsFormallyCorrect(byte[] packet);

        string GetPacketIdtlt(byte[] packet);

        NewSessionManagement CanStartNewSession(byte[] packet);
    }

    public enum NewSessionManagement
    {
        StartNewSession,
        DoNotStartNewSession,
        StartNewSessionIfNotPresent
    }
}
