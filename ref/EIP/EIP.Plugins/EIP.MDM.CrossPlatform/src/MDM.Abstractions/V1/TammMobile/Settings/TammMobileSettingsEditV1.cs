using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings
{
    /// <summary>
    /// Tamm Mobile Settings edit info V1
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammMobileSettingsEditV1 : ITrnDto
    {
        /// <summary>
        /// Total number of assigned licenses
        /// </summary>
        [TrnMap(MdmProperty.AssignedLicensesTotalNumber)]
        public uint? AssignedLicensesTotalNumber { get; set; }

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
        /// License Assignment Mode
        /// </summary>
        [TrnMap(MdmProperty.LicenseAssignmentMode)]
        public TammMobileLicenseAssignmentMode? LicenseAssignmentMode { get; set; }

        /// <summary>
        /// Software modules activation info
        /// </summary>
        [TrnMap(MdmProperty.SwModuleActivationInfo)]
        public List<SwModuleActivationInfoReducedV1> SwModuleActivationInfo { get; set; }

        /// <summary>
        /// Number of days of Threshold for expired licenses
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