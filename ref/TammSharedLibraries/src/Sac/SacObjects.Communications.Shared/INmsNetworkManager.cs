using System.Collections.Generic;

namespace SACObjects.Communications
{
    public interface INmsNetworkManager
    {
        bool AllDetectionsRead { get; }

        void GdM_Apply(string idtlt, int bufferByteSize);
        void Network_Apply();
        void Network_Read(string idtlt, int capacity, bool readAll);
        void SkipDetectionsRead(DetectionsList dl);
        IEnumerable<string> GetBlackList(string tkt);
        bool ForceBlackListRead { get; set; }
    }
}