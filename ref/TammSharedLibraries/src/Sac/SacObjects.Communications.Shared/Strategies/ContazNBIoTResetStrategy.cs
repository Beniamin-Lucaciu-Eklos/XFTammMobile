using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.CtzInfo;

namespace SACObjects.Communications.Strategies
{
    public class ContazNbiotResetStrategy : ContazNbiotStrategy
    {
        public ContazNbiotResetStrategy(ContazNBIoTProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandsContainer)
            : base(protocol, anagrafica, commandsContainer)
        {
            allowedPacketsForReset();
            executeStrategyStep = ExecuteStepForReset;
        }

        private void allowedPacketsForReset()
        {
            allowedPackets = new Dictionary<UDPStrategyPhase, CtzPacketType[]>
            {
                { UDPStrategyPhase.BeforeConnection, new CtzPacketType[] { CtzPacketType.Connection } },
                { UDPStrategyPhase.Connected, new CtzPacketType[] { CtzPacketType.Null, } },
                { UDPStrategyPhase.ClockSetting, new CtzPacketType[] { CtzPacketType.Null, CtzPacketType.Write } },
                { UDPStrategyPhase.EndSession, new CtzPacketType[] { CtzPacketType.Null, } }
            };
        }

        private SharedInfo.PacketsContainer ExecuteStepForReset(byte[] receivedPacket, CtzPacketType receivedPacketType, IStrategyResult sr)
        {
            switch (phase)
            {
                case UDPStrategyPhase.BeforeConnection:
                    return ExecuteConnection(receivedPacket, sr);

                case UDPStrategyPhase.Connected:
                    phase = UDPStrategyPhase.ClockSetting;
                    return ExecuteStep(null, sr);

                case UDPStrategyPhase.ClockSetting:
                    return ExecuteSetClock(receivedPacketType, sr);

                case UDPStrategyPhase.EndSession:
                    return ExecuteEndSession(sr);
            }
            return null;
        }

        private SharedInfo.PacketsContainer ExecuteSetClock(CtzPacketType receivedPacketType, IStrategyResult sr)
        {
            phase = UDPStrategyPhase.ClockSetting;

            byte[] buffer = new byte[0];

            if (receivedPacketType == CtzPacketType.Null)
            {
                DateTime deviceNow = ctzDataManager.BaseTime.ConvertLocalToDeviceTime(DateTime.Now);
                bool isDeviceTimeDst = ctzDataManager.BaseTime.IsDeviceDst(deviceNow);
                buffer = ((ContazNBIoTProtocol)baseProtocol).buildSetClockPacket(deviceNow, isDeviceTimeDst);
            }
            else if (receivedPacketType == CtzPacketType.Write)
            {
                phase = UDPStrategyPhase.EndSession;
                return ExecuteStep(null, sr);
            }
            return new SharedInfo.PacketsContainer(buffer);
        }

        public override SharedInfo.PacketsContainer ExecuteStep(byte[] receivedPacket, IStrategyResult sr)
        {
            CtzPacketType receivedPacketType = CtzObjectInfo.getPacketType(receivedPacket);

            if (!CheckPacket(receivedPacketType, phase))
            {
                //Termino la sessione
                phase = exitPhase;
                return ExecuteStep(null, sr);
            }

            if (phase == UDPStrategyPhase.BeforeConnection)
            {
                //Popolo il CNCID con l'IDTLT della stessa strategyResult per fare in modo che il campo CNCID venga 
                //popolato nella tabella LET. Questo servirà poi all'MDM per stabilire il legame tra meter ed hub.
                //Per prudenza popolo il CNCID solo dopo che il meter ha inviato la risposta alla richiesta di connessione.
                sr.CNCID = sr.IDTLT;
            }

            if (executeStrategyStep != null)
                return executeStrategyStep(receivedPacket, receivedPacketType, sr);

            return null;
        }


        public override void PostProcess(IStrategyResult sr)
        {
            //Questo metodo deve contenere le azioni da fare in post process
            //ossia dopo l'esecuzione della strategia. 
            //Le uniche strategie in cui il metodo è popolato sono la ContazNBIoTStrategy
            //e la ContazNBIoTDataDownloadStrategy.
            //Attualmente è usato solo per il calcolo del tempo rimanente di vita della batteria
            //Per hub e Meter integrati.  
        }

    }
}

