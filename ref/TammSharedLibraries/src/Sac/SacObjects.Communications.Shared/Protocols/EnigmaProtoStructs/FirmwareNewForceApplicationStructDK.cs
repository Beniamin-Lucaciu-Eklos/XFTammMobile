using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public class FirmwareNewForceApplicationStructDk : FirmwareUploadStatusStructDk
    {
        public FirmwareNewForceApplicationStructDk(EnigmaDeviceType devType) : base(EnigmaStructID.FirmwareNewForceApplication, devType)
        {
        }
    }
}
