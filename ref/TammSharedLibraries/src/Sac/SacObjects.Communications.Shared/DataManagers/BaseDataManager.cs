using SACObjects.Abstractions;
using SharedDataStore;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.DataManagers
{
    public interface IBaseDataManager
    {
        bool EstraiDati(object dataPack, IStrategyResult sr);
        void ProcessDati(IStrategyResult sr, DeviceParameters Dtm);
    }

    public abstract class BaseDataManager : IBaseDataManager
    {
        public BaseDataManager()
        {

        }

        public BaseDataManager(DeviceEventsInfoMapper eventsInfoMapper)
        {
            LoggerManager.Info($"BaseDataManager constructor called with Info mapper of type ({eventsInfoMapper?.GetType().Name})");
            EventsInfoMapper = eventsInfoMapper;
        }

        /// <summary>
        /// Metodo di estrazione ed interpretazione dei dati da una lettura e conseguente inserimento nel posto corretto nella IStrategyResult
        /// </summary>
        /// <param name="dataPack">Dati ricevuti corredati di quanto occorre per la loro interpretazione</param>
        /// <param name="sr">Strategy result che conterrà i risultati</param>
        /// <returns>True se l'interpretazione è avvenuta</returns>
        public abstract bool EstraiDati(object dataPack, IStrategyResult sr);
        /// <summary>
        /// Metodo di post processing da richiamare dopo avere interrotto la comunicazione per eseguire tutte quelle operazioni che non avevano necssità
        /// di essere completate mentre il dispositivo remoto era collegato
        /// </summary>
        /// <param name="sr">IStrategyResult che contiene dati di partenza e finali dell'elaborazione</param>
        public abstract void ProcessDati(IStrategyResult sr, DeviceParameters Dtm);

        //Il meccanismo di DataRetention potrebbe essere implementato in vari modi, anche senza l'uso del MeasureStorage
        //quindi non è opportuno limitarlo al MeasureStorageDataManager
        protected DataRetention DataStore;

        /// <summary>
        /// Mapper degli eventi del dispositivo, contiene le informazioni per la normalizzazione degli eventi
        /// </summary>
        public DeviceEventsInfoMapper EventsInfoMapper { get; set; }

        /// <summary>
        /// Retrieves normalized event information based on the provided raw event code and log source.
        /// </summary>
        /// <remarks>This method maps the specified log source to an internal queue representation and
        /// uses it to locate the corresponding event information for the given raw code.</remarks>
        /// <param name="rawCode">The raw event code to be mapped to normalized event information.</param>
        /// <param name="queue">The log source from which the event originates. Defaults to <see cref="LogSource.metrological"/>.</param>
        /// <returns>A <see cref="DeviceEventInfoV1"/> object containing the normalized event information. Returns <see
        /// langword="null"/> if no matching event information is found.</returns>
        protected DeviceEventInfoV1 GetEventInfoNormalized(int rawCode, LogSource queue = LogSource.metrological)
        {
            MdmDeviceEventQueue MdmQueue = EventMapHelper.MapQueueEnums(queue);
            return EventsInfoMapper?.FindInfo(rawCode, MdmQueue);
        }

        /// <summary>
        /// Populates the properties of a <see cref="MeterEvent"/> instance based on the provided <see
        /// cref="DeviceEventInfoV1"/> data.
        /// </summary>
        /// <remarks>This method assigns values to the <see cref="MeterEvent.GlobalID"/>, <see
        /// cref="MeterEvent.Descrizione"/>, and <see cref="MeterEvent.InizioFine"/> properties based on the
        /// corresponding fields in the <see cref="DeviceEventInfoV1"/> instance. If <paramref name="info"/> contains a
        /// null value for <see cref="DeviceEventInfoV1.Timing"/>, the <see cref="MeterEvent.InizioFine"/> property is
        /// set to <see cref="EventStartEnd.NonDefinito"/>.</remarks>
        /// <param name="me">The <see cref="MeterEvent"/> instance to be characterized. This parameter must not be null.</param>
        /// <param name="info">The <see cref="DeviceEventInfoV1"/> containing event data used to populate the <see cref="MeterEvent"/>
        /// properties. This parameter must not be null.</param>
        protected static void CharacterizeEvent(MeterEvent me, DeviceEventInfoV1 info)
        {
            me.GlobalID = (int?)info.Value;
            me.Descrizione = info.RawDescription;
            me.InizioFine = info.Timing.HasValue ? EventMapHelper.MapTimingEnums(info.Timing.Value) : EventStartEnd.NonDefinito;
        }

        protected ConfigParametersGroup GetSrConfigParameters(IStrategyResult sr)
        {
            ConfigParametersGroup cpg = null;
            if (sr.CurrentDeviceConfiguration is GasMeterConfiguration gmc)
            {
                if (gmc.ConfigParameters == null)
                    gmc.ConfigParameters = new ConfigParametersGroup();
                cpg = gmc.ConfigParameters;
            }
            else
                LoggerManager.Error($"ID {sr.Id} - Invalid data storage for MeterConfiguration: ConfigParametersGroup");

            return cpg;
        }


        protected VolumeConversionGroup GetSrVolumeConversion(IStrategyResult sr)
        {
            VolumeConversionGroup vcg = null;

            if (sr.CurrentDeviceConfiguration is GasMeterConfiguration gmc)
            {
                if (gmc.VolumeConversion == null)
                    gmc.VolumeConversion = new VolumeConversionGroup();
                vcg = gmc.VolumeConversion;
            }
            else
                LoggerManager.Error($"ID {sr.Id} - Invalid data storage for MeterConfiguration: VolumeConversionGroup");

            return vcg;
        }
    }
}
