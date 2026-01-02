using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_INTR;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Interruptions
{
    public static class InterruptionV1MappingHelper
    {
        public static WebElectricInterruptionV1 Map(M_INTREx dto, ITrnContext context)
        {
            var result = new WebElectricInterruptionV1();

            var company = new CompanyMainInfoV1()
            {
                Id = new SINFOKEY { IDN = dto.IDN }.GetId(context.Encryptor),
                Description = dto.DNE1,
            };

            var keyMse = new MSEKEY() { IDN = dto.IDN, KSE = dto.KSE };
            var keyUte = new UTEKEY() { IDN = dto.IDN, KUT = dto.KUT };

            var supplyPoint = new SupplyPointMainInfoV1()
            {
                Id = keyUte.GetId(context.Encryptor),
                Code = dto.CODUTE,
            };

            var device = new DeviceMainInfoV1()
            {
                Id = keyMse.GetId(context.Encryptor),
                SerialNumber = dto.CODMSE
            };

            var rawData = dto.DAT.TryDeserializeJson<ElectricInterruptionRawDataV1>(context);

            result.AcquisitionDate = dto.DTA;
            result.Company = company;
            result.Device = device;
            result.DurationSecs = (ulong)dto.DUR;
            result.Kind = dto.TYP.Wrap(context);
            result.Phase = dto.PHS.Wrap(context);
            result.StartDate = dto.DTS;
            result.Statistics = rawData?.Statistics;
            result.SupplyPoint = supplyPoint;
            result.StatisticsDescription = GetStatisticsDescription(result.Statistics, context);

            return result;
        }

        private static string GetStatisticsDescription(ElectricInterruptionStatisticsV1 statistics, ITrnContext context)
        {
            var descriptions = new StringBuilder();

            string resourcePrefix = nameof(ElectricInterruptionStatistics);

            descriptions.Append(context.Resources.GetConstantResource(resourcePrefix, nameof(ElectricInterruptionStatistics.TransientVoltageInterruptionsSecs), context.User.GetCultureInfo()) + ": " + statistics.TransientVoltageInterruptionsSecs.ToString() + " " + TrnSeparators.ValuesSeparator + " ");
            descriptions.Append(context.Resources.GetConstantResource(resourcePrefix, nameof(ElectricInterruptionStatistics.ShortVoltageInterruptionsSecs), context.User.GetCultureInfo()) + ": " + statistics.ShortVoltageInterruptionsSecs.ToString() + " " + TrnSeparators.ValuesSeparator + " ");
            descriptions.Append(context.Resources.GetConstantResource(resourcePrefix, nameof(ElectricInterruptionStatistics.LongVoltageInterruptionsSecs), context.User.GetCultureInfo()) + ": " + statistics.LongVoltageInterruptionsSecs.ToString() + " " + TrnSeparators.ValuesSeparator + " ");
            descriptions.Append(context.Resources.GetConstantResource(resourcePrefix, nameof(ElectricInterruptionStatistics.TransientVoltageInterruptionsCount), context.User.GetCultureInfo()) + ": " + statistics.TransientVoltageInterruptionsCount.ToString() + " " + TrnSeparators.ValuesSeparator + " ");
            descriptions.Append(context.Resources.GetConstantResource(resourcePrefix, nameof(ElectricInterruptionStatistics.ShortVoltageInterruptionsCount), context.User.GetCultureInfo()) + ": " + statistics.ShortVoltageInterruptionsCount.ToString() + " " + TrnSeparators.ValuesSeparator + " ");
            descriptions.Append(context.Resources.GetConstantResource(resourcePrefix, nameof(ElectricInterruptionStatistics.LongVoltageInterruptionsCount), context.User.GetCultureInfo()) + ": " + statistics.LongVoltageInterruptionsCount.ToString() + " " + TrnSeparators.ValuesSeparator + " ");

            return descriptions.ToString();
        }

        public static M_INTR Map(InternalElectricInterruptionV1 dto, ITrnContext context)
        {
            var keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.CompanyId, context.Encryptor);
            var keyCommand = TrnModelKey.FromId<M_SCMDKEY>(dto.CommandId, context.Encryptor);

            var keyDeviceId = TrnModelKey.FromId<MSEKEY>(dto.DeviceId, context.Encryptor);
            var keySupplyPointId = TrnModelKey.FromId<UTEKEY>(dto.SupplyPointId, context.Encryptor);

            M_INTR dal = new M_INTR();
            dal.IDN = keySinfo.IDN;
            dal.KSE = keyDeviceId.KSE;
            dal.KUT = keySupplyPointId.KUT;
            dal.PHS = dto.RawData.Phase.Value;
            dal.TYP = dto.RawData.Kind.Value;
            dal.DTS = dto.RawData.StartDate.Value;
            dal.DUR = dto.RawData.DurationSecs.Value;
            dal.DAT = dto.RawData.SerializeAsJson(context);
            dal.DTA = dto.RawData.AcquisitionDate;
            dal.DTE = dto.ReceivingDate;
            dal.KSCMD = keyCommand.KSCMD;

            return dal;
        }
    }
}