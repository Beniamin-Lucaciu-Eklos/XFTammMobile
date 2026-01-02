using TammMobile.Comm.Enigma.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.TShield.DataType;

namespace TammMobile.Comm.Enigma.Types
{
    public class GprsCommunicationStructure : IEnigmaStructure<GprsCommunicationStructure>
    {
        public readonly QualifiedByteArray QGprsPrimaryClientNumber = new QualifiedByteArray(7);
        public readonly QualifiedByteArray QGprsBackupClientNumber = new QualifiedByteArray(7);
        public readonly QualifiedByteArray QGprsConnectionParams = new QualifiedByteArray(59);

        public void ReadFrom(Stream src)
        {
            try
            {
                QGprsPrimaryClientNumber.ReadFrom(src);
                QGprsBackupClientNumber.ReadFrom(src);
                QGprsConnectionParams.ReadFrom(src);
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
                QGprsPrimaryClientNumber.WriteTo(dst);
                QGprsBackupClientNumber.WriteTo(dst);
                QGprsConnectionParams.WriteTo(dst);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void GetValuesFrom(GprsCommunicationStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(GprsCommunicationStructure other, bool modifiedOnly)
        {
            QGprsPrimaryClientNumber.GetValuesFrom(other.QGprsPrimaryClientNumber, modifiedOnly);
            QGprsBackupClientNumber.GetValuesFrom(other.QGprsBackupClientNumber, modifiedOnly);
            QGprsConnectionParams.GetValuesFrom(other.QGprsConnectionParams, modifiedOnly);
        }

        public override string ToString()
        {
            try
            {
                return string.Format("GprsPrimaryClientNumber = {0}, GprsBackupClientNumber = {1}, GprsConnectionParams = {2}",
                                        QGprsPrimaryClientNumber.Value.ValueToString(),
                                        QGprsBackupClientNumber.Value.ValueToString(),
                                        QGprsConnectionParams.Value.ValueToString());
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return base.ToString();
            }
        }
    }
}