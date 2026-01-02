using DBEnum;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MMUEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters
{
    public static class SupplyPointMeterV1MappingHelper
    {
        public static SupplyPointMeterV1 MapSupplyPointMeterV1(MMUEx mmuEx, ITrnContext context)
        {
            SupplyPointMeterV1 dto = new SupplyPointMeterV1();

            if (!mmuEx.IsValid())
                return dto;

            dto.Id = mmuEx.GetId(context.Encryptor);
            dto.InstallationDate = mmuEx.DMON;
            dto.RemovalDate = null;
            dto.PhysicalAddress = mmuEx.INDFIS;
            dto.DevicePhoneNumber = mmuEx.TEL;
            dto.DeviceNetworkAddress = !mmuEx.IPA.IsNullOrWhiteSpace() && !mmuEx.IPP.IsNullOrWhiteSpace() ? mmuEx.IPA + ":" + mmuEx.IPP : null;
            dto.IpAddress = mmuEx.IPA;
            dto.IpPort = mmuEx.IPP;
            if (mmuEx.DMOF != DateTime.MaxValue)
                dto.RemovalDate = mmuEx.DMOF;
            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(mmuEx, context);
            dto.Meter = MapMeterV1(mmuEx, context);

            return dto;
        }

        public static InternalSupplyPointMeterV1 MapInternalSupplyPointMeterV1(MMU mmu, ITrnContext context)
        {
            InternalSupplyPointMeterV1 dto = new InternalSupplyPointMeterV1();

            UTEKEY keyUte = new UTEKEY() { IDN = mmu.IDN, KUT = mmu.KUT };
            MSEKEY keyMse = new MSEKEY() { IDN = mmu.IDN, KSE = mmu.KSE };

            if (!(mmu.IsValid() && keyUte.IsValid() && keyMse.IsValid()))
                return dto;

            dto.Id = mmu.GetId(context.Encryptor);
            dto.InstallationDate = mmu.DMON;
            dto.RemovalDate = null;
            if (mmu.DMOF != DateTime.MaxValue)
                dto.RemovalDate = mmu.DMOF;
            dto.SupplyPointId = keyUte.GetId(context.Encryptor);
            dto.MeterId = keyMse.GetId(context.Encryptor);

            return dto;
        }

        public static InstalledMeterV1 MapInstalledMeterV1(MSEEx mseEx, ITrnContext context)
        {
            SupplyPointMeterV1 dto = new SupplyPointMeterV1();

            if (mseEx.IDN.IsNullOrWhiteSpace() || mseEx.KMU.IsNullOrWhiteSpace())
                return dto;

            dto.Id = new MMUKEY() { IDN = mseEx.IDN, KMU = mseEx.KMU }.GetId(context.Encryptor);
            dto.InstallationDate = mseEx.DMON;
            dto.RemovalDate = null;
            if (mseEx.DMOF != DateTime.MaxValue)
                dto.RemovalDate = mseEx.DMOF;

            return dto;
        }

        public static InstalledMeterV1 MapInstalledMeterV1(UTEEx uteEx, ITrnContext context)
        {
            InstalledMeterV1 dto = new InstalledMeterV1();

            if (uteEx.IDN.IsNullOrWhiteSpace() || uteEx.KMU.IsNullOrWhiteSpace())
                return dto;

            dto.Id = new MMUKEY() { IDN = uteEx.IDN, KMU = uteEx.KMU }.GetId(context.Encryptor);
            dto.InstallationDate = uteEx.DMON.Value;
            dto.RemovalDate = uteEx.DMOF.HasValue && uteEx.DMOF.Value == DateTime.MaxValue ? null : uteEx.DMOF;

            return dto;
        }

        public static MeterMainInfoV1 MapMeterMainInfoV1(MSE mse, ITrnContext context)
        {
            MeterMainInfoV1 dto = new MeterMainInfoV1();

            if (!mse.IsValid())
                return dto;

            dto.Id = mse.GetId(context.Encryptor);
            dto.SerialNumber = mse.CODMSE;
            dto.RemoteReadingId = mse.IDTLT;

            return dto;
        }

        public static MeterV1 MapMeterV1(MMUEx mmuEx, ITrnContext context)
        {
            MeterV1 dto = new MeterV1();

            if (mmuEx.IDN.IsNullOrWhiteSpace() || mmuEx.KSE.IsNullOrWhiteSpace())
                return dto;

            dto.Id = new MSEKEY() { IDN = mmuEx.IDN, KSE = mmuEx.KSE }.GetId(context.Encryptor);
            dto.SerialNumber = mmuEx.CODMSE;
            dto.Brand = mmuEx.MAM;
            dto.Model = mmuEx.MOM;
            dto.Description = mmuEx.BRAND_MODEL;
            dto.Service = mmuEx.KS.Wrap(context);
            dto.SizeClass = (mmuEx.KS == MdmServiceKind.Electric ? MapMdmExternalSizeClassKind(mmuEx.TTM, mmuEx.CODMTE) : MapMdmExternalSizeClassKind(mmuEx.CLM)).Wrap(context);
            dto.Digits = mmuEx.NCM;
            dto.MinimumSize = mmuEx.POI;
            dto.MaximumSize = mmuEx.POM;
            dto.HesProtocol = mmuEx.PROTOCOL.ToDeviceHesProtocolV1();

            dto.Kind = null; //default value
            if (mmuEx.TYP.IsNullOrWhiteSpace() && mmuEx.FTYM.IsNullOrWhiteSpace())
                dto.Kind = MdmMeterKind.Meter.Wrap(context);
            if (mmuEx.TYP.IsNullOrWhiteSpace() && mmuEx.FTYM == "C")
                dto.Kind = MdmMeterKind.SmartMeter.Wrap(context);

            dto.CommunicationMode = mmuEx.FCM.Wrap(context);

            dto.RemoteReadingId = mmuEx.IDTLT;
            dto.CommunicationParameters = MapDeviceCommunicationParametersV1(mmuEx, context);

            if (mmuEx.KS == MdmServiceKind.Electric)
            {
                dto.ElectricMeterCategory = SupplyPointMeterV1MappingHelper.MapMdmMeterCategoryForElectricServiceKind(mmuEx.TTM, mmuEx.CODMTE).Wrap(context);
            }

            return dto;
        }

        public static MeterV1 MapMeterV1(UTEEx uteEx, ITrnContext context)
        {
            MeterV1 dto = new MeterV1();

            if (uteEx.IDN.IsNullOrWhiteSpace() || uteEx.KSE.IsNullOrWhiteSpace())
                return dto;

            dto.Id = new MSEKEY() { IDN = uteEx.IDN, KSE = uteEx.KSE }.GetId(context.Encryptor);
            dto.SerialNumber = uteEx.CODMSE;
            dto.Brand = uteEx.MAM;
            dto.Model = uteEx.MOM;
            dto.Description = uteEx.BRAND_MODEL;
            dto.Service = uteEx.KS.Wrap(context);
            dto.SizeClass = (uteEx.KS == MdmServiceKind.Electric ? MapMdmExternalSizeClassKind(uteEx.TTM, uteEx.CODMTE) : MapMdmExternalSizeClassKind(uteEx.CLM)).Wrap(context);
            dto.Digits = uteEx.NCM;
            dto.MinimumSize = uteEx.POI;
            dto.MaximumSize = uteEx.POM;
            dto.HesProtocol = uteEx.PROTOCOL.ToDeviceHesProtocolV1();

            dto.Kind = null; //default value
            if (uteEx.TYP.IsNullOrWhiteSpace() && uteEx.FTYM.IsNullOrWhiteSpace())
                dto.Kind = MdmMeterKind.Meter.Wrap(context);
            if (uteEx.TYP.IsNullOrWhiteSpace() && uteEx.FTYM == "C")
                dto.Kind = MdmMeterKind.SmartMeter.Wrap(context);

            if (uteEx.KS == MdmServiceKind.Electric)
            {
                dto.ElectricMeterCategory = MapMdmMeterCategoryForElectricServiceKind(uteEx.TTM, uteEx.CODMTE).Wrap(context);
            }

            dto.RemoteReadingId = uteEx.IDTLT;
            dto.CommunicationParameters = MapDeviceCommunicationParametersV1(uteEx, context);
            dto.CommunicationMode = uteEx.MMU_FCM.Wrap(context);
            return dto;
        }

        public static DeviceCommunicationParametersV1 MapDeviceCommunicationParametersV1(MSEEx mseEx, ITrnContext context)
        {
            return new DeviceCommunicationParametersV1()
            {
                FirmwareVersion = mseEx.VF,
            };
        }

        public static DeviceCommunicationParametersV1 MapDeviceCommunicationParametersV1(MMUEx mmuEx, ITrnContext context)
        {
            return new DeviceCommunicationParametersV1()
            {
                FirmwareVersion = mmuEx.VF,
            };
        }

        public static DeviceCommunicationParametersV1 MapDeviceCommunicationParametersV1(MMCEx mmcEx, ITrnContext context)
        {
            return new DeviceCommunicationParametersV1()
            {
                FirmwareVersion = mmcEx.VF,
            };
        }

        public static DeviceCommunicationParametersV1 MapDeviceCommunicationParametersV1(UTEEx uteEx, ITrnContext context)
        {
            return new DeviceCommunicationParametersV1()
            {
                FirmwareVersion = uteEx.VF,
            };
        }

        public static InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> MapForTammExtendedSynchronization(M_MMUEX_MMU orm, ITrnContext context)
        {
            var item = new InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>()
            {
                ActualFields = new InternalSupplyPointMeterForTammSynchronizationV1()
                {
                    InstallationDate = orm.DMON,
                    RemovalDate = orm.DMOF,
                    IpAddress = orm.IPA,
                    IpPort = orm.IPP,
                    PrimaryPhoneNumber = orm.TEL,
                    SecondaryPhoneNumber = orm.TELD,
                    CommunicationModeForElectricService = orm.FCM?.GetDbValue(),
                    HesProtocolCode = orm.DL,
                    RemoteReadingId = orm.IDTLT,
                    PhysicalAddress = orm.INDFIS,
                    ServiceKind = orm.KS,
                    PhysicalDeliveryPointsCategory = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(orm.PPR_FCAT, orm.RUTG, orm.RUTH),
                    SerialNumber = orm.CODMSE,
                    SupplyPointId = (new UTEKEY() { IDN = orm.IDN, KUT = orm.KUT }).GetId(context.Encryptor),
                    DeviceId = (new MSEKEY() { IDN = orm.IDN, KSE = orm.KSE }).GetId(context.Encryptor),
                    DeviceStatus = orm.FMS,
                    DisableClockSynchronization = orm.NCLK
                },
                Id = orm.GetId(context.Encryptor),
                SupplyPointCode = orm.CODUTE,
                CompanyId = (new SINFOKEY() { IDN = orm.IDN }).GetId(context.Encryptor),
                LastUpdate = orm.UPD.ToString().TryUnPackDateTimeyyyyMMddHHmmss(),
                StoredFields = orm.VCHECK.DeserializeJson<InternalSupplyPointMeterForTammSynchronizationV1>(context)
            };

            return item;
        }

        public static MdmExternalSizeClassKind? MapMdmExternalSizeClassKind(string typeSizeClass)
        {
            if (typeSizeClass == null)
            {
                return null;
            }

            if (!DBEnum<MdmSizeClassKind>.TryParseDBValue(typeSizeClass, out MdmSizeClassKind _sizeClass )) {
                return null;
            }

            switch (_sizeClass)
            {
                case MdmSizeClassKind.G1dot6:
                    return MdmExternalSizeClassKind.G1dot6;
                case MdmSizeClassKind.G2dot5:
                    return MdmExternalSizeClassKind.G2dot5;
                case MdmSizeClassKind.G4:
                    return MdmExternalSizeClassKind.G4;
                case MdmSizeClassKind.G5:
                    return MdmExternalSizeClassKind.G5;
                case MdmSizeClassKind.G6:
                    return MdmExternalSizeClassKind.G6;
                case MdmSizeClassKind.G10:
                    return MdmExternalSizeClassKind.G10;
                case MdmSizeClassKind.G16:
                    return MdmExternalSizeClassKind.G16;
                case MdmSizeClassKind.G22:
                    return MdmExternalSizeClassKind.G22;
                case MdmSizeClassKind.G25:
                    return MdmExternalSizeClassKind.G25;
                case MdmSizeClassKind.G40:
                    return MdmExternalSizeClassKind.G40;
                case MdmSizeClassKind.G65:
                    return MdmExternalSizeClassKind.G65;
                case MdmSizeClassKind.G80:
                    return MdmExternalSizeClassKind.G80;
                case MdmSizeClassKind.G100:
                    return MdmExternalSizeClassKind.G100;
                case MdmSizeClassKind.G150:
                    return MdmExternalSizeClassKind.G150;
                case MdmSizeClassKind.G160:
                    return MdmExternalSizeClassKind.G160;
                case MdmSizeClassKind.G200:
                    return MdmExternalSizeClassKind.G200;
                case MdmSizeClassKind.G250:
                    return MdmExternalSizeClassKind.G250;
                case MdmSizeClassKind.G400:
                    return MdmExternalSizeClassKind.G400;
                case MdmSizeClassKind.G650:
                    return MdmExternalSizeClassKind.G650;
                case MdmSizeClassKind.G700:
                    return MdmExternalSizeClassKind.G700;
                case MdmSizeClassKind.G1000:
                    return MdmExternalSizeClassKind.G1000;
                case MdmSizeClassKind.G1600:
                    return MdmExternalSizeClassKind.G1600;
                case MdmSizeClassKind.G2500:
                    return MdmExternalSizeClassKind.G2500;
                case MdmSizeClassKind.Gdm:
                    return MdmExternalSizeClassKind.Gme;
                case MdmSizeClassKind.Gme:
                    return MdmExternalSizeClassKind.Gme;
                case MdmSizeClassKind.Gism:
                    return MdmExternalSizeClassKind.SinglePhase;
                case MdmSizeClassKind.Gist:
                    return MdmExternalSizeClassKind.ThreePhase;
                case MdmSizeClassKind.Giss:
                    return MdmExternalSizeClassKind.ThreePhaseSemiDirect;
                case MdmSizeClassKind.Gemis:
                    return MdmExternalSizeClassKind.SinglePhase;
                case MdmSizeClassKind.Getis:
                    return MdmExternalSizeClassKind.ThreePhase;
                case MdmSizeClassKind.Gesis:
                    return MdmExternalSizeClassKind.ThreePhaseSemiDirect;
                default:
                    return null;
            }            
        }

        public static MdmExternalSizeClassKind? MapMdmExternalSizeClassKind(string type, string subtype)
        {

            if (type.IsNullOrEmpty())
                return null;

            if (type == MdmSizeClassKind.Gdm.GetDbValue())
                return MdmExternalSizeClassKind.Gme;
            else if (type == MdmSizeClassKind.Gme.GetDbValue())
                return MdmExternalSizeClassKind.Gme;
            else if (type == "E")
            {
                if (subtype == MdmSizeClassKind.Gism.GetDbValue())
                    return MdmExternalSizeClassKind.SinglePhase;
                else if (subtype == MdmSizeClassKind.Gist.GetDbValue())
                    return MdmExternalSizeClassKind.ThreePhase;
                else if (subtype == MdmSizeClassKind.Giss.GetDbValue())
                    return MdmExternalSizeClassKind.ThreePhaseSemiDirect;
                else if (subtype == MdmSizeClassKind.Gemis.GetDbValue())
                    return MdmExternalSizeClassKind.SinglePhase;
                else if (subtype == MdmSizeClassKind.Getis.GetDbValue())
                    return MdmExternalSizeClassKind.ThreePhase;
                else if (subtype == MdmSizeClassKind.Gesis.GetDbValue())
                    return MdmExternalSizeClassKind.ThreePhaseSemiDirect;
                else
                    return MdmExternalSizeClassKind.Gme;
            }

            return null;
        }
        public static MdmMeterCategoryForElectricServiceKind? MapMdmMeterCategoryForElectricServiceKind(string type, string subtype)
        {

            if (type.IsNullOrEmpty())
                return null;

            if (type == MdmSizeClassKind.Gdm.GetDbValue())
                return MdmMeterCategoryForElectricServiceKind.GME;
            else if (type == MdmSizeClassKind.Gme.GetDbValue())
                return MdmMeterCategoryForElectricServiceKind.GME;
            else if (type == "E")
            {
                if (subtype == MdmSizeClassKind.Gism.GetDbValue())
                    return MdmMeterCategoryForElectricServiceKind.Enel1G;
                else if (subtype == MdmSizeClassKind.Gist.GetDbValue())
                    return MdmMeterCategoryForElectricServiceKind.Enel1G;
                else if (subtype == MdmSizeClassKind.Giss.GetDbValue())
                    return MdmMeterCategoryForElectricServiceKind.Enel1G;
                else if (subtype == MdmSizeClassKind.Gemis.GetDbValue())
                    return MdmMeterCategoryForElectricServiceKind.Enel2G;
                else if (subtype == MdmSizeClassKind.Getis.GetDbValue())
                    return MdmMeterCategoryForElectricServiceKind.Enel2G;
                else if (subtype == MdmSizeClassKind.Gesis.GetDbValue())
                    return MdmMeterCategoryForElectricServiceKind.Enel2G;
                else
                    return MdmMeterCategoryForElectricServiceKind.GME;
            }

            return null;
        }
        public static MdmExternalSizeClassKind? MapMdmExternalSizeClassKind(double? size)
        {
            if (!size.HasValue)
                return null;

            if (size.Value == 1.6)
                return MdmExternalSizeClassKind.G1dot6;
            else if (size.Value == 2.5)
                return MdmExternalSizeClassKind.G2dot5;
            else if (size.Value == 4)
                return MdmExternalSizeClassKind.G4;
            else if (size.Value == 5)
                return MdmExternalSizeClassKind.G5;
            else if (size.Value == 6)
                return MdmExternalSizeClassKind.G6;
            else if (size.Value == 10)
                return MdmExternalSizeClassKind.G10;
            else if (size.Value == 16)
                return MdmExternalSizeClassKind.G16;
            else if (size.Value == 22)
                return MdmExternalSizeClassKind.G22;
            else if (size.Value == 25)
                return MdmExternalSizeClassKind.G25;
            else if (size.Value == 40)
                return MdmExternalSizeClassKind.G40;
            else if (size.Value == 65)
                return MdmExternalSizeClassKind.G65;
            else if (size.Value == 80)
                return MdmExternalSizeClassKind.G80;
            else if (size.Value == 100)
                return MdmExternalSizeClassKind.G100;
            else if (size.Value == 150)
                return MdmExternalSizeClassKind.G150;
            else if (size.Value == 160)
                return MdmExternalSizeClassKind.G160;
            else if (size.Value == 200)
                return MdmExternalSizeClassKind.G200;
            else if (size.Value == 250)
                return MdmExternalSizeClassKind.G250;
            else if (size.Value == 400)
                return MdmExternalSizeClassKind.G400;
            else if (size.Value == 650)
                return MdmExternalSizeClassKind.G650;
            else if (size.Value == 700)
                return MdmExternalSizeClassKind.G700;
            else if (size.Value == 1000)
                return MdmExternalSizeClassKind.G1000;
            else if (size.Value == 1600)
                return MdmExternalSizeClassKind.G1600;
            else if (size.Value == 2500)
                return MdmExternalSizeClassKind.G2500;

            return null;
        }
      
        public static double? MapDoubleMdmSizeClassKind(MdmExternalSizeClassKind? kind)
        {
            if (!kind.HasValue)
                return null;

            if (kind.Value == MdmExternalSizeClassKind.G1dot6)
                return 1.6;
            else if (kind.Value == MdmExternalSizeClassKind.G2dot5)
                return 2.5;
            else if (kind.Value == MdmExternalSizeClassKind.G4)
                return 4;
            else if (kind.Value == MdmExternalSizeClassKind.G5)
                return 5;
            else if (kind.Value == MdmExternalSizeClassKind.G6)
                return 6;
            else if (kind.Value == MdmExternalSizeClassKind.G10)
                return 10;
            else if (kind.Value == MdmExternalSizeClassKind.G16)
                return 16;
            else if (kind.Value == MdmExternalSizeClassKind.G22)
                return 22;
            else if (kind.Value == MdmExternalSizeClassKind.G25)
                return 25;
            else if (kind.Value == MdmExternalSizeClassKind.G40)
                return 40;
            else if (kind.Value == MdmExternalSizeClassKind.G65)
                return 65;
            else if (kind.Value == MdmExternalSizeClassKind.G80)
                return 80;
            else if (kind.Value == MdmExternalSizeClassKind.G100)
                return 100;
            else if (kind.Value == MdmExternalSizeClassKind.G150)
                return 150;
            else if (kind.Value == MdmExternalSizeClassKind.G160)
                return 160;
            else if (kind.Value == MdmExternalSizeClassKind.G200)
                return 200;
            else if (kind.Value == MdmExternalSizeClassKind.G250)
                return 250;
            else if (kind.Value == MdmExternalSizeClassKind.G400)
                return 400;
            else if (kind.Value == MdmExternalSizeClassKind.G650)
                return 650;
            else if (kind.Value == MdmExternalSizeClassKind.G700)
                return 700;
            else if (kind.Value == MdmExternalSizeClassKind.G1000)
                return 1000;
            else if (kind.Value == MdmExternalSizeClassKind.G1600)
                return 1600;
            else if (kind.Value == MdmExternalSizeClassKind.G2500)
                return 2500;

            return null;
        }
        
        public static string MapStringMdmSizeClassKind(MdmSizeClassKind? kind)
        {
            if (!kind.HasValue)
                return null;

            if (kind.Value == MdmSizeClassKind.Gdm)
                return MdmSizeClassKind.Gdm.GetDbValue();
            else if (kind.Value == MdmSizeClassKind.Gme)
                return MdmSizeClassKind.Gme.GetDbValue();
            else if (kind.Value == MdmSizeClassKind.Gism)
                return MdmSizeClassKind.Gism.GetDbValue();
            else if (kind.Value == MdmSizeClassKind.Gist)
                return MdmSizeClassKind.Gist.GetDbValue();
            else if (kind.Value == MdmSizeClassKind.Giss)
                return MdmSizeClassKind.Giss.GetDbValue();
            else if (kind.Value == MdmSizeClassKind.Gemis)
                return MdmSizeClassKind.Gemis.GetDbValue();
            else if (kind.Value == MdmSizeClassKind.Getis)
                return MdmSizeClassKind.Getis.GetDbValue();
            else if (kind.Value == MdmSizeClassKind.Gesis)
                return MdmSizeClassKind.Gesis.GetDbValue();

            return null;
        }

        public static void MapWithBaseSupplyPointMeterV1(MMU mmu, SupplyPointMeterV1 dto, string ups, DateTime upd, ITrnContext context)
        {
            MMUKEY keyMmu = UTEKEY.FromId<MMUKEY>(dto.Id, context.Encryptor);
            UTEKEY keyUte = UTEKEY.FromId<UTEKEY>(dto.SupplyPoint.Id, context.Encryptor);
            MSEKEY keyMse = UTEKEY.FromId<MSEKEY>(dto.Meter.Id, context.Encryptor);

            mmu.IDN = keyMmu.IDN;
            mmu.KMU = keyMmu.KMU;
            mmu.KUT = keyUte.KUT;
            mmu.KSE = keyMse.KSE;
            mmu.DMON = !dto.InstallationDate.HasValue ? DateTime.MinValue : dto.InstallationDate.Value;
            mmu.DMOF = !dto.RemovalDate.HasValue ? DateTime.MaxValue : dto.RemovalDate.Value;
            mmu.UPS = ups;
            mmu.UPD = upd;
            mmu.IPA = dto.IpAddress;
            mmu.IPP = dto.IpPort;
            mmu.TEL = dto.DevicePhoneNumber;
            mmu.INDFIS = dto.PhysicalAddress;
            mmu.FCM = dto.Meter.CommunicationMode;
        }
    }
}