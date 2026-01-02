using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SACObjects.Communications;
using System.Xml;
using SharedDataStore;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_UNITSpm1_FiorentiniSsm_Strategy : Dlms_UNITSpm1_Strategy
    {
        public const int NBIOT_FIRMWARE_BLOCK_SIZE = 198;

        public Dlms_UNITSpm1_FiorentiniSsm_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica)
            : base(protocol, anagrafica)
        {
            DeviceFirmwareVersion = new SamgasFirmwareVersion(anagrafica.VF);

            BaseDataMan = new Dlms_UNITSpm1_FiorentiniSsm169_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ, DeviceFirmwareVersion);
            Option_MaintenanceWindow.OffsetInSeconds = DeviceFirmwareVersion.IsAtLeast(2, 23); //Per default mi aspetto la versione VECCHIA
        }

        protected override bool DeviceEnabledForShiftClockAdjust(double deltaSeconds)
        {
            if ((anagrafica.COST == Costruttore.FIORENTINI_RSE_169 || anagrafica.COST == Costruttore.FIORENTINI_SSM_169) && deltaSeconds < 0)
                return DeviceFirmwareVersion.IsAtLeast(2, 15); //Per default considero la versione buggata così da non rischiare danni. VF indicata da mail di Claudio Biotti di mercoledì 25/05/2016 16:24
            return true;
        }

        //Forse alcuni test sono CUSTOM del FIORENTINI
        //L'event counter riportato dalla CF17 è il numero di eventi scattati 0-based (è sempre maggiore di 1 dell'Id dell'ultimo Evento)
        protected override PreProtected_Get_CF15 SetupEventRequest(uint LastPresentEventInQueue, uint LastKnownEvent, int tolerance)
        {
            return base.SetupEventRequest(LastPresentEventInQueue - 1, LastKnownEvent, tolerance);
        }

        #region Costruzione custom di pacchetti preprotetti

        protected override Dlms_UNITSpxx_DataManager.DlmsScript Setup_DLMS_script(string obisCode, UInt16 Selector)
        {
            return DeviceFirmwareVersion.IsAtLeast(3)  //Le nuove versioni sono maggiormente aderenti alla norma e gli NBIoT vanno sempre bene
                ? new Dlms_UNITSpxx_DataManager.DlmsScript(obisCode, Selector)
                : new Dlms_UNITSpxx_DataManager.UNITS_Custom_DLMS_script(obisCode, Selector);
        }

        protected override DateTime CustomizedActivationDate(DateTime activation_date)
        {
            return (DeviceFirmwareVersion.IsAtLeast(3))
                ? (BaseDataMan as Dlms_UNITSpm1_FiorentiniSsm169_DataManager).BaseTime.ConvertRemoteToUTC(activation_date)
                : activation_date;
        }

        protected override bool BuildPacketsFor_CF15(PreProtected_Get_CF15 mcr)
        {
            if (mcr.FromSelectiveAccess.HasValue && mcr.ToSelectiveAccess.HasValue)
            {
                XmlDocument unused;
                AskRangedSelectiveAccess(
                    DlmsObjectId.CompactFrame15,
                    DlmsObjectId.MetrologicalEventCounter,
                    DlmsAttributeId.Attr2,
                    mcr.FromSelectiveAccess,
                    mcr.ToSelectiveAccess,
                    out unused);
            }
            else
            {
                object unused;
                AskValue(DlmsObjectId.CompactFrame15, DlmsAttributeId.Attr2, out unused);
            }
            return true;
        }

        //Dovrebbe (!?!) essere usato solo dall'NB-IoT
        protected override bool BuildPacketsFor_DownloadFirmware(PreProtected_DownloadFirmware mcr)
        {
            //Inizializzazione
            SendValue(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr5, true);
            FirmwareHelper.Info fwi;
            if (!FirmwareHelper.Info_Cache.TryGet(mcr.FileName, out fwi))
            {
                LoggerManager.Warn("ID {0} - firwamre info missing from cache", anagrafica.IDTLT);
                return false;
            }
            image_transfer_initiate(anagrafica.IDTLT, fwi.signature, (uint)fwi.dat.Length, mcr.ActivationDate);
            //Blocchi
            uint image_block_size = GetImageBlockSize();
            for (uint i = 0, cnt = 0; i < fwi.dat.Length; i += image_block_size, cnt++)
            {
                image_block_transfer(cnt, fwi.dat.Skip((int)i).Take((int)image_block_size).ToArray());
            }
            return true;
        }

        /// <summary>
        /// Dimensione del pacchetto durante la fase di trasmissione confermata
        /// </summary>
        /// <returns></returns>
        protected override uint GetImageBlockSize()
        {
            //Vedi anche SetPreProtected_EnableUnicastFWImageTransfer per la dimensione in fase non confermata
            int size = (anagrafica.MCI == InboundCommunicationMode.NBIoT) ? NBIOT_FIRMWARE_BLOCK_SIZE : FIRMWARE_BLOCK_SIZE;
            LoggerManager.Warn("ID {0} - Used default image block size of {1} bytes", anagrafica.IDTLT, size);
            return (uint)size;
        }

        #endregion
    }
}
