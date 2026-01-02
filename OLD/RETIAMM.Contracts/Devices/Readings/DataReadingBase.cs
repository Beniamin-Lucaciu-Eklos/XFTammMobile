using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings
{
    public interface IDataReadingsType
    {
        DataReadingsTypes DataReadingsType { get; }
    }

    public abstract class DataReadingBase : IDataReadingsType
    {
        public abstract DataReadingsTypes DataReadingsType { get; }
    }
}
