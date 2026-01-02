using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class CtrV8PfModslimsgDataManager : CtrV8IgsDataManager
    {
        protected int ofg = 6;

        //Questo in realtà non serve perchè questo datamanager è riservato agli apparati FIORENTINI_MODUSSLIM_SG che sono gestiti solo
        //in TSG, e quindi dobbiamo SEMPRE fare la estrazione per Smartgrid. Però lo metto perchè chissà che in futuro questi stessi
        //apparati (che poi altro non sono che dei TECLAB GENIUS SLIM) non debbano essere gestiti anche per lo smartMetering.
        protected readonly bool smartGridExtraction = true;

        public CtrV8PfModslimsgDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
            this.ofg = ofgc;
        }

        #region Conversione da MeterTrace a SingleSample

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            if (!smartGridExtraction)
            {
                base.ProcessDati(sr, Dtm);
                return;
            }

            MeterTraceToSingleSample(sr);

            foreach (MeterEvent meterEv in sr.Events)
            {
                CtrProcessaDatiEvento(meterEv);
            }

            ProcessDiag(sr);
        }


        #region Nuova conversione a SingleSample

        static readonly OutType[] SingleSampleTypes = new OutType[] { OutType.P_h, OutType.T_h, OutType.Qb_h, OutType.Qm_1h };

        //ATTENZIONE!!! Io considero che in una meterTrace oraria la ReferenceDate è il timestamp del campione più recente.
        //Ma gli IGS ed i FAST, nelle MeterTrace di grandezze giornaliere non rispettano la specifica.
        //Nelle Trace_C di grandezza giornaliere la specifica dice che la data di riferimento deve essere quella del campione
        //più recente, ma negli apparati IGS e FAST, nelle Trace_C di grandezza giornaliere, la data di riferimento è quella
        //del campione più vecchio, e le data di riferimento della risposta ed è diversa dalla data di riferimento che era
        //stata inviata nella richiesta. 
        //Verificare che non faccia così anche per le Trace_C di grandezza orarie.

        public void MeterTraceToSingleSample(IStrategyResult sr)
        {
            List<SingleSample> SingleSampleList;
            List<MeterTrace> TraceToBeDeleted = new List<MeterTrace>();
            SingleSample Ss = null;

            //Seleziono solo le Trace che hanno OutType inviabili come SingleSample
            //Quelle per il P_h, T_h, Qb_h e Qm_1h.
            foreach (MeterTrace MeterTrace in sr.Trace.Where(T => SingleSampleTypes.Contains(T.PhysicalQuantity)))
            {
                SingleSampleList = new List<SingleSample>();

                if ((MeterTrace != null) && (MeterTrace.Values != null))
                {
                    OutType TraceOutType = DataHelper.GetOutTypeForSingleSample(MeterTrace.PhysicalQuantity);
                    if (TraceOutType == OutType.None)
                    {
                        LoggerManager.Warn($"Can't find SingleSample type for {MeterTrace.PhysicalQuantity}");
                        //Se non posso trovare l'out type da inserire nel SingleSample passo alla meterTrace successiva
                        break;
                    }

                    //Nella Trace_C del CTR la data di riferimento indica il giorno di riferimento della trace.
                    //Il primo campione è il più vecchio, ossia è quello relativo all'ora OFG+1 del giorno di riferimento della trace
                    //Quindi il timestamp del primo campione della trace si ottiene con DataRif.Date() a cui si aggiunge OFG+1.
                    //In realtà basta DataRif + OFG + 1 perchè DataRif è già alla mezzanotte 
                    int NumValues = Math.Min(24, MeterTrace.Values.Length);
                    int HourToAdd = ofg + 1;
                    for (int i = 0; i < NumValues; i++)
                    {
                        Ss = new SingleSample
                        {
                            TimeStamp = MeterTrace.ReferenceDate.AddHours(HourToAdd++),
                            PhysicalQuantity = TraceOutType,
                            Value = MeterTrace.Values[i]
                        };
                        SingleSampleList.Add(Ss);
                    }
                }
                TraceToBeDeleted.Add(MeterTrace);

                sr.SamplesList.AddRange(SingleSampleList);
            }
            sr.Trace.RemoveAll(mt => TraceToBeDeleted.Contains(mt));
        }

        #endregion Nuova conversione a SingleSample

        #endregion Conversione da MeterTrace a SingleSample
    }
}
