using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SmsCplTxStrategy : CtrV8SmsBaseTxStrategy
    {
        public CtrV8SmsCplTxStrategy(CtrV8SmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8DataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
        }

        protected override List<byte[]> BuildBackupQueriesForTableTraceC(CtrObj[] traceCBIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyRegistryEnhanced srAnagrafica, DateTime when)
        {
            List<byte[]> queryDumps = new List<byte[]>();
            for (int index = 0; index < traceCBIDs.Length; index++)
            {
                CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)traceCBIDs[index]);
                
                if (objProps == null)
                {
                    LoggerManager.Warn($"ID {srAnagrafica.IDTLT}: Proprietà non definite per l'oggetto 0x{(ushort)traceCBIDs[index]:X2}");
                    continue;
                }

                if (IsMeasurePresent(traceCBIDs[index], when))
                    continue;

                CtrTraceCData reqData = new CtrTraceCData();
                reqData.byPASSW = passw;
                reqData.wIdObj = UintHelper.SwapUshort((ushort)traceCBIDs[index]);
                reqData.byPeriod = byPeriod;
                //ATTENZIONE: workaround per aggirare un bug del firmware di CPL
                //reqData.byDataRifA = (byte)(when.AddDays(1).Year - 2000);
                //reqData.byDataRifM = (byte)when.AddDays(1).Month;
                //reqData.byDataRifG = (byte)when.AddDays(1).Day;  

                //CTRV8Q_TraceCPacket pckTC = new CTRV8Q_TraceCPacket(0, 0, byChannel, reqData.structToByteArray());
                CtrPacket pckTC = ctrBaseProtocol.CreateCtrPacket(0, 0, byChannel, reqData);
                queryDumps.Add(((CtrV8SmsProtocol)ctrBaseProtocol).PackMessage(pckTC, false));
            }
            return queryDumps;
        }
    }
}
