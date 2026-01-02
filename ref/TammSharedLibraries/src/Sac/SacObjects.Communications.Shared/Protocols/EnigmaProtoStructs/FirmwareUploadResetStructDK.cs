using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public class FirmwareUploadResetStructDk : FirmwareUploadStatusStructDk
    {
        public FirmwareUploadResetStructDk(EnigmaDeviceType devType) : base(EnigmaStructID.FirmwareUploadReset, devType)
        {
        }
    }
}
