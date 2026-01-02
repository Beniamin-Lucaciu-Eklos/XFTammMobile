using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies
{
    public class NMS_UNITSpp3_Telereading_Strategy : NMS_UNITSpp3_Strategy
    {
        public NMS_UNITSpp3_Telereading_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands) : base(protocol, anagrafica, commands)
        {
            _Protocol.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(30);
            SINGLE_ENROLLMENT_REQUEST_SIZE = 20;    //Da concordare con Telereading il valore più adatto
            //Max PDU size ridotta a 2048 come da accordi con Telereading per i problemi con GIGAS (call conference e mail del 6/12/19)
            PresetContext.NegotiatedMaxPduSize = 2048;
            base.BaseDataMan = new NMS_Dlms_Telereading_Datamanager(TimeZoneHelper.OFG_STANDARD_GAS, (TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DST != DSTValue.Disabled);
        }

        protected override int MAX_Command_Buffer_Size
        {
            get
            {
                //return _Protocol.ContextInfo.NegotiatedMaxPduSize / 20;  //Ancora non basta come segnalato su Task #3854 di KB (28/03/2017 17:03)
                return 1360; //Spazio sufficiente per 17 comandi da 80 byte
            }        
        }

        #region Aggiornamento firmwre

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            //Come da mail di Fiorenzo Costa di martedì 26/07/2016 13:31
            //Il formato accettato per l'inizializzazione dell'Image Transfer è:
            //09 23 04 10 KKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKK 04 08 HHHHHHHHHHHHHHHH 04 05 DDDDDDDDDD
            return BuildImageIdentifierStd2(KDL, Hash, ActivationDate);
        }

        protected override uint GetImageBlockSize()
        {
            //return AskImageBlockSize();
            return 600;     //Dimensione blocco sul primo file inviato da Fiorenzo Costa
        }
        #endregion 
    }
}
