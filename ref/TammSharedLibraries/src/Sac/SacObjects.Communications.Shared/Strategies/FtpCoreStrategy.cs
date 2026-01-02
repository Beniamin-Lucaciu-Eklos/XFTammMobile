using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public abstract class FtpCoreStrategy : BaseStrategy
    {
        public FtpCoreStrategy(FtpCoreProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, null)
        {
            BaseDataMan = new FtpCoreDataManager(anagrafica.TMZ);
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.BaseDevice);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;

            //sr.CommunicationStartTime = DateTime.Now;  <--- In questo modo misuro solo il tempo di parsing del file, non dovrei tenere conto anche del tempo per reuperare il file??
            ParseCsvFile(sr);
            //sr.CommunicationEndTime = DateTime.Now;
            return sr;
        }

        private void ParseCsvFile(IStrategyResult sr)
        {
            try
            {
                string fileName = baseProtocol.LocalAddress;
                string[] allLines = ((FtpCoreProtocol)baseProtocol).RecvAllData();
                if (allLines?.Length > 0)
                    BaseDataMan.EstraiDati(allLines, sr);
                else
                    LoggerManager.Debug($"ID {sr.IDTLT} - There're no readings in this file");
                sr.CommunicationResult = MeterCommunicationResult.OK_OK;
            }
            catch (Exception ex)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Parse Csv file exception: {ex.Message}");
                sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
            }
        }

        public override void Terminate()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Strategy end");
        }

        public override void End()
        {
            baseProtocol.EndSession(false);
        }
    }
}
