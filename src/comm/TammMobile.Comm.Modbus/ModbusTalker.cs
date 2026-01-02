using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Tsm;
using TammMobile.Comm.Modbus.Layers;
using TammMobile.Core.Comm;
using Terranova.CrossPlatform.Core.Abstractions;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus
{
    public class ModbusTalker : IDeviceTalker<ModbusFieldBase, ModbusSettings>
    {
        private IPhysicalLayer _physicalLayer;
        private ModbusLayer _modbusLayer;

        public ModbusTalker()
        {
            //_physicalLayer = new PhysicalLayer(unitOfWork.Context.Device.ICommDevice);
            _modbusLayer = new ModbusLayer();
        }

        public Tsm.ModBus.ModBusSecureConnection Connection { get { return _modbusLayer.Connection; } }

        public async Task<TrnTaskOutcome<ConnectionStatus>> ConnectAsync(ModbusSettings settings, IDevice device)
        {
            ModbusConnectAndIdentifyTask tConnect = new ModbusConnectAndIdentifyTask(_physicalLayer, _modbusLayer, settings, device);
            var result = await tConnect.RunAsync();
            return result;
        }

        public async Task<TrnTaskOutcome<ModbusFieldBase[]>> ReadAsync(ModbusSettings settings, IDevice device, params ModbusFieldBase[] properties)
        {
            ModbusReadTask tRead = new ModbusReadTask(device, _modbusLayer.Connection, properties);
            var result = await tRead.RunAsync();
            return result;
        }

        public async Task<TrnTaskOutcome<ModbusFieldBase[]>> WriteAsync(ModbusSettings settings, IDevice device, params ModbusFieldBase[] properties)
        {
            ModbusWriteTask tWrite = new ModbusWriteTask(device, _modbusLayer.Connection, properties);
            var result = await tWrite.RunAsync();
            return result;
        }

        public async Task DisconnectAsync(ModbusSettings settings, IDevice device)
        {
            try
            {
                if (!settings.KeepConnectionOpened)
                    await _modbusLayer.DisconnectAsync(settings);
            }
            finally
            {
                if (!settings.KeepPhysicalLayerOpened)
                    await _physicalLayer.DisconnectAsync(settings);
            }
        }

        public bool IsPhysicalLayerConnected { get { return _physicalLayer.IsConnected; } }

        public bool IsProtocolLayerConnected { get { return _modbusLayer.IsConnected; } }

        public virtual void Dispose()
        {
            try
            {
                try
                {
                    _modbusLayer.Dispose();
                }
                finally
                {
                    _physicalLayer.Dispose();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                //intentionally not rethrown
            }
        }
    }
}