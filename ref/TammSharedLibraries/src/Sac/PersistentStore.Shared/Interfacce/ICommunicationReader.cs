namespace PersistentStore
{
    public interface ICommunicationReader
    {
        bool AddCommunicationAddedHandler(CommunicationAddedEventHandler handler);
        void RemoveCommunicationAddedHandler(CommunicationAddedEventHandler handler);
    }
}
