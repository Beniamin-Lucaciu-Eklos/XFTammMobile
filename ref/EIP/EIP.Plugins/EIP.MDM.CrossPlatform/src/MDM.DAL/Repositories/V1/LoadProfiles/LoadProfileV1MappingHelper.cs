using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles
{
    public static class LoadProfileInfoV1MappingHelper
    {
        public static LoadProfileInfoV1 MapLoadProfileInfoV1(UTELoadProfileVersion uteLPInfo, ITrnContext context)
        {
            LoadProfileInfoV1 dto = new LoadProfileInfoV1();

            var uteLPKey = new UTELoadProfileKey()
            {
                IDN = uteLPInfo.IDN,
                KUT = uteLPInfo.KUT,
                DTQ = uteLPInfo.CAL_DTG,
                TYPQ = uteLPInfo.M_ILPQ_TYPQ.ToString(),
            };

            dto.Id = uteLPKey.GetId(context.Encryptor);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(uteLPInfo, context);
            dto.Service = uteLPInfo.KS.Wrap(context);
            dto.SupplyPointCode = uteLPInfo.CODUTE;
            dto.Granularity = MdmLoadProfileGranularity.QuarterHourly.Wrap(context);
            dto.PhysicalQuantityCode = QuarterHourLoadProfileV1MappingHelper.MapLoadProfileMeasureTypeCode(uteLPInfo.M_ILPQ_TYPQ);
            dto.PhysicalQuantityDescription = QuarterHourLoadProfileV1MappingHelper.MapLoadProfileMeasureTypeDescription(uteLPInfo.M_ILPQ_TYPQ, context);
            dto.Timestamp = uteLPInfo.CAL_DTG;
            var daylightSaving = QuarterHourLoadProfileV1MappingHelper.MapMdmDaylightSavingBySampledate(uteLPInfo.CAL_DTG, uteLPInfo.SINFO_TMZ);
            dto.DaylightSaving = daylightSaving.Wrap();
            dto.AvailableVersions = null;
            if (uteLPInfo.ERAW.HasValue && uteLPInfo.ERAW.Value)
                dto.AvailableVersions = new List<uint>() { 0 };

            return dto;
        }

        public static VersionedLoadProfileInfoV1 MapVersionedLoadProfileV1(uint version, UTELoadProfile uteLP, ITrnContext context)
        {
            VersionedLoadProfileInfoV1 dto = new VersionedLoadProfileInfoV1();

            var uteLPKey = new UTELoadProfileKey()
            {
                IDN = uteLP.IDN,
                KUT = uteLP.KUT,
                DTQ = uteLP.CAL_DTG,
                TYPQ = uteLP.M_ILPQ_TYPQ.ToString(),
            };

            dto.Id = uteLPKey.GetId(context.Encryptor);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(uteLP, context);
            dto.Service = uteLP.KS.Wrap(context);
            dto.Version = version;
            dto.SupplyPointCode = uteLP.CODUTE;
            dto.CabinCode = uteLP.NTOBJ_CODOBJ;
            dto.DeviceSerialNumber = uteLP.MSE_CODMSE;
            dto.PhysicalDeliveryPointsCategory = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(uteLP.PPR_FCAT, uteLP.RUTG, uteLP.RUTH).Wrap(uteLP.KS.GetDbValue(), context);
            dto.HesProtocol = uteLP.XLUT_DL.ToDeviceHesProtocolV1();
            dto.AvailablePower = uteLP.UTV_PWF;
            dto.Programming2GDate = uteLP.MMU_DTPL2G;
            dto.Commissioning2GDate = uteLP.DTPMS;
            dto.Granularity = MdmLoadProfileGranularity.QuarterHourly.Wrap(context);
            dto.PhysicalQuantityCode = QuarterHourLoadProfileV1MappingHelper.MapLoadProfileMeasureTypeCode(uteLP.M_ILPQ_TYPQ);
            dto.PhysicalQuantityDescription = QuarterHourLoadProfileV1MappingHelper.MapLoadProfileMeasureTypeDescription(uteLP.M_ILPQ_TYPQ, context);
            dto.UnitOfMeasurement = QuarterHourLoadProfileV1MappingHelper.MapMdmUnitOfMeasurement(uteLP.M_ILPQ_TYPQ).Wrap(context);
            dto.Timestamp = uteLP.CAL_DTG;

            var ta = (float)(uteLP.MMU_KAPI ?? 1) / (uteLP.MMU_KASI.HasValue ? (uteLP.MMU_KASI == 0 ? 1 : uteLP.MMU_KASI) : 1);
            var tv = (float)(uteLP.MMU_KVPI ?? 1) / (uteLP.MMU_KVSI.HasValue ? (uteLP.MMU_KVSI == 0 ? 1 : uteLP.MMU_KVSI) : 1);
            dto.Value = uteLP.M_ILPQ_AVOL.HasValue ? uteLP.M_ILPQ_AVOL * (ta ?? 1) * (tv ?? 1) : null;

            dto.NumberSamples = (uteLP.M_ILPQ_NCO ?? 0) + (uteLP.M_ILPQ_NCK ?? 0) + (uteLP.M_ILPQ_NCG ?? 0);
            dto.ProgressPercentage = 0;
            dto.TAMMAcquisitionDate = uteLP.M_ILPQ_DTE;
            dto.DCAcquisitionDate = uteLP.M_IREA_DTE;
            dto.PrevalidationResult = uteLP.M_ILPQ_FSTPV.Wrap(context);
            dto.ReadingInterval = uteLP.UTPAR_TRT_VAS.Wrap(context);
            dto.IsSupplyActive = uteLP.ISACTIVE;
            var daylightSaving = QuarterHourLoadProfileV1MappingHelper.MapMdmDaylightSavingBySampledate(uteLP.CAL_DTG, uteLP.SINFO_TMZ);
            dto.DaylightSaving = daylightSaving.Wrap();
            if (uteLP.M_ILPQ_PCT.HasValue)
                dto.ProgressPercentage = Convert.ToInt32(uteLP.M_ILPQ_PCT.Value);
            /* (NOTE): 
                1. The ProgressPercentage value doesn't show in any grid of RetiMDMNew
                2. The ProgressPercentage value is incorrect for the load profile with DST day start as the sample date
            int? progressPercentage = null;
            int nco = uteLP.M_ILPQ_NCO.HasValue ? uteLP.M_ILPQ_NCO.Value : 0;
            int ncg = uteLP.M_ILPQ_NCG.HasValue ? uteLP.M_ILPQ_NCG.Value : 0;
            int nck = uteLP.M_ILPQ_NCK.HasValue ? uteLP.M_ILPQ_NCK.Value : 0;
            int nce = uteLP.M_ILPQ_NCE.HasValue ? uteLP.M_ILPQ_NCE.Value : 0;
            double percentValue = nco + ncg + nck;
            double baseValue = nco + ncg + nck + nce;
            if (baseValue > 0)
            {
                if (nce >= 4 && daylightSaving == MdmDaylightSaving.SpringForward)
                {
                    baseValue -= 4;
                }

                double ratio = percentValue / baseValue;
                var percentage = ratio * 100;
                progressPercentage = Convert.ToInt32(Math.Floor(percentage));
            }
            dto.ProgressPercentage = progressPercentage; 
            */

            /*  (TODO) 25/06/2020
            (NOTE): will they be implemented in the future?
            var mockDt = new DateTime(2020, 6, 25);
            dto.LastValidationDate = mockDt;
            dto.LastValidationResult = MdmExternalValidationType.Ok.Wrap(context);
            dto.LastVersionType = MdmVersionType.Elaborated.Wrap(context);
            dto.LastVersionTyping = null;
            dto.LastVersionConsumption = 1;
            dto.SIIValidationDate = mockDt;
            dto.SIIValidationOutcome = MdmExternalValidationType.Ok.Wrap(context);
            dto.SIISentDate = mockDt;
            */

            return dto;
        }

        public static VersionedLoadProfileChartV1 MapVersionedLoadProfileChartV1(MdmServiceKind service, uint version, M_ILPQChartEx milpqChartEx, ITrnContext context)
        {
            var dto = new VersionedLoadProfileChartV1();

            if (!milpqChartEx.IsValid())
                return null;

            dto.Id = milpqChartEx.GetId(context.Encryptor);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(milpqChartEx, context);
            dto.Service = service.Wrap(context);
            dto.Version = version;
            dto.Granularity = MdmLoadProfileGranularity.QuarterHourly.Wrap(context);
            dto.PhysicalQuantityCode = QuarterHourLoadProfileV1MappingHelper.MapLoadProfileMeasureTypeCode(milpqChartEx.TYPQ);
            dto.PhysicalQuantityDescription = QuarterHourLoadProfileV1MappingHelper.MapLoadProfileMeasureTypeDescription(milpqChartEx.TYPQ, context);
            dto.UnitOfMeasurement = QuarterHourLoadProfileV1MappingHelper.MapMdmUnitOfMeasurement(milpqChartEx.TYPQ).Wrap(context);
            dto.Timestamp = milpqChartEx.DTG;
            dto.Series1 = milpqChartEx.SERIES1 ?? 0;
            dto.Series2 = milpqChartEx.SERIES2 ?? 0;
            dto.Series3 = milpqChartEx.SERIES3 ?? 0;
            dto.Series4 = milpqChartEx.SERIES4 ?? 0;
            dto.Series5 = milpqChartEx.SERIES5 ?? 0;
            dto.Series6 = milpqChartEx.SERIES6 ?? 0;

            return dto;
        }

        public static LoadProfileRejectedV1 MapLoadProfileRejectedV1(UTELoadProfileRejected uteLPRejected, ITrnContext context)
        {
            LoadProfileRejectedV1 dto = new LoadProfileRejectedV1();

            var uteLPKey = new UTELoadProfileKey()
            {
                IDN = uteLPRejected.IDN,
                KUT = uteLPRejected.KUT,
                DTQ = uteLPRejected.CAL_DTG,
                TYPQ = uteLPRejected.M_ILPQR_TYPQ.ToString(),
            };

            dto.Id = uteLPKey.GetId(context.Encryptor);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(uteLPRejected, context);
            dto.Service = uteLPRejected.KS.Wrap(context);
            dto.SupplyPointCode = uteLPRejected.CODUTE;
            dto.Granularity = MdmLoadProfileGranularity.QuarterHourly.Wrap(context);
            dto.PhysicalQuantityCode = QuarterHourLoadProfileV1MappingHelper.MapLoadProfileMeasureTypeCode(uteLPRejected.M_ILPQR_TYPQ);
            dto.PhysicalQuantityDescription = QuarterHourLoadProfileV1MappingHelper.MapLoadProfileMeasureTypeDescription(uteLPRejected.M_ILPQR_TYPQ, context);
            dto.Timestamp = uteLPRejected.CAL_DTG;
            dto.SizeClass = SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(uteLPRejected.SIZE_CLASS).Wrap();
            dto.SupplyPointCustomer = uteLPRejected.DUT;
            dto.DeviceSerialNumber = uteLPRejected.MSE_CODMSE;
            dto.UnitOfMeasurement = QuarterHourLoadProfileV1MappingHelper.MapMdmUnitOfMeasurement(uteLPRejected.M_ILPQR_TYPQ).Wrap(context);
            dto.Source = uteLPRejected.M_ILPQR_RSRC.Wrap(context);
            dto.LatestTimestamp = uteLPRejected.M_ILPQR_DTE;
            dto.Status = uteLPRejected.MSE_FMS.Wrap(context);
            
            return dto;
        }

        public static void MapPhysicalQuantityRangeKindForAllService(MdmServiceKind service, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> contractConditionPhysicalQuantityRange, out TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, out TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange)
        {
            gasPhysicalQuantityRange = null;
            noGasPhysicalQuantityRange = null;

            if (contractConditionPhysicalQuantityRange.IsApplicable())
            {
                if (service == MdmServiceKind.Gas && contractConditionPhysicalQuantityRange.Value.Count == 1)
                {
                    gasPhysicalQuantityRange = new TrnEnumFilter<MdmPhysicalQuantityRangeKind>(contractConditionPhysicalQuantityRange.Value[0]);
                }
                else if (service != MdmServiceKind.Gas)
                {
                    noGasPhysicalQuantityRange = contractConditionPhysicalQuantityRange;
                }
            }
        }

        public static InternalLoadProfileForAlarmProcessingV1 MapForAlarmProcessing(M_ILPQA_AlarmInfo item, IMdmContext context)
        {
            var result = new InternalLoadProfileForAlarmProcessingV1()
            {
                Id = item.ID,
                StartProcessingDate = item.DTS,
                DeviceId = (new MSEKEY() { IDN = item.IDN, KSE = item.KSE }).GetId(context.Encryptor),
                SamplingDate = item.DTQ,
                MeasureType = item.TYPQ,
                ReceivingDate = item.DTE,
                Source = item.RSRC,
                ImportingDate = item.DTIM,
                NSamplesOK = item.NCO,
                NSamplesKO = item.NCK,
                NSamplesNull = item.NCE,
                NSamplesOutage = item.NCG,
                ServiceKind = item.KS,
            };

            return result;
        }
    }
}
