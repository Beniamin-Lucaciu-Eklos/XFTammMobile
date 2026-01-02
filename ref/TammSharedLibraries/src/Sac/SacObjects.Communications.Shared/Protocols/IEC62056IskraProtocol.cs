using PersistentStore;
using SACObjects.Communications.Devices;
using SharedDataStore;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class IEC62056IskraProtocol : IEC62056Protocol
    {
        public IEC62056IskraProtocol(IBaseDevice device) : base(device)
        {

        }

        public IEC62056IskraProtocol(IBaseDevice device, StrategyMode SM, string idtlt) : base(device, SM, idtlt)
        {

        }

        public IEC62056IskraProtocol(IBaseDevice device, string idtlt) : base(device, idtlt)
        {
        }

        protected override string TryAgain(int delay)
        {
            //In caso di access server sicuramente non c'è il Consereth perchè sono chiamati in GSM
            if (anagrafica.OUTPOLICY == OutboundPolicyMode.ASPrimary)
                return base.TryAgain(delay);


            //Nell'ISKRA GPRS il secondo tentativo non viene fatto senza matricola ma si prova a vedere se implementa il protocollo Consereth
            if (cmod == StrategyMode.GPRS_Outbound)
            {
                // potrei non aver ricevuto risposta perchè viene usato un modem GPRS ISKRA con protocollo proprietario Consereth, provo a cambiare.
                LoggerManager.Info("ID {0} - Switch to Cosereth protocol ", _device.sHeaderLog);
                Consereth = true;
                ParityCheck = ParityCheckType.pcNone;
                return FastSwitchCommandMode(delay);
            }
            else //Caso GSM_Primary
                return base.TryAgain(delay);
        }

    }
}
