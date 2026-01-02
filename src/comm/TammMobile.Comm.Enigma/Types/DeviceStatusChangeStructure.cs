using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Enigma.Types
{
    public class DeviceStatusChangeStructure : IEnigmaStructure<DeviceStatusChangeStructure>
    {
        public byte NewStatus { get; set; }

        public void ReadFrom(Stream src)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void WriteTo(Stream dst)
        {
            try
            {
                dst.WriteByte(NewStatus);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void GetValuesFrom(DeviceStatusChangeStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(DeviceStatusChangeStructure other, bool modifiedOnly)
        {
            if (!modifiedOnly || other.NewStatus != NewStatus)
                NewStatus = other.NewStatus;
        }

        public override string ToString()
        {
            try
            {
                return string.Format("NewStatus = {0}", NewStatus);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return base.ToString();
            }
        }
    }
}
