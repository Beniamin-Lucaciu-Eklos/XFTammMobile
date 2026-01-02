using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspm1MeteritaliaStrategyTnv : DlmsUniTspm1StrategyTnv
    {
        public DlmsUniTspm1MeteritaliaStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica)
            : base(protocol, anagrafica)
        {
            IsGetWithListSupported = false;
            DeviceFirmwareVersion = new MeteritaliaFirmwareVersion(anagrafica.VF);

            BaseDataMan = new DlmsUniTspm1MeteritaliaDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (Abstractions.SharedHelpers.TimeZoneHelper.Zone)anagrafica.TMZ);
        }

        #region Costruzione custom di pacchetti preprotetti

        protected override bool BuildPacketsFor_DisconnectControl(PreProtected_DisconnectControl mcr)
        {
            if (DeviceFirmwareVersion.IsAtLeast(5, 7) || int.Parse(anagrafica.IDTLT.Substring(6, 2)) >= 23)
                return BuildPacketsForES4DisconnectControl(mcr);
            else
                return BuildPackectForDisconnectControl(mcr);
        }

        private bool BuildPackectForDisconnectControl(PreProtected_DisconnectControl mcr)
        {
            if (mcr.ActivationDate.TimeOfDay == TimeSpan.Zero)
                mcr.ActivationDate += TimeSpan.FromHours(1);
            //I MeterItalia non gestiscono date di attuazione nel passato (vedi mail Forapani di: giovedì 3 novembre 2016 17:50)
            //Passato -> DISCONNECT: non ci sarà chiusura periodo fatturazione (pace è una feature del device quella di non chiudere nel passato)
            //Futuro  -> CF9: se fallisce perché arriva tardi, pace. È una feature del device
            //Il confronto va fatto con la timezone del misuratore!
            DateTime adesso = (BaseDataMan as DlmsUniTspm1MeteritaliaDataManagerTnv).BaseTime.RemoteNow;
            if (mcr.ActivationDate > adesso)
                return base.BuildPacketsFor_DisconnectControl(mcr);
            if (mcr.Operation == "CC" || mcr.Operation == "CAP")
            {
                PreprotectedForMethodInvoke(DlmsObjectId.DisconnectControlObject, DlmsMethodId.Method1, DataParametersBuilder.SingleElementList((byte)0));
            }
            else if (mcr.Operation == "AR")
            {
                PreprotectedForMethodInvoke(DlmsObjectId.DisconnectControlObject, DlmsMethodId.Method2, DataParametersBuilder.SingleElementList((byte)0));
            }
            else
                return false;
            return true;
        }

        private bool BuildPacketsForES4DisconnectControl(PreProtected_DisconnectControl mcr)
        {
            try
            {
                switch (mcr.Operation.ToUpper())
                {
                    case "CC":
                        {
                            DlmsUniTsDataManagerTnv.DlmsScript script = new DlmsUniTsDataManagerTnv.DlmsScript("0.0.10.0.106.255", (UInt16)(mcr.ClosingWithSnapshot ? 3 : 1));
                            PreprotectedForSendSetRequest(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList);

                            List<DlmsDataParameter> x = BuildParametersForActivationDateMeterItalia(mcr.ActivationDate);
                            PreprotectedForSendSetRequest(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x);
                        }
                        break;
                    case "AR":
                        {
                            DlmsUniTsDataManagerTnv.DlmsScript script = new DlmsUniTsDataManagerTnv.DlmsScript("0.0.10.0.106.255", 2);
                            PreprotectedForSendSetRequest(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList);

                            List<DlmsDataParameter> x = BuildParametersForActivationDateMeterItalia(mcr.ActivationDate);
                            PreprotectedForSendSetRequest(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x);
                        }
                        break;
                    default:
                        LoggerManager.Warn($"ID {mcr.IDTLT} - Command '{mcr.Operation.ToUpper()}' not implemented");
                        break;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Exception {ex} - Message {ex.Message}");
                return false;
            }
            return true;
        }

        public List<DlmsDataParameter> BuildParametersForActivationDateMeterItalia(DateTime x)
        {
            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();
            parametersList.OpenStructure();
            parametersList.AddOctetString(DlmsDataManagerTnv.TimeToCosemString(x.TimeOfDay));
            parametersList.AddOctetString(DlmsDataManagerTnv.DateToCosemStringWithDayOfWeek(x.Date));
            parametersList.CloseStructure();
            parametersList.CloseArray();
            return parametersList.Lista;
        }

        #region Eventi

        protected override bool BuildPacketsFor_CF15(PreProtected_Get_CF15 mcr)
        {
            if (mcr.FromSelectiveAccess.HasValue && mcr.ToSelectiveAccess.HasValue)
                PreprotectedForRangedSelectiveAccess(DlmsObjectId.CompactFrame15, DlmsObjectId.MetrologicalEventCounter, DlmsAttributeId.Attr2, mcr.FromSelectiveAccess, mcr.ToSelectiveAccess);
            else
                PreprotectedForAskValue(DlmsObjectId.CompactFrame15, DlmsAttributeId.Attr2);

            return true;
        }

        #endregion Eventi

        protected override bool BuildPacketsFor_CF10(PreProtected_CF10 mcr)
        {
            return BuildPreprotectedWithoutCF10SetRequest(mcr);
        }

        protected override DataParametersBuilder ComposePushSchedulerList(DlmsDateTime[] SchedulingTimes, DlmsDateTime[] ValidatingTimes)
        {

            //La programmazione del Push1 e 2 non sono indipendenti.
            //Se sul Push2 è presente la WildCard 0xDD (EOB) sul Push1 va usata la 0xDB (tutti i giorni tranne EOB)
            //Da valutare se implementano le altre 

            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();

            //Attenzione! Verificare che SchedulingTimes e ValidatingTimes abbiano sempre le stesse dimensioni
            //Per ora faccio fallire
            if (SchedulingTimes.Length != ValidatingTimes.Length)
            {
                LoggerManager.Error("Scheduler1 and Scheduler2 do not have the same length");
                throw new ArgumentException();
            }

            for (int i = 0; i < SchedulingTimes.Length; i++)
            {
                if (ValidatingTimes[i].dayofweek == 0xDD)
                {
                    SchedulingTimes[i].dayofweek = 0xDB;                  
                }
            }

            //Sembra che in caso di programmazione dell wild card 0xDD e 0xDB non sia consentito specificare il giorno
            foreach (DlmsDateTime item in SchedulingTimes.Where(t => t.dayofweek == 0xDD || t.dayofweek == 0xDB))
            {
                item.day = 0xFF;
            }

            // MeterItalia non vuole date secche nel futuro e su suggerimento
            //di Alex Cocconi di MeterItalia occorre programmare comunque tutte le finestre con zeri per quelli che si vuole disabilitare
            foreach (DlmsDateTime ExecutionTime in SchedulingTimes)
            {
                if (!DlmsDateTime.IsFarInTheFutureDefaultDate(ExecutionTime))
                {
                    parametersList.OpenStructure();
                    parametersList.AddOctetString(ExecutionTime.AsValueForTimeType);
                    parametersList.AddOctetString(ExecutionTime.AsValueForDateType);
                    parametersList.CloseStructure();
                }
                else
                {
                    parametersList.OpenStructure();
                    parametersList.AddOctetString(new byte[] { 0, 0, 0, 0 });
                    parametersList.AddOctetString(new byte[] { 0, 0, 0, 0, 0 });
                    parametersList.CloseStructure();
                }
            }

            parametersList.CloseArray();

            return parametersList;
        }

        protected override byte[] GetSendDestination()
        {
            //Sembra che il MeterItalia non voglia la lunghezza dell'octetstring quindi invece di 020101
            // vuole solo 0101.  In questo caso mettendo solo 01 nel vettore la lunghezza viene 01 e quindi 
            //siamo fortunati perchè nella compact frame verrà 0101
            return new byte[] { 1 };
        }
     
        protected override DataParametersBuilder ComposePushObjectList(byte[] LogicalName)
        {   //NON è possibile sostituire la CF associata alla PUSH per il MeterItalia_169 (mail 02-07-2024 di Alex Cocconi di MeterItalia )
            return null;
        }


        #endregion
    }
}
