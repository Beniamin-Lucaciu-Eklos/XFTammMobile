using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Attributes
{
    [Serializable]
    public class MaxFlowAttribute : Attribute
    {
        public float Value { get; private set; }

        public MaxFlowAttribute(float maxFlow)
        {
            Value = maxFlow;
        }
    }
}
