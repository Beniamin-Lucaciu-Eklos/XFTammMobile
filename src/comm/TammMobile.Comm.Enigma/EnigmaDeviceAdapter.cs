using TammMobile.Comm.Enigma.Layers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core.Comm;
using TammMobile.Core.Extensions;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using TammMobile.Core.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.Comm.Enigma
{
    public class EnigmaDeviceAdapter : TMDeviceAdapter<EnigmaFieldBase, EnigmaSettings>
    {
        public EnigmaDeviceAdapter(ICommUnitOfWork unitOfWork, IPhysicalConnectionCreator physicalConnectionCreator)
            : base(unitOfWork)
        {
            Initialize(physicalConnectionCreator);
        }

        protected void Initialize(IPhysicalConnectionCreator physicalConnectionCreator)
        {
            Talker = new EnigmaTalker();
            var physicalSettings = new PhysicalConnectionSettings(() => EnigmaSettings.DefaultBaudRate, () => EnigmaSettings.DefaultStopBits);
            CurrentSettings = new EnigmaSettings(EnigmaSettings.DefaultTimeout, EnigmaSettings.DefaultRetries,
                                                    physicalSettings,
                                                    () => UnitOfWork.Context.Device.With(x => x.Model).With(x => x.KeepConnectionOpened),
                                                    () => UnitOfWork.Context.Device.With(x => x.Model).With(x => x.KeepPhysicalLayerOpened));
        }

        public EnigmaTalker Talker { get; protected set; }

        public override TammMobileDeviceProtocolKind Protocol => throw new NotImplementedException();

        public async Task<TrnTaskOutcome<ConnectionStatus>> ConnectTalker()
        {
            return await ConnectTalker(EnigmaSettings.DefaultTimeout, EnigmaSettings.DefaultRetries, null);
        }

        public async Task<TrnTaskOutcome<ConnectionStatus>> ConnectTalker(int timeout, int retries, int? overallTimeout)
        {
            var physicalSettings = new PhysicalConnectionSettings(() => EnigmaSettings.DefaultBaudRate, () => EnigmaSettings.DefaultStopBits);
            CurrentSettings = new EnigmaSettings(timeout, retries,
                                                    physicalSettings,
                                                    () => UnitOfWork.Context.Device.With(x => x.Model).With(x => x.KeepConnectionOpened),
                                                    () => UnitOfWork.Context.Device.With(x => x.Model).With(x => x.KeepPhysicalLayerOpened));
            CurrentSettings.OverallTimeout = overallTimeout;
            var connectResult = await Talker.ConnectAsync(CurrentSettings, Device);
            return connectResult;
        }

        public override async Task DisconnectTalkerAsync(EnigmaSettings settings)
        {
            await Talker.DisconnectAsync(settings, null);
        }

        protected override void Dispose(bool disposing)
        {
            try
            {
                var physicalSettings = new PhysicalConnectionSettings(() => EnigmaSettings.DefaultBaudRate, () => EnigmaSettings.DefaultStopBits);
                EnigmaSettings settings = new EnigmaSettings(0, 0, physicalSettings, () => false, () => false);
                DisconnectTalkerAsync(settings);
                Talker.Dispose();
            }
            catch
            {
                //intentionally empty
            }
        }

    }
}