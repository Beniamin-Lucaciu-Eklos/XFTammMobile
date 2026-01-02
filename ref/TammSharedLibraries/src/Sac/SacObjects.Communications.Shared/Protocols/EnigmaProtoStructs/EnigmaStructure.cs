using SharedDataStore;
using System;
using System.IO;
using Tsm.Comm;

namespace SACObjects.Communications.Protocols
{
    public abstract class EnigmaStructure : IReadable, IWriteable
    {
        public readonly EnigmaStructID structureID;
        private EnigmaDeviceType devType;
        public EnigmaDeviceType deviceType
        {
            get { return devType; }
            set
            {
                if (structureID == EnigmaStructID.Anagraphic)
                    devType = value;
                else
                    throw new Exception("Cannot change device type)");
            }
        }

        public EnigmaStructure(EnigmaStructID enigmaStructId, EnigmaDeviceType devType)
        {
            structureID = enigmaStructId;
            this.devType = devType;
        }

        public abstract void SetValue(EnigmaObject dkObject, byte channel, object value);

        public abstract void ReadFrom(Stream src);

        public abstract void WriteTo(Stream dst);

        public static EnigmaStructure CreateEnigmaStructure(EnigmaStructID enigmaStructId, EnigmaDeviceType deviceType)
        {
            EnigmaStructure newCreature = null;
            newCreature = CreateEnigmaStructureCommon(enigmaStructId, deviceType);
            if (newCreature == null)
            {
                switch (deviceType)
                {
                    case EnigmaDeviceType.DK:
                        newCreature = CreateEnigmaStructureDK(enigmaStructId);
                        break;

                    case EnigmaDeviceType.NXT:
                        newCreature = CreateEnigmaStructureNXT(enigmaStructId);
                        break;
                }
            }
            return newCreature;
        }


        private static EnigmaStructure CreateEnigmaStructureCommon(EnigmaStructID enigmaStructId, EnigmaDeviceType deviceType)
        {
            EnigmaStructure newCreature = null;
            if (enigmaStructId >= EnigmaStructID.MissionsLogEStatGroup1 && enigmaStructId <= EnigmaStructID.MissionsLogEStatGroup3)
            {
                newCreature = new MissionsLogEStatConfStructure(enigmaStructId, deviceType);
            }
            else if (enigmaStructId >= EnigmaStructID.MissionsLogEContGroup1 && enigmaStructId <= EnigmaStructID.MissionsLogEContGroup3)
            {
                newCreature = new MissionsLogEContConfStructure(enigmaStructId, deviceType);
            }
            else
            {
                //Vedere se qui si trova un metodo più intelligente dello switch.
                switch (enigmaStructId)
                {
                    case EnigmaStructID.Anagraphic:
                        //Type type = typeof(AnagraficaDispositivoStructure);
                        //newCreature = (EnigmaStructure)Activator.CreateInstance(type, System.Reflection.BindingFlags.NonPublic);
                        newCreature = new AnagraficaDispositivoStructure(deviceType);
                        break;

                    case EnigmaStructID.Diagnostic:
                        newCreature = new DiagnosticsStructure(deviceType);
                        break;

                    case EnigmaStructID.DailyReport:
                        newCreature = new DailyLogStructure(deviceType);
                        break;

                    case EnigmaStructID.TimeZone:
                        newCreature = new TimeZoneStructure(deviceType);
                        break;
                    case EnigmaStructID.ConfigGPRS:
                        newCreature = new GprsCommunicationStructure(deviceType);
                        break;

                    case EnigmaStructID.ConfigTelNumDataSms:
                        newCreature = new DataAndSmsPhoneNumbersStructure(deviceType);
                        break;

                    case EnigmaStructID.MissionOffParameters:
                        newCreature = new ConfigMissionOffStruct(deviceType);
                        break;

                    case EnigmaStructID.ActionSincroClock:
                        newCreature = new ActionSincroClockStruct(deviceType);
                        break;

                    case EnigmaStructID.SyncroStruct:
                        newCreature = new SyncroStructure(deviceType);
                        break;

                    case EnigmaStructID.ActionSendSyncro:
                        newCreature = new ActionSendSyncroStruct(deviceType);
                        break;

                    case EnigmaStructID.ActionChangeStatus:
                        newCreature = new ActionChangeStatus(deviceType);
                        break;
                }
            }
            return newCreature;
        }

        private static EnigmaStructure CreateEnigmaStructureDK(EnigmaStructID enigmaStructId)
        {
            EnigmaStructure newCreature = null;
            if (enigmaStructId >= EnigmaStructID.ConfigChannel1 && enigmaStructId <= EnigmaStructID.ConfigChannel12)
            {
                newCreature = new ChannelsConfigurationStructureDk(enigmaStructId, EnigmaDeviceType.DK);
            }
            if (enigmaStructId >= EnigmaStructID.ReadingsLogStatChannel1 && enigmaStructId <= EnigmaStructID.ReadingsLogStatChannel12)
            {
                throw new Exception($"Invalid structure id {enigmaStructId} for device type {EnigmaDeviceType.DK}");
            }
            if (enigmaStructId >= EnigmaStructID.ReadingsLogContChannel1 && enigmaStructId <= EnigmaStructID.ReadingsLogContChannel12)
            {
                throw new Exception($"Invalid structure id {enigmaStructId} for device type {EnigmaDeviceType.DK}");
            }
            else
            {
                //Vedere se qui si trova un metodo più intelligente dello switch.
                switch (enigmaStructId)
                {
                    case EnigmaStructID.Status:
                        newCreature = new DeviceStatusStructureDk(EnigmaDeviceType.DK);
                        break;
                    case EnigmaStructID.DailyReport01:
                        newCreature = new DailyLogStructureDk(EnigmaStructID.DailyReport01, EnigmaDeviceType.DK);
                        break;
                    case EnigmaStructID.DailyReport02:
                        newCreature = new DailyLogStructureDk(EnigmaStructID.DailyReport02, EnigmaDeviceType.DK);
                        break;
                    case EnigmaStructID.DailyReport03:
                        newCreature = new DailyLogStructureDk(EnigmaStructID.DailyReport03, EnigmaDeviceType.DK);
                        break;
                    case EnigmaStructID.ConfigModemStart:
                        newCreature = new ModemConfigurationStructureDk(EnigmaDeviceType.DK);
                        break;
                    case EnigmaStructID.ReadExtendedLogs:
                        newCreature = new ReadExtendedLogsDk(EnigmaDeviceType.DK);
                        break;
                    case EnigmaStructID.ConfigReadingChannels:
                        newCreature = new AllChannelsConfigurationStructureDk(EnigmaDeviceType.DK);
                        break;
                    case EnigmaStructID.FirmwareUploadStatus:
                        newCreature = new FirmwareUploadStatusStructDk(EnigmaDeviceType.DK);
                        break;
                    case EnigmaStructID.FirmwareUploadStart:
                        newCreature = new FirmwareUploadStartStructDk(EnigmaDeviceType.DK);
                        break;
                    case EnigmaStructID.FirmwareUploadPage:
                        newCreature = new FirmwareUploadPageStructDk(EnigmaDeviceType.DK);
                        break;
                    case EnigmaStructID.FirmwareNewForceApplication:
                        newCreature = new FirmwareNewForceApplicationStructDk(EnigmaDeviceType.DK);
                        break;
                    case EnigmaStructID.FirmwareUploadReset:
                        newCreature = new FirmwareUploadResetStructDk(EnigmaDeviceType.DK);
                        break;
                }
            }
            return newCreature;
        }
        private static EnigmaStructure CreateEnigmaStructureNXT(EnigmaStructID enigmaStructId)
        {
            EnigmaStructure newCreature = null;
            if (enigmaStructId >= EnigmaStructID.ConfigChannel1 && enigmaStructId <= EnigmaStructID.ConfigChannel12)
            {
                newCreature = new ChannelsConfigurationStructureNxt(enigmaStructId, EnigmaDeviceType.NXT);
            }
            if (enigmaStructId >= EnigmaStructID.ReadingsLogStatChannel1 && enigmaStructId <= EnigmaStructID.ReadingsLogStatChannel12)
            {
                newCreature = new ReadStatLogsStructNxt(enigmaStructId, EnigmaDeviceType.NXT);
            }
            if (enigmaStructId >= EnigmaStructID.ReadingsLogContChannel1 && enigmaStructId <= EnigmaStructID.ReadingsLogContChannel12)
            {
                newCreature = new ReadContLogsStructNxt(enigmaStructId, EnigmaDeviceType.NXT);
            }
            if (enigmaStructId >= EnigmaStructID.LogStatChannel1Summary && enigmaStructId <= EnigmaStructID.LogStatChannel12Summary)
            {
                newCreature = new StatLogsSummaryStructNxt(enigmaStructId, EnigmaDeviceType.NXT);
            }
            if (enigmaStructId >= EnigmaStructID.LogContChannel1Summary && enigmaStructId <= EnigmaStructID.LogContChannel12Summary)
            {
                newCreature = new ContLogsSummaryStructNxt(enigmaStructId, EnigmaDeviceType.NXT);
            }

            else
            {
                //Vedere se qui si trova un metodo più intelligente dello switch.
                switch (enigmaStructId)
                {
                    case EnigmaStructID.Status:
                        newCreature = new DeviceStatusStructureNxt(EnigmaDeviceType.NXT);
                        break;
                    case EnigmaStructID.DailyReport01:
                        newCreature = new DailyLogStructureNxt(EnigmaStructID.DailyReport01, EnigmaDeviceType.NXT);
                        break;
                    case EnigmaStructID.DailyReport02:
                        newCreature = new DailyLogStructureNxt(EnigmaStructID.DailyReport02, EnigmaDeviceType.NXT);
                        break;
                    case EnigmaStructID.DailyReport03:
                        newCreature = new DailyLogStructureNxt(EnigmaStructID.DailyReport03, EnigmaDeviceType.NXT);
                        break;
                    case EnigmaStructID.ConfigModemStart:
                        newCreature = new ModemConfigurationStructureNxt(EnigmaDeviceType.NXT);
                        break;
                    case EnigmaStructID.ConfigReadingChannels:
                        newCreature = new AllChannelsConfigurationStructureNxt(EnigmaDeviceType.NXT);
                        break;
                }
            }
            return newCreature;
        }


        /// <summary>
        /// Estrazione dei dati così come sono stati ricevuti dal device.
        /// Eventuali aggiustamenti dovranno essere fatti in seguito, possibilmente in fase di post processing (conversioni di orario, unità di misura, etc)
        /// </summary>
        /// <param name="sr"></param>
        /// <returns></returns>
        public abstract bool ExtractData(IStrategyResult sr);

    }
}
