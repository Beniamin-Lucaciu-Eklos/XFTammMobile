using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspm1MetersitDataManagerTnv : DlmsUniTspm1DataManagerTnv
    {

        public DlmsUniTspm1MetersitDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone Zona)
            : base(OFG, Zona) { }


        /// <summary>
        /// Nel Metersit l'indice FirstNotTransferredBlock è in base 1 e non zero come tutti gli altri costruttori
        /// ma magicamente quando manca il primo scrivono zero!!
        /// </summary>
        public class MetersitTransferStatusCF13 : CompactFrames.LegacyTransferStatusCF13
        {
            public override bool Extract(byte[] CompactFrame)
            {
                if (!base.Extract(CompactFrame))
                    return false;
                if (FirstNotTransferredBlock.HasValue && FirstNotTransferredBlock > 0)
                    FirstNotTransferredBlock--;
                return true;
            }
        }

        protected override CompactFrames.TransferStatusCF13 GetCF13(byte[] cfBytes)
        {
            return new MetersitTransferStatusCF13();
        }


        // Lo stato del disconnect control non è rilevante, viene chiesto solo per dar tempo alla valvola di chiudersi senza problemi nel caso si sia chiesta anche una CF20 per fine periodo di fatturazione
        protected override bool Load_DisconnectControl(IStrategyResult sr, DlmsReceivedData dlmsReceivedData)
        {
            object Risposta = dlmsReceivedData.dlmsValueAndType.value;

            if (Risposta == null)
            {
                LoggerManager.Debug("ID {0} - Error reading DisconnectControl", sr.IDTLT);
                return false;
            }
            else
            {
                if ((Risposta is byte) ||       //"Enum" per Control_State
                    (Risposta is bool))         //"Bool" per Output_State
                {
                    //Non m'interessa lo stato della valvola, usato solo per perdere tempo e dar modo alla valvola di completar il movimento
                    return true;
                }
                else if (Risposta is byte[])
                {
                    return StorePushedData(sr, Risposta as byte[]);
                }
                else
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} - Error reading DisconnectControl");
                    return false;
                }
            }
        }


        #region ValidityCheck 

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

        #endregion ValidityCheck 

        #region Estrazioni ------------------------------------------------------------------------
        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        }

        #endregion Estrazioni ------------------------------------------------------------------------
    }
}