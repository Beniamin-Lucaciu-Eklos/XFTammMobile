using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Layers;
using Tsm;
using System.Threading.Tasks;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.Comm.Modbus
{
    public class ModbusDeviceAdapter : TMDeviceAdapter<ModbusFieldBase, ModbusSettings>
    {
        public const int DefaultTimeout = 15000;
        public const int DefaultRetries = 3;
        public const int DefaultBaudRate = 9600;
        public const Tsm.Comm.StopBits DefaultStopBits = Tsm.Comm.StopBits.One;
        public const Tsm.ModBus.ModBusMode DefaultModbusMode = Tsm.ModBus.ModBusMode.ASCII;

        public ModbusDeviceAdapter(ICommUnitOfWork unitOfWork, IPhysicalConnectionCreator physicalConnectionCreator)
            : base(unitOfWork)
        {
            Initialize(physicalConnectionCreator);
        }

        protected void Initialize(IPhysicalConnectionCreator physicalConnectionCreator)
        {
            Talker = new ModbusTalker();
            var physicalSettings = new PhysicalConnectionSettings(() => DefaultBaudRate, () => DefaultStopBits);
            CurrentSettings = new ModbusSettings(UnitOfWork.Context.Device, DefaultModbusMode, DefaultTimeout, DefaultRetries, physicalSettings, UnitOfWork.Context.Device.Keys.KEYT, 0,
                                                    () => UnitOfWork.Context.Device.Model.KeepConnectionOpened,
                                                    () => UnitOfWork.Context.Device.Model.KeepPhysicalLayerOpened);
        }

        public ModbusTalker Talker { get; protected set; }

        public override TammMobileDeviceProtocolKind Protocol => throw new NotImplementedException();

        public async Task<TrnTaskOutcome<ConnectionStatus>> ConnectTalker()
        {
            return await ConnectTalker(CurrentSettings.ModbusMode, CurrentSettings.Key, null);
        }

        public async Task<TrnTaskOutcome<ConnectionStatus>> ConnectTalker(Tsm.ModBus.ModBusMode mode)
        {
            return await ConnectTalker(mode, CurrentSettings.Key, null);
        }

        public async Task<TrnTaskOutcome<ConnectionStatus>> ConnectTalker(int? overallTimeout)
        {
            return await ConnectTalker(CurrentSettings.ModbusMode, CurrentSettings.Key, overallTimeout);
        }

        public async Task<TrnTaskOutcome<ConnectionStatus>> ConnectTalker(Tsm.ModBus.ModBusMode mode, string key, int? overallTimeout)
        {
            CurrentSettings.ModbusMode = mode;
            CurrentSettings.Key = key;
            CurrentSettings.OverallTimeout = overallTimeout;
            var connectResult = await Talker.ConnectAsync(CurrentSettings, Device);

            return connectResult;
        }

        public override async Task DisconnectTalkerAsync(ModbusSettings settings)
        {
            await Talker.DisconnectAsync(settings, null);
        }

        public string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, ModbusFieldBase taskProperty, ITMDeviceData values)
        {
            string detailedDescription = null;
            return detailedDescription;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            try
            {
                //var physicalSettings = new PhysicalConnectionSettings(() => DefaultBaudRate, () => DefaultStopBits);
                //var settings = new ModbusSettings(UnitOfWork.Context.Device, DefaultModbusMode, DefaultTimeout, DefaultRetries, physicalSettings, null, 0, () => false, () => false);
                //DisconnectTalkerAsync(settings);
                //Talker.Dispose();
            }
            catch
            {
                //intentionally empty
            }
        }
    }
}