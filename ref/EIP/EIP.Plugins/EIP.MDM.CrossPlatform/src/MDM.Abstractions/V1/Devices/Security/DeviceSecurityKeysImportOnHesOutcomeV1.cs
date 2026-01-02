using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceSecurityKeysImportOnHesOutcomeV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Result)]
        public bool Result { get; set; }

        [TrnMap(MdmProperty.FailureInfo)]
        public FailureInfoV1 FailureInfo { get; set; }
    }
}
