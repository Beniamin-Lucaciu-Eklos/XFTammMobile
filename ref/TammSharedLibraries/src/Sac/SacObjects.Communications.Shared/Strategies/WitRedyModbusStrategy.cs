using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.WitReadyDataManager;


namespace SACObjects.Communications.Strategies
{
    public class WitRedyModbusStrategy : BaseStrategy
    {
        public WitRedyModbusStrategy(WitRedyProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            DeviceAddress = WitRedyProtocol.GetAddressFromIdtlt(anagrafica.IDTLT);
            BaseDataMan = new WitReadyDataManager(TimeZoneHelper.OFG_STANDARD_H2O);
        }

        WitReadyDataManager WitDataManager { get { return (WitReadyDataManager)BaseDataMan; } }

        private readonly byte DeviceAddress;

        WitRedyProtocol WIT_REDYProtocol { get { return ((WitRedyProtocol)baseProtocol); } }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.WaterMeter);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            try
            {
                sr.CommunicationResult = executeResult;
                sr.Bookmark = BookMarks.Identification;

                List<WitRedyData> listWit = ReadAllData();
                if (listWit.Count > 0)
                {
                    WitDataManager.ExtractAndProcessData(listWit, sr);
                    sr.Bookmark = BookMarks.Readings;
                    InsertTmOrRemoveMeasures(sr);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception: {ex.Message}", ex);
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            sr.CommunicationResult = executeResult;
            return sr;
        }

        private List<WitRedyData> ReadAllData()
        {
            List<WitRedyData> listWit = new List<WitRedyData>();
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                try
                {
                    listWit.Add(RetriveWitObject(DeviceAddress, 0x21, 24, ReadObject.Tot_Parziale_GG_P));
                    listWit.Add(RetriveWitObject(DeviceAddress, 0x41, 2, ReadObject.Tot_Cum));
                    listWit.Add(RetriveWitObject(DeviceAddress, 0x43, 2, ReadObject.Tot_Mese_P));
                    listWit.Add(RetriveWitObject(DeviceAddress, 0x45, 2, ReadObject.Tot_GG_P));
                    listWit.Add(RetriveWitObject(DeviceAddress, 0x48, 1, ReadObject.PORTATA));
                    listWit.Add(RetriveWitObject(DeviceAddress, 0x4C, 1, ReadObject.DIAGNOSTICA));
                }
                catch (Exception)
                {
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding;
                    return new List<WitRedyData>();
                }
            }
            else
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Read skipped for error: {executeResult}");
            }
            return listWit;
        }

        private WitRedyData RetriveWitObject(byte remoteAddress, ushort addr, ushort numbOfRegs, ReadObject objectToRead)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking object {objectToRead} from address {addr} for {numbOfRegs} Register");
            return new WitRedyData() { DATA = WIT_REDYProtocol.ReadObject(remoteAddress, addr, numbOfRegs), ReadObject = objectToRead };
        }

        #region TraceMeasure

        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Tot_Vm_g:
                    return 0;
                case OutType.Qm_1h:
                    return 1;
                default:
                    return -1;
            }
        }

        /// <summary>
        /// Inserisce le misure nelle tracemeasure, se già presenti le rimuove dalla StrategyResult
        /// </summary>
        /// <param name="sr"></param>
        protected override void InsertTmOrRemoveMeasures(IStrategyResult sr)
        {
            MeasureGroup MisureAggregate = new MeasureGroup(OutType.Tot_Vm_g, new List<OutType>() {
                OutType.Tot_Vm_g,
                OutType.Tot_Vme_g,
                OutType.Tot_Vm_pf,
            });

            InsertTmOrRemoveMeasures(sr, MisureAggregate);
            if (sr.Trace?.Count > 0)
                InsertTmOrRemoveTrace(sr, OutType.Qm_1h);
        }

        #endregion

        public override void End()
        {
            this.baseProtocol.EndSession(false);
        }

        public override void Terminate()
        {
        }
    }

}










