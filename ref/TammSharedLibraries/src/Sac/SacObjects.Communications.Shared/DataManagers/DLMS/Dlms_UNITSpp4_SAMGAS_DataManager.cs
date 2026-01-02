using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpp4_Samgas_DataManager : Dlms_UNITSpxx_DataManager
    {
        public static readonly DlmsProfileElement UNITShour_ProfileElement = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.Dbase_Hour_Fiorentini, new CapturedEntityDescriptor[]
        {
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
            new CapturedEntityDescriptor(OutType.Qb_h,             OutType.Qb_h,      DlmsDataType.LongUnsigned, MillimateUnitConverter),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.LongUnsigned)
        });

        public DeviceFirmwareVersion CurrentVersion;

        public virtual DlmsProfileElement GetUNITShour_Profile()
        {
            return UNITShour_ProfileElement;
        }

        public Dlms_UNITSpp4_Samgas_DataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone, DeviceFirmwareVersion Version) //, int sla)
            : base(OFG, RemoteZone)
        {
            //if (sla == 1)
            //    ActualDBases.Add(UNITShour_ProfileElement);
            CurrentVersion = Version;
        }

        #region Estrazioni ------------------------------------------------------------------------

        /// <summary>
        /// Estrazione di misure provenienti da richieste specifiche per ogni implementazione.
        /// Viene invocata quando sono rilevate PostProcessUnits non riferibili ai DBases
        /// </summary>
        /// <param name="sIDTLT">Stringa per log</param>
        /// <param name="item">Struttura da elaborare</param>
        protected override void DBCustomExtraction(string sIDTLT, DlmsPostProcessUnit item)
        {
            //Nel caso specifico del SAMGAS l'unica differenza dagli standard è per le richiesta (che non può essere fatta a giorni pieni)
            //Quindi per l'estrazione può essere usato il metodo standard
            DBStandardExtraction(sIDTLT, UNITShour_ProfileElement, item);
        }

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            byte[] versione = (oResult as byte[]).Take(2).ToArray();    //Modifica richiesta da Cristiano Moroncelli (Fiorentini) con mail di venerdì 06/05/2016 13:49
            return Store_VF_asDecimalSequence(sr, versione, objId);
        }

        #endregion

        #region Eventi ----------------------------------------------------------------------------

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            //Nota! nelle descrizioni sono compresi i Custom Fiorentini e Digicom, tanto non collidono con quelli standard.
            if (CurrentVersion.IsAtLeast(8, 2))
                return GetEventDescription_12(id, logSrc);

            return base.GetEventDescription(id, logSrc);
        }


        #endregion
    }
}
