
using TammMobile.Comm.Enigma.Helpers;
using TammMobile.Comm.Enigma.Types.DroneKompact;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public abstract class UploadFirmwareBaseAttribute : EnigmaFieldBase<UploadFirmwareStatusStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.EnigmaNext,
            ModelParam.EnigmaDroneKompact,
        };

        public UploadFirmwareBaseAttribute()
            : this(0, null)
        {
        }

        public UploadFirmwareBaseAttribute(byte structureID, IDevice device)
            : base(structureID, TMDeviceFieldWriteMode.UploadFirmware, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new UploadFirmwareStatusStructure(OnWrite);
        }

        protected abstract void OnWrite(Stream dst);

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            var enigmaForReading = valuesForReading.Enigma;

            DoSafe(() => enigmaForReading.FirmwareUploadStatus.SetValue(ExtractFirmwareUploadStatus()),
                   ex => enigmaForReading.FirmwareUploadStatus.Invalidate(ex));

            DoSafe(() =>
                    {
                        enigmaForReading.FirmwareToBeUploaded.SetValue(new EnigmaFirmwareToBeUploaded(), ValueException);
                    },
                    ex => enigmaForReading.FirmwareToBeUploaded.Invalidate(ex));
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            base.AknowledgeReading(valuesForReading, ValueException);
        }

        private FirmwareUploadStatus ExtractFirmwareUploadStatus()
        {
            byte content = Value.FirmwareUploadStatus;

            if (content == 0x0)
                return FirmwareUploadStatus.UploadInactive;
            else if (content == 0x1)
                return FirmwareUploadStatus.UploadInProgress;
            else if (content == 0x2)
                return FirmwareUploadStatus.UploadCompleted;
            else if (content == 0x3)
                return FirmwareUploadStatus.FirmwareConsistencyCheckInProgress;
            else if (content == 0x4)
                return FirmwareUploadStatus.FirmwareConsistencyCheckFailed;
            else if (content == 0x5)
                return FirmwareUploadStatus.FirmwareConsistencyCheckSucceeded;
            else if (content == 0x6)
                return FirmwareUploadStatus.FirmwareActivationStarted;
            else if (content == 0x7)
                return FirmwareUploadStatus.FirmwareActivationFailed;
            else if (content == 0x8)
                return FirmwareUploadStatus.FirmwareActivationCompleted;
            else if (content == 0x9)
                return FirmwareUploadStatus.PreviousFirmwareReactivation;
            else
                return FirmwareUploadStatus.UploadInactive;
        }

        public override UploadFirmwareStatusStructure Value { get; protected set; }
    }
}