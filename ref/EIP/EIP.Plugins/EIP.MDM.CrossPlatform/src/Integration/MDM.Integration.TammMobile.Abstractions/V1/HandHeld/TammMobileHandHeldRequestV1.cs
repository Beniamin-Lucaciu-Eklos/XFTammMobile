using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HandHeld
{
    public interface ITammMobileHandHeldRequestV1
    {
        /// <summary>
        /// Hand held id
        /// </summary>
        string HandHeldId { get; set; }

        /// <summary>
        /// Device Id computed by TSML
        /// </summary>
        string DeviceId { get; set; }

        /// <summary>
        /// Hand held info
        /// </summary>
        HandHeldInfoV1 HandHeldInfo { get; set; }

        /// <summary>
        /// App version
        /// </summary>
        string ApplicationVersion { get; set; }

        /// <summary>
        /// Mobile platform
        /// </summary>
        TammMobilePlatform? Platform { get; set; }
    }

    public class TammMobileHandHeldRequestV1 : ITammMobileHandHeldRequestV1
    {
        /// <summary>
        /// Hand held id
        /// </summary>
        public string HandHeldId { get; set; }

        /// <summary>
        /// Device Id computed by TSML
        /// </summary>
        public string DeviceId { get; set; }

        /// <summary>
        /// Hand held info
        /// </summary>
        public HandHeldInfoV1 HandHeldInfo { get; set; }

        /// <summary>
        /// App version
        /// </summary>
        public string ApplicationVersion { get; set; }

        /// <summary>
        /// Mobile platform
        /// </summary>
        public TammMobilePlatform? Platform { get; set; }
    }
}
