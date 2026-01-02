using System.Collections.Generic;
using System.Globalization;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes
{
    public abstract class IEC21StringArrayAttribute : IEC21TMDeviceField<string[]>
    {
        protected IEC21StringArrayAttribute(string register, string registerArgument, char commandTypeId, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
           : base(register, registerArgument, commandTypeId, registersCount, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue();

                for (int i = 0; i < RegistersCount; i++)
                {
                    var registerNumber = int.Parse(Register, CultureInfo.InvariantCulture) + i;

                    if (!Value[i].IsNullOrWhiteSpace())
                        tv.Add(registerNumber.ToString(CultureInfo.InvariantCulture), Value[i]);
                    else
                        break;
                }

                return tv;
            }
        }

        protected override void OnAcquireValue(string[] value)
        {
            var values = new List<string>();

            foreach (string sarValue in value)
            {
                values.Add(sarValue.RemoveNullTerminator() ?? string.Empty);
            }

            SetValue(values.ToArray());
        }

        public override string[] Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }
    }
}
