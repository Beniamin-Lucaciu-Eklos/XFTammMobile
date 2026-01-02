using TammMobile.Common;
using TammMobile.Common.Apm;
using TammMobile.Common.Comm.Layers;
using TammMobile.Common.Extensions;


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using TammMobile.Comm.Modbus;
using TammMobile.Comm.Modbus.Layers;
using TammMobile.Comm.Modbus.Attributes.FIO;



namespace TammMobile.Comm.Tasks.Modbus.FIO
{
    public class IdentifyDeviceForFIOActivityTask : TMDeviceActivityTaskBaseForFIO<Exception>
    {
        public IdentifyDeviceForFIOActivityTask(ModbusDeviceAdapter adapter)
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

                PerformFIODetection();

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

        private void PerformFIODetection()
        {
            try
            {
                var physicalSettings = new PhysicalConnectionSettings(() => ModbusDeviceAdapter.DefaultBaudRate, () => ModbusDeviceAdapter.DefaultStopBits, () => ModbusDeviceAdapter.DefaultHandshake);
                Adapter.CurrentSettings = new ModbusSettings(Adapter.Device, ModbusDeviceAdapter.DefaultModbusMode,
                                                                ModbusDeviceAdapter.DefaultTimeout, ModbusDeviceAdapter.DefaultRetries,
                                                                physicalSettings, Adapter.Device.Keys.KEYT, ModbusSlave.Slave1,
                                                                () => Adapter.Device.Model.KeepConnectionOpened,
                                                                () => Adapter.Device.Model.KeepPhysicalLayerOpened);

                FIOModbusSerialNumberAttribute serialNumber = new FIOModbusSerialNumberAttribute(Adapter.Device);

                if (!TammMobileDebug.CommunicationDemo)
                {
                    Adapter.ConnectTalker();

                    ITaskResult<ModbusFieldBase[]> identifyResult = Adapter.Talker.Read(Adapter.CurrentSettings, Adapter.Device, (ModbusFieldBase)serialNumber);
                    if (identifyResult.Outcome[0].HasValueException)
                        throw new NoDeviceDetectedException(identifyResult.Outcome[0].ValueException);
                }
                else
                    serialNumber.SetValue("327452934");

                //Non c'è modo di distinguere MiniDL da MiniEVCD, hanno stessa mappa e fw
                Adapter.Device.SerialNumber.SetValue(serialNumber.Value);
                Adapter.Device.Model.Attach(ModbusOperationMapResolver.DoIt(Adapter.Device.Model.Kind));
            }
            finally
            {
                Adapter.DisconnectTalker(Adapter.CurrentSettings);
            }
        }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}