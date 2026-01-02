using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Comm.Enigma.Types;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class PostCardSMSMethod : EnigmaFieldBase<PostCardSMSStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.EnigmaNext,
            ModelParam.EnigmaDroneKompact
        };

        public PostCardSMSMethod()
            : this(null)
        {
        }

        public PostCardSMSMethod(IDevice device)
            : base(0x26, TMDeviceFieldWriteMode.Exec, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new PostCardSMSStructure();
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(PostCardSMSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            enigmaForReading.PostCardReasonValue.SetValue(enigmaForWriting.PostCardReasonValue.Value,
                                                            enigmaForWriting.PostCardReasonValue.ValueException);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            if (enigmaForWriting.PostCardReasonValue.IsValid)
                Value.PostCardReason = BuildPostCardReasonValueBytes(enigmaForWriting.PostCardReasonValue.Value);

            SetValue(Value);
        }

        private byte BuildPostCardReasonValueBytes(EnigmaPostCardReasonValue value)
        {
            switch (value)
            {
                case EnigmaPostCardReasonValue.PrimoAvvio:
                    return 11;
                case EnigmaPostCardReasonValue.RiavvioDopoInterruzione:
                    return 12;
                case EnigmaPostCardReasonValue.ChiusuraTemporanea:
                    return 98;
                case EnigmaPostCardReasonValue.ChiusuraDefinitiva:
                    return 99;
                case EnigmaPostCardReasonValue.MRIReset:
                    return 1;
                case EnigmaPostCardReasonValue.MRISostituzione:
                    return 2;
                case EnigmaPostCardReasonValue.Altro:
                    return 255;
                case EnigmaPostCardReasonValue.None:
                    return 0;
                default:
                    throw new ArgumentException("Unknown Post Card Reason: " + value.ToString());
            }
        }

        public override PostCardSMSStructure Value { get; protected set; }
    }
}