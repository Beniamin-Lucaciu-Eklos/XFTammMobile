using TammMobile.Comm.Modbus.Attributes.FIO;
using TammMobile.Comm.Modbus.Layers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Tsm;

namespace TammMobile.Comm.Modbus
{
    public class ModbusConnectAndIdentifyTask : ConnectAndIdentifyDeviceTask<ModbusSettings>
    {
        private ModbusLayer _modbusLayer;

        public ModbusConnectAndIdentifyTask(IPhysicalLayer physicalLayer, ModbusLayer modbusLayer, ModbusSettings settings, IDevice device)
            : base(physicalLayer, settings, device)
        {
            _modbusLayer = modbusLayer;
        }

        protected override async Task<TrnTaskOutcome<ConnectionStatus>> DoWork()
        {
            try
            {
                await DisconnectAsync(Settings);
                await PhysicalLayer.ConnectAsync(Settings, null);
                //Connect(Settings, PhysicalLayer.LowerLayer);

                return new TrnTaskOutcome<ConnectionStatus>(ConnectionStatus.Connected);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                try
                {
                    await DisconnectAsync(Settings.ForForcedDisconnection<ModbusSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                return new TrnTaskOutcome<ConnectionStatus>(ex);
            }
        }

        private void Connect(ModbusSettings settings, ILowerLayer lowerLayer)
        {
            try
            {
                _modbusLayer.Connect(settings, lowerLayer);

                switch (settings.Identity.Model.ProtocolVersion)
                {
                    default:
                        break;
                }
            }
            catch (TsmFixupException ex)
            {
                throw new NoDeviceDetectedException(ex);
            }
            catch (TimeoutException ex)
            {
                throw new NoDeviceDetectedException(ex);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private Task DisconnectAsync(ModbusSettings settings)
        {
            return _modbusLayer.DisconnectAsync(settings).ContinueWith(prec => PhysicalLayer.DisconnectAsync(settings));
        }
    }
}