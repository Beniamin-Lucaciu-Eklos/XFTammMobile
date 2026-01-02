using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings
{
    public static class ReadingV1MappingHelper
    {
        public static ReadingV1 MapReadingV1(M_IREAEx m_ireaEx, ITrnContext context)
        {
            return new ReadingV1()
            {
                Id = m_ireaEx.GetId(context.Encryptor),
                SupplyPointCode = m_ireaEx.CODUTE,
                SupplyPointCustomer = m_ireaEx.DUT,
                DeviceSerialNumber = m_ireaEx.CODMSE,
                Source = m_ireaEx.RSRC.Wrap(context),
                PhysicalQuantity = m_ireaEx.TYPL.Wrap(context),
                UnitOfMeasurement = ReadingsExtensions.MapMdmUnitOfMeasurement(m_ireaEx.TYPL).Wrap(context),
                ReadingType = m_ireaEx.TLE.Wrap(context),
                Origin = m_ireaEx.TSRC.Wrap(context),
                Timestamp = m_ireaEx.DTCL,
                ReceivingDate = m_ireaEx.DTE,
                SizeClass = SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(m_ireaEx.SIZE_CLASS).Wrap(context),
                Status = m_ireaEx.MSE_FMS.Wrap(context),
                Value = m_ireaEx.VTOT,
                ValueRate1 = m_ireaEx.VR1,
                ValueRate2 = m_ireaEx.VR2,
                ValueRate3 = m_ireaEx.VR3,
                ValueRate4 = m_ireaEx.VR4,
                ValueRate5 = m_ireaEx.VR5,
                ValueRate6 = m_ireaEx.VR6,
                ValidationStatus = m_ireaEx.FVAL.Wrap(context),
                ValidationDetail = m_ireaEx.FVALD,
                Company = new CompanyMainInfoV1()
                {
                    Id = m_ireaEx.IDN,
                    Description = m_ireaEx.DNE1
                },
                PrevalidationResult = m_ireaEx.FSTPV.Wrap(context),
            };
        }


        public static M_IREA MapReadingV1(ReadingV1 reading, ITrnContext context)
        {
            M_IREAKEY keyRea = TrnModelKey.FromId<M_IREAKEY>(reading.Id, context.Encryptor);
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(reading.Company?.Id, context.Encryptor);

            M_IREA mirea = new M_IREA()
            {
                IDN = keyRea.IDN,
                KSE = keyRea.KSE,
                DTCL = keyRea.DTCL,
                TYPL = keyRea.TYPL,
                TLE = keyRea.TLE,
                TSRC = reading.Origin?.Value.GetValueOrDefault(MdmReadingOrigin.Spontaneous) ?? MdmReadingOrigin.Spontaneous,
                DTE = DateTime.Now,
                VTOT = reading.Value,
                VR1 = reading.ValueRate1,
                VR2 = reading.ValueRate2,
                VR3 = reading.ValueRate3,
                VR4 = reading.ValueRate4,
                VR5 = reading.ValueRate5,
                VR6 = reading.ValueRate6,
                RSRC = reading.Source.Value.Value,
                FVAL = reading.ValidationStatus?.Value.GetValueOrDefault(MdmReadingValidity.Invalid) ?? MdmReadingValidity.Invalid,
                FVALD = reading.ValidationDetail,
                FSTPV = reading.PrevalidationResult?.Value,
            };

            return mirea;
        }

        public static List<ReadingData> MapReadingData(List<M_IREAEx> m_ireaExs, ITrnContext context)
        {
            var items = new List<ReadingData>();

            IEnumerable<IGrouping<string, M_IREAEx>> readingsGroupedByDeviceSerialNumber = m_ireaExs.GroupBy(t => t.CODMSE);

            foreach (IGrouping<string, M_IREAEx> readingsOfDeviceSerialNumber in readingsGroupedByDeviceSerialNumber)
            {
                IEnumerable<IGrouping<DateTime, M_IREAEx>> readingsOfDeviceSerialNumberGroupedByTimestamp = readingsOfDeviceSerialNumber.GroupBy(t => t.DTCL);

                foreach (IGrouping<DateTime, M_IREAEx> readingsOfDeviceSerialNumberOfSingleDay in readingsOfDeviceSerialNumberGroupedByTimestamp)
                {
                    ReadingData positiveReading = null;
                    ReadingData negativeReading = null;

                    foreach (M_IREAEx m_ireaEx in readingsOfDeviceSerialNumberOfSingleDay)
                    {
                        switch (m_ireaEx.TYPL)
                        {
                            case MdmReadingMeasureType.Tot_EnActive_Wit:
                                positiveReading = positiveReading.CheckAndBuildReadingData(ReadingData.FSMValue.Positive, m_ireaEx, context);
                                positiveReading.Fascia1Attiva = m_ireaEx.VR1;
                                positiveReading.Fascia2Attiva = m_ireaEx.VR2;
                                positiveReading.Fascia3Attiva = m_ireaEx.VR3;
                                break;

                            case MdmReadingMeasureType.Tot_EnActive_Exc:
                                negativeReading = negativeReading.CheckAndBuildReadingData(ReadingData.FSMValue.Negative, m_ireaEx, context);
                                negativeReading.Fascia1Attiva = m_ireaEx.VR1;
                                negativeReading.Fascia2Attiva = m_ireaEx.VR2;
                                negativeReading.Fascia3Attiva = m_ireaEx.VR3;
                                break;

                            case MdmReadingMeasureType.Tot_IndReactiveEn_Wit:
                                positiveReading = positiveReading.CheckAndBuildReadingData(ReadingData.FSMValue.Positive, m_ireaEx, context);
                                positiveReading.Fascia1Reattiva = m_ireaEx.VR1;
                                positiveReading.Fascia2Reattiva = m_ireaEx.VR2;
                                positiveReading.Fascia3Reattiva = m_ireaEx.VR3;
                                break;

                            case MdmReadingMeasureType.Tot_IndReactiveEn_Exc:
                                negativeReading = negativeReading.CheckAndBuildReadingData(ReadingData.FSMValue.Negative, m_ireaEx, context);
                                negativeReading.Fascia1Reattiva = m_ireaEx.VR1;
                                negativeReading.Fascia2Reattiva = m_ireaEx.VR2;
                                negativeReading.Fascia3Reattiva = m_ireaEx.VR3;
                                break;

                            case MdmReadingMeasureType.PeakPower_Active_Wit:
                                positiveReading = positiveReading.CheckAndBuildReadingData(ReadingData.FSMValue.Positive, m_ireaEx, context);
                                positiveReading.Fascia1Picco = m_ireaEx.VR1;
                                positiveReading.Fascia2Picco = m_ireaEx.VR2;
                                positiveReading.Fascia3Picco = m_ireaEx.VR3;
                                break;

                            case MdmReadingMeasureType.PeakPower_Active_Exc:
                                negativeReading = negativeReading.CheckAndBuildReadingData(ReadingData.FSMValue.Negative, m_ireaEx, context);
                                negativeReading.Fascia1Picco = m_ireaEx.VR1;
                                negativeReading.Fascia2Picco = m_ireaEx.VR2;
                                negativeReading.Fascia3Picco = m_ireaEx.VR3;
                                break;

                            default:
                                continue;
                        }
                    }

                    items.AddReadingDataIfExist(positiveReading);
                    items.AddReadingDataIfExist(negativeReading);
                }
            }

            items.ForEach(t =>
            {
                t.Esito = Abstractions.V1.Erp.Reti.Readings.Esito.LetturaEseguita.GetDbValue();
            });

            return items;
        }

        private static ReadingData CheckAndBuildReadingData(this ReadingData readingData, ReadingData.FSMValue signOfReading, M_IREAEx m_ireaEx, ITrnContext context)
        {
            if (readingData == null)
            {
                return new ReadingData
                {
                    DataEsecuzione = m_ireaEx.DTCL,
                    DataAcquisizione = m_ireaEx.DTE, //TODO(Jonathan): if DTE < DTCL then DTE = DTCL
                    CodePDR = m_ireaEx.CODUTE,
                    MeterSerialNumber = m_ireaEx.CODMSE,
                    SignOfMeasure = signOfReading,
                    ReadingId = m_ireaEx.GetId(context.Encryptor)
                };
            }
            else
            {
                return readingData;
            }
        }

        private static void AddReadingDataIfExist(this List<ReadingData> readings, ReadingData readingData)
        {
            if (readingData != null)
                readings.Add(readingData);
        }

        public static M_IREA_INSERT MapInternalDeviceReadingV1(InternalDeviceReadingV1 deviceReading, ITrnContext context)
        {
            var sinfoKey = TrnModelKey.FromId<SINFOKEY>(deviceReading.CompanyId, context.Encryptor);
            var mseKey = TrnModelKey.FromId<MSEKEY>(deviceReading.DeviceId, context.Encryptor);

            var reading = deviceReading.Reading;

            return new M_IREA_INSERT
            {
                Key = BuildM_IREAKEY(sinfoKey, mseKey, deviceReading, context),
                Dte = DateTime.Now,
                Fval = reading.ValidationStatus.Value,
                Fvald = reading.ValidationDetail,
                Rsrc = reading.Source.Value,
                Tsrc = reading.Origin.GetValueOrDefault(MdmReadingOrigin.Spontaneous),
                Vtot = reading.Value,
                Vr1 = reading.ValueRate1,
                Vr2 = reading.ValueRate2,
                Vr3 = reading.ValueRate3,
                Vr4 = reading.ValueRate4,
                Vr5 = reading.ValueRate5,
                Vr6 = reading.ValueRate6,
            };
        }

        public static M_IREAP_INSERT MapInternalDeviceReadingForProcessingV1(InternalDeviceReadingForProcessingV1 deviceReading, ITrnContext context)
        {
            var sinfoKey = TrnModelKey.FromId<SINFOKEY>(deviceReading.CompanyId, context.Encryptor);
            var mseKey = TrnModelKey.FromId<MSEKEY>(deviceReading.DeviceId, context.Encryptor);

            var reading = deviceReading.Reading;
            var now = DateTime.Now;
            ValidateReadingForInsert(reading);

            return new M_IREAP_INSERT
            {
                FST = Abstractions.MdmReadingStatus.New,
                IDN = sinfoKey.IDN,
                KSE = mseKey.KSE,
                DTCL = reading.Timestamp.Value,
                TYPL = reading.PhysicalQuantity.Value,
                TLE = reading.ReadingType.Value,
                TSRC = reading.Origin.GetValueOrDefault(MdmReadingOrigin.Spontaneous),
                DTE = now,
                FVAL = reading.ValidationStatus.Value,
                FVALD = reading.ValidationDetail,
                RSRC = reading.Source.Value,
                VTOT = reading.Value,
                VR1 = reading.ValueRate1,
                VR2 = reading.ValueRate2,
                VR3 = reading.ValueRate3,
                VR4 = reading.ValueRate4,
                VR5 = reading.ValueRate5,
                VR6 = reading.ValueRate6,
                REQID = deviceReading.HesTicket,
                ORDC = reading.OrderIndex,
                UCD = now
            };
        }

        public static M_IREAP_INSERT MapInternalDeviceReadingForProcessingV1(M_EREARaw reading, ITrnContext context)
        {
            var now = DateTime.Now;
            ValidateReadingForProcessing(reading);

            return new M_IREAP_INSERT
            {
                FST = Abstractions.MdmReadingStatus.New,
                IDN = reading.IDN,
                KSE = reading.KSE,
                DTCL = reading.DTCL,
                TYPL = reading.TYPL,
                TLE = reading.TLE,
                TSRC = reading.TSRC,
                DTE = reading.DTE,
                FVAL = reading.FVAL,
                FVALD = reading.FVALD,
                RSRC = reading.RSRC,
                VTOT = reading.VTOT,
                VR1 = reading.VR1,
                VR2 = reading.VR2,
                VR3 = reading.VR3,
                VR4 = reading.VR4,
                VR5 = reading.VR5,
                VR6 = reading.VR6,
                REQID = reading.REQID,
                ORDC = reading.ORDC,
                UCD = now
            };
        }

        private static void ValidateReadingForInsert(InternalReadingRawDataV1 reading)
        {
            if (reading == null)
            {
                throw new Exception("Cannot map values to insert null reading");
            }

            var details = $"Device serial number: {reading.DeviceSerialNumber}, Remote reading ID: {reading.RemoteReadingId}";

            if (reading.Timestamp == null)
            {
                throw new Exception($"Cannot map values to insert device reading with null Timestamp. {details}");
            }
            if (reading.PhysicalQuantity == null)
            {
                throw new Exception($"Cannot map values to insert device reading with null PhysicalQuantity. {details}");
            }
            if (reading.ReadingType == null)
            {
                throw new Exception($"Cannot map values to insert device reading with null ReadingType. {details}");
            }
            if (reading.ValidationStatus == null)
            {
                throw new Exception($"Cannot map values to insert device reading with null ValidationStatus. {details}");
            }
            if (reading.Source == null)
            {
                throw new Exception($"Cannot map values to insert device reading with null Source. {details}");
            }
        }

        private static void ValidateReadingForProcessing(M_EREARaw reading)
        {
            if (reading == null)
            {
                throw new Exception("Cannot map values to insert null reading");
            }
        }

        private static M_IREAKEY BuildM_IREAKEY(SINFOKEY sinfoKey, MSEKEY mseKey, InternalDeviceReadingV1 deviceReading, ITrnContext context)
        {
            var reading = deviceReading.Reading;

            reading.ApplyRetrocompatibilityRules();

            return new M_IREAKEY
            {
                IDN = sinfoKey.IDN,
                KSE = mseKey.KSE,
                DTCL = reading.Timestamp.Value,
                TYPL = reading.PhysicalQuantity.Value,
                TLE = reading.ReadingType.Value
            };
        }

        public static M_IREAEx MapInternalReadingRawDataV1(InternalReadingRawDataV1 reading, string supplyPointCode, ITrnContext context, string deviceSerialNumber = null)
        {
            DateTime dtNow = DateTime.Now;

            reading.ApplyRetrocompatibilityRules();

            return new M_IREAEx()
            {
                CODMSE = !reading.DeviceSerialNumber.IsNullOrWhiteSpace() ? reading.DeviceSerialNumber : deviceSerialNumber,
                DTCL = reading.Timestamp.HasValue ? reading.Timestamp.Value : DateTime.MinValue,
                TYPL = reading.PhysicalQuantity.Value,
                TLE = reading.ReadingType.Value,
                TSRC = reading.Origin.GetValueOrDefault(MdmReadingOrigin.Spontaneous),
                DTE = dtNow,
                VR1 = reading.ValueRate1,
                VR2 = reading.ValueRate2,
                VR3 = reading.ValueRate3,
                VR4 = reading.ValueRate4,
                VR5 = reading.ValueRate5,
                VR6 = reading.ValueRate6,
                VTOT = reading.Value,
                RSRC = reading.Source.Value,
                FVAL = reading.ValidationStatus.Value,
                FVALD = reading.ValidationDetail,
                CODUTE = supplyPointCode,
            };
        }

        public static InternalReadingForAlarmProcessingV1 MapForAlarmProcessing(M_IREAA_AlarmInfo item, IMdmContext context)
        {
            var result = new InternalReadingForAlarmProcessingV1()
            {
                Id = item.ID,
                StartProcessingDate = item.DTS,
                DeviceId = (new MSEKEY() { IDN = item.IDN, KSE = item.KSE }).GetId(context.Encryptor),
                SamplingDate = item.DTCL,
                MeasureType = item.TYPL,
                ReadingType = item.TLE,
                Validity = item.FVAL,
                TotalConsumption = item.VTOT,
                ServiceKind = item.KS,
            };

            return result;
        }

        public static AlarmSizeClassKind MapSizeClassForAlarm(MdmSizeClassKind? sizeClassKind)
        {
            if (sizeClassKind == null)
                return AlarmSizeClassKind.None;

            switch (sizeClassKind)
            {
                case MdmSizeClassKind.Gme:
                case MdmSizeClassKind.Gdm:
                    return AlarmSizeClassKind.Gme;
                case MdmSizeClassKind.Gism:
                case MdmSizeClassKind.Gemis:
                    return AlarmSizeClassKind.SinglePhase;
                case MdmSizeClassKind.Gist:
                case MdmSizeClassKind.Getis:
                    return AlarmSizeClassKind.ThreePhase;
                case MdmSizeClassKind.Giss:
                case MdmSizeClassKind.Gesis:
                    return AlarmSizeClassKind.ThreePhaseSemiDirect;
                default:
                    return AlarmSizeClassKind.None;
            }
        }
    }
}
