using SharedDataStore;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspp4MetersitNbIoTDataManagerTnv : DlmsUniTsPxxDataManagerTnv
    {
        public DlmsUniTspp4MetersitNbIoTDataManagerTnv()
            : base()
        {
            //Nothing custom for now
        }

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            if (oResult is byte[] bResult)
                return Store_VF_asAsciiString(sr, bResult.Take(4).ToArray(), objId);
            LoggerManager.Warn($"ID {sr.Id} - Invalid type for {objId} VF: it's not a byte[]!");
            return false;
        }

        protected override ValidityCheck CheckMeasureWithDiagnostic(byte[] status)
        {
            //Lettura invalidata se presenti i seguenti BIT
            //B00: Sincronizzazione orologio fallita        0x01
            //B03: Algoritmo di misura in errore            0x08
            //B04: Errore generico apparato                 0x10
            //B05: Errore portata: rilevato overflow        0x20    RIMOSSO 16/3/2021 a seguito di chiarimenti da parte di Vergani sul concetto di overflow
            byte Mask = (byte)(0x19 & ValidationMask.Mask);     //Bit 4,3,1  -> 0x19 
            if ((status[0] & Mask) != 0)
                return ValidityCheck.Invalid;
            return ValidityCheck.Ok;
        }

        //Ovverride necessario perchè Metersit mette una versione estesa a DoubleLongunsigned nel secondo elemento
        //della Structure, al contrario di quanto indiato dal blue book 12-2
        protected override bool StoreLteSignalLevelExtra(IStrategyResult sr, object oResult)
        {
            try
            {
                if (sr.InternalInfo.NetMonitoring == null)
                    sr.InternalInfo.NetMonitoring = new NetworkMonitoring();

                DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;
                if (oVector.Length != 5)
                    return false;

                sr.InternalInfo.NetMonitoring.T3402 = (ushort)oVector[0].value;
                sr.InternalInfo.NetMonitoring.T3412 = (ushort?)(uint)oVector[1].value;  //Qui c'è un DoubleLongUnsigned

                sr.InternalInfo.NetMonitoring.RSRQ = ConvertRSRQ_dbm((byte)oVector[2].value);

                sr.InternalInfo.NetMonitoring.RSRP = ConvertRSRP_dbm((byte)oVector[3].value);

                sr.InternalInfo.NetMonitoring.QRxlevMin = (sbyte)oVector[4].value;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got lte_quality_of_service: T3402 {sr.InternalInfo.NetMonitoring.T3402}; T3412 {sr.InternalInfo.NetMonitoring.T3412};" +
                   $" RSRQ {sr.InternalInfo.NetMonitoring.RSRQ} dBm; RSRP {sr.InternalInfo.NetMonitoring.RSRP} dBm; qRxlevMin {sr.InternalInfo.NetMonitoring.QRxlevMin}");

                return true;
            }
            catch (Exception Ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error storing LteSignalLevelExtra: {Ex.Message}");
                return false;
            }
        }

    }
}
