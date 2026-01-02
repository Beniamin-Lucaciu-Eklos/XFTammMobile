using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes
{
    public abstract class IEC2116BytesRegistriesAttribute : IEC21StringArrayAttribute
    {
        protected IEC2116BytesRegistriesAttribute(string register, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, DefaultRegisterArgument, registersCount, device, modelParams)
        {
        }

        protected IEC2116BytesRegistriesAttribute(string register, string registerArgument, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, registerArgument, DefaultCommandTypeId, registersCount, device, modelParams)
        {
        }

        protected virtual string[] BuildRawValueFor16BytesRegistries(string value)
        {
            string[] registers = new string[RegistersCount];

            value = value ?? string.Empty;

            for (int i = 0; i < RegistersCount; i++)
            {
                registers[i] = string.Empty;

                if (value.Length >= i * 16)
                {
                    int startIndex = i * 16;
                    int blockLength = (i + 1) * 16;
                    registers[i] = value.Length >= blockLength
                                    ? value.Substring(startIndex, blockLength - startIndex)
                                    : value.Substring(startIndex);
                }
            }

            return registers;
        }
    }
}