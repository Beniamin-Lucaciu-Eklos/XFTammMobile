using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public class FirmwareOldVersionRestoreStructDk : FirmwareUploadStatusStructDk
    {
        public FirmwareOldVersionRestoreStructDk(EnigmaDeviceType devType) : base(EnigmaStructID.FirmwareOldVersionRestore, devType)
        {
        }
    }
}