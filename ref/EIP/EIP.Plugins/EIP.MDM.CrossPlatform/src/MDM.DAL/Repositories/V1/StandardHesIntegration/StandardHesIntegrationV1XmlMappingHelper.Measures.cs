using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Measures.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static partial class StandardHesIntegrationV1XmlMappingHelper
    {
        public static InternalQuarterHourLoadProfileRawDataV1 MapPublishLoadProfile(LoadProfilePublishLoadProfile loadProfilePublish, TrnTimeZone timeZone)
        {
            var timeZoneInfo = TrnDateTimeHelper.GetTimeZoneInfo(timeZone);

            // sample data:
            // sample separator: dollar char "$"
            // values separator: pipe char "|", divides quarterly-hour samples with control bit (0=ok, 1=sample not valid, others to be mapped)
            // 133|0$121|0$120|0$126|0$133|0$122|0$122|0$134|0$123|0$123|0$129|0$134|0$123|0$125|0$136|0$124|0$125|0$128|0$129|0$123|0$122|0$133|0$121|0$121|0$124|0$129|0$120|0$119|0$239|0$152|0$47|0$15|0$12|0$35|0$8|0$50|0$4|0$4|0$15|0$3|0$4|0$13|0$4|0$4|0$11|0$7|0$4|0$8|0$10|0$3|0$5|0$14|0$3|0$3|0$16|0$3|0$3|0$12|0$7|0$3|0$24|0$35|0$25|0$45|0$29|0$22|0$66|0$43|0$20|0$10|0$99|0$5|0$10|0$14|0$30|0$33|0$44|0$31|0$8|0$15|0$4|0$3|0$7|0$13|0$9|0$13|0$18|0$30|0$85|0$194|0$146|0$143|0$139|0$119|0$122|0$157|0

            var loadProfile = new InternalQuarterHourLoadProfileRawDataV1()
            {
                Timestamp = loadProfilePublish.Date,
                Values = MapLoadProfileSamplesForValues(loadProfilePublish.Samples, loadProfilePublish.Date, timeZoneInfo),
                Checks = MapLoadProfileSamplesForChecks(loadProfilePublish.Samples, loadProfilePublish.Date, timeZoneInfo)
            };

            loadProfile.DeviceSerialNumber = loadProfilePublish.MeterSerialNumber;
            loadProfile.Source = MdmExternalDataSource.Hes;
            loadProfile.PhysicalQuantity = MapMdmQuarterHourLoadProfilePhysicalQuantity(loadProfilePublish.PhysicalQuantity);
            loadProfile.TimeZone = timeZone;
            loadProfile.ReceivingDate = DateTime.Now;

            return loadProfile;
        }

        private static double?[] MapLoadProfileSamplesForValues(string loadProfileSamples, DateTime samplesDate, TimeZoneInfo timeZoneInfo)
        {
            bool isDaylightSavingsTransitionStartDay = samplesDate.IsDaylightSavingsTransitionStartDay(timeZoneInfo);

            bool isDaylightSavingsTransitionEndDay = samplesDate.IsDaylightSavingsTransitionEndDay(timeZoneInfo);

            string[] lpSampleItems = loadProfileSamples.Split('$');

            double?[] items = new double?[lpSampleItems.Length];

            for (int i = 0; i < lpSampleItems.Length; i++)
            {
                string[] lpSampleValidityAndValue = lpSampleItems[i].Split('|');
                double tmpSampleValue;
                items[i] = double.TryParse(lpSampleValidityAndValue[0], out tmpSampleValue) ? tmpSampleValue : (double?)null;
            }

            if (isDaylightSavingsTransitionStartDay)
                items = ApplySamplesShiftForDaylightSavingsTransitionStartDay(items);
            else if (isDaylightSavingsTransitionEndDay)
                items = ApplySamplesShiftForDaylightSavingsTransitionEndDay(items);

            return items;
        }

        private static double?[] ApplySamplesShiftForDaylightSavingsTransitionStartDay(double?[] items)
        {
            double?[] shiftedItems = new double?[items.Length + 4];

            for (int i = 0; i < items.Length; i++)
            {
                int indexForShift = i;

                if (i >= 8)
                    indexForShift += 4;

                shiftedItems[indexForShift] = items[i];
            }

            return shiftedItems;
        }

        private static double?[] ApplySamplesShiftForDaylightSavingsTransitionEndDay(double?[] items)
        {
            double?[] shiftedItems = new double?[items.Length];
            double?[] itemsOf25thHour = new double?[4];

            for (int i = 0; i < 12; i++)
            {
                shiftedItems[i] = items[i];
            }

            // repeated hour between 02:00 AM and 03:00 AM shifted at 25th hour
            itemsOf25thHour[0] = items[12];
            itemsOf25thHour[1] = items[13];
            itemsOf25thHour[2] = items[14];
            itemsOf25thHour[3] = items[15];

            for (int i = 12; i < 96; i++)
            {
                shiftedItems[i] = items[i + 4];
            }

            shiftedItems[96] = itemsOf25thHour[0];
            shiftedItems[97] = itemsOf25thHour[1];
            shiftedItems[98] = itemsOf25thHour[2];
            shiftedItems[99] = itemsOf25thHour[3];

            return shiftedItems;
        }

        private static MdmLoadProfileValidityRawData?[] MapLoadProfileSamplesForChecks(string loadProfileSamples, DateTime samplesDate, TimeZoneInfo timeZoneInfo)
        {
            bool isDaylightSavingsTransitionStartDay = samplesDate.IsDaylightSavingsTransitionStartDay(timeZoneInfo);

            bool isDaylightSavingsTransitionEndDay = samplesDate.IsDaylightSavingsTransitionEndDay(timeZoneInfo);

            string[] lpSampleItems = loadProfileSamples.Split('$');

            MdmLoadProfileValidityRawData?[] items = new MdmLoadProfileValidityRawData?[lpSampleItems.Length];

            for (int i = 0; i < lpSampleItems.Length; i++)
            {
                string[] lpSampleValidityAndValue = lpSampleItems[i].Split('|');
                items[i] = MapLoadProfilesSampleValidity(lpSampleValidityAndValue[1]);
            }

            if (isDaylightSavingsTransitionStartDay)
                items = ApplySamplesShiftForDaylightSavingsTransitionStartDay(items);
            else if (isDaylightSavingsTransitionEndDay)
                items = ApplySamplesShiftForDaylightSavingsTransitionEndDay(items);

            return items;
        }

        private static MdmLoadProfileValidityRawData?[] ApplySamplesShiftForDaylightSavingsTransitionStartDay(MdmLoadProfileValidityRawData?[] items)
        {
            MdmLoadProfileValidityRawData?[] shiftedItems = new MdmLoadProfileValidityRawData?[items.Length + 4];

            for (int i = 0; i < items.Length; i++)
            {
                int indexForShift = i;

                // samples between 02:00 AM and 03:00 AM
                if (i >= 8 && i <= 11)
                    shiftedItems[i] = MdmLoadProfileValidityRawData.Null;

                if (i >= 8)
                    indexForShift += 4;

                shiftedItems[indexForShift] = items[i];
            }

            return shiftedItems;
        }

        private static MdmLoadProfileValidityRawData?[] ApplySamplesShiftForDaylightSavingsTransitionEndDay(MdmLoadProfileValidityRawData?[] items)
        {
            MdmLoadProfileValidityRawData?[] shiftedItems = new MdmLoadProfileValidityRawData?[items.Length];
            MdmLoadProfileValidityRawData?[] itemsOf25thHour = new MdmLoadProfileValidityRawData?[4];

            for (int i = 0; i < 12; i++)
            {
                shiftedItems[i] = items[i];
            }

            // repeated hour between 02:00 AM and 03:00 AM shifted at 25th hour
            itemsOf25thHour[0] = items[12];
            itemsOf25thHour[1] = items[13];
            itemsOf25thHour[2] = items[14];
            itemsOf25thHour[3] = items[15];

            for (int i = 12; i < 96; i++)
            {
                shiftedItems[i] = items[i + 4];
            }

            shiftedItems[96] = itemsOf25thHour[0];
            shiftedItems[97] = itemsOf25thHour[1];
            shiftedItems[98] = itemsOf25thHour[2];
            shiftedItems[99] = itemsOf25thHour[3];

            return shiftedItems;
        }

        /// <remarks>
        /// ref: "CONFIGURAZIONE CORRETTA BIT DI CONTROLLO CURVE DI CARICO", 11/12/2019 13:21
        /// 0 : tutto ok
        /// 1: interruzione inferiore a 1 minuto
        /// 2: interruzione superiore a 1 minuto
        /// 3: campione non valido
        /// </remarks>
        public static MdmLoadProfileValidityRawData MapLoadProfilesSampleValidity(string loadProfiles)
        {
            switch (loadProfiles)
            {
                case "0":
                    return MdmLoadProfileValidityRawData.Ok;
                case "1":
                    return MdmLoadProfileValidityRawData.OutageOfLessThan1Minute;
                case "2":
                    return MdmLoadProfileValidityRawData.OutageLongerThan1Minute;
                case "3":
                    return MdmLoadProfileValidityRawData.Invalid;
                default:
                    return MdmLoadProfileValidityRawData.Null;
            }
        }

        private static MdmQuarterHourLoadProfileMeasureType MapMdmQuarterHourLoadProfilePhysicalQuantity(Queues.StandardIntegration.Electric.Measures.LoadProfiles.PhysicalQuantityType physicalQuantity)
        {
            switch (physicalQuantity)
            {
                case Queues.StandardIntegration.Electric.Measures.LoadProfiles.PhysicalQuantityType.ImportedActiveEnergy:
                    return MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import;
                case Queues.StandardIntegration.Electric.Measures.LoadProfiles.PhysicalQuantityType.ExportedActiveEnergy:
                    return MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export;
                case Queues.StandardIntegration.Electric.Measures.LoadProfiles.PhysicalQuantityType.ImportedReactiveInductiveEnergy:
                    return MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import;
                case Queues.StandardIntegration.Electric.Measures.LoadProfiles.PhysicalQuantityType.ExportedReactiveInductiveEnergy:
                    return MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export;
                case Queues.StandardIntegration.Electric.Measures.LoadProfiles.PhysicalQuantityType.ImportedReactiveCapacitiveEnergy:
                    return MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import;
                case Queues.StandardIntegration.Electric.Measures.LoadProfiles.PhysicalQuantityType.ExportedReactiveCapacitiveEnergy:
                    return MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export;
                default:
                    throw new TrnNotSupportedException($"Load Profile Physical Quantity {physicalQuantity} not supported");
            }
        }

        public static InternalReadingRawDataV1 MapPublishReading(ReadingPublishReading publishReading)
        {
            InternalReadingRawDataV1 item = MapPublishReadingSample(publishReading, publishReading.PhysicalQuantity);

            item.DeviceSerialNumber = publishReading.MeterSerialNumber;
            item.RemoteReadingId = MdmConstants.DefaultRemoteReadingId;
            item.ReadingType = MapPublishReadingType(publishReading.Type);
            item.Origin = MapPublishReadingOrigin(publishReading.Origin);
            item.Source = MdmExternalDataSource.Hes;
            item.ValidationStatus = MapPublishReadingValidity(publishReading.Validity);

            return item;
        }

        private static MdmReadingType MapPublishReadingType(ReadingType readingType)
        {
            switch (readingType)
            {
                case ReadingType.Daily:
                    return MdmReadingType.Daily;
                case ReadingType.Instantaneous:
                    return MdmReadingType.Instantaneous;
                case ReadingType.BillingPeriod:
                    return MdmReadingType.BillingPeriod;
                default:
                    throw new TrnNotSupportedException($"ReadingType \"{readingType}\" not supported");
            }
        }

        private static MdmReadingOrigin? MapPublishReadingOrigin(OriginType originType)
        {
            switch (originType)
            {
                case OriginType.Spontaneous:
                    return MdmReadingOrigin.Spontaneous;
                case OriginType.SupplyActivationOrder:
                    return MdmReadingOrigin.SupplyActivation;
                case OriginType.SupplyDisconnectionOrder:
                    return MdmReadingOrigin.SupplyDisconnection;
                case OriginType.SupplyReductionOrder:
                    return MdmReadingOrigin.SupplyReduction;
                case OriginType.AccountTransferOrder:
                    return MdmReadingOrigin.AccountTransfer;
                case OriginType.DeviceReprogrammingOrder:
                    return MdmReadingOrigin.DeviceReprogramming;
                case OriginType.InstallationOrder:
                    return MdmReadingOrigin.Installation;
                case OriginType.RemovalOrder:
                    return MdmReadingOrigin.Removal;
                case OriginType.DataReadingOrder:
                    return MdmReadingOrigin.DataReading;
                case OriginType.SupplyActivationPostArrearageOrder:
                    return MdmReadingOrigin.SupplyActivationPostArrearage;
                default:
                    return null;
            }
        }

        private static MdmReadingValidity MapPublishReadingValidity(ValidityType validityType)
        {
            switch (validityType)
            {
                case ValidityType.Valid:
                    return MdmReadingValidity.Ok;
                case ValidityType.Partial:
                case ValidityType.Invalid:
                    return MdmReadingValidity.Invalid;
                default:
                    throw new TrnNotSupportedException($"ValidityType \"{validityType}\" not supported");
            }
        }

        private static InternalReadingRawDataV1 MapPublishReadingSample(ReadingPublishReading publishReading, Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType physicalQuantityType)
        {
            InternalReadingRawDataV1 reading = new InternalReadingRawDataV1();

            reading.Timestamp = publishReading.Timestamp;

            reading.PhysicalQuantity = MapPublishReadingPhysicalQuantityTypeToReadingMeasureType(physicalQuantityType);

            FillValues(reading, publishReading.Values);

            return reading;
        }

        private static MdmReadingMeasureType MapPublishReadingPhysicalQuantityTypeToReadingMeasureType(Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType physicalQuantityType)
        {
            switch (physicalQuantityType)
            {
                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ImportedActiveEnergy:
                    return MdmReadingMeasureType.Tot_EnActive_Wit;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ImportedReactiveInductiveEnergy:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Wit;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ExportedActiveEnergy:
                    return MdmReadingMeasureType.Tot_EnActive_Exc;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ImportedReactiveCapacitiveEnergy:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Wit;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ExportedReactiveCapacitiveEnergy:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Exc;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ExportedReactiveInductiveEnergy:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Exc;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ImportedActivePeakPower:
                    return MdmReadingMeasureType.PeakPower_Active_Wit;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ExportedActivePeakPower:
                    return MdmReadingMeasureType.PeakPower_Active_Exc;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ImportedReactiveInductivePeakPower:
                    return MdmReadingMeasureType.PeakPower_IndReactive_Wit;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ExportedReactiveInductivePeakPower:
                    return MdmReadingMeasureType.PeakPower_IndReactive_Exc;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ImportedReactiveCapacitivePeakPower:
                    return MdmReadingMeasureType.PeakPower_CapReactive_Wit;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ExportedReactiveCapacitivePeakPower:
                    return MdmReadingMeasureType.PeakPower_CapReactive_Exc;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ImportedActivePeakPowerAverage:
                    return MdmReadingMeasureType.PeakPower_Average_Active_Wit;

                case Queues.StandardIntegration.Electric.Measures.Readings.PhysicalQuantityType.ExportedActivePeakPowerAverage:
                    return MdmReadingMeasureType.PeakPower_Average_Active_Exc;

                default:
                    throw new TrnNotSupportedException($"PhysicalQuantityType \"{physicalQuantityType}\" not supported");
            }
        }

        private static MdmReadingOrigin MapMdmReadingOrigin(OriginType originType)
        {
            switch (originType)
            {
                case OriginType.Spontaneous:
                    return MdmReadingOrigin.Spontaneous;
                case OriginType.SupplyActivationOrder:
                    return MdmReadingOrigin.SupplyActivation;
                case OriginType.SupplyDisconnectionOrder:
                    return MdmReadingOrigin.SupplyDisconnection;
                case OriginType.SupplyReductionOrder:
                    return MdmReadingOrigin.SupplyReduction;
                case OriginType.AccountTransferOrder:
                    return MdmReadingOrigin.AccountTransfer;
                case OriginType.DeviceReprogrammingOrder:
                    return MdmReadingOrigin.DeviceReprogramming;
                case OriginType.InstallationOrder:
                    return MdmReadingOrigin.Installation;
                case OriginType.RemovalOrder:
                    return MdmReadingOrigin.Installation;
                case OriginType.DataReadingOrder:
                    return MdmReadingOrigin.DataReading;
                case OriginType.SupplyActivationPostArrearageOrder:
                    return MdmReadingOrigin.SupplyActivationPostArrearage;
                default:
                    throw new TrnNotSupportedException($"OriginType \"{originType}\" not supported");
            }
        }

        private static MdmReadingMeasureType MapMdmReadingMeasureType(Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType physicalQuantity)
        {
            switch (physicalQuantity)
            {
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ImportedActiveEnergy:
                    return MdmReadingMeasureType.Tot_EnActive_Wit;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ExportedActiveEnergy:
                    return MdmReadingMeasureType.Tot_EnActive_Exc;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ImportedReactiveInductiveEnergy:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Wit;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ExportedReactiveInductiveEnergy:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Exc;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ImportedReactiveCapacitiveEnergy:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Wit;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ExportedReactiveCapacitiveEnergy:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Exc;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ImportedActivePeakPower:
                    return MdmReadingMeasureType.PeakPower_Active_Wit;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ExportedActivePeakPower:
                    return MdmReadingMeasureType.PeakPower_Active_Exc;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ImportedReactiveInductivePeakPower:
                    return MdmReadingMeasureType.PeakPower_IndReactive_Wit;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ExportedReactiveInductivePeakPower:
                    return MdmReadingMeasureType.PeakPower_IndReactive_Exc;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ImportedReactiveCapacitivePeakPower:
                    return MdmReadingMeasureType.PeakPower_CapReactive_Wit;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ExportedReactiveCapacitivePeakPower:
                    return MdmReadingMeasureType.PeakPower_CapReactive_Exc;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ImportedActivePeakPowerAverage:
                    return MdmReadingMeasureType.PeakPower_Average_Active_Wit;
                case Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ExportedActivePeakPowerAverage:
                    return MdmReadingMeasureType.PeakPower_Average_Active_Exc;
                default:
                    throw new TrnNotSupportedException($"PhysicalQuantityType \"{physicalQuantity}\" not supported");
            }
        }
    }
}
