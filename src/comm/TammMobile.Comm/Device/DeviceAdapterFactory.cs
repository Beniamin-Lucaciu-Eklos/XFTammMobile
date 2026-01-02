using System;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Comm.IEC21;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.Device
{
    //TMBL [COMM_SHARED]
    public class DeviceAdapterFactory : IDeviceAdapterFactory
    {
        private readonly ITMContext _context;

        public DeviceAdapterFactory(ITMContext context)
        {
            _context = context;
        }

        //TMBL Device Adapter Create
        public IDeviceAdapter Create(ITMDevice device)
        {
            switch (device.Model.Protocol)
            {
                case TammMobileDeviceProtocolKind.EnelSmpr:
                    return new SMPRDeviceAdapter(device, _context);

                case TammMobileDeviceProtocolKind.Dlms:
#if !DEBUG_TEST_FEATURES
                    return new DLMSDeviceAdapter(device, _context);
#else
                    return !_context.Application.DebugOptions.IsCommDemo
                            ? new DLMSDeviceAdapter(device, _context)
                            : new DLMSDeviceAdapterFake(device, _context);
#endif
                //case TammMobileDeviceProtocolKind.MODBUS:
                //    return new ModbusDeviceAdapter(device, physicalConnectionCreator, svcAMM);

                case TammMobileDeviceProtocolKind.Ctr:
#if !DEBUG_TEST_FEATURES
                    return new CtrDeviceAdapter(device, _context);
#else
                    return !_context.Application.DebugOptions.IsCommDemo
                            ? new CtrDeviceAdapter(device, _context)
                            : new CtrDeviceAdapterFake(device, _context);
#endif

                case TammMobileDeviceProtocolKind.Iec:
#if !DEBUG_TEST_FEATURES
                    return new IEC21DeviceAdapter(device, _context);
#else
                    return !_context.Application.DebugOptions.IsCommDemo
                            ? new IEC21DeviceAdapter(device, _context)
                            : new IEC21DeviceAdapterFake(device, _context);
#endif

                //case TammMobileDeviceProtocolKind.ENIGMA:
                //    return new EnigmaDeviceAdapter(device, physicalConnectionCreator, svcAMM);

                case TammMobileDeviceProtocolKind.FiorentiniNfc:
#if !DEBUG_TEST_FEATURES
                    return new FiorentiniNfcDeviceAdapter(device, _context);
#else
                    return !_context.Application.DebugOptions.IsCommDemo
                            ? new FiorentiniNfcDeviceAdapter(device, _context)
                            : new FiorentiniNfcDeviceAdapterFake(device, _context);
#endif
                default:
                    throw new NotImplementedException("Not implemented protocol: " + device.Model.Protocol.ToString());
            }
        }

        public static T Unbox<T>(IDeviceAdapter adapter) where T : IDeviceAdapter
        {
            return (T)adapter;
        }

        private static string _workingFolder;
        public static string WorkingFolder
        {
            get { return _workingFolder; }
            set
            {
                _workingFolder = value;
                //Ctr.CtrDeviceAdapter.WorkingFolder = _workingFolder;
            }
        }
    }
}
