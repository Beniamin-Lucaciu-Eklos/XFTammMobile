using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication
{
    public static class DeviceCommunicationSessionStatisticsV1MappingHelper
    {
        public static DeviceCommunicationSessionStatisticsV1 MapDeviceCommunicationSessionStatisticsV1(M_ICOMDEx micomdEx, ITrnContext context)
        {
            var dto = new DeviceCommunicationSessionStatisticsV1();

            if (!micomdEx.IsValid())
                return dto;

            dto.Id = micomdEx.GetId(context.Encryptor);
            dto.Source = micomdEx.SRC;
            dto.Date = micomdEx.DTC;
            dto.DurationSecs = (uint?)micomdEx.DUR;
            dto.ReceivedPacketsCount = (uint?)micomdEx.PRX;
            dto.SentPacketsCount = (uint?)micomdEx.PTX;
            dto.ReceivedBytesCount = (uint?)micomdEx.BRX;
            dto.SentBytesCount = (uint?)micomdEx.BTX;
            dto.AcquisitionDate = micomdEx.DTE;
            dto.Mode = micomdEx.MOD.Wrap(context);
            dto.LastHesStrategyStep = micomdEx.BMK.Wrap(context);
            dto.Result = micomdEx.FST.Wrap(context);
            dto.FailReason = micomdEx.GRA.Wrap(context);
            dto.Company = MapCompanyMainInfoV1(micomdEx, context);
            dto.Device = MapWarehouseDeviceV1(micomdEx, context);

            return dto;
        }

        public static DeviceCommunicationSessionStatisticsExtendedV1 MapDeviceCommunicationSessionStatisticsExtendedV1(M_ICOMDExEx micomdExEx, ITrnContext context)
        {
            var dto = new DeviceCommunicationSessionStatisticsExtendedV1();

            if (!micomdExEx.IsValid())
                return dto;

            dto.Id = micomdExEx.GetId(context.Encryptor);
            dto.Source = micomdExEx.SRC;
            dto.Date = micomdExEx.DTC;
            dto.DurationSecs = (uint?)micomdExEx.DUR;
            dto.ReceivedPacketsCount = (uint?)micomdExEx.PRX;
            dto.SentPacketsCount = (uint?)micomdExEx.PTX;
            dto.ReceivedBytesCount = (uint?)micomdExEx.BRX;
            dto.SentBytesCount = (uint?)micomdExEx.BTX;
            dto.AcquisitionDate = micomdExEx.DTE;
            dto.Mode = micomdExEx.MOD.Wrap(context);
            dto.LastHesStrategyStep = micomdExEx.BMK.Wrap(context);
            dto.Result = micomdExEx.FST.Wrap(context);
            dto.FailReason = micomdExEx.GRA.Wrap(context);
            dto.Company = MapCompanyMainInfoV1(micomdExEx, context);
            dto.Device = MapWarehouseDeviceV1(micomdExEx, context);
            dto.SupplyPoint = MapSupplyPointMainInfoV1(micomdExEx, context);
            dto.Customer = MapCustomerMainInfoV1(micomdExEx, context);

            return dto;
        }

        public static M_COMDT MapInternalDeviceCommunicationTestV1(InternalDeviceCommunicationTestV1 internalDto, IMdmContext context)
        {
            M_PLGKEY plgKey = M_PLG.FromId<M_PLGKEY>(internalDto.Info.SourceRequest.HesPluginId, context.Encryptor);
            SINFOKEY sinfoKey = SINFOKEY.FromId<SINFOKEY>(internalDto.Info.SourceRequest.CompanyId, context.Encryptor);

            M_COMDT commTest = new M_COMDT()
            {
                IDN = sinfoKey.IDN,
                RSRC = internalDto.Source,
                FST = internalDto.Status,
                KPL = plgKey.KPL,
                HESTKT = internalDto.HesTicket,
                IDTLT = internalDto.Info.SourceRequest.RemoteReadingId,
                PRT = internalDto.Info.SourceRequest.HesProtocolCode,
                DAT = internalDto.Info.TrySerializeAsJson(context),
                UCD = internalDto.CreationDate,
                UCS = internalDto.CreationOperatorDescription,
            };

            return commTest;
        }

        public static DeviceCommunicationTestV1 MapDeviceCommunicationTestV1(M_COMDTEx mcomdtEx, ITrnContext context)
        {
            var dto = new DeviceCommunicationTestV1();

            if (!mcomdtEx.IsValid())
                return dto;

            var requestInfo = mcomdtEx.DAT?.TryDeserializeJson<InternalDeviceCommunicationTestRequestInfoV1>(context);

            dto.Id = mcomdtEx.GetId(context.Encryptor);
            dto.Company = MapCompanyMainInfoV1(mcomdtEx, context);
            dto.Source = mcomdtEx.RSRC.Wrap(context);
            dto.RemoteReadingId = mcomdtEx.IDTLT;

            if (requestInfo != null && requestInfo.SourceRequest != null)
            {
                if (requestInfo.SourceRequest.Mode.HasValue) 
                {
                    switch (requestInfo.SourceRequest.Mode)
                    {
                        case MdmOutboundCallCommunicationMode.GPRS:
                            dto.DeviceContactAddress = requestInfo.SourceRequest.DeviceNetworkAddress;
                            break;

                        case MdmOutboundCallCommunicationMode.GSM:
                        case MdmOutboundCallCommunicationMode.AccessServer:
                            dto.DeviceContactAddress = requestInfo.SourceRequest.DevicePhoneNumber;
                            break;
                    }
                }

                dto.ApplyDeviceClockSynchronizationStrategy = requestInfo.SourceRequest.ApplyDeviceClockSynchronizationStrategy;
            }

            dto.Status = mcomdtEx.FST.Wrap(context);

            dto.DeviceCommunicationInfo = new DeviceCommunicationSessionStatisticsInfoV1();

            if (mcomdtEx.FST != MdmDeviceCommunicationTestStatus.Pending)
            {
                dto.DeviceCommunicationInfo.Source = mcomdtEx.CSRC;
                dto.DeviceCommunicationInfo.Date = mcomdtEx.DTC;
                dto.DeviceCommunicationInfo.DurationSecs = mcomdtEx.DUR ?? 0;
                dto.DeviceCommunicationInfo.ReceivedPacketsCount = mcomdtEx.PRX ?? 0;
                dto.DeviceCommunicationInfo.SentPacketsCount = mcomdtEx.PTX ?? 0;
                dto.DeviceCommunicationInfo.ReceivedBytesCount = mcomdtEx.BRX ?? 0;
                dto.DeviceCommunicationInfo.SentBytesCount = mcomdtEx.BTX ?? 0;
                dto.DeviceCommunicationInfo.AcquisitionDate = mcomdtEx.DTE;
                dto.DeviceCommunicationInfo.Mode = mcomdtEx.MOD.Wrap(context);
                dto.DeviceCommunicationInfo.LastHesStrategyStep = mcomdtEx.BMK.Wrap(context);
                dto.DeviceCommunicationInfo.Result = mcomdtEx.FSTC.Wrap(context);
                dto.DeviceCommunicationInfo.FailReason = mcomdtEx.GRA.Wrap(context);
            }

            dto.CreationDate = mcomdtEx.UCD;

            M_PLGKEY plgKey = new M_PLGKEY() { IDN = mcomdtEx.IDN, KPL = mcomdtEx.KPL };
            dto.HesPlugin = new HesPluginMainInfoV1()
            {
                Id = plgKey.GetId(context.Encryptor),
                Description = mcomdtEx.DPL
            };

            dto.HesProtocol = new DeviceHesProtocolV1()
            {
                Code = mcomdtEx.PRT,
                Description = DeviceHesProtocolCodeExtensions.MapCodeToDescription(mcomdtEx.PRT)
            };

            dto.EndDate = mcomdtEx.DTE;
            dto.CommandExternalId = mcomdtEx.HESTKT;

            return dto;
        }

        public static InternalCommunicationForAlarmProcessingV1 MapForAlarmProcessing(M_ICOMDA_KS icomda, IMdmContext context)
        {
            if (!icomda.IsValid())
                return null;

            var result = new InternalCommunicationForAlarmProcessingV1();

            result.Id = icomda.ID;
            result.DeviceId = (new MSEKEY() { IDN = icomda.IDN, KSE = icomda.KSE }).GetId(context.Encryptor);
            result.CommunicationDate = $"{icomda.DC}{icomda.TC}".ParseDbValue(StringDateMode.yyyyMMddHHmmss);
            result.CommunicationResult = icomda.FSTC;
            result.ServiceKind = icomda.KS;

            return result;
        }

        private static CompanyMainInfoV1 MapCompanyMainInfoV1(M_ICOMDEx micomdEx, ITrnContext context)
        {
            var dto = new CompanyMainInfoV1();

            var sinfoKey = new SINFOKEY() { IDN = micomdEx.IDN };

            if (!sinfoKey.IsValid())
                return dto;

            dto = CompanyV1MappingHelper.MapCompanyMainInfoV1(micomdEx, context);

            return dto;
        }

        private static CompanyMainInfoV1 MapCompanyMainInfoV1(M_COMDTEx mcomdtEx, ITrnContext context)
        {
            var dto = new CompanyMainInfoV1();

            var sinfoKey = new SINFOKEY() { IDN = mcomdtEx.IDN };

            if (!sinfoKey.IsValid())
                return dto;

            dto = CompanyV1MappingHelper.MapCompanyMainInfoV1(mcomdtEx, context);

            return dto;
        }

        private static WarehouseDeviceV1 MapWarehouseDeviceV1(M_ICOMDEx micomdEx, ITrnContext context)
        {
            var dto = new WarehouseDeviceV1();

            var mseKey = new MSEKEY() { IDN = micomdEx.IDN, KSE = micomdEx.KSE };

            if (!mseKey.IsValid())
                return dto;

            MSEEx mseEx = new MSEEx()
            {
                IDN = micomdEx.IDN,
                KSE = micomdEx.KSE,
                CODMSE = micomdEx.CODMSE,
                MAM = micomdEx.MAM,
                MOM = micomdEx.MOM,
                BRAND_MODEL = micomdEx.BRAND_MODEL,
                KS = micomdEx.KS,
                TTM = micomdEx.TTM,
                CODMTE = micomdEx.CODMTE,
                CLM = micomdEx.CLM,
                NCM = micomdEx.NCM,
                POI = micomdEx.POI,
                POM = micomdEx.POM,
                FMS = micomdEx.FMS,
                FTYM = micomdEx.FTYM,
                TYP = micomdEx.TYP,
                IDTLT = micomdEx.IDTLT,
                PROTOCOL = micomdEx.PROTOCOL,
                VF = micomdEx.VF,
                DNE1 = micomdEx.DNE1,
            };

            return WarehouseDeviceV1MappingHelper.MapWarehouseDeviceV1(mseEx, context);
        }

        private static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(M_ICOMDExEx micomdExEx, ITrnContext context)
        {
            var dto = new SupplyPointMainInfoV1();

            var uteKey = new UTEKEY() { IDN = micomdExEx.IDN, KUT = micomdExEx.KUT };

            if (!uteKey.IsValid())
                return dto;

            dto = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(micomdExEx, context);

            return dto;
        }

        private static CustomerMainInfoV1 MapCustomerMainInfoV1(M_ICOMDExEx micomdExEx, ITrnContext context)
        {
            var dto = new CustomerMainInfoV1();

            var keyUfi = new UFIKEY() { IDN = micomdExEx.IDN, KUF = micomdExEx.KUF };
            var keyUtu = new UTUKEY() { IDN = micomdExEx.IDN, KUU = micomdExEx.KUU };

            if (!keyUfi.IsValid() && !keyUtu.IsValid())
                return dto;

            dto.Id = keyUfi.IsValid() ? keyUfi.GetId(context.Encryptor) : keyUtu.GetId(context.Encryptor);
            dto.Code = micomdExEx.CODUU;
            dto.Description = micomdExEx.DESCR;

            return dto;
        }
    }
}