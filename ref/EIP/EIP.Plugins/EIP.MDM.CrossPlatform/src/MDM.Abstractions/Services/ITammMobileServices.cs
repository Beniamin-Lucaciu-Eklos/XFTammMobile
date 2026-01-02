using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HandHeld;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.HandHelds;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface ITammMobileServices : ITrnDIDependent<IMdmUnitOfWork>
    {
        TammMobileSettingsV1 LoadForWfm(string wfmId);

        uint GetAssignedLicensesTotalNumber(string wfmId);

        TammMobileLicenseAssignmentMode GetLicenseAssignmentMode(string wfmId);

        List<TammMobileLicenseExtendedV1> SearchLicenses(TammMobileLicenseV1Filters filters, TrnSearchSettingsV1 settings);

        uint GetNumberOfTokenLicenseValidityDays(string wfmId);

        SecurityKeyV1 BuildEnelTwoBeatToken(uint? numberOfValidityDays);

        TammMobileHandHeldV1 UpdateHandHeldInfo(ITammMobileHandHeldRequestV1 request);

        TammMobileHandHeldV1 CreateHandHeldInfo(TammMobileLicenseRequestV1 request);

        TammMobileLogV1 CreateLog(TammMobileLicenseLogRawDataV1 dto);

        TammMobileLogV1 CreateLog(TammMobileDeviceSecurityKeysLogRawDataV1 dto);

        ITammMobileLicenseV1Service License { get; }

        ITammMobileSettingV1Service Setting { get; }

        IDeviceSecurityKeysV1Service DeviceSecurityKeys { get; }

        ITammMobileHandHeldV1Service HandHeld { get; }

        ITammMobileLogV1Service Log { get; }

        ITammMobileWorkOrderV1Service WorkOrder { get; }
    }
}
