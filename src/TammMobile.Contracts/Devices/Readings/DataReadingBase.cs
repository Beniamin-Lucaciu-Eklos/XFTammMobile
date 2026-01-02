using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices.Readings
{
    public interface IDataReadingsType
    {
        DataReadingsType DataReadingsType { get; }
    }

    public abstract class DataReadingBase : IDataReadingsType
    {
        public abstract DataReadingsType DataReadingsType { get; }
    }
}
