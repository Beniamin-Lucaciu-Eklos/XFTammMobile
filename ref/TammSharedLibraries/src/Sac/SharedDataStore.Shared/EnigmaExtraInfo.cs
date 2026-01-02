using System;
using System.Collections.Generic;

namespace SharedDataStore
{
    public class EnigmaExtraInfo : ExtraInfo
    {

        #region Estrazione missioni

        public Guid CurrCtcId { get; set; } = Guid.Empty;

        private Dictionary<Guid, double> CtcInfoDict = null;

        public void AddEntry(Guid guid, double lastSampleSeconds)
        {
            if (CtcInfoDict == null)
                CtcInfoDict = new Dictionary<Guid, double>();

            CtcInfoDict.Add(guid, lastSampleSeconds);
        }

        public double GetLastSampleSeconds(Guid guid)
        {
            if (CtcInfoDict == null)
                return -1;

            if (!CtcInfoDict.ContainsKey(guid))
                return -1;

            return (CtcInfoDict[guid]);
        }

        public bool UpdateLastSampleSeconds(Guid guid, double lastSampleSeconds)
        {
            if (CtcInfoDict == null)
                return false;

            if (!CtcInfoDict.ContainsKey(guid))
                return false;

            CtcInfoDict[guid] = lastSampleSeconds;
            return true;
        }

        #endregion

        #region Conversione da Device Time a Remote Time
        public TimeSpan OfgSpan { get; set; }
        public byte RemoteZoneByte { get; set; }
        public byte DeviceZoneByte { get; set; }
        #endregion

        #region Aggiornamento firmware

        public string CurrentFirmwareVersion { get; set; }
        public string NewFirmwareVersion { get; set; }
        public FirmwareUploadStatus FirmwareUploadStatus { get; set; }
        public ushort FirstMissingPage { get; set; }
        public DateTime? ActivationDateTime { get; set; }

        public string FirmwareDataDump()
        {
            return $"CurrentFirmwareVersion: {CurrentFirmwareVersion}, NewFirmwareVersion: {NewFirmwareVersion}, FirmwareUploadStatus: {FirmwareUploadStatus}, FirstMissingPage: {FirstMissingPage}, ActivationDateTime: " + (ActivationDateTime.HasValue ? ActivationDateTime.ToString() : "NULL");
        }
        #endregion
    }

    public enum FirmwareUploadStatus : ushort
    {
        NoDownload = 0,
        DownloadRunning = 1,
        DownloadEnded = 2,
        MacCheckRunning = 3,
        MacCheckFailed = 4,
        MacCheckOk = 5,
        FirmwareActivationStarted = 6,
        FirmwareActivationFailed = 7,
        FirmwareActivationEnded = 8,
        OldFirmwareRestore = 9
    }
}
