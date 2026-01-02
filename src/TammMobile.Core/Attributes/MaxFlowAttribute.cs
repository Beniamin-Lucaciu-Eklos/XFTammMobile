using System;

namespace TammMobile.Core
{
    [Serializable]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class MaxFlowAttribute : Attribute
    {
        public float Value { get; private set; }

        public MaxFlowAttribute(float maxFlow)
        {
            Value = maxFlow;
        }
    }
}
