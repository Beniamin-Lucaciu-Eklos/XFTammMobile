using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Helpers;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Helpers;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;
using TammMobile.Core.Devices.Types;
using TammMobile.Core.Devices;
using Tsm.Dlms;

namespace TammMobile.Comm.Dlms.Types.General.Iskra
{
    public class LoadProfileCaptureObjectForIskraMT880 : DLMSGMEAverageLoadProfileCaptureObject
    {
        public LoadProfileCaptureObjectForIskraMT880(object[] content, Dictionary<string, DlmsAttributeDescriptor> configuration, int? period)
            : base(content, configuration, period)
        {
        }

        private void initializeConfiguration()
        {
            if (configuration is null || configuration.Count == 0)
                configuration = IskraMT880LoadProfileHelper.GetDefaultCaptureObjectsMap();
        }

        protected new void Initialize(object[] content)
        {
            this.content = content;

            initializeConfiguration();

            string[] keys = configuration.Keys.ToArray();

            int index = 0;
            foreach (string key in keys)
            {
                if (IskraMT880LoadProfileHelper.ClockObis.ToString().Equals(key))
                {
                    if (content[index] is not null)
                        clock = IskraMT880DateTimeHelper.dateTimeToLongDateTimeString((byte[])content[index]);
                }
                else if (IskraMT880LoadProfileHelper.ProfileStatusObis.ToString() == key)
                {
                    //TODO...
                    //int status = DLMSHelpers.ConvertNumericRegisterValueToInteger(content[index]);
                    //isValid = (status & IskraMT880LoadProfileHelper.ProfileStatusDataNotValid) == 0;
                }
                else if (IskraMT880LoadProfileHelper.LastAverageDemandRegisterActiveEnergyImportObis.ToString() == key)
                {
                    //lastAverageDemandRegisterActiveEnergyImport = DLMSHelpers.ConvertUnsignedRegisterValueToDouble(content[index], IskraMT880MeasureHelper.EnergyScaler);
                }
                else if (IskraMT880LoadProfileHelper.LastAverageDemandRegisterActiveEnergyExportObis.ToString() == key)
                {
                    //lastAverageDemandRegisterActiveEnergyExport = DLMSHelpers.ConvertUnsignedRegisterValueToDouble(content[index], IskraMT880MeasureHelper.EnergyScaler);
                }
                else if (IskraMT880LoadProfileHelper.LastAverageDemandRegisterReactiveEnergyQIObis.ToString() == key)
                {
                    //lastAverageDemandRegisterReactiveEnergyQI = DLMSHelpers.ConvertUnsignedRegisterValueToDouble(content[index], IskraMT880MeasureHelper.EnergyScaler);
                }
                else if (IskraMT880LoadProfileHelper.LastAverageDemandRegisterReactiveEnergyQIIObis.ToString() == key)
                {
                    //lastAverageDemandRegisterReactiveEnergyQII = DLMSHelpers.ConvertUnsignedRegisterValueToDouble(content[index], IskraMT880MeasureHelper.EnergyScaler);
                }
                else if (IskraMT880LoadProfileHelper.LastAverageDemandRegisterReactiveEnergyQIIIObis.ToString() == key)
                {
                    //lastAverageDemandRegisterReactiveEnergyQIII = DLMSHelpers.ConvertUnsignedRegisterValueToDouble(content[index], IskraMT880MeasureHelper.EnergyScaler);
                }
                else if (IskraMT880LoadProfileHelper.LastAverageDemandRegisterReactiveEnergyQIVObis.ToString() == key)
                {
                    //lastAverageDemandRegisterReactiveEnergyQIV = DLMSHelpers.ConvertUnsignedRegisterValueToDouble(content[index], IskraMT880MeasureHelper.EnergyScaler);
                }

                index += 1;
            }
        }

        public new EnergyTrace toEnergyTrace()
        {
            EnergyTrace trace = new EnergyTrace();

            initializeConfiguration();

            string[] keys = configuration.Keys.ToArray();

            int channelIndex = 0;
            foreach (string key in keys)
            {
                if (IskraMT880LoadProfileHelper.ClockObis.ToString() == key)
                {
                    trace.timestamp = getClock();
                }
                else
                {
                    LogPhase logPhase = new LogPhase(LogPhase.All);

                    if (IskraMT880LoadProfileHelper.ProfileStatusObis.ToString() != key)
                    {
                        if (IskraMT880LoadProfileHelper.LastAverageDemandRegisterActiveEnergyImportObis.ToString() == key)
                        {
                            trace.addLog(channelIndex, new EnergyTraceSample(TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER, logPhase, GMEMeasureHelper.ActiveEnergyUnitMeasure, lastAverageDemandRegisterActiveEnergyImport, isValid));
                        }
                        else if (IskraMT880LoadProfileHelper.LastAverageDemandRegisterActiveEnergyExportObis.ToString() == key)
                        {
                            trace.addLog(channelIndex, new EnergyTraceSample(TammDeviceFieldModelParam.EXPORTED_ACTIVE_ENERGY_TOTALIZER, logPhase, GMEMeasureHelper.ActiveEnergyUnitMeasure, lastAverageDemandRegisterActiveEnergyExport, isValid));
                        }
                        else if (IskraMT880LoadProfileHelper.LastAverageDemandRegisterReactiveEnergyQIObis.ToString() == key)
                        {
                            trace.addLog(channelIndex, new EnergyTraceSample(TammDeviceFieldModelParam.IMPORTED_REACTIVE_INDUCTIVE_ENERGY, logPhase, GMEMeasureHelper.ReactiveEnergyUnitMeasure, lastAverageDemandRegisterReactiveEnergyQI, isValid));
                        }
                        else if (IskraMT880LoadProfileHelper.LastAverageDemandRegisterReactiveEnergyQIIObis.ToString() == key)
                        {
                            trace.addLog(channelIndex, new EnergyTraceSample(TammDeviceFieldModelParam.IMPORTED_REACTIVE_CAPACITIVE_ENERGY, logPhase, GMEMeasureHelper.ReactiveEnergyUnitMeasure, lastAverageDemandRegisterReactiveEnergyQII, isValid));
                        }
                        else if (IskraMT880LoadProfileHelper.LastAverageDemandRegisterReactiveEnergyQIIIObis.ToString() == key)
                        {
                            trace.addLog(channelIndex, new EnergyTraceSample(TammDeviceFieldModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY, logPhase, GMEMeasureHelper.ReactiveEnergyUnitMeasure, lastAverageDemandRegisterReactiveEnergyQIII, isValid));
                        }
                        else if (IskraMT880LoadProfileHelper.LastAverageDemandRegisterReactiveEnergyQIVObis.ToString() == key)
                        {
                            trace.addLog(channelIndex, new EnergyTraceSample(TammDeviceFieldModelParam.EXPORTED_REACTIVE_CAPACITIVE_ENERGY, logPhase, GMEMeasureHelper.ReactiveEnergyUnitMeasure, lastAverageDemandRegisterReactiveEnergyQIV, isValid));
                        }

                        channelIndex += 1;
                    }
                }
            }

            return trace;
        }
    }
}

