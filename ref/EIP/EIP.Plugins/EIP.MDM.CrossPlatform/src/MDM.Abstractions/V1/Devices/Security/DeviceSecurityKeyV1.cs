using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security
{
    /// <summary>
    /// A device security key
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceSecurityKeysV1 : ITrnDto
    {
        public DeviceSecurityKeysV1()
        {
            SecurityKeys = new List<SecurityKeyV1>();
        }

        /// <summary>
        /// Supply point code: can be null (in that case, DeviceSerialNumber need to be NOT null)
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Device serial number: can be null (in that case, SupplyPointCode need to be NOT null)
        /// </summary>
        [TrnMap(MdmProperty.DeviceSerialNumber)]
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Hes Protocol code
        /// </summary>
        [TrnMap(MdmProperty.HesProtocolCode)]
        public string HesProtocolCode { get; set; }

        /// <summary>
        /// List of related <see cref="SecurityKeyV1"/>
        /// </summary>
        [TrnMap(MdmProperty.SecurityKeys)]
        public List<SecurityKeyV1> SecurityKeys { get; set; }


        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(SupplyPointCode), SupplyPointCode)
                .Add(nameof(DeviceSerialNumber), DeviceSerialNumber)
                .Add(nameof(HesProtocolCode), HesProtocolCode)
                .Add(SecurityKeys);
        }
    }
}

