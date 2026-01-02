using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HandHeld;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses
{
    [ExcludeFromCodeCoverage]
    public class TammMobileLicenseRequestMainInfoV1
    {
        /// <summary>
        /// Wfm Id
        /// </summary>
        public string WfmId { get; set; }

        /// <summary>
        /// Device Id computed by TSML
        /// </summary>
        public string DeviceId { get; set; }

        /// <summary>
        /// Activation Key computed by TSML
        /// </summary>
        public string ActivationKey { get; set; }

        /// <summary>
        /// Hand held id
        /// </summary>
        public string HandHeldId { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class TammMobileLicenseRequestV1 : TammMobileLicenseRequestMainInfoV1,
                                                ITammMobileHandHeldRequestV1,
                                                ITrnAcquireService<ITammMobileHandHeldRequestV1, TammMobileLicenseRequestV1>
    {
        /// <summary>
        /// Hand held info
        /// </summary>
        public HandHeldInfoV1 HandHeldInfo { get; set; }

        /// <summary>
        /// App version
        /// </summary>
        public string ApplicationVersion { get; set; }

        /// <summary>
        /// Operator
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// Mobile platform
        /// </summary>
        public TammMobilePlatform? Platform { get; set; }

        public TammMobileLicenseRequestV1 Acquire(ITammMobileHandHeldRequestV1 other)
        {
            if (other is not null && other != this)
            {
                HandHeldId = other.HandHeldId;
                DeviceId = other.DeviceId;

                if (other.HandHeldInfo is not null)
                {
                    if (HandHeldInfo is null)
                    {
                        HandHeldInfo = new HandHeldInfoV1();
                    }

                    HandHeldInfo.Acquire(other.HandHeldInfo);
                }
                else
                {
                    HandHeldInfo = null;
                }

                ApplicationVersion = other.ApplicationVersion;
                Platform = other.Platform;
            }

            return this;
        }
    }
}
