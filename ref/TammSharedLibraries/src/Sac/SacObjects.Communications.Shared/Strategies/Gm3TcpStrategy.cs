using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Threading;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.SharedInfo;

namespace SACObjects.Communications.Strategies
{
    public class Gm3TcpStrategy : Gm3Strategy
    {
        private Gm3TcpProtocol gm3TcpProtocol
        {
            get { return (Gm3TcpProtocol)baseProtocol; }
        }

        public Gm3TcpStrategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandsContainer) : base(protocol, anagrafica, commandsContainer)
        {
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = CreateStrategyResult();
            sr.IDTLT = anagrafica.IDTLT;
            ReadyToStart();

            //Processo il primo pacchetto che è stato ricevuto dal protocollo e sul quale è stata fatta la identificazione
            //In alternativa, potrebbero essere anche N pacchetti
            PacketsContainer pc = ExecuteStep(gm3TcpProtocol.IdentificationPackets(), sr);
            SendPackets(pc);

            byte[] ReceivedPacket;
            int nRx;
            int timeout = 600000;
            while (phase != UDPStrategyPhase.Finished)
            {
                try
                {
                    nRx = gm3TcpProtocol.ReceivePacket(out ReceivedPacket, timeout);
                    if (nRx <= 0)
                    {
                        LoggerManager.Error($"ID {IDTLT} - Received {nRx} bytes: communication will stop in phase {phase} to prevent loop");
                        phase = UDPStrategyPhase.Finished;
                    }
                    pc = ExecuteStep(ReceivedPacket, sr);
                    SendPackets(pc);
                }
                catch (Exception e)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Communication interrupted in phase {phase} for Exception {e}");
                    return sr;
                }
            }
            return sr;
        }

        public override void OffLineExecute(IStrategyResult sr)
        {
            //Nella macchina a stati viene eseguita la PostProcess alla fine della strategia. 
            //Nel flusso del TCP invece, viene chiamata la OfflineExecute. Per non duplicare codice, si chiama la base
            base.PostProcess(sr);
        }

        public override PacketsContainer ExecuteStep(byte[] receivedPacket, IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Current phase: {phase}");
            return base.ExecuteStep(receivedPacket, sr);
        }

        protected override PacketsContainer ExecuteAsyncSteps(List<byte[]> gm3Frames, IStrategyResult sr)
        {
            PacketsContainer retval = base.ExecuteAsyncSteps(gm3Frames, sr);

            if (/*((phase == UDPStrategyPhase.ReceivingRegisteredNextData) || (phase == UDPStrategyPhase.ReceivingCurrentEvents)) &&*/
                (currHeaderInfo is HttpHeaderInfo) &&
                ((((HttpHeaderInfo)currHeaderInfo).HttpRequestType) != "POST"))
            {
                phase = UDPStrategyPhase.IdentificationReceived;
                return ExecuteStep(null, sr);
            }
            //else if (currHeaderInfo.HeaderType == Gm3HeaderType.NoHeader && phase==UDPStrategyPhase.WaitForHeaderOnly)
            //{
            //    //phase = UDPStrategyPhase.WaitForHeaderOnly;
            //    return ExecuteStep(null, sr);
            //}

            return retval;
        }


        private void SendPackets(PacketsContainer pc)
        {
            if ((pc == null) || (pc.Count == 0))
                return;


            for (int i = 0; i < pc.Count; i++)
            {
                byte[] buffer = pc.GetBuffer(i);
                if (buffer?.Length > 0)
                {
                    if (pc is DelaiedPacketsContainer)
                    {
                        int delay = ((DelaiedPacketsContainer)pc).GetDelay(i);
                        Thread.Sleep(delay);
                    }
                    gm3TcpProtocol.Send(buffer);
                }
            }

        }
    }
}
