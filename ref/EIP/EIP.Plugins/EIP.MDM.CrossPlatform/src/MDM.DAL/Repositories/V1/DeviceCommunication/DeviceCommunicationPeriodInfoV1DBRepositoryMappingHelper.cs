using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication
{
    public static class DeviceCommunicationPeriodInfoV1DBRepositoryMappingHelper
    {
        private static Func<int, int, ITrnContext, TrnEnum<MdmDailyDeviceCommunicationOutcome>> getOutcome = (completedSuccessfully, failed, context) =>
        {
            MdmDailyDeviceCommunicationOutcome? outcome = null;

            if (completedSuccessfully + failed == 0)
                outcome = MdmDailyDeviceCommunicationOutcome.NoCommunications;

            else if (completedSuccessfully > 0 && failed == 0)
                outcome = MdmDailyDeviceCommunicationOutcome.AllCompletedSuccessfully;

            else if (completedSuccessfully > 0 && failed > 0)
                outcome = MdmDailyDeviceCommunicationOutcome.PartiallyCompletedSuccessfully;

            else if (completedSuccessfully == 0 && failed > 0)
                outcome = MdmDailyDeviceCommunicationOutcome.AllFailed;

            return outcome.Wrap(context);
        };

        public static WebDeviceCommunicationPeriodInfoV1 Map(List<M_LYCOMDSTATXLYCOMDEx> dtos, TrnDateTimeFilter dailyDeviceCommunicationDate, ITrnContext context)
        {
            List<WebDailyDeviceCommunicationReducedInfoV1> dtoDailyInformations = new();

            foreach (var column in dtos)
            {
                var DailyInformation = new WebDailyDeviceCommunicationReducedInfoV1()
                {
                    Id = new M_LYCOMDSTATKEY() { IDN = column.IDN, KSE = column.KSE, DTLY = column.DTLY }.GetId(context.Encryptor),
                    CommunicationsCount = (uint)column.NFSTO + (uint)column.NFSTK,
                    Date = column.DTLY,
                    ExpectedCommunicationsCount = (uint)column.XLYCOMD_NEXP,
                    IsDeviceInstalled = column.INSTALLED == "X",
                    IsSupplyActive = column.ISACTIVE,
                    Outcome = getOutcome(column.NFSTO, column.NFSTK, context)
                };

                dtoDailyInformations.Add(DailyInformation);
            }

            M_LYCOMDSTATXLYCOMDEx rowDto = dtos.FirstOrDefault();

            CompanyMainInfoV1 company = new()
            {
                Id = new SINFOKEY { IDN = rowDto.IDN }.GetId(context.Encryptor),
                Description = rowDto.SINFO_DNE1,
            };

            UTEKEY keyUte = new() { IDN = rowDto.IDN, KUT = rowDto.UTE_KUT };

            WebSupplyPointReducedV1 supplyPoint = new()
            {
                Id = keyUte.GetId(context.Encryptor),
                Code = rowDto.UTE_CODUTE,
                FurtherInfo = new SupplyPointFurtherInfoV1()
                {
                    PhysicalDeliveryPointsCategory = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(rowDto.PPR_FCAT, rowDto.RUTG, rowDto.RUTH).Wrap(context),
                },
                MasterCode = rowDto.MASTERCODE
            };

            MSEKEY keyMse = new() { IDN = rowDto.IDN, KSE = rowDto.KSE };

            WebDeviceReducedV1 device = new()
            {
                Id = keyMse.GetId(context.Encryptor),
                SerialNumber = rowDto.MSE_CODMSE,
                FurtherInfo = new DeviceFurtherInfoV1()
                {
                    ElectricMeterCategory = rowDto.METERCAT.Wrap(context)
                },
                HesProtocol = new DeviceHesProtocolV1()
                {
                    Code = rowDto.PROTOCOL,
                    Description = DeviceHesProtocolCodeExtensions.MapCodeToDescription(rowDto.PROTOCOL)
                },
                RemoteReadingId = rowDto.IDTLT
            };

            WebDeviceCommunicationPeriodInfoV1 result = new();

            result.Company = company;
            result.SupplyPoint = supplyPoint;
            result.Device = device;
            result.PeriodTo = dailyDeviceCommunicationDate.ToValue.Value;
            result.PeriodFrom = dailyDeviceCommunicationDate.FromValue.Value;
            result.DailyInformations = dtoDailyInformations;
            result.IsSupplyActive = dtoDailyInformations.OrderByDescending(x => x.Date).FirstOrDefault().IsSupplyActive;
            return result;
        }

        public static WebDailyDeviceCommunicationInfoV1 Map(List<M_LYCOMDSTATXLYCOMDEx> dtos, DateTime dailyDeviceCommunicationDate, ITrnContext context)
        {
            var result = new WebDailyDeviceCommunicationInfoV1();

            var dto = dtos.FirstOrDefault() ?? new M_LYCOMDSTATXLYCOMDEx();

            InternalDailyDeviceCommunicationsComputationInfoV1 computationInfo = dto.XLYCOMD_DAT.DeserializeJson<InternalDailyDeviceCommunicationsComputationInfoV1>(context);

            result.Id = new M_LYCOMDSTATKEY() { IDN = dto.IDN, KSE = dto.KSE, DTLY = dto.DTLY }.GetId(context.Encryptor);
            result.CommunicationsCount = (uint)dto.NFSTO + (uint)dto.NFSTK;
            result.CompletedSuccessfullyCount = (uint)dto.NFSTO;
            result.FailedCount = (uint)dto.NFSTK;
            result.Date = dailyDeviceCommunicationDate;
            result.Outcome = getOutcome(dto.NFSTO, dto.NFSTK, context);
            result.ExpectedCommunicationsCount = (uint)dto.XLYCOMD_NEXP;
            result.IsDeviceInstalled = computationInfo?.IsDeviceInstalled == true;
            result.ExpectedCommunicationsInfo = computationInfo?.ExpectedCommunicationInfos;

            return result;
        }
    }
}