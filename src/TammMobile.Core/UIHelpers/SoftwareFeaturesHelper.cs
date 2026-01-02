using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Security;
using TammMobile.Core.SoftwareOptions;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.UIHelpers
{
    public static class SoftwareFeaturesHelper
    {
        public static bool IsProfilingEnabled(string companyId, ITMSoftwareOptionsService swSettings)
        {
            return swSettings?.IsEnabled(companyId, MdmSwSettingConstants.TammMobileModuleCodeForOperatorProfilesAdvancedManagement) ?? false;
        }

        public static bool IsAuthorizedForUser(ITMContext context, string swFeatureToCheck)
        {
            var companyId = context.User.CompanyId;
            var enabledSwFeaturesCodes = context.User.SwFeatureCodes;
            var swSettings = context.Application.SoftwareOptions;

            bool isSwFeatureAuthorized = IsAuthorized(swFeatureToCheck, companyId, enabledSwFeaturesCodes, swSettings);
            return isSwFeatureAuthorized;
        }

        public static bool IsAuthorized(string swFeatureToCheck, string companyId, IEnumerable<string> enabledSwFeaturesCodes, ITMSoftwareOptionsService swSettings)
        {
            bool isProfilingEnabled = IsProfilingEnabled(companyId, swSettings);

            if (!isProfilingEnabled)
                return true;

            if (swFeatureToCheck.IsNullOrEmpty())
                return true;

            return enabledSwFeaturesCodes?.Contains(swFeatureToCheck) ?? false;
        }

        public static bool IsTotalizersReadingsAuthorized(ITrnMobileUser user, ITMSoftwareOptionsService softwareSettings)
        {
            return
                 softwareSettings.IsEnabled(user.CompanyId, MdmSwSettingConstants.TammMobileModuleCodeForAcquiringReadings269_2022)

                 && IsAuthorized(TMSwFeatureCodes.StandAloneGasMeter_Menu_TotalizersReading_XMG9,
                                    user.CompanyId,
                                    user.SwFeatureCodes,
                                    softwareSettings);
        }
    }
}
