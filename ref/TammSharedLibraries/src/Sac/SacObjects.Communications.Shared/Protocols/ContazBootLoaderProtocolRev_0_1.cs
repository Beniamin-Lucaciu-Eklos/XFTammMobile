using SACObjects.Communications.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.Protocols
{
    public class ContazBootLoaderProtocolRev_0_1
    {
        #region pacchetti per firmware upgrade

        //Questo è un po' farragginoso ma permette ai bootloader protocol di intervenire sul payload da inviare
        public byte[] buildFirmwareUpgradeStartPacketPayload(byte[] frmwPassword)   //Attualmente questo metodo potrebbe essere eliminato (non è nemmeno virtual)
        {                                                                           //Con versioni future del protocollo potrebbe diventare necessario renderlo virtuale, quindi per adesso lo lasciamo
            return frmwPassword;
        }

        public virtual byte[] buildFirmwareUpgradeEndPacketPayload(byte[] checkSum)
        {
            byte[] retVal = new byte[] { 0x00, 0x00 };
            return retVal;
        }

        public byte[] buildFirmwarePagePacketPayload(ushort pageNumber, byte[] segment)
        {
            byte[] pageNumberByteArray = BitConverter.GetBytes(pageNumber);
            byte[] payload = new byte[pageNumberByteArray.Length + segment.Length];
            Array.Copy(pageNumberByteArray, 0, payload, 0, pageNumberByteArray.Length);
            Array.Copy(segment, 0, payload, 2, segment.Length);
            return payload;
        }

        #endregion pacchetti per firmware upgrade
    }
}
