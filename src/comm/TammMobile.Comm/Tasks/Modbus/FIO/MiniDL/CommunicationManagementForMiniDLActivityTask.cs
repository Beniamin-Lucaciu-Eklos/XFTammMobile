using TammMobile.Comm.Modbus;
using TammMobile.Comm.Modbus.Layers;
using TammMobile.Common;
using TammMobile.Common.Apm;
using TammMobile.Common.Extensions;



using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Modbus.FIO.MiniDL
{
    public class CommunicationManagementForMiniDLActivityTask : TMDeviceActivityTaskBaseForMiniDL<Exception>
    {
        public CommunicationManagementForMiniDLActivityTask(ModbusDeviceAdapter adapter, IDeviceActivity activity)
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
        
        protected override void PreparePendingOperations()
        {
            IDeviceReadingData valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationKind.CAL_S, valuesForWriting.AwakeningTime1.Value.PackTimeHHmm() != device.AwakeningTime1.Value.PackTimeHHmm());

            PreparePendingOperation(DeviceOperationKind.RCS_S, valuesForWriting.MiniDL.RetryStrategy.Value != device.MiniDL.RetryStrategy.Value
                                                                || valuesForWriting.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.Value != device.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.Value
                                                                || valuesForWriting.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.Value != device.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.Value
                                                                || valuesForWriting.MiniDL.PeriodicStrategyNumberOfCallRetries.Value != device.MiniDL.PeriodicStrategyNumberOfCallRetries.Value);

            valuesForWriting.SACCommunicationEnabled.SetValue(true);
            PreparePendingOperation(DeviceOperationKind.CAS_S, valuesForWriting.SACCommunicationEnabled.Value != device.SACCommunicationEnabled.Value);            

            PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);

            PreparePendingOperation(DeviceOperationKind.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);
            PreparePendingOperation(DeviceOperationKind.TEL_S, valuesForWriting.SimTelephoneNumber.Value != device.SimTelephoneNumber.Value);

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
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}