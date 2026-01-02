using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.DataManagers
{
    public class ModbusInfo
    {
        public enum ModbusFunction : byte
        {
            ReadHoldingRegisters = 0x03,
            ReadInputRegisters = 0x04,
            ForceSingleCoil = 0x05,
            PresetSingleRegister = 0x06,
            PresetMultipleRegisters = 0x10,
            Null = 0xFF
        }
    }
}
