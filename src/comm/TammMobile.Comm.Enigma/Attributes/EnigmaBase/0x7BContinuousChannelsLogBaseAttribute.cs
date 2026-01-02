using TammMobile.Comm.Enigma.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public abstract class ContinuousChannelsLogBaseAttribute : EnigmaFieldBase<ContinuousChannelsGroupLogStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.EnigmaNext,
            ModelParam.EnigmaDroneKompact,
        };

        public ContinuousChannelsLogBaseAttribute(byte structureID, IDevice device)
            : base(structureID, TMDeviceFieldWriteMode.Program, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new ContinuousChannelsGroupLogStructure();
        }

        protected abstract FourChannelsConfiguration ResolveConfigurations(IEnigmaDeviceValues enigmaValues);
        protected abstract ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues);

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            var enigmaForReading = valuesForReading.Enigma;
            FourChannelsConfiguration configurationsForReading = ResolveConfigurations(enigmaForReading);
            ITMDeviceValue<object> rawReadValue = ResolveRawReadValue(enigmaForReading);

            DoSafe(() =>
            {
                rawReadValue.SetValue(Value, ValueException);
            },
            ex =>
            {
                rawReadValue.Invalidate(ex);
                throw ex;
            });

            DoSafe(() =>
            {
                Action<ITMDeviceValue<EnigmaChannelConfiguration>, ContinuousChannelLogStructure> acknowledge = (dvEcc, chLog) =>
                {
                    bool isComplexValueToBeAssigned = false;

                    DoSafe(() =>
                    {
                        EnigmaChannelConfiguration ecc = dvEcc.Value;
                        isComplexValueToBeAssigned = ecc == null;
                        if (isComplexValueToBeAssigned)
                            ecc = new EnigmaChannelConfiguration();

                        ecc.ContinuousLogEnabled = chLog.Enabled == 1;

                        if (isComplexValueToBeAssigned)
                            dvEcc.SetValue(ecc, ValueException);
                    },
                    ex =>
                    {
                        if (isComplexValueToBeAssigned)
                            dvEcc.Invalidate(ex);
                        throw ex;
                    });
                };

                acknowledge(configurationsForReading.ChannelConfiguration1, Value.SECLChannel1);
                acknowledge(configurationsForReading.ChannelConfiguration2, Value.SECLChannel2);
                acknowledge(configurationsForReading.ChannelConfiguration3, Value.SECLChannel3);
                acknowledge(configurationsForReading.ChannelConfiguration4, Value.SECLChannel4);
            },
            ex =>
            {
                rawReadValue.Invalidate(ex);
            });
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            FourChannelsConfiguration configurationsForReading = ResolveConfigurations(valuesForReading.Enigma);
            FourChannelsConfiguration configurationsForWriting = ResolveConfigurations(valuesForWriting.Enigma);
            ITMDeviceValue<object> rawReadValueForReading = ResolveRawReadValue(valuesForReading.Enigma);

            rawReadValueForReading.SetValue(Value, ValueException);

            configurationsForReading.ChannelConfiguration1.Value.ContinuousLogEnabled = configurationsForWriting.ChannelConfiguration1.Value.ContinuousLogEnabled;
            configurationsForReading.ChannelConfiguration1.SetValue(configurationsForReading.ChannelConfiguration1.Value, configurationsForWriting.ChannelConfiguration1.ValueException);

            configurationsForReading.ChannelConfiguration2.Value.ContinuousLogEnabled = configurationsForWriting.ChannelConfiguration2.Value.ContinuousLogEnabled;
            configurationsForReading.ChannelConfiguration2.SetValue(configurationsForReading.ChannelConfiguration2.Value, configurationsForWriting.ChannelConfiguration2.ValueException);

            configurationsForReading.ChannelConfiguration3.Value.ContinuousLogEnabled = configurationsForWriting.ChannelConfiguration3.Value.ContinuousLogEnabled;
            configurationsForReading.ChannelConfiguration3.SetValue(configurationsForReading.ChannelConfiguration3.Value, configurationsForWriting.ChannelConfiguration3.ValueException);

            configurationsForReading.ChannelConfiguration4.Value.ContinuousLogEnabled = configurationsForWriting.ChannelConfiguration4.Value.ContinuousLogEnabled;
            configurationsForReading.ChannelConfiguration4.SetValue(configurationsForReading.ChannelConfiguration4.Value, configurationsForWriting.ChannelConfiguration4.ValueException);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            FourChannelsConfiguration configurationsForWriting = ResolveConfigurations(valuesForWriting.Enigma);

            ContinuousChannelsGroupLogStructure lastReadStructure = (ContinuousChannelsGroupLogStructure)ResolveRawReadValue(valuesForReading.Enigma).Value;
            ContinuousChannelsGroupLogStructure structureToWrite = new ContinuousChannelsGroupLogStructure();
            structureToWrite.GetValuesFrom(lastReadStructure);

            Action<ITMDeviceValue<EnigmaChannelConfiguration>, ContinuousChannelLogStructure> enableDisable = (cfg, channelLog) =>
            {
                if (cfg.IsValid)
                {
                    if (cfg.Value.ContinuousLogEnabled)
                        channelLog.Enable();
                    else
                        channelLog.Disable();
                }
            };

            enableDisable(configurationsForWriting.ChannelConfiguration1, structureToWrite.SECLChannel1);
            enableDisable(configurationsForWriting.ChannelConfiguration2, structureToWrite.SECLChannel2);
            enableDisable(configurationsForWriting.ChannelConfiguration3, structureToWrite.SECLChannel3);
            enableDisable(configurationsForWriting.ChannelConfiguration4, structureToWrite.SECLChannel4);

            SetValue(structureToWrite);
        }

        public override ContinuousChannelsGroupLogStructure Value { get; protected set; }
    }

    public class ContinuousChannelsLog1Attribute : ContinuousChannelsLogBaseAttribute
    {
        public ContinuousChannelsLog1Attribute(IDevice device)
            : base(0x7B, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(ContinuousChannelsLog1Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override FourChannelsConfiguration ResolveConfigurations(IEnigmaDeviceValues enigmaValues)
        {
            FourChannelsConfiguration fcc = new FourChannelsConfiguration();
            fcc.ChannelConfiguration1 = enigmaValues.Channel1Configuration;
            fcc.ChannelConfiguration2 = enigmaValues.Channel2Configuration;
            fcc.ChannelConfiguration3 = enigmaValues.Channel3Configuration;
            fcc.ChannelConfiguration4 = enigmaValues.Channel4Configuration;
            return fcc;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadContinuousChannelsLog1;
        }
    }

    public class ContinuousChannelsLog2Attribute : ContinuousChannelsLogBaseAttribute
    {
        public ContinuousChannelsLog2Attribute(IDevice device)
            : base(0x7C, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(ContinuousChannelsLog2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override FourChannelsConfiguration ResolveConfigurations(IEnigmaDeviceValues enigmaValues)
        {
            FourChannelsConfiguration fcc = new FourChannelsConfiguration();
            fcc.ChannelConfiguration1 = enigmaValues.Channel5Configuration;
            fcc.ChannelConfiguration2 = enigmaValues.Channel6Configuration;
            fcc.ChannelConfiguration3 = enigmaValues.Channel7Configuration;
            fcc.ChannelConfiguration4 = enigmaValues.Channel8Configuration;
            return fcc;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadContinuousChannelsLog2;
        }
    }

    public class ContinuousChannelsLog3Attribute : ContinuousChannelsLogBaseAttribute
    {
        public ContinuousChannelsLog3Attribute(IDevice device)
            : base(0x7D, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(ContinuousChannelsLog3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override FourChannelsConfiguration ResolveConfigurations(IEnigmaDeviceValues enigmaValues)
        {
            FourChannelsConfiguration fcc = new FourChannelsConfiguration();
            fcc.ChannelConfiguration1 = enigmaValues.Channel9Configuration;
            fcc.ChannelConfiguration2 = enigmaValues.Channel10Configuration;
            fcc.ChannelConfiguration3 = enigmaValues.Channel11Configuration;
            fcc.ChannelConfiguration4 = enigmaValues.Channel12Configuration;
            return fcc;
        }

        protected override ITMDeviceValue<object> ResolveRawReadValue(IEnigmaDeviceValues enigmaValues)
        {
            return enigmaValues.RawReadContinuousChannelsLog3;
        }
    }
}
