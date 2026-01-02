using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SmsElsterRxStrategy : CtrV8SmsBaseRxStrategy
    {
        public CtrV8SmsElsterRxStrategy(CtrV8SmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8ElsterDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            return Execute(communicationMode, new CtrFunctions[] { CtrFunctions.IDENTIF, CtrFunctions.VOLUNTARY_V8, CtrFunctions.ANSWER }, CtrFunctions.IDENTIF);
        }

        protected override void SendDisplayString(byte byChannel, byte[] passw, string message)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrSmsExecuteData reqData = new CtrSmsExecuteData();
                reqData.byPASSW = passw;
                reqData.byPSES = 0;
                reqData.wIdObj = UintHelper.SwapUshort((ushort)CtrObj.VisualizzaStampaMessaggio);

                CtrObj ctrObj = CtrObj.VisualizzaStampaMessaggio;
                string valueToSend = "0;255;10110100;10123123;" + message;
                byte[] value = mDataManager.FormatValue(ctrObj, valueToSend);
                if (value == null)
                {
                    throw new ArgumentException($"Unsupported value type for object 0x{(ushort)ctrObj:X4}");
                }

                reqData.SetFData(value);
                CtrPacket pckE = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData);
                ctrBaseProtocol.PackSend(pckE, false);
            }
            else
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }
    }
}
