using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.SupplyPointMeter2GEnabling;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications.Content;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_NTFE;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeter2GEnabling
{
    public static class SupplyPointMeter2GEnablingV1MappingHelper
    {
        public static MessaInServizio2G Map2GEnablingInfoForMdmw(ErpNotificationSupplyPointMeter2GEnablingContentV1 enablingInfo)
        {
            MessaInServizio2G item = new MessaInServizio2G()
            {
                CODUTE = enablingInfo.SupplyPointCode,
                CODMSE = enablingInfo.DeviceSerialNumber,
                DataMessaInServizio2G = enablingInfo.EnablingDate.GetValueOrDefault(DateTime.MinValue),
                LetturaMessaInServizio2G = new LetturaMessaInServizio2G()
                {
                    Fascia1Attiva = Map2GEnablingReadingValue(enablingInfo.ImportedActiveEnergyTotalizerValueRate1),
                    Fascia2Attiva = Map2GEnablingReadingValue(enablingInfo.ImportedActiveEnergyTotalizerValueRate2),
                    Fascia3Attiva = Map2GEnablingReadingValue(enablingInfo.ImportedActiveEnergyTotalizerValueRate3),
                    Fascia4Attiva = Map2GEnablingReadingValue(enablingInfo.ImportedActiveEnergyTotalizerValueRate4),
                    Fascia5Attiva = Map2GEnablingReadingValue(enablingInfo.ImportedActiveEnergyTotalizerValueRate5),
                    Fascia6Attiva = Map2GEnablingReadingValue(enablingInfo.ImportedActiveEnergyTotalizerValueRate6),
                    Fascia1Reattiva = Map2GEnablingReadingValue(enablingInfo.ImportedReactiveInductiveEnergyTotalizerValueRate1),
                    Fascia2Reattiva = Map2GEnablingReadingValue(enablingInfo.ImportedReactiveInductiveEnergyTotalizerValueRate2),
                    Fascia3Reattiva = Map2GEnablingReadingValue(enablingInfo.ImportedReactiveInductiveEnergyTotalizerValueRate3),
                    Fascia4Reattiva = Map2GEnablingReadingValue(enablingInfo.ImportedReactiveInductiveEnergyTotalizerValueRate4),
                    Fascia5Reattiva = Map2GEnablingReadingValue(enablingInfo.ImportedReactiveInductiveEnergyTotalizerValueRate5),
                    Fascia6Reattiva = Map2GEnablingReadingValue(enablingInfo.ImportedReactiveInductiveEnergyTotalizerValueRate6),
                    Fascia1Picco = Map2GEnablingReadingValue(enablingInfo.ImportedActivePowerPeakValueRate1),
                    Fascia2Picco = Map2GEnablingReadingValue(enablingInfo.ImportedActivePowerPeakValueRate2),
                    Fascia3Picco = Map2GEnablingReadingValue(enablingInfo.ImportedActivePowerPeakValueRate3),
                    Fascia4Picco = Map2GEnablingReadingValue(enablingInfo.ImportedActivePowerPeakValueRate4),
                    Fascia5Picco = Map2GEnablingReadingValue(enablingInfo.ImportedActivePowerPeakValueRate5),
                    Fascia6Picco = Map2GEnablingReadingValue(enablingInfo.ImportedActivePowerPeakValueRate6),
                },
                LetturaImmessoMessaInServizio2G = new LetturaMessaInServizio2G()
                {
                    Fascia1Attiva = Map2GEnablingReadingValue(enablingInfo.ExportedActiveEnergyTotalizerValueRate1),
                    Fascia2Attiva = Map2GEnablingReadingValue(enablingInfo.ExportedActiveEnergyTotalizerValueRate2),
                    Fascia3Attiva = Map2GEnablingReadingValue(enablingInfo.ExportedActiveEnergyTotalizerValueRate3),
                    Fascia4Attiva = Map2GEnablingReadingValue(enablingInfo.ExportedActiveEnergyTotalizerValueRate4),
                    Fascia5Attiva = Map2GEnablingReadingValue(enablingInfo.ExportedActiveEnergyTotalizerValueRate5),
                    Fascia6Attiva = Map2GEnablingReadingValue(enablingInfo.ExportedActiveEnergyTotalizerValueRate6),
                    Fascia1Reattiva = Map2GEnablingReadingValue(enablingInfo.ExportedReactiveInductiveEnergyTotalizerValueRate1),
                    Fascia2Reattiva = Map2GEnablingReadingValue(enablingInfo.ExportedReactiveInductiveEnergyTotalizerValueRate2),
                    Fascia3Reattiva = Map2GEnablingReadingValue(enablingInfo.ExportedReactiveInductiveEnergyTotalizerValueRate3),
                    Fascia4Reattiva = Map2GEnablingReadingValue(enablingInfo.ExportedReactiveInductiveEnergyTotalizerValueRate4),
                    Fascia5Reattiva = Map2GEnablingReadingValue(enablingInfo.ExportedReactiveInductiveEnergyTotalizerValueRate5),
                    Fascia6Reattiva = Map2GEnablingReadingValue(enablingInfo.ExportedReactiveInductiveEnergyTotalizerValueRate6),
                    Fascia1Picco = Map2GEnablingReadingValue(enablingInfo.ExportedActivePowerPeakValueRate1),
                    Fascia2Picco = Map2GEnablingReadingValue(enablingInfo.ExportedActivePowerPeakValueRate2),
                    Fascia3Picco = Map2GEnablingReadingValue(enablingInfo.ExportedActivePowerPeakValueRate3),
                    Fascia4Picco = Map2GEnablingReadingValue(enablingInfo.ExportedActivePowerPeakValueRate4),
                    Fascia5Picco = Map2GEnablingReadingValue(enablingInfo.ExportedActivePowerPeakValueRate5),
                    Fascia6Picco = Map2GEnablingReadingValue(enablingInfo.ExportedActivePowerPeakValueRate6),
                },
            };

            return item;
        }

        private static double? Map2GEnablingReadingValue(double? ImportedActiveEnergyTotalizerValueRate1)
        {
            return ImportedActiveEnergyTotalizerValueRate1 / 1000 ?? null;
        }

        public static InternalProcessedErpNotificationV1 MapForProcessedErpNotification(M_NTFE_PROCESSED_INFO_ForRetiEnergia2GEnablingInfoAlghorithm mntfeProcessed, ITrnContext context)
        {
            return new InternalProcessedErpNotificationV1()
            {
                Id = new M_NTFEKEY() { IDN = mntfeProcessed.IDN, TYPN = mntfeProcessed.TYPN, KNTFE = mntfeProcessed.KNTFE }.GetId(context.Encryptor),
                Raw = mntfeProcessed.DATS
            };
        }

        public static ErpNotificationSupplyPointMeter2GEnablingContentV1 MapMntfeProcessedInfo(M_NTFE_PROCESSED_INFO_ForRetiEnergia2GEnablingInfoAlghorithm mntfeProcessed, ITrnContext context)
        {
            var supplyPointMeter2GEnabling = new ErpNotificationSupplyPointMeter2GEnablingContentV1()
            {
                SupplyPointCode = mntfeProcessed.CODUTE,
                DeviceSerialNumber = mntfeProcessed.CODMSE
            };

            // VAL is a EnablingDate
            supplyPointMeter2GEnabling.EnablingDate = DateTime.ParseExact(mntfeProcessed.VAL, "yyyyMMddHHmm", CultureInfo.InvariantCulture);

            supplyPointMeter2GEnabling.ImportedActiveEnergyTotalizerValueRate1 = mntfeProcessed.APT_VR1;
            supplyPointMeter2GEnabling.ImportedActiveEnergyTotalizerValueRate2 = mntfeProcessed.APT_VR2;
            supplyPointMeter2GEnabling.ImportedActiveEnergyTotalizerValueRate3 = mntfeProcessed.APT_VR3;
            supplyPointMeter2GEnabling.ImportedActiveEnergyTotalizerValueRate4 = mntfeProcessed.APT_VR4;
            supplyPointMeter2GEnabling.ImportedActiveEnergyTotalizerValueRate5 = mntfeProcessed.APT_VR5;
            supplyPointMeter2GEnabling.ImportedActiveEnergyTotalizerValueRate6 = mntfeProcessed.APT_VR6;
            supplyPointMeter2GEnabling.ExportedActiveEnergyTotalizerValueRate1 = mntfeProcessed.AST_VR1;
            supplyPointMeter2GEnabling.ExportedActiveEnergyTotalizerValueRate2 = mntfeProcessed.AST_VR2;
            supplyPointMeter2GEnabling.ExportedActiveEnergyTotalizerValueRate3 = mntfeProcessed.AST_VR3;
            supplyPointMeter2GEnabling.ExportedActiveEnergyTotalizerValueRate4 = mntfeProcessed.AST_VR4;
            supplyPointMeter2GEnabling.ExportedActiveEnergyTotalizerValueRate5 = mntfeProcessed.AST_VR5;
            supplyPointMeter2GEnabling.ExportedActiveEnergyTotalizerValueRate6 = mntfeProcessed.AST_VR6;

            supplyPointMeter2GEnabling.ImportedReactiveInductiveEnergyTotalizerValueRate1 = mntfeProcessed.IPT_VR1;
            supplyPointMeter2GEnabling.ImportedReactiveInductiveEnergyTotalizerValueRate2 = mntfeProcessed.IPT_VR2;
            supplyPointMeter2GEnabling.ImportedReactiveInductiveEnergyTotalizerValueRate3 = mntfeProcessed.IPT_VR3;
            supplyPointMeter2GEnabling.ImportedReactiveInductiveEnergyTotalizerValueRate4 = mntfeProcessed.IPT_VR4;
            supplyPointMeter2GEnabling.ImportedReactiveInductiveEnergyTotalizerValueRate5 = mntfeProcessed.IPT_VR5;
            supplyPointMeter2GEnabling.ImportedReactiveInductiveEnergyTotalizerValueRate6 = mntfeProcessed.IPT_VR6;
            supplyPointMeter2GEnabling.ExportedReactiveInductiveEnergyTotalizerValueRate1 = mntfeProcessed.IST_VR1;
            supplyPointMeter2GEnabling.ExportedReactiveInductiveEnergyTotalizerValueRate2 = mntfeProcessed.IST_VR2;
            supplyPointMeter2GEnabling.ExportedReactiveInductiveEnergyTotalizerValueRate3 = mntfeProcessed.IST_VR3;
            supplyPointMeter2GEnabling.ExportedReactiveInductiveEnergyTotalizerValueRate4 = mntfeProcessed.IST_VR4;
            supplyPointMeter2GEnabling.ExportedReactiveInductiveEnergyTotalizerValueRate5 = mntfeProcessed.IST_VR5;
            supplyPointMeter2GEnabling.ExportedReactiveInductiveEnergyTotalizerValueRate6 = mntfeProcessed.IST_VR6;

            supplyPointMeter2GEnabling.ImportedActivePowerPeakValueRate1 = mntfeProcessed.PPA_VR1;
            supplyPointMeter2GEnabling.ImportedActivePowerPeakValueRate2 = mntfeProcessed.PPA_VR2;
            supplyPointMeter2GEnabling.ImportedActivePowerPeakValueRate3 = mntfeProcessed.PPA_VR3;
            supplyPointMeter2GEnabling.ImportedActivePowerPeakValueRate4 = mntfeProcessed.PPA_VR4;
            supplyPointMeter2GEnabling.ImportedActivePowerPeakValueRate5 = mntfeProcessed.PPA_VR5;
            supplyPointMeter2GEnabling.ImportedActivePowerPeakValueRate6 = mntfeProcessed.PPA_VR6;
            supplyPointMeter2GEnabling.ExportedActivePowerPeakValueRate1 = mntfeProcessed.PPQ_VR1;
            supplyPointMeter2GEnabling.ExportedActivePowerPeakValueRate2 = mntfeProcessed.PPQ_VR2;
            supplyPointMeter2GEnabling.ExportedActivePowerPeakValueRate3 = mntfeProcessed.PPQ_VR3;
            supplyPointMeter2GEnabling.ExportedActivePowerPeakValueRate4 = mntfeProcessed.PPQ_VR4;
            supplyPointMeter2GEnabling.ExportedActivePowerPeakValueRate5 = mntfeProcessed.PPQ_VR5;
            supplyPointMeter2GEnabling.ExportedActivePowerPeakValueRate6 = mntfeProcessed.PPQ_VR6;

            return supplyPointMeter2GEnabling;
        }
    }
}
