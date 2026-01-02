using System;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Position;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_UTEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.PIM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.STE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTSTA;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTV;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Plants;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointBillingSystems;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointConditions;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointCustomers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointStatus;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints
{
    public static class SupplyPointV1MappingHelper
    {
        public static SupplyPointV1 MapSupplyPointV1(UTEEx uteEx, ITrnContext context)
        {
            SupplyPointV1 dto = new SupplyPointV1();

            if (!uteEx.IsValid())
                return dto;

            FillSupplyPointReducedV1(dto, uteEx, context);

            dto.MasterCode = uteEx.MASTERCODE;
            dto.IsMaster = dto.Code == dto.MasterCode;
            dto.Plant = PlantV1MappingHelper.MapPlantV1(uteEx, context);
            dto.Position = MapPositionV1(uteEx, context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(uteEx, context);

            return dto;
        }

        public static void FillSupplyPointReducedV1(SupplyPointReducedV1 dto, UTE ute, ITrnContext context)
        {
            dto.Id = ute.GetId(context.Encryptor);
            dto.Code = ute.CODUTE;
            dto.Service = ute.KS.Wrap(context);
            dto.ConnectionDate = ute.DTON;
            dto.RemovalDate = ute.DTOF.HasValue && ute.DTOF.Value == DateTime.MaxValue ? null : ute.DTOF;
            dto.Note = ute.NTE;
            dto.Location = ute.UBM;
            dto.Accessibility = (ute.FAC ?? MdmAccessibilityKind.ToBeVerified).Wrap(context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(ute.IDN, null, context);
        }

        public static SupplyPointReducedV1 MapSupplyPointReducedV1(UTE ute, ITrnContext context)
        {
            SupplyPointV1 dto = new SupplyPointV1();

            if (!ute.IsValid())
                return dto;

            FillSupplyPointReducedV1(dto, ute, context);

            return dto;
        }

        public static SupplyPointExtendedV1 MapSupplyPointExtendedV1(UTEEx uteEx, ITrnContext context)
        {
            SupplyPointExtendedV1 dto = new SupplyPointExtendedV1();

            dto.Id = uteEx.GetId(context.Encryptor);
            dto.Code = uteEx.CODUTE;
            dto.MasterCode = uteEx.MASTERCODE;
            dto.IsMaster = dto.Code == dto.MasterCode;
            dto.Service = uteEx.KS.Wrap(context);
            dto.ConnectionDate = uteEx.DTON;
            dto.RemovalDate = uteEx.DTOF.HasValue && uteEx.DTOF.Value == DateTime.MaxValue ? null : uteEx.DTOF;
            dto.Note = uteEx.NTE;
            dto.Location = uteEx.UBM;
            dto.Accessibility = (uteEx.FAC ?? MdmAccessibilityKind.ToBeVerified).Wrap(context);
            dto.Status = SupplyPointStatusV1MappingHelper.MapSupplyStatusV1(uteEx, context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(uteEx, context);
            dto.Contract = MapSupplyCurrentContractV1(uteEx, context);
            dto.BillingSystem = SupplyPointBillingSystemV1MappingHelper.MapSupplyBillingSystemV1(uteEx, context);
            dto.Customer = SupplyPointCustomerV1MappingHelper.MapSupplyCustomerV1(uteEx, context);
            dto.Plant = PlantV1MappingHelper.MapPlantV1(uteEx, context);
            dto.Position = MapPositionV1(uteEx, context);
            dto.Meter = SupplyPointMeterV1MappingHelper.MapMeterV1(uteEx, context);
            dto.InstalledMeter = SupplyPointMeterV1MappingHelper.MapInstalledMeterV1(uteEx, context);
            dto.PhysicalDeliveryPointsCategory = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(uteEx.FCAT, uteEx.RUTG, uteEx.RUTH).Wrap(context);
            return dto;
        }

        public static SupplyCurrentContractV1 MapSupplyCurrentContractV1(UTEEx uteEx, ITrnContext context)
        {
            SupplyCurrentContractV1 dto = new SupplyCurrentContractV1();

            if (uteEx.IDN.IsNullOrWhiteSpace() || uteEx.KUC.IsNullOrWhiteSpace())
                return new SupplyCurrentContractV1();

            dto.Id = new UTCKEY() { IDN = uteEx.IDN, KUC = uteEx.KUC }.GetId(context.Encryptor);
            dto.Status = (uteEx.FSV ?? MdmSupplyContractStatusKind.Active).Wrap(context);
            dto.ActivationDate = uteEx.DCON;
            dto.ClosureDate = uteEx.DCOF.HasValue && uteEx.DCOF.Value == DateTime.MaxValue ? null : uteEx.DCOF;
            dto.Condition = SupplyPointConditionV1MappingHelper.MapSupplyConditionV1(uteEx, context);

            return dto;
        }

        public static PositionV1 MapPositionV1(UTEEx uteEx, ITrnContext context)
        {
            PositionV1 dto = new PositionV1();

            if (!uteEx.IsValid())
                return null;

            if (!uteEx.XKSE.IsNullOrWhiteSpace() && !uteEx.KST.IsNullOrWhiteSpace())
                dto.Id = new UteCseSteKEY() { IDN = uteEx.IDN, KUT = uteEx.KUT, KCOM = uteEx.KCOM, KST = uteEx.KST }.GetId(context.Encryptor);
            else
                dto.Id = uteEx.GetId(context.Encryptor);

            dto.ServedMunicipality = ServedMunicipalityV1MappingHelper.MapServedMunicipalityV1(uteEx, context);
            dto.ServedMunicipalityStreet = ServedMunicipalityStreetV1MappingHelper.MapServedMunicipalityStreetV1(uteEx, context);

            if (dto.ServedMunicipalityStreet == null && !uteEx.IND.IsNullOrWhiteSpace())
            {
                dto.ServedMunicipalityStreet = new ServedMunicipalityStreetV1();
                dto.ServedMunicipalityStreet.Id = uteEx.GetId(context.Encryptor);
                dto.ServedMunicipalityStreet.Street = MapPositionV1Street(uteEx.IND);
            }

            dto.Address = uteEx.ADDR;
            dto.StreetNumber = uteEx.STREET_NUMBER;
            dto.Suite = uteEx.NIN;
            dto.Room = uteEx.ROOM;
            dto.GPSPoint = MapGPSPointV1(uteEx, context);
            dto.FullAddress = MapFullAddress(dto.ServedMunicipality, dto.ServedMunicipalityStreet, dto.StreetNumber, dto.Suite, dto.Room);

            return dto;
        }

        public static GPSPointV1 MapGPSPointV1(UTEEx uteEx, ITrnContext context)
        {
            return new GPSPointV1()
            {
                Id = uteEx.GetId(context.Encryptor),
                XCoordinate = uteEx.POSX,
                YCoordinate = uteEx.POSY,
                ZCoordinate = uteEx.POSZ,
                MapDatum = uteEx.TGPS.Wrap(context),
            };
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(UTEEx uteEx, ITrnContext context)
        {
            SupplyPointMainInfoV1 dto = new SupplyPointMainInfoV1();

            if (!uteEx.IsValid())
                return dto;

            dto.Id = uteEx.GetId(context.Encryptor);
            dto.Code = uteEx.CODUTE;
            dto.MasterCode = uteEx.MASTERCODE;

            return dto;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(UTSTAEx utstaEx, ITrnContext context)
        {
            SupplyPointMainInfoV1 dto = new SupplyPointMainInfoV1();

            dto.Id = new UTEKEY() { IDN = utstaEx.IDN, KUT = utstaEx.KUT }.GetId(context.Encryptor);
            dto.Code = utstaEx.CODUTE;
            dto.MasterCode = utstaEx.MASTERCODE;

            return dto;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(UTEUTPAR uteUtpar, ITrnContext context)
        {
            SupplyPointMainInfoV1 dto = new SupplyPointMainInfoV1();

            dto.Id = new UTEKEY() { IDN = uteUtpar.IDN, KUT = uteUtpar.KUT }.GetId(context.Encryptor);
            dto.Code = uteUtpar.CODUTE;
            dto.MasterCode = uteUtpar.MASTERCODE;

            return dto;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(UTUEx utuEx, ITrnContext context)
        {
            SupplyPointMainInfoV1 dto = new SupplyPointMainInfoV1();

            dto.Id = new UTEKEY() { IDN = utuEx.IDN, KUT = utuEx.KUT }.GetId(context.Encryptor);
            dto.Code = utuEx.CODUTE;
            dto.MasterCode = utuEx.MASTERCODE;

            return dto;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(UTCEx utcEx, ITrnContext context)
        {
            SupplyPointMainInfoV1 dto = new SupplyPointMainInfoV1();

            dto.Id = new UTEKEY() { IDN = utcEx.IDN, KUT = utcEx.KUT }.GetId(context.Encryptor);
            dto.Code = utcEx.CODUTE;
            dto.MasterCode = utcEx.MASTERCODE;

            return dto;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(UTVEx utvEx, ITrnContext context)
        {
            SupplyPointMainInfoV1 dto = new SupplyPointMainInfoV1();

            dto.Id = new UTEKEY() { IDN = utvEx.IDN, KUT = utvEx.KUT }.GetId(context.Encryptor);
            dto.Code = utvEx.CODUTE;
            dto.MasterCode = utvEx.MASTERCODE;

            return dto;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(MMUEx mmuEx, ITrnContext context)
        {
            SupplyPointMainInfoV1 dto = new SupplyPointMainInfoV1();

            if (mmuEx.IDN.IsNullOrWhiteSpace() || mmuEx.KUT.IsNullOrWhiteSpace())
                return dto;

            dto.Id = new UTEKEY() { IDN = mmuEx.IDN, KUT = mmuEx.KUT }.GetId(context.Encryptor);
            dto.Code = mmuEx.CODUTE;
            dto.MasterCode = mmuEx.MASTERCODE;

            return dto;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(MSEEx mseEx, ITrnContext context)
        {
            SupplyPointMainInfoV1 dto = new SupplyPointMainInfoV1();

            if (mseEx.IDN.IsNullOrWhiteSpace() || mseEx.KUT.IsNullOrWhiteSpace())
                return dto;

            dto.Id = new UTEKEY() { IDN = mseEx.IDN, KUT = mseEx.KUT }.GetId(context.Encryptor);
            dto.Code = mseEx.CODUTE;
            dto.MasterCode = mseEx.MASTERCODE;

            return dto;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(MMCEx mmcEx, ITrnContext context)
        {
            SupplyPointMainInfoV1 dto = new SupplyPointMainInfoV1();

            if (mmcEx.IDN.IsNullOrWhiteSpace() || mmcEx.KUT.IsNullOrWhiteSpace())
                return dto;

            dto.Id = new UTEKEY() { IDN = mmcEx.IDN, KUT = mmcEx.KUT }.GetId(context.Encryptor);
            dto.Code = mmcEx.CODUTE;
            dto.MasterCode = mmcEx.MASTERCODE;

            return dto;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(PIMEx pimEx, ITrnContext context)
        {
            SupplyPointMainInfoV1 dto = new SupplyPointMainInfoV1();

            dto.Id = pimEx.GetId(context.Encryptor);
            dto.Code = pimEx.CODUTE;
            dto.MasterCode = pimEx.MASTERCODE;

            return dto;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(M_IDEDExEx midedDDEx, ITrnContext context)
        {
            UTEKEY keyUte = new UTEKEY() { IDN = midedDDEx.IDN, KUT = midedDDEx.KUT };
            SupplyPointMainInfoV1 supplyPoint = new SupplyPointMainInfoV1();

            supplyPoint.Id = keyUte.GetId(context.Encryptor);
            supplyPoint.MasterCode = midedDDEx.MASTERCODE;
            supplyPoint.Code = midedDDEx.CODUTE;

            return supplyPoint;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(M_IDEDCEx m_idedcEx, ITrnContext context)
        {
            UTEKEY keyUte = new UTEKEY() { IDN = m_idedcEx.IDN, KUT = m_idedcEx.KUT };
            SupplyPointMainInfoV1 supplyPoint = new SupplyPointMainInfoV1();

            supplyPoint.Id = keyUte.GetId(context.Encryptor);
            supplyPoint.MasterCode = m_idedcEx.MASTERCODE;
            supplyPoint.Code = m_idedcEx.CODUTE;

            return supplyPoint;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(M_ICOMDExEx micomdExEx, ITrnContext context)
        {
            UTEKEY keyUte = new UTEKEY() { IDN = micomdExEx.IDN, KUT = micomdExEx.KUT };
            SupplyPointMainInfoV1 supplyPoint = new SupplyPointMainInfoV1();

            supplyPoint.Id = keyUte.GetId(context.Encryptor);
            supplyPoint.MasterCode = micomdExEx.MASTERCODE;
            supplyPoint.Code = micomdExEx.CODUTE;

            return supplyPoint;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(M_ICOMDREx micomdrEx, ITrnContext context)
        {
            UTEKEY keyUte = new UTEKEY() { IDN = micomdrEx.IDN, KUT = micomdrEx.KUT };
            SupplyPointMainInfoV1 supplyPoint = new SupplyPointMainInfoV1();

            supplyPoint.Id = keyUte.GetId(context.Encryptor);
            supplyPoint.MasterCode = micomdrEx.MASTERCODE;
            supplyPoint.Code = micomdrEx.CODUTE;

            return supplyPoint;
        }

        public static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(M_IEVEEx ieveEx, ITrnContext context)
        {
            if (string.IsNullOrEmpty(ieveEx.KUT)) return null;

            SupplyPointMainInfoV1 dto = new SupplyPointMainInfoV1();
            UTEKEY keyUte = new UTEKEY() { IDN = ieveEx.IDN, KUT = ieveEx.KUT };

            dto.Id = keyUte.GetId(context.Encryptor);
            dto.Code = ieveEx.CODUTE;
            dto.MasterCode = ieveEx.MASTERCODE;

            return dto;
        }

        public static UTE MapSupplyPointV1(SupplyPointV1 dto, string kpp, string ups, DateTime upd, ITrnContext context)
        {
            UTE ute = new UTE();

            MapWithBaseSupplyPointV1(ute, dto, kpp, ups, upd, context);

            return ute;
        }

        public static void MapWithBaseSupplyPointV1(UTE ute, SupplyPointV1 dto, string kpp, string ups, DateTime upd, ITrnContext context)
        {
            UTEKEY keyUte = UTEKEY.FromId<UTEKEY>(dto.Id, context.Encryptor);
            CSEKEY keyCse = CSEKEY.FromId<CSEKEY>(dto.Position.ServedMunicipality.Id, context.Encryptor);
            STEKEY keySte = CSEKEY.FromId<STEKEY>(dto.Position.ServedMunicipalityStreet.Id, context.Encryptor);

            ute.IDN = keyUte.IDN;
            ute.KUT = keyUte.KUT;
            ute.KS = dto.Service.Value.Value;
            ute.CODUTE = dto.Code;
            ute.DTON = dto.ConnectionDate;
            ute.DTOF = dto.RemovalDate;
            ute.NTE = dto.Note;
            ute.UBM = dto.Location;
            ute.FAC = (!dto.Accessibility.HasValue() || (dto.Accessibility.HasValue() && dto.Accessibility.Value == MdmAccessibilityKind.ToBeVerified)) ? null : dto.Accessibility.Value;
            ute.NIN = dto.Position.Suite;

            int? ncn = null;
            string nca = string.Empty;
            TryMapUTENcnNna(dto.Position.StreetNumber, context.Logger, ref ncn, ref nca);
            ute.NCN = ncn;
            ute.NCA = nca;
            ute.NSC = MapUteNSC(dto.Position.Room);
            ute.NPI = MapUteNPI(dto.Position.Room);
            ute.IND = MapUteIND(dto.Position.ServedMunicipality.City, dto.Position.ServedMunicipalityStreet.Street, dto.Position.StreetNumber, context.Logger);
            ute.POSX = dto.Position.GPSPoint.XCoordinate;
            ute.POSY = dto.Position.GPSPoint.YCoordinate;
            ute.POSZ = dto.Position.GPSPoint.ZCoordinate;
            ute.TGPS = dto.Position.GPSPoint.MapDatum != null && dto.Position.GPSPoint.MapDatum.Value.HasValue ? dto.Position.GPSPoint.MapDatum.Value.Value : (MdmMapDatumKind?)null;
            ute.KCOM = keyCse.KCOM;
            ute.KST = keySte.KST;
            ute.KPP = kpp;
            ute.UPS = ups;
            ute.UPD = upd;
        }

        private static void TryMapUTENcnNna(string streetNumber, ITrnLogger logger, ref int? ncn, ref string nca)
        {
            try
            {
                if (!string.IsNullOrEmpty(streetNumber))
                {
                    bool finishNCN = false;
                    string numberStr = string.Empty;
                    int temp;

                    foreach (char c in streetNumber)
                    {
                        if (!finishNCN && int.TryParse(c.ToString(), out temp))
                        {
                            numberStr += c;
                        }
                        else
                        {
                            if (c.ToString() == ";")
                            {
                                if (finishNCN)
                                    nca += c.ToString();
                                else
                                {
                                    // do nothing
                                }
                            }
                            else
                                nca += c.ToString();

                            finishNCN = true;
                        }
                    }

                    if (!string.IsNullOrEmpty(numberStr))
                    {
                        if (int.TryParse(numberStr, out temp))
                            ncn = temp;
                    }

                }
            }
            catch (Exception ex)
            {
                logger.WriteError(ex);
            }
        }

        private static string MapUteNSC(string room)
        {
            return !room.IsNullOrEmpty() && room.Contains(";") ? room.Split(';')[0] : room;
        }

        private static string MapUteNPI(string room)
        {
            return !room.IsNullOrEmpty() && room.Contains(";") && room.Split(';').Length > 1 ? room.Split(';')[1] : null;
        }

        private static string MapUteIND(string city, string street, string streetNumber, ITrnLogger logger)
        {
            if (city.IsNullOrEmpty() && street.IsNullOrEmpty() && streetNumber.IsNullOrEmpty())
                return null;

            int? ncn = null;
            string nca = string.Empty;
            TryMapUTENcnNna(streetNumber, logger, ref ncn, ref nca);
            return $"{city};{street};{ncn};{nca}";
        }

        private static string MapPositionV1Street(string uteIND)
        {
            if (uteIND.IsNullOrEmpty())
                return uteIND;

            // Note: check that the address is composed by the rule: city;street;street Number;street Number extension
            if (uteIND.Split(';').Length == 4)
                return uteIND.Split(';')[1];

            // Note: check that the address is composed by the rule: street,street Number(/?)street Number extension
            if (uteIND.Split(',').Length == 2)
                return uteIND.Split(',')[0];

            return uteIND;
        }

        private static string MapFullAddress(ServedMunicipalityV1 servedMunicipality, ServedMunicipalityStreetV1 servedMunicipalityStreet, string streetNumber, string suite, string room)
        {
            StringBuilder fullAddress = new StringBuilder();
            fullAddress.Append($@"{(servedMunicipality != null && !servedMunicipality.State.IsNullOrWhiteSpace() ? servedMunicipality.State : string.Empty)};");
            fullAddress.Append($@"{(servedMunicipality != null && !servedMunicipality.Province.IsNullOrWhiteSpace() ? servedMunicipality.Province : string.Empty)};");
            fullAddress.Append($@"{(servedMunicipality != null && !servedMunicipality.City.IsNullOrWhiteSpace() ? servedMunicipality.City : string.Empty)};");
            fullAddress.Append($@"{(servedMunicipality != null && !servedMunicipality.PostalCode.IsNullOrWhiteSpace() ? servedMunicipality.PostalCode : string.Empty)};");
            fullAddress.Append($@"{(servedMunicipalityStreet != null && !servedMunicipalityStreet.Street.IsNullOrWhiteSpace() ? servedMunicipalityStreet.Street : string.Empty)};");
            fullAddress.Append($@"{(servedMunicipalityStreet != null && !servedMunicipalityStreet.Block.IsNullOrWhiteSpace() ? servedMunicipalityStreet.Block : string.Empty)};");
            fullAddress.Append($@"{(!streetNumber.IsNullOrWhiteSpace() ? streetNumber : string.Empty)};");
            fullAddress.Append($@"{(!suite.IsNullOrWhiteSpace() ? suite : string.Empty)};");
            fullAddress.Append($@"{(!room.IsNullOrWhiteSpace() ? room : string.Empty)}");

            return fullAddress.ToString();
        }

        public static InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1> MapForTammExtendedSynchronization(M_UTEEX_UTE orm, ITrnContext context)
        {
            var item = new InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1>()
            {
                ActualFields = orm.IsDeleted ? null : new InternalSupplyPointForTammSynchronizationV1()
                {
                    Service = orm.KS,
                    SupplyPointCode = orm.CODUTE,
                    Municipality = orm.DCOM,
                    PhysicalDeliveryPointsCategory = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(orm.PPR_FCAT, orm.RUTG, orm.RUTH),
                    Street = orm.DST,
                    StreetNumber = orm.NCN,
                    StreetNumberExtension = orm.NCA,
                    SupplyPointGroup = orm.UTPAR_VAS,
                    LineExternalId = orm.NTOBJ_CODOBJ
                },
                Id = orm.GetId(context.Encryptor),
                CompanyId = (new SINFOKEY() { IDN = orm.IDN }).GetId(context.Encryptor),
                LastUpdate = orm.UPD.ToString().TryUnPackDateTimeyyyyMMddHHmmss(),
                StoredFields = orm.VCHECK.DeserializeJson<InternalSupplyPointForTammSynchronizationV1>(context)
            };

            return item;
        }
    }
}