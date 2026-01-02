using TammMobile.Comm.Enigma.Layers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using TammMobile.Core.Comm;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using TammMobile.Core.Extensions;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma
{
    public class EnigmaTalker : IDeviceTalker<EnigmaFieldBase, EnigmaSettings>
    {
        private IPhysicalLayer _physicalLayer;
        private EnigmaLayer _enigmaLayer;

        public EnigmaTalker()
        {
            //_physicalLayer = new PhysicalLayer(unitOfWork.Context.Device.ICommDevice);
            _enigmaLayer = new EnigmaLayer();
        }

        public async Task<TrnTaskOutcome<ConnectionStatus>> ConnectAsync(EnigmaSettings settings, IDevice device)
        {
            EnigmaConnectAndIdentifyTask tConnect = new EnigmaConnectAndIdentifyTask(_physicalLayer, _enigmaLayer, settings, device);
            var result = await tConnect.RunAsync();
            return result;
        }

        public async Task<TrnTaskOutcome<EnigmaFieldBase[]>> ReadAsync(EnigmaSettings settings, ICommUnitOfWork unitOfWork, params EnigmaFieldBase[] properties)
        {
            EnigmaReadTask tRead = new EnigmaReadTask(_enigmaLayer.Connection, properties);
            var result = await tRead.RunAsync();
            return result;
        }

        public Task<TrnTaskOutcome<EnigmaFieldBase[]>> ReadAsync(EnigmaSettings settings, IDevice device, params EnigmaFieldBase[] properties)
        {
            throw new NotImplementedException();
        }

        public async Task<TrnTaskOutcome<EnigmaFieldBase[]>> WriteAsync(EnigmaSettings settings, IDevice device, params EnigmaFieldBase[] properties)
        {
            EnigmaWriteTask tWrite = new EnigmaWriteTask(_enigmaLayer.Connection, properties);
            var result = await tWrite.RunAsync();
            return result;
        }

        public async Task DisconnectAsync(EnigmaSettings settings, IDevice device)
        {
            try
            {
                if (!settings.With(x => x.KeepConnectionOpened))
                    await _enigmaLayer.DisconnectAsync(settings);
            }
            finally
            {
                if (!settings.With(x => x.KeepPhysicalLayerOpened))
                    await _physicalLayer.DisconnectAsync(settings);
            }
        }

        public bool IsPhysicalLayerConnected { get { return _physicalLayer.IsConnected; } }

        public bool IsProtocolLayerConnected { get { return _enigmaLayer.IsConnected; } }

        public virtual void Dispose()
        {
            try
            {
                try
                {
                    _enigmaLayer.Dispose();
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