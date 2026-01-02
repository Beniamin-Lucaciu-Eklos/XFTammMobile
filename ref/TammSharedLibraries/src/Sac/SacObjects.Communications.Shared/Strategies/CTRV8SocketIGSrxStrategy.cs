using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.Strategies
{
    public class Ctrv8SocketIgsRxStrategy : CtrV8SocketBaseRxStrategy
    {

        public Ctrv8SocketIgsRxStrategy(CtrV8SocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8IgsDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

            waitForEndSessionAnswer = false; //qui e' necessario perche' nella classe CTRBaseStrategy e' a true
        }


        #region Lettura totalizzatori

        //Questo metodo serve per richiedere il Tot_Vme_g per sostituire il valore sbagliato che arriva con le traces P_h
        protected override void AskForMissingTotalizers(CtrObj grandezza, byte byChannel, byte[] passw, DateTime when, IStrategyResult sr)
        {
            //Ho appena chiesto la trace_C della P_h e devo chiedere anche la trace giornaliera del Tot_Vme_g (2.3.3)
            if (grandezza == CtrObj.P_h)
            {
                PerformAskForMissingTotalizers(grandezza, byChannel, passw, when, sr);
            }
        }

        #endregion


        //22/11/2024
        //Gianluca Piga di Fast ci ha detto che il FIORENTINI_MODUS non supporta i seguenti oggetti: 
        //A.1.6   Z_i
        //A.C.2   CH4C
        //A.C.7   Zb_i
        //13.7.2  Imp_Vbs
        //Quando richiediamo gli oggetti dei parametri del gas, per risparmiare pacchetti, chiediamo
        //più di un oggetto per pacchetto. Se il meter non supporta uno degli oggetti richiesti dovrebbe
        //Rispondere valorizzando gli oggetti supportati e mettendo un qualificatore a 0xFF agli oggetti
        //non supportati, ma il MODUS non fa così e risponde NACK alle richieste pacchetti che contengono
        //anche un solo ogetto non supportato, in questo modi ci perdiamo anche gli oggetti supportati dal
        //meter ma che sono stati richiesti nello stesso pacchetto con gli oggetti non supportati.
        //Per ovviare di ricevere dei NACK dobbiamo rimuovere glioggetti non supportati.
        //Per ora non faccio distinzione tra i vari costruttori che usano questa strategia. 
        protected override List<CtrObj> GetMeterConfigurationObjectList(string pdr)
        {
            List<CtrObj> ctrObjectList = base.GetMeterConfigurationObjectList(pdr);

            ctrObjectList.Remove(CtrObj.Z_i);
            ctrObjectList.Remove(CtrObj.CH4C);
            ctrObjectList.Remove(CtrObj.Zb_i);
            ctrObjectList.Remove(CtrObj.Imp_Vbs);

            //return ctrObjectList.OrderBy(x => x).ToList();
            return ctrObjectList;
        }


        //E' necessario fare l'override di questo metodo perchè in IGS gli oggetti relativi ai parametri di analisi dei gas
        //sono controllati dal sigillo 09h e non dal 0Ah come dovrebbe essere, anche se a riguardo la specifica non è chiara
        protected override string ChooseSeal(string Key)
        {
            string retString = string.Empty;
            string lowerKey = Key.ToLower();

            switch (lowerKey)
            {
                case "11.0.0":
                    //Reset coda eventi
                    retString = "01";
                    break;

                case "11.0.2":
                    //Cambiamento di stato
                    retString = "04";
                    break;

                case "11.0.3":
                    //Ripristino condizioni di default
                    retString = "03";
                    break;

                case "11.0.4":
                    //Ripristino condizioni di fabbrica
                    retString = "02";
                    break;

                //In realta' non tutte le password necessitano dello
                //sblocco di questo sigillo
                case "11.0.5":
                    //Ripristino della password di default
                    retString = "0C";
                    break;


                case "a.3.6":
                case "a.4.6":
                case "a.5.6":
                case "a.c.0":
                case "a.c.3":
                case "a.c.4":
                case "a.c.8":
                    retString = "09";
                    break;


                //In realtà IGS non gestisce questi oggetti: sotto il sigillo 10 non c'è nessun oggetto.
                case "a.c.1":
                case "a.c.2":
                case "b.2.6":
                    //parametri di analisi dei gas
                    retString = "0A";
                    break;

            }
            return retString;
        }

        #region Metodi per il download del firmware

        protected override bool GetPadlInfo(ref PADL padl, byte byChannel, byte[] passw, IStrategyResult sr)
        {
            bool retVal = true;
            LoggerManager.Debug($"ID {anagrafica.IDTLT}: VF in anagrafica: {anagrafica.VF} VF in AllPa: {sr.MeterInfo.VF}.");

            //Prediligo la VF estratta dall'ALL_PA al momento della identificazione
            string vf = string.IsNullOrEmpty(sr.MeterInfo.VF) ? anagrafica.VF : sr.MeterInfo.VF;

            retVal = base.GetPadlInfo(ref padl, byChannel, passw, sr);
            if ((retVal) && (!String.IsNullOrEmpty(vf)))
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Uso la versione firmware {vf}.");

                //Workaround per gestire un bug nei FAST: Esprimono il PADL.segm su un solo byte anzichè su due come vorrebbe la specifica.
                if (vf.Substring(0, 3) == "100")
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Sovrascrivo i valori del padl letto dal misuratore");
                    padl.trama = 0;  //imposto la trama lunga
                    padl.segm = (ushort)(padl.segm >> 8);
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: numero di segmenti ricevuti: {padl.segm}");
                    return retVal;
                }

                if (vf.Substring(0, 3) == "200")
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Sovrascrivo i valori del padl letto dal misuratore");
                    if (String.Compare(vf, "20000O") > 0)
                    {
                        padl.trama = 0;  //imposto la trama lunga
                    }
                    else
                    {
                        padl.trama = 1;  //imposto la trama corta
                    }
                    return retVal;
                }
            }
            return retVal;
        }

        #endregion
    }
}
