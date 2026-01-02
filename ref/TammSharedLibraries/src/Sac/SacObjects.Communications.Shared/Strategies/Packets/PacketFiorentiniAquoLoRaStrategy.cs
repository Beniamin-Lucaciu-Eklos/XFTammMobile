using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.Strategies.BaseStrategy;

namespace SACObjects.Communications.Strategies.Packets
{

    public class PacketFiorentiniAquoLoRaStrategy : AbstractPacketBaseStrategy
    {
        public PacketFiorentiniAquoLoRaStrategy(StrategyRegistryEnhanced anagrafica, BaseProtocol Protocol = null)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter, Protocol)
        {
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketFiorentiniAquoLoRaDataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, true, TimeSpan.FromHours(_anagrafica.OFGC));
        }

        protected override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Tot_Vm_g:
                    return 0;
                case OutType.Qm_1h:
                    return 2;
                default:
                    return -1;
            }
        }

        protected override IEnumerable<OutType>[] GetReadingsFamilies()
        {
            OutType[] Family_1 = new OutType[] {
                OutType.Tot_Vm_g,
                OutType.Tot_Vmr_g,
                OutType.T_max_g,
                OutType.T_min_g
            };
            return new OutType[][] { Family_1 };
        }


        protected override bool BuildPacketsFor_DisconnectControl(PreProtected_DisconnectControl mcr)
        {   //mcr.Operation    CC   AR   LL
            //mcr.Parameters 100,20  (100 = decalitri, 20 = giorni)

            byte[] DownlinkValveControl;

            switch (mcr.Operation)
            {
                case "CC":
                    DownlinkValveControl = CreateValveCommand(0x71);
                    break;
                case "AR":
                    DownlinkValveControl = CreateValveCommand(0x50);
                    break;
                case "LL":
                    if (string.IsNullOrEmpty(mcr.Parameters))
                    {
                        LoggerManager.Error($"ID - {_anagrafica.IDTLT}: Parameters can't be null or empty for this command");
                        return false;
                    }
                    string[] Param = mcr.Parameters.Split(',');
                    if (Param.Length != 2)
                    {
                        LoggerManager.Error($"ID - {_anagrafica.IDTLT}: Wrong number of parameters: aspected 2, received {Param.Length}");
                        return false;
                    }
                    DownlinkValveControl = CreateLimitationCommand(Param[0], Param[1]);
                    break;
                default:
                    LoggerManager.Error($"ID - {_anagrafica.IDTLT}: Wrong parameter: aspected [LL, CC, AR],  received {mcr.Operation}");
                    return false;
            }



            if (DownlinkValveControl != null)
            {
                return (_protocol as LoraProtocol).CreatePacket(DownlinkValveControl, 1);
            }
            else
                return false;
        }

        /// <summary>
        /// Creazione del comando di movimentazione valvola
        /// </summary>
        /// <param name="Cmd"></param>
        /// <returns></returns>
        private byte[] CreateValveCommand(byte Cmd)
        {

            byte[] InstallerPSW = GetInstallerPassword();
            if (InstallerPSW.Length != 4)
                return null;

            //Lettura da App.config dei tempi da includere nel comando e, se necessario, set del bit MASK_VALV_TIMES: 0x08
            List<byte> Timing = ReadTiming(ref Cmd);

            List<byte> Command = new List<byte>()
            {
                0x03,
                InstallerPSW[3],
                InstallerPSW[2],
                InstallerPSW[1],
                InstallerPSW[0],
                Cmd
            };

            if (Timing != null)
                Command.AddRange(Timing);

            return Command.ToArray();

        }

        /// <summary>
        /// Legge da file di configurazione i timing per la movimentazione della valvola e setta il flag 
        /// </summary>
        /// <param name="Com"></param>
        /// <returns></returns>
        private List<byte> ReadTiming(ref byte Com)
        {
            //TMBL [SHARING ConfigurationManager]
            string Timing = SacApplication.Current.Options.FiorentiniAquosValveTiming;
            if (!string.IsNullOrEmpty(Timing))
            {
                string[] Time = Timing.Split(',');
                if (Time.Length != 4)
                {
                    LoggerManager.Error($"ID - {_anagrafica.IDTLT}: Wrong config settings for FiorentiniAquos_ValveTiming: {Timing}");
                    return null;
                }
                List<byte> Times = new List<byte>();
                foreach (string T in Time)
                {
                    if (byte.TryParse(T, out byte B))
                        Times.Add(B);
                    else
                    {
                        LoggerManager.Error($"ID - {_anagrafica.IDTLT}: Wrong config settings for FiorentiniAquos_ValveTiming: {T} is not a byte");
                        return null;
                    }

                }
                //Occorre impostare il bit MASK_VALV_TIMES: 0x08
                Com = (byte)(Com | 0x08);
                return Times;
            }
            return null;
        }

        /// <summary>
        /// Creazione del comando di limitazione
        /// </summary>
        /// <param name="DL"></param>
        /// <param name="DR"></param>
        /// <returns></returns>
        private byte[] CreateLimitationCommand(string DL, string DR)
        {
            byte[] InstallerPSW = GetInstallerPassword();
            if (InstallerPSW.Length != 4)
                return null;
            //DL contiene litri, nel comando occorre spedire i decalitri quindi va diviso per 10
            if (!uint.TryParse(DL, out uint dl))
            {
                LoggerManager.Error($"ID - {_anagrafica.IDTLT}: decaliters per day {DL} is not a valid number");
                return null;
            }
            if (dl > 2550)
            {
                LoggerManager.Error($"ID - {_anagrafica.IDTLT}: decaliters per day {DL} is too large, max 2550");
                return null;
            }
            byte decal = (byte)(dl / 10);
            if (!byte.TryParse(DR, out byte dr))
            {
                LoggerManager.Error($"ID - {_anagrafica.IDTLT}: days remaining {DR} is not a valid byte");
                return null;
            }

            byte[] Result = new byte[]
            {
                0x0D,
                InstallerPSW[3],
                InstallerPSW[2],
                InstallerPSW[1],
                InstallerPSW[0],
                decal,
                dr,

            };
            return Result;
        }


        private byte[] GetInstallerPassword()
        {
            string password = Encoding.ASCII.GetString(StringByteHelper.StringToByteArray(_anagrafica.Profile.PSW1));
            return StringByteHelper.StringToByteArray(password);
        }
    }
}
