using TammMobile.Contracts.IValue;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Logging
{
    public class MiniDLLoggingParameters : IEnumerable<MiniDLLogParametersValues>, ITakingValues<MiniDLLoggingParameters>
    {
        public MiniDLLogParametersValues Parameter1 { get; set; }
        public MiniDLLogParametersValues Parameter2 { get; set; }
        public MiniDLLogParametersValues Parameter3 { get; set; }
        public MiniDLLogParametersValues Parameter4 { get; set; }
        public MiniDLLogParametersValues Parameter5 { get; set; }
        public MiniDLLogParametersValues Parameter6 { get; set; }
        public MiniDLLogParametersValues Parameter7 { get; set; }
        public MiniDLLogParametersValues Parameter8 { get; set; }
        public MiniDLLogParametersValues Parameter9 { get; set; }
        public MiniDLLogParametersValues Parameter10 { get; set; }

        public bool AnyParameterConfigured()
        {
            return this.First() != MiniDLLogParametersValues.Undefined;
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

        public IEnumerator<MiniDLLogParametersValues> GetEnumerator()
        {
            return new List<MiniDLLogParametersValues>()
                        { Parameter1, Parameter2, Parameter3, Parameter4, Parameter5, Parameter6, Parameter7, Parameter8, Parameter9, Parameter10 }
            .GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }
    }
}