using TammMobile.Comm.Modbus.Methods.FIO.MiniDL;
using TammMobile.Common;
using TammMobile.Common.Apm;
using TammMobile.Common.Extensions;



using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using TammMobile.Comm.Modbus;
using TammMobile.Comm.Modbus.Layers;
using TammMobile.Comm.Modbus.Attributes;

namespace TammMobile.Comm.Tasks.Modbus.FIO.MiniDL
{
    public class InstallationForMiniDLActivityTask : TMDeviceActivityTaskBaseForMiniDL<Exception>
    {
        public InstallationForMiniDLActivityTask(ModbusDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalker();

                PreparePendingOperations();
                PerformPendingSequenceOperations();

                PerformStartLoggingOperationIfNeeded();

                ITask<Exception> sacCommunicationTest = DeviceActivityTaskFactory.CreateForCommunicationTestOrDefault(Activity, Adapter, false);
                if (sacCommunicationTest != null)
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);

                    IsProgressIndeterminate = true;
                    if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                        throw new TaskCanceledException();

                    ITaskResult<Exception> resSacCommunication = ExecuteNested(sacCommunicationTest);
                }

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<ModbusSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected void PerformStartLoggingOperationIfNeeded()
        {
            if (!Activity.ValuesForWriting.MiniDL.Slave3LoggingSettings.Value.IsActive
                && !Activity.ValuesForWriting.MiniDL.Slave4LoggingSettings.Value.IsActive
                && !Activity.ValuesForWriting.MiniDL.Slave5LoggingSettings.Value.IsActive)
            {
                return;
            }

            IsProgressIndeterminate = true;

            IDeviceOperation opeStartLog = this.Activity.CurrentSequence.Add(DeviceOperationKind.LOS_S);

            if (Activity.ValuesForWriting.MiniDL.Slave3LoggingSettings.Value.IsActive)
            {
                if (!PerformStartLoggingOperation(opeStartLog, new MiniDLLogSlave3StartMethod(Activity.Device)))
                    return;
            }

            if (Activity.ValuesForWriting.MiniDL.Slave4LoggingSettings.Value.IsActive)
            {
                if (!PerformStartLoggingOperation(opeStartLog, new MiniDLLogSlave4StartMethod(Activity.Device)))
                    return;
            }

            if (Activity.ValuesForWriting.MiniDL.Slave5LoggingSettings.Value.IsActive)
            {
                if (!PerformStartLoggingOperation(opeStartLog, new MiniDLLogSlave5StartMethod(Activity.Device)))
                    return;
            }
        }

        private bool PerformStartLoggingOperation(IDeviceOperation opeStartLog, ModbusUShortAttribute startMethod)
        {
            OnProgressChanged(opeStartLog.Description, 0);
            ITaskResult<ModbusFieldBase[]> taskResult = PerformOperation(opeStartLog, startMethod);
            return opeStartLog.Result == DeviceOperationResult.Successful;
        }

        protected override void PreparePendingOperations()
        {
            IDeviceReadingData valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationKind.DST_S, true);

            valuesForWriting.LocalTime.SetValue(DateTime.Now);
            PreparePendingOperation(DeviceOperationKind.CLO_S, true);

            PreparePendingOperation(DeviceOperationKind.LOE_S, true);

            PreparePendingOperation(DeviceOperationKind.LGI_S, (valuesForWriting.MiniDL.Slave3LoggingSettings.IsValid && valuesForWriting.MiniDL.Slave3LoggingSettings.Value.IsActive)
                || (valuesForWriting.MiniDL.Slave4LoggingSettings.IsValid && valuesForWriting.MiniDL.Slave4LoggingSettings.Value.IsActive)
                || (valuesForWriting.MiniDL.Slave5LoggingSettings.IsValid && valuesForWriting.MiniDL.Slave5LoggingSettings.Value.IsActive));

            PreparePendingOperation(DeviceOperationKind.PTC_S, valuesForWriting.MiniDL.PlantCode.Value.ToStringNullIfZero() != device.MiniDL.PlantCode.Value.ToStringNullIfZero());

            PreparePendingOperation(DeviceOperationKind.GAS_S, valuesForWriting.StartOfConventionalGasDay.Value.PackTimeHHmm() != device.StartOfConventionalGasDay.Value.PackTimeHHmm());
            PreparePendingOperation(DeviceOperationKind.CAL_S, valuesForWriting.AwakeningTime1.Value.PackTimeHHmm() != device.AwakeningTime1.Value.PackTimeHHmm());

            PreparePendingOperation(DeviceOperationKind.RCS_S, valuesForWriting.MiniDL.RetryStrategy.Value != device.MiniDL.RetryStrategy.Value
                                                    || valuesForWriting.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.Value != device.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.Value
                                                    || valuesForWriting.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.Value != device.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.Value
                                                    || valuesForWriting.MiniDL.PeriodicStrategyNumberOfCallRetries.Value != device.MiniDL.PeriodicStrategyNumberOfCallRetries.Value);

            valuesForWriting.SACCommunicationEnabled.SetValue(true);
            PreparePendingOperation(DeviceOperationKind.CAS_S, valuesForWriting.SACCommunicationEnabled.Value != device.SACCommunicationEnabled.Value);

            PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            PreparePendingOperation(DeviceOperationKind.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);
            PreparePendingOperation(DeviceOperationKind.ICC_S, valuesForWriting.ICCID.Value != device.ICCID.Value);

            PreparePendingOperation(DeviceOperationKind.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                                || valuesForWriting.Password.Value != device.Password.Value);

            PreparePendingOperation(DeviceOperationKind.TEL_S, valuesForWriting.SimTelephoneNumber.Value != device.SimTelephoneNumber.Value);

            PreparePendingOperation(DeviceOperationKind.DES_S, valuesForWriting.MiniDL.AddressTypeSet1.Value != device.MiniDL.AddressTypeSet1.Value
                                                            || valuesForWriting.MiniDL.AddressSet1.Value != device.MiniDL.AddressSet1.Value
                                                            || valuesForWriting.MiniDL.AddressTypeSet2.Value != device.MiniDL.AddressTypeSet2.Value
                                                            || valuesForWriting.MiniDL.AddressSet2.Value != device.MiniDL.AddressSet2.Value
                                                            || valuesForWriting.MiniDL.AddressTypeSet3.Value != device.MiniDL.AddressTypeSet3.Value
                                                            || valuesForWriting.MiniDL.AddressSet3.Value != device.MiniDL.AddressSet3.Value
                                                            || valuesForWriting.MiniDL.AddressTypeSet4.Value != device.MiniDL.AddressTypeSet4.Value
                                                            || valuesForWriting.MiniDL.AddressSet4.Value != device.MiniDL.AddressSet4.Value);

            PreparePendingOperation(DeviceOperationKind.AL1_S, !valuesForWriting.MiniDL.Sensor1AlarmThresholds.Equals(device.MiniDL.Sensor1AlarmThresholds));
            PreparePendingOperation(DeviceOperationKind.AL2_S, !valuesForWriting.MiniDL.Sensor2AlarmThresholds.Equals(device.MiniDL.Sensor2AlarmThresholds));

            PreparePendingOperation(DeviceOperationKind.LT1_S, valuesForWriting.MiniDL.Sensor1LowerThreshold.Value.ToStringNullIfZero() != device.MiniDL.Sensor1LowerThreshold.Value.ToStringNullIfZero());
            PreparePendingOperation(DeviceOperationKind.LT2_S, valuesForWriting.MiniDL.Sensor2LowerThreshold.Value.ToStringNullIfZero() != device.MiniDL.Sensor2LowerThreshold.Value.ToStringNullIfZero());

            PreparePendingOperation(DeviceOperationKind.Ut1S, valuesForWriting.MiniDL.Sensor1UpperThreshold.Value.ToStringNullIfZero() != device.MiniDL.Sensor1UpperThreshold.Value.ToStringNullIfZero());
            PreparePendingOperation(DeviceOperationKind.UT2_S, valuesForWriting.MiniDL.Sensor2UpperThreshold.Value.ToStringNullIfZero() != device.MiniDL.Sensor2UpperThreshold.Value.ToStringNullIfZero());

            valuesForWriting.Status.SetValue(DeviceStatus.Normal);
            PreparePendingOperation(DeviceOperationKind.SCN_A, true);

            AdvancedSettingsForMiniDLActivityTask.PreparePendingOperationsForAnalysisData(this);

            PreparePendingOperation(DeviceOperationKind.PIV_S, valuesForWriting.PulseWeightVM.Value != device.PulseWeightVM.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}