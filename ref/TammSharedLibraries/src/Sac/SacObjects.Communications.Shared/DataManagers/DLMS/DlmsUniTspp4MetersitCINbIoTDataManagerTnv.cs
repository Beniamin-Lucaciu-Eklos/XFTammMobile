using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspp4MetersitCINbIoTDataManagerTnv : DlmsUniTspp4MetersitNbIoTDataManagerTnv
    {
        public static DlmsProfileElement MetersitCIHourly_ProfileElement = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.MetersitCIHourlyProfile, new CapturedEntityDescriptor[]
           {    //0-0:99.1.4.255 -> 0x0000630104FF -> MetersitCIHourlyProfile
                new CapturedEntityDescriptor(OutType.Clock,        OutType.None,  DlmsDataType.OctetString),
                new CapturedEntityDescriptor(OutType.Qb_h,         OutType.Qb_h,  DlmsDataType.DoubleLongUnsigned, -3),
                new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None, DlmsDataType.LongUnsigned),

           });

        public DlmsUniTspp4MetersitCINbIoTDataManagerTnv() : base()
        {
            //Nothing custom for now
        }

        /// <summary>
        /// Estrazione di misure provenienti da richieste specifiche per ogni implementazione.
        /// Viene invocata quando sono rilevate PostProcessUnits non riferibili ai DBases
        /// </summary>
        /// <param name="sIDTLT">Stringa per log</param>
        /// <param name="item">Struttura da elaborare</param>
        protected override void DBCustomExtraction(string sIDTLT, DlmsPostProcessUnitTnv item)
        {
            DBStandardExtraction(sIDTLT, MetersitCIHourly_ProfileElement, item);
        }


        /// <summary>
        /// Corregge l'orario nel caso la richiesta sia fatta in orario diverso da quello Device (es. MetersitCIHourlyProfile)
        /// </summary>
        /// <param name="elemento"></param>
        /// <param name="dttimeStamp"></param>
        /// <returns></returns>
        protected override DateTime FixTimeStamp(DlmsProfileElement elemento, DateTime dttimeStamp)
        {
            //Nel caso di MetersitCIHourlyProfile, l'orario estratto in precedenza è stato trasformato da UTC in Remote,
            //ma in questo caso era già Remote.Quindi dobbiamo applicare la conversione inversa per ottenere l'orario corretto
            if (elemento.Obis == DlmsObjectId.MetersitCIHourlyProfile)
                return BaseTime.ConvertRemoteToUTC(dttimeStamp);
            return dttimeStamp;
        }

        protected override void CreateMissingDaysFromRequest(DlmsProfileElement element, List<DlmsDataParameter> lp, out DateTime dtBeginRequest_R, out DateTime dtEndRequest_R)
        {
            if (element.Obis != DlmsObjectId.MetersitCIHourlyProfile)
                base.CreateMissingDaysFromRequest(element, lp, out dtBeginRequest_R, out dtEndRequest_R);
            else
            {
                dtBeginRequest_R = DateTime.Parse(lp[0].value);
                dtEndRequest_R = DateTime.Parse(lp[1].value);
            }
        }

        protected override bool FixDstStartInvalid(MeterTrace mt)
        {   //Per il MetersitCIHourlyProfile non c'è bisogno di correggere l'orario di inizio DST, il "buco" è già gestito
            return true;
        }

    }
}
