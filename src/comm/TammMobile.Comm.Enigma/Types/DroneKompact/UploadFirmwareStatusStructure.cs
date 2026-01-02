using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Enigma.Types.DroneKompact
{
    public class UploadFirmwareStatusStructure : IEnigmaStructure<UploadFirmwareStatusStructure>
    {
        public const int SerialNumberLength = 8;
        public byte[] SerialNumber { get; set; }

        public const int DeviceFamilyCodeLength = 3;
        public byte[] DeviceFamilyCode { get; set; }

        public const int CurrentFirmwareVersionLength = 6;
        public byte[] CurrentFirmwareVersion { get; set; }

        public const int CurrentFirmwareComeInDateLength = 4;
        public byte[] CurrentFirmwareComeInDate { get; set; }

        public byte FirmwareUploadStatus { get; set; }

        public const int FirmwareToBeUploadedVersionLength = 6;
        public byte[] FirmwareToBeUploadedVersion { get; set; }

        public const int LoadingNewFirmwareDateTimeLength = 4;
        public byte[] LoadingNewFirmwareDateTime { get; set; }

        public const int NewFirmwareUploadingTotalPagesLength = 2;
        public byte[] NewFirmwareUploadingTotalPages { get; set; }

        public const int FirstMissingPageLength = 2;
        public byte[] FirstMissingPage { get; set; }

        private Action<Stream> _fWriteTo;

        public UploadFirmwareStatusStructure(Action<Stream> fWriteTo)
        {
            _fWriteTo = fWriteTo;
        }

        public void ReadFrom(Stream src)
        {
            try
            {
                /*   SerialNumber = src.ReadBytes(SerialNumberLength);
                   DeviceFamilyCode = src.ReadBytes(DeviceFamilyCodeLength);
                   CurrentFirmwareVersion = src.ReadBytes(CurrentFirmwareVersionLength);
                   CurrentFirmwareComeInDate = src.ReadBytes(CurrentFirmwareComeInDateLength);
                   FirmwareUploadStatus = Convert.ToByte(src.ReadByte());
                   FirmwareToBeUploadedVersion = src.ReadBytes(FirmwareToBeUploadedVersionLength);
                   LoadingNewFirmwareDateTime = src.ReadBytes(LoadingNewFirmwareDateTimeLength);
                   NewFirmwareUploadingTotalPages = src.ReadBytes(NewFirmwareUploadingTotalPagesLength);
                   FirstMissingPage = src.ReadBytes(FirstMissingPageLength);*/
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void WriteTo(Stream dst)
        {
            if (_fWriteTo != null)
                _fWriteTo(dst);
        }

        public void GetValuesFrom(UploadFirmwareStatusStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(UploadFirmwareStatusStructure other, bool modifiedOnly)
        {
            SerialNumber = new List<byte>(other.SerialNumber).ToArray();
            DeviceFamilyCode = new List<byte>(other.DeviceFamilyCode).ToArray();
            CurrentFirmwareVersion = new List<byte>(other.CurrentFirmwareVersion).ToArray();
            CurrentFirmwareComeInDate = new List<byte>(other.CurrentFirmwareComeInDate).ToArray();
            FirmwareUploadStatus = other.FirmwareUploadStatus;
            FirmwareToBeUploadedVersion = new List<byte>(other.FirmwareToBeUploadedVersion).ToArray();
            LoadingNewFirmwareDateTime = new List<byte>(other.LoadingNewFirmwareDateTime).ToArray();
            NewFirmwareUploadingTotalPages = new List<byte>(other.NewFirmwareUploadingTotalPages).ToArray();
            FirstMissingPage = new List<byte>(other.FirstMissingPage).ToArray();
        }

        public override string ToString()
        {
            try
            {
                return string.Format("SerialNumber = {0}, DeviceFamilyCode = {1}, CurrentFirmwareVersion = {2}, CurrentFirmwareComeInDate = {3}, "
                                    + "FirmwareUploadStatus = {4}, FirmwareToBeUploadedVersion = {5} LoadingNewFirmwareDateTime = {6}, "
                                    + "NewFirmwareUploadingTotalPages = {7}, FirstMissingPage = {8}",
                                        SerialNumber.ValueToString(),
                                        DeviceFamilyCode.ValueToString(),
                                        CurrentFirmwareVersion.ValueToString(),
                                        CurrentFirmwareComeInDate.ValueToString(),
                                        FirmwareUploadStatus.ValueToString(),
                                        FirmwareToBeUploadedVersion.ValueToString(),
                                        LoadingNewFirmwareDateTime.ValueToString(),
                                        NewFirmwareUploadingTotalPages.ValueToString(),
                                        FirstMissingPage.ValueToString());
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return base.ToString();
            }
        }
    }
}