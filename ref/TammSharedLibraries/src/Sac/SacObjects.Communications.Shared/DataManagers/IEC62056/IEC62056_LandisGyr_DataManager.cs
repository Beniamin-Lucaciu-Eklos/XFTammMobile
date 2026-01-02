using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.DataManagers
{
    public class IEC62056_LandisGyr_DataManager : IEC62056_DataManager
    {
        #region COMANDI =======================================================================================================

        public IEC62056_LandisGyr_DataManager(DeviceParameters Parameters, Costruttore Cost, DateTime dti)
            : base(Parameters, Cost, dti)
        {
            //COMMAND_TIME = new IEC62056Command('1', "0.9.1");
            //COMMAND_DATE = new IEC62056Command('1', "0.9.2");
            COMMAND_DATETIME = new IEC62056Command('2', "C001");

            COMMAND_EVENTLOG = new IEC62056Command[] { new IEC62056Command('5', "P.98", "1yyMMddHHmm") };

            COMMAND_DBASE15 = new IEC62056Command('6', "P.01", "1yyMMddHHmm");

            READOUT_BILLINGCOUNTER = new tReadoutElement("0.1.0");
            READOUT_BILLINGDATE = new tReadoutElement("0.9.7");
            READOUT_BILLINGTIME = new tReadoutElement("0.9.6");

            READOUT_EEA_Tot = new tReadoutElement("1.8.0");
            READOUT_EEA_F1 = new tReadoutElement("1.8.1");
            READOUT_EEA_F2 = new tReadoutElement("1.8.2");
            READOUT_EEA_F3 = new tReadoutElement("1.8.3");

            READOUT_EEAexp_Tot = new tReadoutElement("2.8.0");
            READOUT_EEAexp_F1 = new tReadoutElement("2.8.1");
            READOUT_EEAexp_F2 = new tReadoutElement("2.8.2");
            READOUT_EEAexp_F3 = new tReadoutElement("2.8.3");

            READOUT_EERInd_Tot = new tReadoutElement("5.8.0");
            READOUT_EERInd_F1 = new tReadoutElement("5.8.1");
            READOUT_EERInd_F2 = new tReadoutElement("5.8.2");
            READOUT_EERInd_F3 = new tReadoutElement("5.8.3");

            READOUT_EERCap_Tot = new tReadoutElement("6.8.0");
            READOUT_EERCap_F1 = new tReadoutElement("6.8.1");
            READOUT_EERCap_F2 = new tReadoutElement("6.8.2");
            READOUT_EERCap_F3 = new tReadoutElement("6.8.3");

            READOUT_EERexpCap_Tot = new tReadoutElement("8.8.0");
            READOUT_EERexpCap_F1 = new tReadoutElement("8.8.1");
            READOUT_EERexpCap_F2 = new tReadoutElement("8.8.2");
            READOUT_EERexpCap_F3 = new tReadoutElement("8.8.3");

            READOUT_EERexpInd_Tot = new tReadoutElement("7.8.0");
            READOUT_EERexpInd_F1 = new tReadoutElement("7.8.1");
            READOUT_EERexpInd_F2 = new tReadoutElement("7.8.2");
            READOUT_EERexpInd_F3 = new tReadoutElement("7.8.3");

            READOUT_EPAMax_Tot = new tReadoutElement("1.6.0");
            READOUT_EPAMax_F1 = new tReadoutElement("1.6.1");
            READOUT_EPAMax_F2 = new tReadoutElement("1.6.2");
            READOUT_EPAMax_F3 = new tReadoutElement("1.6.3");
            READOUT_ETimeStampMaxP_Tot = new tReadoutElement("1.6.0", 1);
            READOUT_ETimeStampMaxP_F1 = new tReadoutElement("1.6.1", 1);
            READOUT_ETimeStampMaxP_F2 = new tReadoutElement("1.6.2", 1);
            READOUT_ETimeStampMaxP_F3 = new tReadoutElement("1.6.3", 1);

            READOUT_EPAexpMax_Tot = new tReadoutElement("2.6.0");
            READOUT_EPAexpMax_F1 = new tReadoutElement("2.6.1");
            READOUT_EPAexpMax_F2 = new tReadoutElement("2.6.2");
            READOUT_EPAexpMax_F3 = new tReadoutElement("2.6.3");
            READOUT_ETimeStampMaxPexp_Tot = new tReadoutElement("2.6.0", 1);
            READOUT_ETimeStampMaxPexp_F1 = new tReadoutElement("2.6.1", 1);
            READOUT_ETimeStampMaxPexp_F2 = new tReadoutElement("2.6.2", 1);
            READOUT_ETimeStampMaxPexp_F3 = new tReadoutElement("2.6.3", 1);


        }

        #endregion




        #region PostProcess ===================================================================================================


        protected override List<MeterEvent> ExtractEventsFromRecord(string sEvent, DateTime dtSelectiveAccessStart)
        {
            //P.98(0221101000000)(0010)()(2)()()(F.F)()(008)(00000000)
            //(ER0002)

            if (string.IsNullOrEmpty(sEvent))   //Riga vuota senza significato
                return new List<MeterEvent>();

            string[] sPart;
            string sHeader;

            if (!DecodeRow(sEvent, out sHeader, out sPart)) //Errore
                return new List<MeterEvent>();

            //Non dovrebbero esistere condizioni di errore che riportano 2+ elementi tra parentesi
            //Ipotizzo quindi che per anddare avanti sia sufficiente avere almeno 2 elementi tra parentesi
            if (sPart.Length < 2)
                return new List<MeterEvent>();

            ClockValue cvTemp = ExtractEventTimeStamp(sPart[0]);
            if (cvTemp.When <= dtSelectiveAccessStart)
                return new List<MeterEvent>();

            MeterEvent mev = new MeterEvent();
            mev.DataEvento = cvTemp.When;
            mev.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(mev.DataEvento);

            //Il numero letto è decimale, va riportato in esadecimale per uniformarlo agli altri
            if (!uint.TryParse(sPart[8], out uint eventCode))
            {
                LoggerManager.Debug($"Error: {sPart[8]} is not a valid event code");
                return new List<MeterEvent>();
            }
            else
            {
                DeviceEventInfoV1 item = GetInfo(Costruttore.LANDISGYR, (int)eventCode);
                mev.Descrizione = item.RawDescription;
                mev.GlobalID = item.GetEgId();
                mev.HexEvento = eventCode.ToString("X");
            }

            List<MeterEvent> lEventiEstratti = new List<MeterEvent>();
            lEventiEstratti.Add(mev);
            return lEventiEstratti;
        }



        protected override DeviceEventInfoV1 GetInfo(Costruttore Cost, int Code)
        {
            //Utilizzo le stesse descrizioni del LandisGyr DLMS
            return DeviceEventsMapper.GetInfo(Costruttore.LANDISGYR, Code, MdmDeviceEventQueue.NonMetrological);
        }

        //La Descrizione, il codice evento, ed il GlobalId sono già stati valorizzati al momento della estrazione
        //dell'evento. Non è necessario riprocessare la coda
        public override void ProcessEventi(IStrategyResult sr)
        {
            return;
        }


        //Il metodo seguente non serve più. Non viene più chiamato nel Processeventi perchè la Descrizione,
        //il codice evento, ed il GlobalId sono già stati valorizzati al momento della estrazione dell'evento.
        //Non è necessario riprocessare la coda.

        ///// <summary>
        ///// Esplicita il valore numerico dell'evento fornendo la descrizione corrispondente e altre informazioni di contorno
        ///// </summary>
        ///// <param name="mEv">Evento da esplicitare</param>
        ///// <returns>Vero se il codice è stato riconosciuto ed elaborato</returns>
        //public override List<MeterEvent> UpdateEventDescriptionShared(MeterEvent mEv)
        //{
        //    List<MeterEvent> Result = new List<MeterEvent>();

        //    var item = DeviceEventsMapper.GetInfo(Costruttore.LANDISGYR, (int)mEv.GlobalID, MdmDeviceEventQueue.NonMetrological);

        //    mEv.HexEvento = mEv.Descrizione;

        //    if (!string.IsNullOrEmpty(item.RawDescription))
        //    {
        //        mEv.Descrizione = item.RawDescription;
        //    }

        //    mEv.GlobalID = (int)item.Value;
        //    mEv.InizioFine = SharedMappedHelper.TimingToStartEnd(item.Timing);
        //    Result.Add(mEv);
        //    return Result;

        //}



        #endregion


        public override tReadOut GetReadout(string sTxt)
        {
            return new tReadOut_Landis(sTxt);
        }

        protected class tReadOut_Landis : tReadOut
        {
            public tReadOut_Landis(string sTxt)
                : base(sTxt)
            {
            }
            public override string FormatBillingKey(string key, int iPostfixIndex)
            {
                return key + "*" + iPostfixIndex.ToString("00");
            }


        }


        public override List<MeterReading> ExtractMeterReadings(int index, DateTime dt, tReadOut readout)
        {
            List<MeterReading> list = base.ExtractMeterReadings(index, dt, readout);

            //Recupero dell'eventuale MAX in fascia 4
            double maxF4;
            MeterReading mr;
            OutType type;

            maxF4 = GetWatt(readout.GetBillingPar("1.6.4", 0, index));
            type = (index == -1) ? OutType.PiccoPotAtt : OutType.PiccoPotAtt_pf;
            mr = list.Find(p => p.PhysicalQuantity == type);
            if (mr == null) //Non dovrebbe mai capitare
            {
                MeterReading Picco = new MeterReading
                {
                    Value = maxF4,
                    Check = ValidityCheck.Ok,
                    PhysicalQuantity = type,
                    Timestamp = dt
                };
                list.Add(Picco);
            }
            else if (maxF4 >= mr.Value)
            {
                mr.Value = maxF4;
                mr.Check = ValidityCheck.Ok; //Se non avevo trovato nessun picco ho un valore "segnaposto" con validità null
            }


            maxF4 = GetWatt(readout.GetBillingPar("2.6.4", 0, index));
            type = (index == -1) ? OutType.PiccoPotAttExp : OutType.PiccoPotAttExp_pf;
            mr = list.Find(p => p.PhysicalQuantity == type);
            if (mr == null)
            {
                MeterReading Picco = new MeterReading
                {
                    Value = maxF4,
                    Check = ValidityCheck.Ok,
                    PhysicalQuantity = type,
                    Timestamp = dt
                };
                list.Add(Picco);
            }
            else if (maxF4 >= mr.Value)
            {
                mr.Value = maxF4;
                mr.Check = ValidityCheck.Ok;
            }

            return list;
        }








    }
}
