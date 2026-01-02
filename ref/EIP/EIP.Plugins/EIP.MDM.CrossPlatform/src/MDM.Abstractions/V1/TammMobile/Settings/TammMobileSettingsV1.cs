using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings
{
    /// <summary>
    /// Tamm Mobile Settings V1
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammMobileSettingsV1 : ITrnDto
    {
        /// <summary>
        /// Company
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Total number of assigned licenses
        /// </summary>
        [TrnMap(MdmProperty.AssignedLicensesTotalNumber)]
        public uint? AssignedLicensesTotalNumber { get; set; }

        /// <summary>
        /// Number of available licenses
        /// </summary>
        [TrnMap(MdmProperty.AvailableLicensesCount)]
        public uint? AvailableLicensesCount { get; set; }

        /// <summary>
        /// Number of activated licenses
        /// </summary>
        [TrnMap(MdmProperty.ActivatedLicensesCount)]
        public uint? ActivatedLicensesCount { get; set; }

        /// <summary>
        /// Number of days of validity of the license token
        /// </summary>
        [TrnMap(MdmProperty.NumberOfTokenLicenseValidityDays)]
        public uint? NumberOfTokenLicenseValidityDays { get; set; }

        /// <summary>
        /// Web server url
        /// </summary>
        [TrnMap(MdmProperty.WebServerUrl)]
        public string WebServerUrl { get; set; }

        /// <summary>
        /// App Id
        /// </summary>
        [TrnMap(MdmProperty.AppId)]
        public string AppId { get; set; }

        /// <summary>
        /// License Assignment Mode
        /// </summary>
        [TrnMap(MdmProperty.LicenseAssignmentMode)]
        public TrnEnum<TammMobileLicenseAssignmentMode> LicenseAssignmentMode { get; set; }

        /// <summary>
        /// Universal windows platform (Windows 10+) enabled
        /// </summary>
        [TrnMap(MdmProperty.UniversalWindowsPlatformEnabled)]
        public bool UniversalWindowsPlatformEnabled { get; set; }

        /// <summary>
        /// Windows platform (Up to Windows 8) enabled
        /// </summary>
        [TrnMap(MdmProperty.WindowsPlatformEnabled)]
        public bool WindowsPlatformEnabled { get; set; }

        /// <summary>
        /// Android platform enabled
        /// </summary>
        [TrnMap(MdmProperty.AndroidPlatformEnabled)]
        public bool AndroidPlatformEnabled { get; set; }

        /// <summary>
        /// Software modules activation info
        /// </summary>
        [TrnMap(MdmProperty.SwModuleActivationInfo)]
        public List<SwModuleActivationInfoReducedV1> SwModuleActivationInfo { get; set; }

        /// <summary>
        /// Company
        /// </summary>
        [TrnMap(MdmProperty.EnvironmentCode)]
        public string EnvironmentCode { get; set; }


        /// <summary>
        /// Number of days of threshold for expired licenses
        /// </summary>
        [TrnMap(MdmProperty.NumberOfExpiredLicenseTolleranceDays)]
        public uint? NumberOfExpiredLicenseTolleranceDays { get; set; }

        /// <summary>
        /// Web server url
        /// </summary>
        [TrnMap(MdmProperty.MeterProgrammerId)]
        public string MeterProgrammerId { get; set; }

        /// <summary>
        /// Number of Threshold Massive WorkForce Data Reading
        /// </summary>
        [TrnMap(MdmProperty.ThresholdMassiveWorkForceDataReading)]
        public uint? ThresholdMassiveWorkForceDataReading { get; set; }

        /// <summary>
        /// Number of days logs are available on the mobile device
        /// </summary>
        [TrnMap(MdmProperty.LogRolloverDays)]
        public uint? LogRolloverDays { get; set; }
    }
}