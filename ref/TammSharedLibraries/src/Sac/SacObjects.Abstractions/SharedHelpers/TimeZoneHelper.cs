using SACObjects.Abstractions.Services;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Abstractions.SharedHelpers
{
    public class TimeZoneHelper
    {
        public readonly static TimeSpan OFG_STANDARD_GAS = new TimeSpan(6, 0, 0);
        public readonly static TimeSpan OFG_STANDARD_ELE = new TimeSpan(0, 0, 0);
        public readonly static TimeSpan OFG_STANDARD_H2O = new TimeSpan(0, 0, 0);

        public enum Zone : byte
        {
            Morocco_Standard_Time = 0,
            UTC = 1,
            GMT_Standard_Time = 2,
            Greenwich_Standard_Time = 3,
            West_Europe_Standard_Time = 4,
            Central_Europe_Standard_Time = 5,
            Romance_Standard_Time = 6,
            East_Europe_Standard_Time = 15,
            FLE_Standard_Time = 17,
            Libya_Standard_Time = 21,
            Russian_Standard_Time = 25,
            Iran_Standard_Time = 27,
            West_Asia_Standard_Time = 35,
            SE_Asia_Standard_Time = 45,
            China_Standard_Time = 47,
            Argentina_Standard_Time = 79,
            SA_Western_Standard_Time = 88,
            Pacific_SA_Standard_Time = 89,
            Central_Standard_Time_Mexico = 96,
            Easter_Island_Standard_Time = 111,
            Magallanes_Standard_Time = 117,
        }

        public TimeZoneInfo Remote { get; protected set; }
        public TimeZoneInfo Device { get; protected set; }
        //public TimeSpan OFG { get; protected set; }
        public TimeSpan OFG { get; set; }                       //Reinserire il 'protected set' quando non sarà più necessario aggiornare l'OFG in funzione del valore segnalato dalla Compact Frame di UNITS
        public Zone RemoteZoneCode { get; protected set; }      //Utilizzato per settare il DST, probabilmente potrebbe essere eliminato andando a recuperare i limiti del DST direttamente dalle TimeZoneInfo
        public sbyte TMZ
        {
            get
            {
                return (sbyte)(Device.BaseUtcOffset.Ticks / TimeSpan.FromHours(1).Ticks);
            }
        }

        public sbyte RemoteTMZ
        {
            get
            {
                return (sbyte)(Remote.BaseUtcOffset.Ticks / TimeSpan.FromHours(1).Ticks);
            }
        }

        private static IDateTimeService _dateTimeService = SacApplication.Current.GetDateTimeService();

        /// <summary>
        /// Costruttore per la classe helper di conversione degli orari
        /// </summary>
        /// <param name="OFG">Ora fine giornata convenzionale</param>
        /// <param name="TMZ">Indice per identificare la ZoneId</param>
        /// <param name="DST">Tipo di gestione del DST da parte del dispositivo</param>
        public TimeZoneHelper()
        {
            //_dateTimeService = SacApplication.Current.GetDateTimeService();
            SetParameters(OFG_STANDARD_GAS, Zone.West_Europe_Standard_Time, true);   //per default ora gas e timezonde dell'europa dell'ovest
        }

        public TimeZoneHelper(TimeSpan OFG, Zone ZoneCode, bool? DSTAutomaticHandling)
        {
            //_dateTimeService = SacApplication.Current.GetDateTimeService();
            SetParameters(OFG, ZoneCode, DSTAutomaticHandling);
        }

        public TimeZoneHelper(TimeSpan OFG, Zone RemoteZoneCode, Zone DeviceZoneCode)
        {
            //_dateTimeService = SacApplication.Current.GetDateTimeService();
            this.OFG = OFG;
            this.RemoteZoneCode = RemoteZoneCode;
            string sZoneId;
            sZoneId = _dateTimeService.KnownTimeZones[(int)RemoteZoneCode];
            Remote = TimeZoneInfo.FindSystemTimeZoneById(sZoneId);
            sZoneId = _dateTimeService.KnownTimeZones[(int)DeviceZoneCode];
            Device = TimeZoneInfo.FindSystemTimeZoneById(sZoneId);
        }

        /// <summary>
        /// Parametri di configurazione per le conversioni orarie
        /// </summary>
        /// <param name="OFG">Ora fine giornata convenzionale</param>
        /// <param name="TMZ">Indicazione della TimeZoneInfo da seguire per il luogo in cui è posto il Meter(è un indice per recuperare la TimeZoneInfo)</param>
        /// <param name="DST">Indicazione se il Meter ha il DST disabilitato o se segue quello della TimeZoneInfo (per ora non prevedo ne possa seguire un altro)</param>
        private void SetParameters(TimeSpan OFG, Zone ZoneCode, bool? AutomaticHandleOfDST)
        {
            this.OFG = OFG;
            RemoteZoneCode = ZoneCode;
            string sZoneId = _dateTimeService.KnownTimeZones[(int)ZoneCode];

            Remote = TimeZoneInfo.FindSystemTimeZoneById(sZoneId);
            Device = (AutomaticHandleOfDST.HasValue) ?
                TimeZoneInfo.CreateCustomTimeZone(Remote.Id + " Device", Remote.BaseUtcOffset, Remote.DisplayName + " Device", Remote.StandardName + " Device", Remote.DaylightName + " Device", Remote.GetAdjustmentRules(), !AutomaticHandleOfDST.Value)
                :
                TimeZoneInfo.FindSystemTimeZoneById("UTC");
        }

        public void SetDeviceToUTC()
        {
            Device = TimeZoneInfo.FindSystemTimeZoneById("UTC");
        }

        public DateTime ConvertRemoteToDeviceTime(DateTime RemoteTimeStamp)
        {
            try
            {
                return TimeZoneInfo.ConvertTime(new DateTime(RemoteTimeStamp.Ticks, DateTimeKind.Unspecified), Remote, Device);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }
        public DateTime ConvertRemoteToConventionalTime(DateTime RemoteTimeStamp)
        {
            return new DateTime(RemoteTimeStamp.Ticks, DateTimeKind.Unspecified) - OFG;
        }
        public DateTime ConvertConventionalToRemoteTime(DateTime ConventionalTimeStamp)
        {
            return new DateTime(ConventionalTimeStamp.Ticks, DateTimeKind.Unspecified) + OFG;
        }
        public DateTime ConvertConventionalToDeviceTime(DateTime ConventionalTimeStamp)
        {
            try
            {
                return TimeZoneInfo.ConvertTime(new DateTime(ConventionalTimeStamp.Ticks + OFG.Ticks, DateTimeKind.Unspecified), Remote, Device);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        public bool IsDstBeginDay(DateTime remoteDy)
        {
            return Remote.GetDaylightTransitionStartForYear(remoteDy.Year)?.Date == remoteDy.Date;
        }

        public bool IsRemoteDst(DateTime timeRemote)
        {
            return Remote.IsDaylightSavingTime(new DateTime(timeRemote.Ticks, DateTimeKind.Unspecified));
        }

        public bool IsDeviceDst(DateTime timeDevice)
        {
            return Device.IsDaylightSavingTime(new DateTime(timeDevice.Ticks, DateTimeKind.Unspecified));
        }

        /// <summary>
        /// Determina se il giorno convenzionale indicato comincia in regime di DST
        /// </summary>
        /// <param name="timestamp">Data da verificare</param>
        /// <returns>True se in regime di DST</returns>
        public bool DstRemoteDay(DateTime convdate)
        {
            return Remote.IsDaylightSavingTime(new DateTime(convdate.Date.Ticks, DateTimeKind.Unspecified));
        }

        /// <summary>
        /// Determina se il giorno convenzionale indicato comincia in regime di DST
        /// </summary>
        /// <param name="timestamp">Data da verificare</param>
        /// <returns>True se in regime di DST</returns>
        public bool DstConventionalDay(DateTime convdate)
        {
            DateTime remoteTime = ConvertConventionalToRemoteTime(convdate.Date);
            return Remote.IsDaylightSavingTime(remoteTime);
        }

        public DateTime ConventionalNow => ConvertRemoteToConventionalTime(ConvertUTCToRemoteTime(DateTime.UtcNow));

        public DateTime RemoteNow => ConvertUTCToRemoteTime(DateTime.UtcNow);

        /// <summary>
        /// Conversione dell'ora del SAC in orario del dispositivo. Tiene conto dell'eventuale DST in vigore sul dispositivo
        /// </summary>
        /// <param name="dtTimeStampSAC">Orario del SAC</param>
        /// <returns>Orario del dispositivo</returns>
        public DateTime ConvertLocalToDeviceTime(DateTime dtTimeStampSAC)
        {
            try
            {
                return TimeZoneInfo.ConvertTime(dtTimeStampSAC, Device);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Conversione dell'ora del SAC in orario del dispositivo. Tiene conto dell'eventuale DST in vigore sul dispositivo
        /// </summary>
        /// <param name="dtTimeStampSAC">Orario del SAC</param>
        /// <returns>Orario del dispositivo</returns>
        public DateTime ConvertLocalToRemoteTime(DateTime dtTimeStampSAC)
        {
            try
            {
                return TimeZoneInfo.ConvertTime(dtTimeStampSAC, Remote);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Determinazione orario UTC del dispositivo
        /// </summary>
        /// <param name="timestamp">Orario riportato dal dispositivo</param>
        /// <returns>tesso orario in formato UTC</returns>
        public DateTime ConvertDeviceToUTC(DateTime timestamp)
        {
            try
            {
                return TimeZoneInfo.ConvertTimeToUtc(new DateTime(timestamp.Ticks, DateTimeKind.Unspecified), Device);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Determinazione orario UTC del remoto
        /// </summary>
        /// <param name="timestamp">Orario in formato remoto</param>
        /// <returns>Stesso orario in formato UTC</returns>
        public DateTime ConvertRemoteToUTC(DateTime timestamp)
        {
            try
            {
                return TimeZoneInfo.ConvertTimeToUtc(new DateTime(timestamp.Ticks, DateTimeKind.Unspecified), Remote);
            }
            catch (Exception ex)
            {
                //Gabriele 30/03/2015: gestione "brutale" dell'errore nella conversione ad UTC di un orario che non esiste. 
                //Errore provocato dal cambio a ora legale, con ricezione di un evento con data compresa fra le 2 e le 3 AM del giorno 29/03/2015
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Determinazione orario UTC del dispositivo
        /// </summary>
        /// <param name="timestamp">Orario riportato dal dispositivo</param>
        /// <returns>tesso orario in formato UTC</returns>
        public DateTime ConvertUTCToRemoteTime(DateTime timestamp)
        {
            try
            {
                return TimeZoneInfo.ConvertTimeFromUtc(new DateTime(timestamp.Ticks, DateTimeKind.Utc), Remote);
            }
            catch (Exception ex)
            {
                //Per gestire il quasi impossbile caso in cui Remote sia null
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        public DateTime ConvertUTCToDeviceTime(DateTime timestamp)
        {
            try
            {
                return TimeZoneInfo.ConvertTimeFromUtc(new DateTime(timestamp.Ticks, DateTimeKind.Utc), Device);
            }
            catch (Exception ex)
            {
                //Per gestire il quasi impossbile caso in cui Device sia null
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Determinazione orario Locale a partire dal formato UTC
        /// </summary>
        /// <param name="timestamp">Orario UTC</param>
        /// <returns>stesso orario in formato locale</returns>
        public DateTime ConvertUTCToLocalTime(DateTime timestamp)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(new DateTime(timestamp.Ticks, DateTimeKind.Utc), TimeZoneInfo.Local);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        public static DateTime? ConvertUTCToLocalTime(DateTime? timestamp)
        {
            return timestamp.HasValue ? TimeZoneInfo.ConvertTimeFromUtc(new DateTime(timestamp.Value.Ticks, DateTimeKind.Utc), TimeZoneInfo.Local) : null;
        }

        /// <summary>
        /// Conversione ora del dispositivo in orario Remoto (aggiustamento dell'eventuale diversa gestione dell'ora legale)
        /// </summary>
        /// <param name="timestamp">Orario riportato dal dispositivo</param>
        /// <returns>Stesso orario in formato Remoto</returns>
        public DateTime ConvertDeviceToRemoteTime(DateTime timestamp_D)
        {
            try
            {
                return TimeZoneInfo.ConvertTime(new DateTime(timestamp_D.Ticks, DateTimeKind.Unspecified), Device, Remote);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Conversione ora del dispositivo in orario convenzionale Remoto
        /// </summary>
        /// <param name="timestamp">Orario riportato dal dispositivo</param>
        /// <returns>Stesso orario in formato Convenzionale Remoto</returns>
        public DateTime ConvertDeviceToConventionalTime(DateTime timestamp_D)
        {
            return ConvertRemoteToConventionalTime(ConvertDeviceToRemoteTime(timestamp_D));
        }

        /// <summary>
        /// Restituisce l'intervallo da aggiungere all'attuale orario remote per ottenere l'attuale orario device
        /// </summary>
        /// <returns>Restituisce l'intervallo da aggiungere all'orario remote per ottenere l'orario device</returns>
        public TimeSpan GetRemoteToDeviceOffset()
        {
            DateTime AdessoUtc = DateTime.UtcNow;
            return Device.GetUtcOffset(AdessoUtc) - Remote.GetUtcOffset(AdessoUtc);
        }
    }
}