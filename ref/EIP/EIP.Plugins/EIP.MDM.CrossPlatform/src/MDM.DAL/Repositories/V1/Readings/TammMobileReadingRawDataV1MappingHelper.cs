using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREAT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings
{
    public static class TammMobileReadingRawDataV1MappingHelper
    {
        public static M_UREAT MapInternalTammMobileReadingRawDataV1(InternalTammMobileReadingRawDataV1 reading, IMdmUnitOfWork uow)
        {
            SINFOKEY sinfokey = TrnModelKey.FromId<SINFOKEY>(reading.CompanyId, uow.Encryptor);
            DateTime dtNow = DateTime.Now;

            reading.ApplyRetrocompatibilityRules();

            return new M_UREAT
            {
                TDEST = MdmDeviceDataDestinationType.MDM2,
                DTS = dtNow,
                KS = reading.Service,
                IDN = sinfokey.IDN,
                CODMSE = reading.DeviceSerialNumber,
                IDTLT = reading.RemoteReadingId,
                CODUTE = reading.SupplyPointCode,
                DTCL = reading.Timestamp ?? DateTime.MinValue,
                TYPL = reading.PhysicalQuantity.Value,
                TLE = reading.ReadingType.Value,
                FVAL = reading.ValidationStatus.Value,
                FVALD = reading.ValidationDetail,
                VTOT = reading.Value,
                VR1 = reading.ValueRate1,
                VR2 = reading.ValueRate2,
                VR3 = reading.ValueRate3,
                VR4 = reading.ValueRate4,
                VR5 = reading.ValueRate5,
                VR6 = reading.ValueRate6,
                DTR = reading.ReceivingDate,
                RSRC = reading.Source.Value,
                PTAG = null,
                UCD = dtNow
            };
        }
    }
}
