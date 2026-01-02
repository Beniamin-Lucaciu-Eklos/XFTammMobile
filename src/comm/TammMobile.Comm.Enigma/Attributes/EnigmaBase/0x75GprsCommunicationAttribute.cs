using System;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Comm.Enigma.Types;
using TammMobile.Comm.Enigma.Extensions;
using System.Globalization;
using System.Collections.Generic;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;
using TammMobile.Core.Extensions;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class GprsCommunicationAttribute : EnigmaFieldBase<GprsCommunicationStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.EnigmaNext,
            ModelParam.EnigmaDroneKompact,
        };

        public GprsCommunicationAttribute()
            : this(null)
        {
        }

        public GprsCommunicationAttribute(IDevice device)
            : base(0x75, TMDeviceFieldWriteMode.Program, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new GprsCommunicationStructure();
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(GprsCommunicationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            var enigmaValues = valuesForReading.Enigma;

            DoSafe(() => enigmaValues.PrimaryGprsAddress.SetValue(ExtractClientNumber(Value.QGprsPrimaryClientNumber.Value), ValueException),
                    ex => enigmaValues.PrimaryGprsAddress.Invalidate(ex));

            DoSafe(() =>
            {
                string gprsParamsSentence = Value.QGprsConnectionParams.Value.ToASCIIDecodedStringEmptyIfNull();
                string[] gprsParamsParts = gprsParamsSentence.Split('\0');

                valuesForReading.Apn.SetValue(gprsParamsParts.Length > 0 ? gprsParamsParts[0] : null, ValueException);
                valuesForReading.Username.SetValue(gprsParamsParts.Length > 1 ? gprsParamsParts[1] : null, ValueException);
                valuesForReading.Password.SetValue(gprsParamsParts.Length > 2 ? gprsParamsParts[2] : null, ValueException);
            },
            ex =>
            {
                valuesForReading.Apn.Invalidate(ex);
                valuesForReading.Username.Invalidate(ex);
                valuesForReading.Password.Invalidate(ex);
            });
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            QSetPrimaryGprsAddressValue(valuesForReading, valuesForWriting);
            QSetGprsConnectionParamsValue(valuesForReading, valuesForWriting);

            SetValue(Value);
        }

        private void QSetPrimaryGprsAddressValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            var currentValue = valuesForReading.Enigma.PrimaryGprsAddress.Value;
            var valueToWrite = valuesForWriting.Enigma.PrimaryGprsAddress.Value;

            if (valueToWrite != currentValue)
            {
                byte[] byIPAddressItems;
                byte[] byPort;
                byte[] byProtocol;

                string[] ipAddressItems = valueToWrite.IpAddress.With(x => x.Split('.'));

                if (ipAddressItems == null || ipAddressItems.Length != 4 || valueToWrite.Port.IsNullOrWhiteSpace())
                {
                    byIPAddressItems = new byte[] { 0, 0, 0, 0 };
                    byPort = new byte[] { 0, 0 };
                }
                else
                {
                    byIPAddressItems = new byte[] { Convert.ToByte(ipAddressItems[0], CultureInfo.InvariantCulture),
                                                        Convert.ToByte(ipAddressItems[1], CultureInfo.InvariantCulture),
                                                        Convert.ToByte(ipAddressItems[2], CultureInfo.InvariantCulture),
                                                        Convert.ToByte(ipAddressItems[3], CultureInfo.InvariantCulture) };

                    ushort port = Convert.ToUInt16(valueToWrite.Port, CultureInfo.InvariantCulture);
                    byPort = BitConverter.GetBytes(port).Swap();
                }

                byProtocol = new byte[1];
                switch (valueToWrite.Protocol)
                {
                    case NetworkCommunicationProtocols.TCP:
                    default:
                        byProtocol[0] = 0;
                        break;
                }

                byte[] byToWrite = new byte[7];

                Buffer.BlockCopy(byIPAddressItems, 0, byToWrite, 0, 4);
                Buffer.BlockCopy(byPort, 0, byToWrite, 4, 2);
                Buffer.BlockCopy(byProtocol, 0, byToWrite, 6, 1);

                Value.QGprsPrimaryClientNumber.Value = byToWrite;
            }
        }

        private void QSetGprsConnectionParamsValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            if (valuesForWriting.Apn.Value != valuesForReading.Apn.Value
                || valuesForWriting.Username.Value != valuesForReading.Username.Value
                || valuesForWriting.Password.Value != valuesForReading.Password.Value)
            {
                byte[] byApn = valuesForWriting.Apn.Value.ToByteArrayWithZerosIfNull();
                byte[] byUsername = valuesForWriting.Username.Value.ToByteArrayWithZerosIfNull();
                byte[] byPassword = valuesForWriting.Password.Value.ToByteArrayWithZerosIfNull();

                byte[] byNullTerminator = Encoding.ASCII.GetBytes(new char[] { '\0' });

                List<byte[]> gprsParams = new List<byte[]>();

                if (byApn != null && byApn.Length > 0)
                    gprsParams.Add(byApn);

                gprsParams.Add(byNullTerminator);

                if (byUsername != null && byUsername.Length > 0)
                {
                    gprsParams.Add(byUsername);
                }
                gprsParams.Add(byNullTerminator);

                if (byPassword != null && byPassword.Length > 0)
                {
                    gprsParams.Add(byPassword);
                }
                gprsParams.Add(byNullTerminator);

                Value.QGprsConnectionParams.Value = gprsParams.SelectMany(x => x).ToArray().Expand(Value.QGprsConnectionParams.Size);
            }
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            if (Value.QGprsPrimaryClientNumber.IsValueTouched())
                enigmaForReading.PrimaryGprsAddress.SetValue(enigmaForWriting.PrimaryGprsAddress.Value, enigmaForWriting.PrimaryGprsAddress.ValueException);

            if (Value.QGprsConnectionParams.IsValueTouched())
            {
                valuesForReading.Apn.SetValue(valuesForWriting.Apn.Value, valuesForWriting.Apn.ValueException);
                valuesForReading.Username.SetValue(valuesForWriting.Username.Value, valuesForWriting.Username.ValueException);
                valuesForReading.Password.SetValue(valuesForWriting.Password.Value, valuesForWriting.Password.ValueException);
            }
        }

        private EnigmaGprsCommunication ExtractClientNumber(byte[] bytesPrimaryGprsAddressValue)
        {
            EnigmaGprsCommunication gprs = new EnigmaGprsCommunication();

            gprs.IpAddress = string.Format("{0}.{1}.{2}.{3}", bytesPrimaryGprsAddressValue[0], bytesPrimaryGprsAddressValue[1], bytesPrimaryGprsAddressValue[2], bytesPrimaryGprsAddressValue[3]);
            gprs.Port = string.Format("{0}", BitConverter.ToUInt16(new byte[] { bytesPrimaryGprsAddressValue[5], bytesPrimaryGprsAddressValue[4] }, 0));

            switch (bytesPrimaryGprsAddressValue[6])
            {
                case 0:
                default:
                    gprs.Protocol = NetworkCommunicationProtocols.TCP;
                    break;
            }

            return gprs;
        }

        public override GprsCommunicationStructure Value { get; protected set; }
    }
}