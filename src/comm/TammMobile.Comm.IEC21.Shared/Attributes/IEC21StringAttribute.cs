using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes
{
    public abstract class IEC21StringAttribute : IEC21TMDeviceField<string>
    {
        protected IEC21StringAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, DefaultRegisterArgument, DefaultCommandTypeId, DefaultRegistersCount, device, modelParams)
        {
        }

        protected IEC21StringAttribute(string register, string registerArgument, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, registerArgument, DefaultCommandTypeId, DefaultRegistersCount, device, modelParams)
        {
        }

        protected IEC21StringAttribute(string register, char commandTypeId, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, DefaultRegisterArgument, commandTypeId, DefaultRegistersCount, device, modelParams)
        {
        }

        protected IEC21StringAttribute(string register, string registerArgument, char commandTypeId, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
           : base(register, registerArgument, commandTypeId, registersCount, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        protected override void OnAcquireValue(string[] value)
        {
            Value = value[0].RemoveNullTerminator();
        }

        public override string Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }
    }
}