using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SocketPfModusSgRxStrategy : CtrV8SocketPfModSlimSgRxStrategy
    {
        public CtrV8SocketPfModusSgRxStrategy(CtrV8SocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands) : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8PfModusDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode/*, forSmartGrid*/);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

            waitForEndSessionAnswer = false; //qui e' necessario perche' nella classe CTRBaseStrategy e' a true

            ctrV8CommandManager = new CtrV8ModusSgCommandManager(protocol, anagrafica, commands, (CtrV8DataManager)BaseDataMan, IgnoreCondition);

            //Del CTRCommandManager
            ctrV8CommandManager.ExecuteGetValue = ExecuteGetValue;

            //Del CTRV8CommandManager
            ctrV8CommandManager.customPreprocessCommands = CustomPreprocessCommands;
            ctrV8CommandManager.ChooseSeal = ChooseSeal;
            ctrV8CommandManager.SendFirmware = SendFirmware;
            ctrV8CommandManager.sendFirmwareDownloadReset = SendFirmwareDownloadReset;
            ctrV8CommandManager.SendWriteExecutePacket = SendWriteExecutePacket;
        }

        protected override bool IgnoreCondition(StrategyCommand command)
        {
            //Se è un comando di valvola non deve essere processato, quindi devo
            //rimuoverlo e restituisco true
            if (command.Key == "11.2.0")
                return true;

            return false;
        }

        //Aggiungo la lettura dei registri riguardanti gli ingressi digitali
        protected override void CustomIdsCorrection(CTRObjectLists objectListsToQuery)
        {
            if ((objectListsToQuery != null) && (meterInfo != null) && (!string.IsNullOrEmpty(meterInfo.CIA)))
            {
                objectListsToQuery.AddCtrObjToRegisterListNoTmCheck(CtrObj.Stat_DI);
                objectListsToQuery.AddCtrObjToRegisterListNoTmCheck(CtrObj.SA_DI);
            }
        }
    }

    public class CtrV8ModusSgCommandManager : CtrV8CommandManager
    {
        public CtrV8ModusSgCommandManager(CtrBaseProtocol ctrProtocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands, CtrDataManager ctrDataManager, Func<StrategyCommand, bool> IgnoreCondition) : base(ctrProtocol, anagrafica, commands, ctrDataManager, IgnoreCondition)
        {
            commandConverter = new MdmCommandsToCtrObjectsConverterForModus();
        }

        //Attenzione!!!
        //Qui devo restituire sempre false! Perchè la rilevazione della presenza del comando valvola serve per 
        //prenotare la lettura delle periodiche alla chiamata successiva per verificare il nuovo stato della valvola.
        //In questo caso però lo stato della valvola non viene controlato tramite la lettura delle periodiche ma
        //tramite la lettura degli ingressi digitali che vengono letti, per questa strategia, a tutte le chiamate.
        protected override bool IsValveCommandPresent(TicketStrategyCommandsCouple commandsGroup)
        {
            //return commandsGroup.Commands.Any(sc => sc.Key == "80.0.3");
            return false;
        }

        //Devo modificare il comando DOUT_WRITE prima di eseguirlo. 
        //Nella traduzione dei comandi da MDMCommand a scrittura su oggetto CTR fino ad ora non c'erano ambiguità perchè
        //un comando veniva eseguito scrivendo nello stesso oggetto su tutti gli apparati CTR perchè l'oggetto era definito
        //dalla specifica. Il comando DOUT_WRITE invece sfocia nella scrittura di oggetti custom, pertanto ogni strategia
        //può scrivere su un oggetto diverso. Anzi, anche all'interno di ogni singola strategia si può scrivere su oggetti
        //diversi secondo il modello o la versione firmware.
        //Posso fare questa modifica in due modi:
        //1) Facendo un override del metodo CTRCommandManager.cmdDecode, dopo la decodifica standard modifico nuovamente
        //   il comando mettendo i giusti oggetti custom da scrivere.
        //2) Facendo un override del metodo CTRV8_Socket_Base_Rx_Strategy.customPreprocessCommands in cui, anche in questoù
        //   caso, modifico nuovamente il comando mettendo i giusti oggetti custom da scrivere.
        //Scelgo la prima opzione perchè mi pare più lineare. L'override del metodo
        //CTRV8_Socket_Base_Rx_Strategy.customPreprocessCommands è usato nella strategia CTRV8_Socket_PF_Rx_Strategy, ma in
        //in quel caso le operazioni da compiere prima di eseguire il comando sono più complicate e comportano la lettura di
        //un oggetto dal meter, in quel caso dovevamo obbligatoriamente agire all'interno della strategia. Nel nostro caso
        //invece possiamo agire all'interno del CommandManager
    }

    public class MdmCommandsToCtrObjectsConverterForModus : MdmCommandsToCtrObjectsConverter
    {
        public MdmCommandsToCtrObjectsConverterForModus()
        {
            MyAdmittedCtrCommands = new MdmCommand[] { MdmCommand.AUTOCONNECT_MODUS };
        }

        protected override CtrCommandObjectInfo CmdDecode(StrategyCommand sc)
        {
            CtrCommandObjectInfo retval = base.CmdDecode(sc);
            if (retval == null)
                retval = CmdDecodeForModus(sc);

            return retval;
        }

        private CtrCommandObjectInfo CmdDecodeForModus(StrategyCommand sc)
        {
            if (!Enum.TryParse(sc.Key, out MdmCommand mdmCmd))
            {
                LoggerManager.Warn($"Invalid CTR command for MODUS {sc.Key}");
                return null;
            }

            switch (mdmCmd)
            {
                case MdmCommand.AUTOCONNECT_MODUS:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.InboundDataCommunicationParameters);

                default:
                    LoggerManager.Warn($"Invalid CTR command for MODUS {sc.Key}");
                    return null;
            }
        }


        //Personalizzo l'ingresso digitale su cui scrivere, ma non l'argomento da scrivere.
        //Attualmente sono gestiti "0" "1" "ON" e "OFF".
        //Se poi sarà necessario personalizzare anche gli argomenti si deve fare l'override
        //del metodo MDMCommandsToCTRObjectsConverter.CheckStatusArgument()
        public override CtrCommandObjectInfo GetCtrCommandObjectInfoForDoWrite(byte doutNumber)
        {
            if ((doutNumber != 3) && (doutNumber != 4))
            {
                LoggerManager.Warn($"Invalid value {doutNumber}: for Digital Out number");
                return null;
            }

            CtrObj doutObj = CtrObj.Custom8003Object;
            if (doutNumber == 4)
                doutObj = CtrObj.Custom8004Object;

            return new CtrCommandObjectInfo(CommandName.SetValue, doutObj);
        }
    }
}
