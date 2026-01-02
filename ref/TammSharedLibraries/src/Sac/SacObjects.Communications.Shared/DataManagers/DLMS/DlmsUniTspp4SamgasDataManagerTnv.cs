using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Linq;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspp4SamgasDataManagerTnv : DlmsUniTsPxxDataManagerTnv
    {
        public static readonly DlmsProfileElement UNITShour_ProfileElement = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.Dbase_Hour_Fiorentini, new CapturedEntityDescriptor[]
        {
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
            new CapturedEntityDescriptor(OutType.Qb_h,             OutType.Qb_h,      DlmsDataType.LongUnsigned, -3),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.LongUnsigned)
        });

        public DeviceFirmwareVersion CurrentVersion;

        public virtual DlmsProfileElement GetUNITShour_Profile()
        {
            return UNITShour_ProfileElement;
        }

        public DlmsUniTspp4SamgasDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone, DeviceFirmwareVersion Version)
            : base(OFG, RemoteZone)
        {
            CurrentVersion = Version;
        }

        #region Estrazioni ------------------------------------------------------------------------

        /// <summary>
        /// Estrazione di misure provenienti da richieste specifiche per ogni implementazione.
        /// Viene invocata quando sono rilevate PostProcessUnits non riferibili ai DBases
        /// </summary>
        /// <param name="sIDTLT">Stringa per log</param>
        /// <param name="item">Struttura da elaborare</param>
        protected override void DBCustomExtraction(string sIDTLT, DlmsPostProcessUnitTnv item)
        {
            //Nel caso specifico del SAMGAS l'unica differenza dagli standard è per le richiesta (che non può essere fatta a giorni pieni)
            //Quindi per l'estrazione può essere usato il metodo standard
            DBStandardExtraction(sIDTLT, UNITShour_ProfileElement, item);
        }

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            try
            {
                byte[] versione = (oResult as byte[]).Take(2).ToArray();
                return StoreVFAsTwoDottedNumbers(sr, versione, objId);
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion Estrazioni ------------------------------------------------------------------------


        #region Eventi ----------------------------------------------------------------------------

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            //Nota! nelle descrizioni sono compresi i Custom Fiorentini e Digicom, tanto non collidono con quelli standard.
            if (CurrentVersion.IsAtLeast(8, 2))
                return GetEventDescription_12(id, logSrc);

            return base.GetEventDescription(id, logSrc);
        }

        #endregion Eventi ----------------------------------------------------------------------------
    }
}
