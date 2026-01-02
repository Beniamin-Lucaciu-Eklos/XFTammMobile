using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WfmPackages;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WfmPackages
{
    public class WfmPackageInfoV1Service : MdmV1Service<IMdmUnitOfWork>, IWfmPackageInfoV1Service
    {
        private readonly IAndroidPackageInfoV1Repository _repoAndroidPackage;
        private readonly ISwSettingV1Repository _repoSwSettings;

        public WfmPackageInfoV1Service(IAndroidPackageInfoV1Repository repoAndroidPackage, ISwSettingV1Repository repoSwSettings)
        {
            _repoAndroidPackage = repoAndroidPackage;
            _repoSwSettings = repoSwSettings;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoAndroidPackage.UnitOfWork = UnitOfWork;
            _repoSwSettings.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<WfmPackageInfoV1> Load(TammMobilePlatform platform)
        {
            try
            {
                var swSettings = _repoSwSettings.SearchByParams(null, "APKP");
                if (swSettings == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.PackageInfo);

                var swSetting = swSettings.FirstOrDefault();
                WfmPackageInfoV1 packageInfo = null;

                switch (platform)
                {
                    case TammMobilePlatform.Android:
                    case TammMobilePlatform.AndroidXamarin:
                        packageInfo = _repoAndroidPackage.LoadPackageInfo(swSetting.Value);
                        break;

                    case TammMobilePlatform.Windows:
                    case TammMobilePlatform.WindowsXamarin:
                    case TammMobilePlatform.UWPXamarin:
                        throw new TrnNotSupportedException();
                }

                if (packageInfo == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.PackageInfo);

                var outcome = packageInfo.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
