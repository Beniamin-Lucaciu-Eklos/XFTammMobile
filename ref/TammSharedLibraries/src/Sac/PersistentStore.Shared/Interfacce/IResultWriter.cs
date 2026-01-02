using System;
using SharedDataStore;

namespace PersistentStore
{
    public interface IResultWriter
    {
        bool DeleteBinaryResult(NetworkCommunicationsReport result);
        
        string AddBinaryResult(NetworkCommunicationsReport result);
        
        string AddBinaryResult(NetworkCommunicationsReport result, string extension);
        
        string RejectBinaryResult(NetworkCommunicationsReport result);
        
        string RejectBinaryResult(NetworkCommunicationsReport result, string extension);
        
        bool AddResult(IStrategyResult result);
    }
}
