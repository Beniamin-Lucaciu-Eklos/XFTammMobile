using TammMobile.Core.BL.LocalStore;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.BL.Import
{
    public class ConfigurationImportFolderManager : LocalStoreManager
    {
        public ConfigurationImportFolderManager(string importPath, ITrnLogger logger)
            : base(importPath, logger)
        {
        }
    }
}
