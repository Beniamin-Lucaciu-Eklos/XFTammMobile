using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.IValue
{
    public interface ITakingValues<T>
    {
        T GetValuesFrom(T other);
    }
}
