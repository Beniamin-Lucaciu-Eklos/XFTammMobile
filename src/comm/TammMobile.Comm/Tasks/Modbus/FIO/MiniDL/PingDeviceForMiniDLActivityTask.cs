using TammMobile.Comm.Modbus;
using TammMobile.Comm.Modbus.Attributes.FIO;
using TammMobile.Comm.Modbus.Layers;
using TammMobile.Common;
using TammMobile.Common.Apm;
using TammMobile.Common.Comm.Layers;
using TammMobile.Common.Extensions;



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Modbus.FIO.MiniDL
{
    public class PingDeviceForMiniDLActivityTask : TMDeviceActivityTaskBaseForMiniDL<Exception>
    {
        private const int DefaultPingDurationMsecs = 2500;

        public PingDeviceForMiniDLActivityTask(ModbusDeviceAdapter adapter)
            : base(adapter, null)
        {
            IsProgressIndeterminate = true;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                var physicalSettings = new PhysicalConnectionSettings(() => ModbusDeviceAdapter.DefaultBaudRate, () => ModbusDeviceAdapter.DefaultStopBits, () => ModbusDeviceAdapter.DefaultHandshake);
                Adapter.CurrentSettings = new ModbusSettings(Adapter.Device, ModbusDeviceAdapter.DefaultModbusMode,
                                                                ModbusDeviceAdapter.DefaultTimeout, ModbusDeviceAdapter.DefaultRetries,
                                                                physicalSettings, Adapter.Device.Keys.KEYT, ModbusSlave.Slave1,
                                                                () => Adapter.Device.Model.KeepConnectionOpened,
                                                                () => Adapter.Device.Model.KeepPhysicalLayerOpened);

                FIOModbusSerialNumberAttribute serialNumber = new FIOModbusSerialNumberAttribute(Adapter.Device);

                if (!TammMobileDebug.CommunicationDemo)
                {
                    Adapter.ConnectTalker(DefaultPingDurationMsecs);

                    ITaskResult<ModbusFieldBase[]> identifyResult = Adapter.Talker.Read(Adapter.CurrentSettings, Adapter.Device, (ModbusFieldBase)serialNumber);
                    if (identifyResult.Outcome[0].HasValueException)
                        throw new NoDeviceDetectedException(identifyResult.Outcome[0].ValueException);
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

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        protected override Exception DefaultResult { get { return null; } }
    }
}