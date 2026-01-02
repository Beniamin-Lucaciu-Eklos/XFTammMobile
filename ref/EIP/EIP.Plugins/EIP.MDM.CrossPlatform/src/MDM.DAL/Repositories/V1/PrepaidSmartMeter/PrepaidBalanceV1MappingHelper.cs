using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidBalance;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.PrepaidBalance
{
    public static class PrepaidBalanceV1MappingHelper
    {
        public static PrepaidBalanceV1 MapPrepaidBalanceV1(M_IREAPrepaymentBalance item, ITrnContext context)
        {
            return new PrepaidBalanceV1()
            {
                Id = item.GetId(context.Encryptor),
                SupplyPointCode = item.CODUTE,
                SerialNumber = item.CODMSE,
                AlertExpireDateTime = item.ADTSC,
                AlertThreshold = item.ATHRES,
                ClosureReading = item.RD1F1,
                ClosureReadingDate = item.RDTCL,
                ExpireDateTime = item.DTSC,
                InstallationReading = item.ID1F1,
                InstallationReadingDate = item.IDTCL,
                LastReading = item.UD1F1,
                LastReadingDate = item.UDTCL,
                Threshold = item.THRES,
                SupplyPointCustomer = item.DUT
            };
        }

        public static M_IREAPrepaymentBalance MapPrepaidBalanceV1(PrepaidBalanceV1 reading, string ups, ITrnContext context)
        {
            M_IREAKEY keyRea = TrnModelKey.FromId<M_IREAKEY>(reading.Id, context.Encryptor);

            return new M_IREAPrepaymentBalance()
            {
                IDN = keyRea.IDN,
                KSE = keyRea.KSE,
                DTCL = keyRea.DTCL,
                TYPL = keyRea.TYPL,
                TLE = keyRea.TLE,
                CODUTE = reading.SupplyPointCode,
                CODMSE = reading.SerialNumber,
                ADTSC = reading.AlertExpireDateTime,
                ATHRES = reading.AlertThreshold,
                RD1F1 = reading.ClosureReading,
                RDTCL = reading.ClosureReadingDate,
                DTSC = reading.ExpireDateTime,
                ID1F1 = reading.InstallationReading,
                IDTCL = reading.InstallationReadingDate,
                UD1F1 = reading.LastReading,
                UDTCL = reading.LastReadingDate,
                THRES = reading.Threshold,
                DUT = reading.SupplyPointCustomer
            };
        }
    }
}