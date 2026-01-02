using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.BL.LocalStore
{
    public class FirmwareVersionsFolderManager : LocalStoreManager
    {
        public FirmwareVersionsFolderManager(string firmwarePath, ITrnLogger logger)
            : base(firmwarePath, logger)
        {
        }
    }
}
