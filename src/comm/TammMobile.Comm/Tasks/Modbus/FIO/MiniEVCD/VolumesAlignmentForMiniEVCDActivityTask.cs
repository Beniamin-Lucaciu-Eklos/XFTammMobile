using TammMobile.Common;
using TammMobile.Common.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using TammMobile.Common.Apm;
using TammMobile.Comm.Modbus.Layers;
using TammMobile.Comm.Modbus;
using TammMobile.Comm.Tasks.Modbus.FIO.MiniDL;

namespace TammMobile.Comm.Tasks.Modbus.FIO.MiniEVCD
{
    public class VolumesAlignmentForMiniEVCDActivityTask : TMDeviceActivityTaskBaseForMiniDL<Exception>
    {
        public VolumesAlignmentForMiniEVCDActivityTask(ModbusDeviceAdapter adapter, IDeviceActivity activity)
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

            bool vmSetNeeded = valuesForWriting.MiniDL.FlowComputer.VolumesVMSet.Value != device.VM.Value;

            PreparePendingOperation(DeviceOperationKind.TVmS, vmSetNeeded);
            if (vmSetNeeded)
                PreparePendingOperation(DeviceOperationKind.TVM_G, true);

            PreparePendingOperation(DeviceOperationKind.RVB_A, valuesForWriting.MiniDL.FlowComputer.VolumesClearVBNeeded.Value);
            PreparePendingOperation(DeviceOperationKind.RVE_A, valuesForWriting.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
