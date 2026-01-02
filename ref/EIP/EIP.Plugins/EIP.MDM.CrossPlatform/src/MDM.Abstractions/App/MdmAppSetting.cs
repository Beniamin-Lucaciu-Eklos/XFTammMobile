using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.WebApi.App;

namespace Terranova.EIP.Plugin.MDM.Abstractions.App
{
    public class MdmAppSettings : TrnWebApiSettings,
                                    ITrnAcquireService<MdmAppSettings, MdmAppSettings>,
                                    ITrnCloneService<MdmAppSettings>
    {
        public new IMdmStorageInfo StorageInfo
        {
            get => base.StorageInfo as IMdmStorageInfo;
            set => base.StorageInfo = value;
        }

        public MdmAppSettings Acquire(MdmAppSettings other)
        {
            base.Acquire(other);

            return this;
        }

        public MdmAppSettings Clone()
        {
            return new MdmAppSettings().Acquire(this);
        }
    }
}