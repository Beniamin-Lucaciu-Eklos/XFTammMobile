using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketSiconiaEf4LoraStrategy : MBusUni13757Strategy
    {
        public PacketSiconiaEf4LoraStrategy(StrategyRegistryEnhanced anagrafica, BaseProtocol protocol = null)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter, protocol)
        {
            _securityHelper = new MBusSecurityHelper(anagrafica);
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketSiconiaEf4LoraDataManager(_anagrafica.IDTLT, (TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeZoneHelper.OFG_STANDARD_GAS);
        }

        protected override int GetByteToSkip(byte firstByteMsg)
        {
            return 0;     //Non c'è da tagliare nulla
        }

        #region Costruzione comandi preprotetti

        //Non provato
        //protected override bool BuildPacketsFor_DataRequest_BatteryResidual()
        //{
        //    //mcr.Operation    Ask Status Frame 
        //    byte[] DownlinkValveControl = new byte[] { 0x80 };
        //    return CreateDownlinkPacket(DownlinkValveControl);
        //}

        protected override bool BuildPacketsFor_DisconnectControl(PreProtected_DisconnectControl mcr)
        {   //mcr.Operation  CC AR  
            //mcr.Parameters (00 = Disconnect, 02 Ready for reconnection)

            List<byte> CommandBody = new List<byte>() { 0x78, 0x01, 0xFD, 0x1F };
            switch (mcr.Operation)
            {
                case "CC": //7801FD1F00
                    CommandBody.Add(0x00);
                    break;
                case "AR":
                    CommandBody.Add(0x02);
                    break;
                default:
                    LoggerManager.Error($"ID - {_anagrafica.IDTLT}: Wrong parameter: only [CC, AR] allowed, received {mcr.Operation}");
                    return false;
            }
            return CreateDownlinkPacket(CommandBody.ToArray());
        }

        protected override bool BuildPacketsFor_ResetDiagnostic(PreProtected_ResetDiagnostic mcr)  // Check

        {   //mcr.Operation    Clear Error Flags 
            //mcr.Parameters(Value of Bit to clean XX XX XX XX)
            byte[] DownlinkValveControl = new byte[] { 0x78, 0x04, 0xFD, 0x97, 0x06, 0x00, 0x00, 0x00, 0x00 };
            return CreateDownlinkPacket(DownlinkValveControl);
        }

        //Non utilizzabile perchè non è uno shift ma un set e non sappiamo quando il comando sarà ricevuto dal misuratore
        //protected override bool BuildPacketsFor_ShiftTime(PreProtected_ShiftTime mcr)
        //{
        //    //mcr.Operation    Clear Error Flags 
        //    //mcr.Parameters(Absolute Date Time Value XX XX XX XX XX XX)
        //    byte[] ComandBody = new byte[] { 0x78, 0x6C, 0x00 };
        //    long times = ((DateTimeOffset)DateTime.Now).ToUnixTimeSeconds();
        //    byte[] timeStamp = BitConverter.GetBytes(times);  // GetByteArray(times);
        //    byte[] DownlinkValveControl = ComandBody.Concat(timeStamp).ToArray();
        //    return CreateDownlinkPacket(DownlinkValveControl);
        //}

        //Usato per prove di integrazione
        //protected override bool BuildPacketsFor_BeaconTime(PreProtected_PeriodicData mcr)  // Usato nei test per settare la frequenza del Beacon Frame
        //{
        //    //mcr.Parameters(Value of Bit to clean XX XX XX XX)
        //    byte[] DownlinkValveControl = new byte[] { 0x78, 0x02, 0xFD, 0x24, 0x01, 0x00, 0x1E }; // Ogni 30min
        //    return CreateDownlinkPacket(DownlinkValveControl);
        //}

        //public override bool BuildPacketsFor_StrategySelection(PreProtected_ShiftTime mcr)
        //{
        //    //The “Profile strategy selection” command allows to change the Data-Frame sending strategy.
        //    //4 profile strategies are available:
        //    //1. 00h = every 6 hours, the current volume + 11 hourly readings(difference).
        //    //2. 01h = every 12 hours, the current volume + 11 hourly readings(difference).
        //    //3. 02h = every hour, the current volume + 11 2 - hourly readings(difference).
        //    //4. 03h = every day, the current volume + 2 daily readings(difference).
        //    string Cmd = mcr.ParametersString;
        //    byte[] DownlinkValveControl = StringByteHelper.StringToByteArray($"20786C00{Cmd}");
        //    if (DownlinkValveControl != null)
        //    {
        //        return (_protocol as LoraProtocol).CreatePacket(DownlinkValveControl, 1);
        //    }
        //    else
        //        return false;
        //}

        private bool CreateDownlinkPacket(byte[] DownlinkValveControl)
        {
            return (DownlinkValveControl != null) && (_protocol as LoraProtocol).CreatePacket(DownlinkValveControl, 32);
        }

        #endregion

    }
}
