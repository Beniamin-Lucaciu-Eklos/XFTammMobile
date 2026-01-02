using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Sim;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters
{
    public static class WarehouseMeterV1MappingHelper
    {
        public static WarehouseMeterV1 MapWarehouseMeterV1(MSEEx mseEx, Dictionary<string, M_PLG> m_plgDefault, ITrnContext context)
        {
            WarehouseMeterV1 dto = new WarehouseMeterV1();

            if (!mseEx.IsValid())
                return dto;

            MapWithBaseWarehouseMeterV1(dto, mseEx, m_plgDefault, context);

            return dto;
        }

        public static void MapWithBaseWarehouseMeterV1(WarehouseMeterV1 dto, MSEEx mseEx, Dictionary<string, M_PLG> m_plgDefault, ITrnContext context)
        {
            dto.Id = mseEx.GetId(context.Encryptor);
            dto.SerialNumber = mseEx.CODMSE;
            dto.Brand = mseEx.MAM;
            dto.Model = mseEx.MOM;
            dto.Description = mseEx.BRAND_MODEL;
            dto.Service = mseEx.KS.Wrap(context);
            dto.SizeClass = (mseEx.KS == MdmServiceKind.Electric ? SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(mseEx.TTM, mseEx.CODMTE) : SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(mseEx.CLM)).Wrap(context);
            //dto.MeasurementConversion = null; //mmuEx.FSL o TBD;
            dto.Digits = mseEx.NCM;
            dto.MinimumSize = mseEx.POI;
            dto.MaximumSize = mseEx.POM;
            dto.Status = mseEx.FMS.Wrap(context);

            dto.Kind = null; //default value
            if (mseEx.TYP.IsNullOrWhiteSpace() && mseEx.FTYM.IsNullOrWhiteSpace())
                dto.Kind = MdmMeterKind.Meter.Wrap(context);
            if (mseEx.TYP.IsNullOrWhiteSpace() && mseEx.FTYM == "C")
                dto.Kind = MdmMeterKind.SmartMeter.Wrap(context);

            dto.HesProtocol = mseEx.PROTOCOL.ToDeviceHesProtocolV1();
            dto.RemoteReadingId = mseEx.IDTLT;
            dto.CommunicationParameters = SupplyPointMeterV1MappingHelper.MapDeviceCommunicationParametersV1(mseEx, context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(mseEx, context);
            dto.Sim = WarehouseMeterV1MappingHelper.MapSimReducedV1(mseEx, context);
            dto.Plugin = MapPluginMainInfoV1(mseEx, m_plgDefault, context);
            dto.IpAddress = mseEx.MMU_IPA;
            dto.IpPort = mseEx.MMU_IPP;
            dto.CommunicationMode = mseEx.MMU_FCM.Wrap(context);
            dto.IsDeviceInstalled = !string.IsNullOrEmpty(mseEx.KMU);
            if (mseEx.KS == MdmServiceKind.Electric)
            {
                dto.ElectricMeterCategory = SupplyPointMeterV1MappingHelper.MapMdmMeterCategoryForElectricServiceKind(mseEx.TTM, mseEx.CODMTE).Wrap(context);
            }

            dto.DisableClockSynchronization = mseEx.M_MSEEX_NCLK;
        }

        public static SimReducedV1 MapSimReducedV1(MSEEx mseEx, ITrnContext context)
        {
            SimReducedV1 dto = new SimReducedV1();

            if ((!mseEx.IDN.IsNullOrWhiteSpace() && !mseEx.SIM_KSE.IsNullOrWhiteSpace()) ||
                (!mseEx.IDN.IsNullOrWhiteSpace() && !mseEx.SIM_KMC.IsNullOrWhiteSpace() && !mseEx.KUT.IsNullOrWhiteSpace() && !mseEx.KMU.IsNullOrWhiteSpace() && !mseEx.KSE.IsNullOrWhiteSpace()))
            {
                if (!mseEx.IDN.IsNullOrWhiteSpace() && !mseEx.SIM_KSE.IsNullOrWhiteSpace())
                    dto.Id = new MSEKEY() { IDN = mseEx.IDN, KSE = mseEx.SIM_KSE }.GetId(context.Encryptor);
                else
                    dto.Id = new MMCKEY() { IDN = mseEx.IDN, KMC = mseEx.SIM_KMC }.GetId(context.Encryptor);

                dto.SerialNumber = mseEx.SIM_CODMSE;
                dto.VoiceNumber = mseEx.SIM_TEL;
                dto.DataNumber = mseEx.SIM_TELD;
                dto.Brand = mseEx.SIM_OPE;
            }

            return dto;
        }

        public static HesPluginMainInfoV1 MapPluginMainInfoV1(MSEEx mseEx, Dictionary<string, M_PLG> m_plgDefault, ITrnContext context)
        {
            HesPluginMainInfoV1 dto = new HesPluginMainInfoV1();

            if (!mseEx.KPL.IsNullOrWhiteSpace())
            {
                dto.Id = new M_PLGKEY() { IDN = mseEx.IDN, KPL = mseEx.KPL }.GetId(context.Encryptor);
                dto.Description = mseEx.DPL;
            }
            else if (m_plgDefault != null && m_plgDefault.ContainsKey(mseEx.IDN))
            {
                M_PLG m_plg = m_plgDefault[mseEx.IDN];
                dto.Id = m_plg.GetId(context.Encryptor);
                dto.Description = m_plg.DPL;
            }

            return dto;
        }

        public static MSE MapWarehouseMeterV1(WarehouseMeterV1 dto, double? clm, string prt, string ktm, string ups, DateTime upd, ITrnContext context)
        {
            MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(dto.Id, context.Encryptor);

            return new MSE()
            {
                IDN = keyMse.IDN ?? null,
                KSE = keyMse.KSE ?? null,
                CODMSE = dto.SerialNumber,
                MAM = dto.Brand,
                MOM = dto.Model,
                KS = dto.Service.Value.Value,
                NCM = dto.Digits,
                POI = dto.MinimumSize,
                POM = dto.MaximumSize,
                IDTLT = dto.RemoteReadingId,
                FMS = dto.Status.Value.Value,
                CLM = clm,
                PRT = prt,
                KTM = ktm,
                UPS = ups,
                UPD = upd,
            };
        }

        public static void MapWithBaseWarehouseMeterV1(MSE mse, WarehouseMeterV1 dto, double? clm, string prt, string ktm, string ups, DateTime upd)
        {
            mse.CODMSE = dto.SerialNumber;
            mse.CLM = clm;
            mse.MAM = dto.Brand;
            mse.MOM = dto.Model;
            mse.NCM = dto.Digits;
            mse.POI = dto.MinimumSize;
            mse.POM = dto.MaximumSize;
            mse.PRT = prt;
            mse.IDTLT = dto.RemoteReadingId;
            mse.KTM = ktm;
            mse.UPS = ups;
            mse.UPD = upd;
        }

        public static void MapWithBaseWarehouseMeterV1(MMU mmu, WarehouseMeterV1 dto, double? clm, string prt, string ktm, string ups, DateTime upd)
        {
            mmu.CODMSE = dto.SerialNumber;
            mmu.CLM = clm;
            mmu.MAM = dto.Brand;
            mmu.MOM = dto.Model;
            mmu.NCM = dto.Digits;
            mmu.POI = dto.MinimumSize;
            mmu.POM = dto.MaximumSize;
            mmu.PRT = prt;
            mmu.IDTLT = dto.RemoteReadingId;
            mmu.KTM = ktm;
            mmu.UPS = ups;
            mmu.UPD = upd;

            mmu.FCM = dto.CommunicationMode.Value;
            mmu.IPA = dto.IpAddress;
            mmu.IPP = dto.IpPort;

        }

        public static TrnEnumArrayFilter<MdmSizeClassKind> MapExternalMeterSizeClassToMeterSizeClass(TrnEnumArrayFilter<MdmExternalSizeClassKind> sizeClass)
        {
            if (sizeClass == null) return null;

            var result = new TrnEnumArrayFilter<MdmSizeClassKind>();
            if (sizeClass.Value != null)
            {
                result.Value = new List<MdmSizeClassKind>();
                foreach (var item in sizeClass.Value)
                {
                    result.Value.AddRange(MapExternalMeterSizeClassToMeterSizeClass(item));
                }
            }
            if (sizeClass.FromValue != null)
            {
                result.FromValue = new List<MdmSizeClassKind>();
                foreach (var item in sizeClass.FromValue)
                {
                    result.FromValue.AddRange(MapExternalMeterSizeClassToMeterSizeClass(item));
                }
            }
            if (sizeClass.ToValue != null)
            {
                result.ToValue = new List<MdmSizeClassKind>();
                foreach (var item in sizeClass.ToValue)
                {
                    result.ToValue.AddRange(MapExternalMeterSizeClassToMeterSizeClass(item));
                }
            }
            return result;
        }
        public static List<MdmSizeClassKind> MapExternalMeterSizeClassToMeterSizeClass(MdmExternalSizeClassKind sizeClass)
        {
            List<MdmSizeClassKind> sizeKinds = new List<MdmSizeClassKind>();
            switch (sizeClass)
            {
                case MdmExternalSizeClassKind.SinglePhase:
                    sizeKinds.Add(MdmSizeClassKind.Gism);
                    sizeKinds.Add(MdmSizeClassKind.Gemis);

                    break;
                case MdmExternalSizeClassKind.ThreePhase:
                    sizeKinds.Add(MdmSizeClassKind.Gist);
                    sizeKinds.Add(MdmSizeClassKind.Getis);

                    break;
                case MdmExternalSizeClassKind.ThreePhaseSemiDirect:
                    sizeKinds.Add(MdmSizeClassKind.Giss);
                    sizeKinds.Add(MdmSizeClassKind.Gesis);
                    break;
                case MdmExternalSizeClassKind.Gme:
                    sizeKinds.Add(MdmSizeClassKind.Gme);
                    sizeKinds.Add(MdmSizeClassKind.Gdm);
                    break;
                default: // all gas's items and GME
                    sizeKinds.Add((MdmSizeClassKind)Enum.Parse(typeof(MdmSizeClassKind), sizeClass.ToString()));
                    break;
            }
            return sizeKinds;
        }
    }
}
