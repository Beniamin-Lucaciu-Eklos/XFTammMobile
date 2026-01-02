using TammMobile.Comm.Enigma.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public abstract class StatisticChannelsLogBaseAttribute : EnigmaFieldBase<StatisticChannelsGroupLogStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.EnigmaNext,
            ModelParam.EnigmaDroneKompact,
        };

        public StatisticChannelsLogBaseAttribute(byte structureID, IDevice device)
            : base(structureID, TMDeviceFieldWriteMode.Program, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new StatisticChannelsGroupLogStructure();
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
                Action<ITMDeviceValue<EnigmaChannelConfiguration>, StatisticChannelLogStructure> acknowledge = (dvEcc, chLog) =>
                {
                    bool isComplexValueToBeAssigned = false;

                    DoSafe(() =>
                    {
                        EnigmaChannelConfiguration ecc = dvEcc.Value;
                        isComplexValueToBeAssigned = ecc == null;
                        if (isComplexValueToBeAssigned)
                            ecc = new EnigmaChannelConfiguration();

                        ecc.StatisticLogEnabled = chLog.Enabled == 1;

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

            configurationsForReading.ChannelConfiguration1.Value.StatisticLogEnabled = configurationsForWriting.ChannelConfiguration1.Value.StatisticLogEnabled;
            configurationsForReading.ChannelConfiguration1.SetValue(configurationsForReading.ChannelConfiguration1.Value, configurationsForWriting.ChannelConfiguration1.ValueException);

            configurationsForReading.ChannelConfiguration2.Value.StatisticLogEnabled = configurationsForWriting.ChannelConfiguration2.Value.StatisticLogEnabled;
            configurationsForReading.ChannelConfiguration2.SetValue(configurationsForReading.ChannelConfiguration2.Value, configurationsForWriting.ChannelConfiguration2.ValueException);

            configurationsForReading.ChannelConfiguration3.Value.StatisticLogEnabled = configurationsForWriting.ChannelConfiguration3.Value.StatisticLogEnabled;
            configurationsForReading.ChannelConfiguration3.SetValue(configurationsForReading.ChannelConfiguration3.Value, configurationsForWriting.ChannelConfiguration3.ValueException);

            configurationsForReading.ChannelConfiguration4.Value.StatisticLogEnabled = configurationsForWriting.ChannelConfiguration4.Value.StatisticLogEnabled;
            configurationsForReading.ChannelConfiguration4.SetValue(configurationsForReading.ChannelConfiguration4.Value, configurationsForWriting.ChannelConfiguration4.ValueException);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            FourChannelsConfiguration configurationsForWriting = ResolveConfigurations(valuesForWriting.Enigma);

            StatisticChannelsGroupLogStructure lastReadStructure = (StatisticChannelsGroupLogStructure)ResolveRawReadValue(valuesForReading.Enigma).Value;
            StatisticChannelsGroupLogStructure structureToWrite = new StatisticChannelsGroupLogStructure();
            structureToWrite.GetValuesFrom(lastReadStructure);

            Action<ITMDeviceValue<EnigmaChannelConfiguration>, StatisticChannelLogStructure> enableDisable = (cfg, channelLog) =>
            {
                if (cfg.IsValid)
                {
                    if (cfg.Value.StatisticLogEnabled)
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

        public override StatisticChannelsGroupLogStructure Value { get; protected set; }
    }

    public class StatisticChannelsLog1Attribute : StatisticChannelsLogBaseAttribute
    {
        public StatisticChannelsLog1Attribute(IDevice device)
            : base(0x78, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(StatisticChannelsLog1Attribute), SupportedMicroOpeParam, SupportedModelParams);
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
            return enigmaValues.RawReadStatisticChannelsLog1;
        }
    }

    public class StatisticChannelsLog2Attribute : StatisticChannelsLogBaseAttribute
    {
        public StatisticChannelsLog2Attribute(IDevice device)
            : base(0x79, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(StatisticChannelsLog2Attribute), SupportedMicroOpeParam, SupportedModelParams);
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
            return enigmaValues.RawReadStatisticChannelsLog2;
        }
    }

    public class StatisticChannelsLog3Attribute : StatisticChannelsLogBaseAttribute
    {
        public StatisticChannelsLog3Attribute(IDevice device)
            : base(0x7A, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(StatisticChannelsLog3Attribute), SupportedMicroOpeParam, SupportedModelParams);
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
            return enigmaValues.RawReadStatisticChannelsLog3;
        }
    }
}