using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspm1FiorentiniSsmStrategyTnv : DlmsUniTspm1StrategyTnv
    {
        public const int NBIOT_FIRMWARE_BLOCK_SIZE = 198;

        public DlmsUniTspm1FiorentiniSsmStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica)
            : base(protocol, anagrafica)
        {
            DeviceFirmwareVersion = new SamgasFirmwareVersion(anagrafica.VF);

            BaseDataMan = new DlmsUniTspm1FiorentiniSsm169DataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ, DeviceFirmwareVersion);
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

        protected override DlmsUniTsDataManagerTnv.DlmsScript SetupDlmsScript(string obisCode, UInt16 Selector)
        {
            return DeviceFirmwareVersion.IsAtLeast(3)  //Le nuove versioni sono maggiormente aderenti alla norma e gli NBIoT vanno sempre bene
                ? new DlmsUniTsDataManagerTnv.DlmsScript(obisCode, Selector)
                : new DlmsUniTsDataManagerTnv.UniTsCustomDlmsScript(obisCode, Selector);
        }

        protected override DateTime CustomizedActivationDate(DateTime activation_date)
        {
            return DeviceFirmwareVersion.IsAtLeast(3)
                ? (BaseDataMan as DlmsUniTspm1FiorentiniSsm169DataManagerTnv).BaseTime.ConvertRemoteToUTC(activation_date)
                : activation_date;
        }

        protected override bool BuildPacketsFor_CF15(PreProtected_Get_CF15 mcr)
        {
            if (mcr.FromSelectiveAccess.HasValue && mcr.ToSelectiveAccess.HasValue)
                PreprotectedForRangedSelectiveAccess(DlmsObjectId.CompactFrame15, DlmsObjectId.MetrologicalEventCounter, DlmsAttributeId.Attr2, mcr.FromSelectiveAccess, mcr.ToSelectiveAccess);
            else
                PreprotectedForAskValue(DlmsObjectId.CompactFrame15, DlmsAttributeId.Attr2);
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
            PreprotectedForImageTransferInitiate(fwi.signature, (uint)fwi.dat.Length, mcr.ActivationDate);
            //Blocchi
            uint image_block_size = GetImageBlockSize();
            for (uint i = 0, cnt = 0; i < fwi.dat.Length; i += image_block_size, cnt++)
            {
                PreprotectedForImageBlockTransfer(cnt, fwi.dat.Skip((int)i).Take((int)image_block_size).ToArray());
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

        #endregion Costruzione custom di pacchetti preprotetti
    }
}
