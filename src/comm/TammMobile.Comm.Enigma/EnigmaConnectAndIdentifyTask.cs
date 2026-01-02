using TammMobile.Comm.Enigma.Layers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Tsm;
using TammMobile.Comm.Enigma.Attributes.EnigmaBase;
using TammMobile.Comm.Enigma.Attributes.DroneKompact;
using TammMobile.Core;
using Terranova.CrossPlatform.Core.Abstractions;
using TammMobile.Core.Comm;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma
{
    public class EnigmaConnectAndIdentifyTask : ConnectAndIdentifyDeviceTask<EnigmaSettings>
    {
        private EnigmaLayer _enigmaLayer;

        public EnigmaConnectAndIdentifyTask(IPhysicalLayer physicalLayer, EnigmaLayer enigmaLayer, EnigmaSettings settings, IDevice device)
            : base(physicalLayer, settings, device)
        {
            _enigmaLayer = enigmaLayer;
        }

        protected override async Task<TrnTaskOutcome<ConnectionStatus>> DoWork()
        {
            try
            {
                bool wasDisconnected = !_enigmaLayer.IsConnected;

                await Disconnect(Settings);

                if (!PhysicalLayer.IsConnected)
                {
                    await PhysicalLayer.ConnectAsync(Settings, null);

                    if (wasDisconnected /*&& Settings.PhysicalSettings.Handshake == Handshake.RequestToSend*/)
                    {
                        while (!PhysicalLayer.IsConnected)
                            Thread.Sleep(500);
                    }
                }

                //await Connect(Settings, PhysicalLayer.LowerLayer);

                await Login();

                List<EnigmaFieldBase> attributesToRead = new List<EnigmaFieldBase>();

                AnagraficaDispositivoAttribute attrDemographics = new AnagraficaDispositivoAttribute(Device);
                attributesToRead.Add(attrDemographics);

                EnigmaReadTask tRead = new EnigmaReadTask(_enigmaLayer.Connection, attributesToRead.ToArray());

                TrnTaskOutcome<EnigmaFieldBase[]> result = await tRead.RunAsync();

                if (result.Exception != null)
                    throw new NoDeviceDetectedException(result.Exception);

                if (result.Outcome[0].HasValueException)
                    throw new NoDeviceDetectedException(result.Outcome[0].ValueException);

                attrDemographics.AknowledgeReading(Device, null);

                return new TrnTaskOutcome<ConnectionStatus>(ConnectionStatus.Connected);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                try
                {
                    await Disconnect(Settings.ForForcedDisconnection<EnigmaSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                return new TrnTaskOutcome<ConnectionStatus>(ex);
            }
        }

        private async Task Login()
        {
            LoginAttribute attrLogin = new LoginAttribute(Device);

            attrLogin.SetValue(LoginAttribute.Administrator, Device.Keys.PWD0);

            var tWrite = new EnigmaWriteTask(_enigmaLayer.Connection, attrLogin);
            TrnTaskOutcome<EnigmaFieldBase[]> result = await tWrite.RunAsync();

            if (result.Exception != null)
                throw new DeviceAuthenticationFailException(result.Exception);

            if (result.Outcome[0].HasValueException)
                throw new DeviceAuthenticationFailException(result.Outcome[0].ValueException);
        }

        private Task Connect(EnigmaSettings settings, ILowerLayer lowerLayer)
        {
            return _enigmaLayer.ConnectAsync(settings, lowerLayer);
        }

        private async Task Disconnect(EnigmaSettings settings)
        {
            try
            {
                await _enigmaLayer.DisconnectAsync(settings);
            }
            finally
            {
                await PhysicalLayer.DisconnectAsync(settings);
            }
        }
    }
}