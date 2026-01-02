using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public partial class LoadProfileV1Service : MdmV1Service<IMdmUnitOfWork>, ILoadProfileV1Service
    {
        private readonly ILoadProfileV1Repository _repoLoadProfile;

        public LoadProfileV1Service(ILoadProfileV1Repository repoLoadProfile)
        {
            _repoLoadProfile = repoLoadProfile;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoLoadProfile.UnitOfWork = UnitOfWork;
        }
    }
}
