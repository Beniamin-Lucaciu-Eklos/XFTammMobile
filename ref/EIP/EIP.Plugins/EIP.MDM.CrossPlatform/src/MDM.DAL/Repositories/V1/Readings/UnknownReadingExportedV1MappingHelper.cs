using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREAT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREATH;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings
{
    public static class UnknownReadingExportedV1MappingHelper
    {
        public static InternalUnknownReadingExportedV1 MapInternalUnknownReadingExportedV1(M_UREAT mureat, ITrnContext context)
        {
            InternalUnknownReadingExportedV1 result = new InternalUnknownReadingExportedV1()
            {
                Id = mureat.ID,
                DestinationType = mureat.TDEST,
                StartSendingDate = mureat.DTS,
                Service = mureat.KS,
                InternalCompanyId = mureat.IDN,
                DeviceSerialNumber = mureat.CODMSE,
                RemoteReadingId = mureat.IDTLT,
                SupplyPointCode = mureat.CODUTE,
                Timestamp = mureat.DTCL,
                PhysicalQuantity = mureat.TYPL,
                ReadingType = mureat.TLE,
                ValidationStatus = mureat.FVAL,
                ValidationDetail = mureat.FVALD,
                Value = mureat.VTOT,
                ValueRate1 = mureat.VR1,
                ValueRate2 = mureat.VR2,
                ValueRate3 = mureat.VR3,
                ValueRate4 = mureat.VR4,
                ValueRate5 = mureat.VR5,
                ValueRate6 = mureat.VR6,
                ReceivingDate = mureat.DTR,
                Source = mureat.RSRC,
                CreationDate = mureat.UCD,
            };

            return result;
        }

        public static M_UREATH MapUnknownHistoricalReadingExported(M_UREAT mureat, DateTime processingExportedDate, ITrnContext context)
        {
            M_UREATH result = new M_UREATH()
            {
                DTP = processingExportedDate,
                TDEST = mureat.TDEST,
                DTS = mureat.DTS,
                KS = mureat.KS,
                IDN = mureat.IDN,
                CODMSE = mureat.CODMSE,
                IDTLT = mureat.IDTLT,
                CODUTE = mureat.CODUTE,
                DTCL = mureat.DTCL,
                TYPL = mureat.TYPL,
                TLE = mureat.TLE,
                FVAL = mureat.FVAL,
                FVALD = mureat.FVALD,
                VTOT = mureat.VTOT,
                VR1 = mureat.VR1,
                VR2 = mureat.VR2,
                VR3 = mureat.VR3,
                VR4 = mureat.VR4,
                VR5 = mureat.VR5,
                VR6 = mureat.VR6,
                DTR = mureat.DTR,
                RSRC = mureat.RSRC,
            };

            return result;
        }
    }
}
