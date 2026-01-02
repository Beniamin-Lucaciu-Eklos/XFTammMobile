using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SACObjects.Communications.Devices;
using System.IO;
using PersistentStore;
using static SACObjects.Communications.DataManagers.CtzInfo;

namespace SACObjects.Communications.Protocols
{
    public class ContazNBIoTRev02Protocol : ContazNBIoTRev01Protocol
    {
        public ContazNBIoTRev02Protocol(IBaseDevice device) 
            : base(device)
        {
        }


        #region override dei metodi per costruzione pacchetti 

        public byte[] buildCallingTimePacket(IEnumerable<byte[]> mStructs, byte[] psw, byte? manualTries, byte[] connectionDelaies)
        {
            byte[] payload = buildCallingTimePacketPayload(mStructs, psw, manualTries, connectionDelaies);
            byte[] retVal = buildBynaryPacket(CtzObjects.Programmation, payload, CtzPacketType.Write);
            return retVal;
        }

        protected byte[] buildCallingTimePacketPayload(IEnumerable<byte[]> mStructBytes, byte[] psw, byte? manualTries, byte[] connectionDelaies)
        {
            byte[] tmp = base.buildCallingTimePacketPayload(mStructBytes, psw, manualTries);

            //In coda devo aggiungere l'array con i 9 ritardi
            byte[] retval = new byte[tmp.Length + 18];
            Array.Copy(tmp, retval, tmp.Length);
            Array.Copy(connectionDelaies, 0, retval, tmp.Length, connectionDelaies.Length);
            return retval;
        }

        #endregion override dei metodi per costruzione pacchetti 

        #region metodi per la costruzione di pacchetti presenti solo nella Rev2

        public byte[] buildSwapProgPacket(SwapStruct swapStruct)
        {
            MemoryStream ms = new MemoryStream();

            ms.WriteByte(swapStruct.active);
            ms.Write(swapStruct.startMStruct, 0, swapStruct.startMStruct.Length);
            ms.Write(swapStruct.endMStruct, 0, swapStruct.endMStruct.Length);

            byte[] payload = ms.ToArray();

            byte[] retVal = buildBynaryPacket(CtzObjects.Swap, payload, CtzPacketType.Write);
            return retVal;
        }


        public byte[] buildModemFotaWindowProgPacket(ModemFotaWindow modemFotaWindow)
        {
            MemoryStream ms = new MemoryStream();

            ms.WriteByte(modemFotaWindow.active);
            ms.Write(modemFotaWindow.ipAddr, 0, modemFotaWindow.ipAddr.Length);
            ms.Write(modemFotaWindow.port, 0, modemFotaWindow.port.Length);
            ms.Write(modemFotaWindow.startMStruct, 0, modemFotaWindow.startMStruct.Length);
            ms.Write(modemFotaWindow.intervalLength, 0, modemFotaWindow.intervalLength.Length);

            byte[] payload = ms.ToArray();

            byte[] retVal = buildBynaryPacket(CtzObjects.ModemFotaWindow, payload, CtzPacketType.Write);
            return retVal;
        }

        #endregion metodi per la costruzione di pacchetti presenti solo nella Rev2

        public class SwapStruct
        {
            public SwapStruct()
            {
                startMStruct = new byte[5];
                endMStruct = new byte[5];
            }
            public byte active { get; set; }
            public byte[] startMStruct { get; set; }
            public byte[] endMStruct { get; set; }
        }

        public class ModemFotaWindow
        {
            public ModemFotaWindow()
            {
                active = 0;
                ipAddr = new byte[16];
                port = new byte[2];
                startMStruct = new byte[5];
                intervalLength = new byte[2];
            }

            public byte active { get; set; }
            public byte[] ipAddr { get; set; }
            public byte[] port { get; set; }
            public byte[] startMStruct { get; set; }
            public byte[] intervalLength { get; set; }
        }
    }
}
