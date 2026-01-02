using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Linq;
using System.Text;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpm1_FiorentiniSsm169_DataManager : Dlms_UNITSpm1_DataManager
    {
        readonly DeviceFirmwareVersion CurrentVersion;

        public Dlms_UNITSpm1_FiorentiniSsm169_DataManager(TimeSpan OFG, TimeZoneHelper.Zone Zona, DeviceFirmwareVersion Version)
            : base(OFG, Zona)
        {
            CurrentVersion = Version;
        }

        #region Estrazioni ------------------------------------------------------------------------

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            byte[] VersionArray = (oResult as byte[]).Take(2).ToArray();
            return Store_VF_asDecimalSequence(sr, VersionArray, objId);
        }

        //CF13 - FW Transfer Status Inversione del significato dei bit per adeguarsi alle FAQ e rovesciamento dell'ordine della bitstring
        protected class SAMGAS_TransferStatus_CF13 : CompactFrames.Legacy_TransferStatus_CF13
        {
            public override bool Extract(byte[] CompactFrame)
            {
                if (!base.Extract(CompactFrame))
                    return false;
                TransferredBlocksFlag = TransferredBlocksFlag.Reverse().ToArray();
                return true;
            }
        }

        protected override CompactFrames.TransferStatus_CF13 GetCF13(byte[] cfBytes)
        {
            if (cfBytes[7] == 0x40) //Sarebbe stato formalmente più corretto verificare la VF ma le versioni errate mettono 9 in questo byte
                return base.GetCF13(cfBytes);

            return new SAMGAS_TransferStatus_CF13();
        }

        //CF15 - Lunghezza fissa del campo Current Association - User Name delle versioni 4.00 e 4.01
        protected class SAMGAS_MetrologicalLogbook_CF15 : CompactFrames.MetrologicalLogbook_CF15
        {
            protected override string ExtractCurrentassociationUserName()
            {
                return Encoding.ASCII.GetString(Extract_OCTETSTRING(4));
            }
        }

        protected override CompactFrames.MetrologicalLogbook_CF15 GetCF15()
        {

            return CurrentVersion.IsConformTo(4) ?
                new SAMGAS_MetrologicalLogbook_CF15() :        //Solo la versione 4 ha la CF15 formattata con il campo Current Application Association di 4 byte
                new CompactFrames.MetrologicalLogbook_CF15();  //Le nuove versioni (e le vecchie) seguono la norma
        }

        #endregion

        #region Eventi ----------------------------------------------------------------------------

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            //Ormai, con la dismissione del NMRT, non serve più controllare se è un nbiot perchè sicuramente è un RF
            if (CurrentVersion.IsAtLeast(9, 2))
                return GetEventDescription_12(id, logSrc);
            
            return base.GetEventDescription(id, logSrc);
        }

        #endregion Eventi -------------------------------------------------------------------------
    }
}
