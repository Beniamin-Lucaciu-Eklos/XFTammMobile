using TammMobile.Contracts.IValue;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices.Readings.Logging
{
    public class MiniDLLoggingParameters : IEnumerable<MiniDLLogParametersValue>, ITakingValues<MiniDLLoggingParameters>
    {
        public MiniDLLogParametersValue Parameter1 { get; set; }
        public MiniDLLogParametersValue Parameter2 { get; set; }
        public MiniDLLogParametersValue Parameter3 { get; set; }
        public MiniDLLogParametersValue Parameter4 { get; set; }
        public MiniDLLogParametersValue Parameter5 { get; set; }
        public MiniDLLogParametersValue Parameter6 { get; set; }
        public MiniDLLogParametersValue Parameter7 { get; set; }
        public MiniDLLogParametersValue Parameter8 { get; set; }
        public MiniDLLogParametersValue Parameter9 { get; set; }
        public MiniDLLogParametersValue Parameter10 { get; set; }

        public bool AnyParameterConfigured()
        {
            return this.First() != MiniDLLogParametersValue.Undefined;
        }

        public MiniDLLoggingParameters GetValuesFrom(MiniDLLoggingParameters other)
        {
            if (other != null)
            {
                Parameter1 = other.Parameter1;
                Parameter2 = other.Parameter2;
                Parameter3 = other.Parameter3;
                Parameter4 = other.Parameter4;
                Parameter5 = other.Parameter5;
                Parameter6 = other.Parameter6;
                Parameter7 = other.Parameter7;
                Parameter8 = other.Parameter8;
                Parameter9 = other.Parameter9;
                Parameter10 = other.Parameter10;
            }

            return this;
        }

        public IEnumerator<MiniDLLogParametersValue> GetEnumerator()
        {
            return new List<MiniDLLogParametersValue>()
                        { Parameter1, Parameter2, Parameter3, Parameter4, Parameter5, Parameter6, Parameter7, Parameter8, Parameter9, Parameter10 }
            .GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }
    }
}