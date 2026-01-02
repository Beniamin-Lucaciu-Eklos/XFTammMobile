using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Enigma.Types;
using TammMobile.Comm.Enigma.Helpers;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public abstract class ChannelConfigurationBaseAttribute : EnigmaFieldBase<ChannelConfigurationStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.EnigmaDroneKompact };

        public ChannelConfigurationBaseAttribute(byte structureID, IDevice device)
            : base(structureID, TMDeviceFieldWriteMode.Program, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new ChannelConfigurationStructure();
        }

        protected abstract ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values);
        protected abstract ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues);

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            var enigmaForReading = valuesForReading.Enigma;
            ITMDeviceValue<EnigmaChannelConfiguration> configurationForReading = ResolveConfiguration(valuesForReading);
            ITMDeviceValue<object> rawReadValue = ResolveRawReadValue(enigmaForReading);

            DoSafe(() =>
            {
                rawReadValue.SetValue(Value, ValueException);

                EnigmaChannelConfiguration ecc = configurationForReading.Value;
                if (ecc == null)
                    ecc = new EnigmaChannelConfiguration();

                ecc.ChannelEnableStatus = ExtractChannelEnableStatus();
                ecc.SamplingInterval = ExtractSamplingInterval();
                ExtractMinimumThresholdAlarmActivation(ecc);
                ExtractMaximumThresholdAlarmActivation(ecc);
                configurationForReading.SetValue(ecc, ValueException);
            },
            ex =>
            {
                rawReadValue.Invalidate(ex);
                configurationForReading.Invalidate(ex);
            });
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;
            ITMDeviceValue<EnigmaChannelConfiguration> configurationForReading = ResolveConfiguration(valuesForReading);
            ITMDeviceValue<EnigmaChannelConfiguration> configurationForWriting = ResolveConfiguration(valuesForWriting);
            ITMDeviceValue<object> rawReadValueForReading = ResolveRawReadValue(enigmaForReading);

            rawReadValueForReading.SetValue(Value, ValueException);

            configurationForReading.Value.ChannelEnableStatus = configurationForWriting.Value.ChannelEnableStatus;
            configurationForReading.Value.SamplingInterval = configurationForWriting.Value.SamplingInterval;
            configurationForReading.Value.MinimumThresholdAlarmActivation = configurationForWriting.Value.MinimumThresholdAlarmActivation;
            configurationForReading.Value.MaximumThresholdAlarmActivation = configurationForWriting.Value.MaximumThresholdAlarmActivation;
            configurationForReading.SetValue(configurationForReading.Value, configurationForWriting.ValueException);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;
            ITMDeviceValue<EnigmaChannelConfiguration> configurationForWriting = ResolveConfiguration(valuesForWriting);

            ChannelConfigurationStructure lastReadStructure = (ChannelConfigurationStructure)ResolveRawReadValue(enigmaForReading).Value;
            ChannelConfigurationStructure structureToWrite = new ChannelConfigurationStructure();
            structureToWrite.GetValuesFrom(lastReadStructure);

            byte[] newConfiguration = new byte[structureToWrite.QChannelConfiguration.Size];
            Buffer.BlockCopy(structureToWrite.QChannelConfiguration.Value, 0, newConfiguration, 0, newConfiguration.Length);

            if (configurationForWriting.IsValid)
            {
                newConfiguration[0] = BuildChannelEnableStatus(configurationForWriting.Value);

                byte[] bySamplingInterval = BuildSamplingInterval(configurationForWriting.Value);
                Buffer.BlockCopy(bySamplingInterval, 0, newConfiguration, 1, 2);

                byte[] byMinimumThresholdAlarmActivation = BuildMinimumThresholdAlarmActivation(configurationForWriting.Value);
                Buffer.BlockCopy(byMinimumThresholdAlarmActivation, 0, newConfiguration, 12, 2);

                byte[] byMaximumThresholdAlarmActivation = BuildMaximumThresholdAlarmActivation(configurationForWriting.Value);
                Buffer.BlockCopy(byMaximumThresholdAlarmActivation, 0, newConfiguration, 16, 2);

                structureToWrite.QChannelConfiguration.Value = newConfiguration;
            }

            SetValue(structureToWrite);
        }

        protected virtual EnigmaChannelEnableStatus ExtractChannelEnableStatus()
        {
            byte channelEnableStatus = Value.QChannelConfiguration.Value[0];
            return channelEnableStatus > 0 ? EnigmaChannelEnableStatus.Enabled : EnigmaChannelEnableStatus.Disabled;
        }

        protected virtual byte BuildChannelEnableStatus(EnigmaChannelConfiguration configurationForWriting)
        {
            return (byte)(configurationForWriting.ChannelEnableStatus == EnigmaChannelEnableStatus.Enabled ? 1 : 0);
        }

        protected virtual ushort ExtractSamplingInterval()
        {
            var configuration = Value.QChannelConfiguration.Value;

            var bySamplingInterval = new byte[] { configuration[1], configuration[2] };

            if (BitConverter.IsLittleEndian)
                Array.Reverse(bySamplingInterval);

            var samplingInterval = BitConverter.ToUInt16(bySamplingInterval, 0);
            return samplingInterval;
        }

        protected virtual byte[] BuildSamplingInterval(EnigmaChannelConfiguration configurationForWriting)
        {
            var bySamplingInterval = BitConverter.GetBytes(configurationForWriting.SamplingInterval);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(bySamplingInterval);
            return bySamplingInterval;
        }

        protected virtual void ExtractMinimumThresholdAlarmActivation(EnigmaChannelConfiguration configurationForReading)
        {
            byte[] byValue = new byte[] { Value.QChannelConfiguration.Value[12], Value.QChannelConfiguration.Value[13] };
            configurationForReading.MinimumThresholdAlarmActivation = EnigmaHelper.ExtractSpecialMiniFloat(byValue, EnigmaHelper.DefaultMiniFloatDecimals);
        }

        protected virtual byte[] BuildMinimumThresholdAlarmActivation(EnigmaChannelConfiguration configurationForWriting)
        {
            byte[] byValue = EnigmaHelper.BuildSpecialMiniFloat(configurationForWriting.MinimumThresholdAlarmActivation, EnigmaHelper.DefaultMiniFloatDecimals);
            return byValue;
        }

        protected virtual void ExtractMaximumThresholdAlarmActivation(EnigmaChannelConfiguration configurationForReading)
        {
            byte[] byValue = new byte[] { Value.QChannelConfiguration.Value[16], Value.QChannelConfiguration.Value[17] };
            configurationForReading.MaximumThresholdAlarmActivation = EnigmaHelper.ExtractSpecialMiniFloat(byValue, EnigmaHelper.DefaultMiniFloatDecimals);
        }

        protected virtual byte[] BuildMaximumThresholdAlarmActivation(EnigmaChannelConfiguration configurationForWriting)
        {
            byte[] byValue = EnigmaHelper.BuildSpecialMiniFloat(configurationForWriting.MaximumThresholdAlarmActivation, EnigmaHelper.DefaultMiniFloatDecimals);
            return byValue;
        }

        public override ChannelConfigurationStructure Value { get; protected set; }
    }

    public class Channel1ConfigurationAttribute : ChannelConfigurationBaseAttribute
    {
        public Channel1ConfigurationAttribute(IDevice device)
            : base(0x63, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(Channel1ConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values)
        {
            return values.Enigma.Channel1Configuration;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadChannel1Configuration;
        }
    }

    public class Channel2ConfigurationAttribute : ChannelConfigurationBaseAttribute
    {
        public Channel2ConfigurationAttribute(IDevice device)
            : base(0x64, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(Channel2ConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values)
        {
            return values.Enigma.Channel2Configuration;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadChannel2Configuration;
        }
    }

    public class Channel3ConfigurationAttribute : ChannelConfigurationBaseAttribute
    {
        public Channel3ConfigurationAttribute(IDevice device)
            : base(0x65, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(Channel3ConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values)
        {
            return values.Enigma.Channel3Configuration;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadChannel3Configuration;
        }
    }

    public class Channel4ConfigurationAttribute : ChannelConfigurationBaseAttribute
    {
        public Channel4ConfigurationAttribute(IDevice device)
            : base(0x66, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(Channel4ConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values)
        {
            return values.Enigma.Channel4Configuration;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadChannel4Configuration;
        }
    }

    public class Channel5ConfigurationAttribute : ChannelConfigurationBaseAttribute
    {
        public Channel5ConfigurationAttribute(IDevice device)
            : base(0x67, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(Channel5ConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values)
        {
            return values.Enigma.Channel5Configuration;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadChannel5Configuration;
        }
    }

    public class Channel6ConfigurationAttribute : ChannelConfigurationBaseAttribute
    {
        public Channel6ConfigurationAttribute(IDevice device)
            : base(0x68, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(Channel6ConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values)
        {
            return values.Enigma.Channel6Configuration;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadChannel6Configuration;
        }
    }

    public class Channel7ConfigurationAttribute : ChannelConfigurationBaseAttribute
    {
        public Channel7ConfigurationAttribute(IDevice device)
            : base(0x69, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(Channel7ConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values)
        {
            return values.Enigma.Channel7Configuration;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadChannel7Configuration;
        }
    }

    public class Channel8ConfigurationAttribute : ChannelConfigurationBaseAttribute
    {
        public Channel8ConfigurationAttribute(IDevice device)
            : base(0x6A, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(Channel8ConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values)
        {
            return values.Enigma.Channel8Configuration;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadChannel8Configuration;
        }
    }

    public class Channel9ConfigurationAttribute : ChannelConfigurationBaseAttribute
    {
        public Channel9ConfigurationAttribute(IDevice device)
            : base(0x6B, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(Channel9ConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values)
        {
            return values.Enigma.Channel9Configuration;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadChannel9Configuration;
        }
    }

    public class Channel10ConfigurationAttribute : ChannelConfigurationBaseAttribute
    {
        public Channel10ConfigurationAttribute(IDevice device)
            : base(0x6C, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(Channel10ConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values)
        {
            return values.Enigma.Channel10Configuration;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadChannel10Configuration;
        }
    }

    public class Channel11ConfigurationAttribute : ChannelConfigurationBaseAttribute
    {
        public Channel11ConfigurationAttribute(IDevice device)
            : base(0x6D, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(Channel11ConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values)
        {
            return values.Enigma.Channel11Configuration;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadChannel11Configuration;
        }
    }

    public class Channel12ConfigurationAttribute : ChannelConfigurationBaseAttribute
    {
        public Channel12ConfigurationAttribute(IDevice device)
            : base(0x6E, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(Channel12ConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<EnigmaChannelConfiguration> ResolveConfiguration(ITMDeviceData values)
        {
            return values.Enigma.Channel12Configuration;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadChannel12Configuration;
        }
    }
}