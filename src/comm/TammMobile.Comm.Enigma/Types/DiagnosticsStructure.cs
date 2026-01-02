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
    public class DiagnosticsStructure : IEnigmaStructure<DiagnosticsStructure>
    {
        public readonly QualifiedByte QDeviceStatus = new QualifiedByte();
        public readonly QualifiedUShort QCurrentDeviceDiagnostics = new QualifiedUShort();
        public readonly QualifiedUShort QCumulativeDiagnosticsForCurrentMetrologicalDay = new QualifiedUShort();
        public readonly QualifiedString QExecLastID = new QualifiedString(8);
        public readonly QualifiedByte QLastPostCardReason = new QualifiedByte();
        public readonly QualifiedByte QBatteryPercent = new QualifiedByte();
        public readonly QualifiedByteArray QUnused = new QualifiedByteArray(5);

        public void ReadFrom(Stream src)
        {
            try
            {
                QDeviceStatus.ReadFrom(src);
                QCurrentDeviceDiagnostics.ReadFrom(src);
                QCumulativeDiagnosticsForCurrentMetrologicalDay.ReadFrom(src);
                QExecLastID.ReadFrom(src);
                QLastPostCardReason.ReadFrom(src);
                QBatteryPercent.ReadFrom(src);
                QUnused.ReadFrom(src);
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
                QDeviceStatus.WriteTo(dst);
                QCurrentDeviceDiagnostics.WriteTo(dst);
                QCumulativeDiagnosticsForCurrentMetrologicalDay.WriteTo(dst);
                QExecLastID.WriteTo(dst);
                QLastPostCardReason.WriteTo(dst);
                QBatteryPercent.WriteTo(dst);
                QUnused.WriteTo(dst);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void GetValuesFrom(DiagnosticsStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(DiagnosticsStructure other, bool modifiedOnly)
        {
            QDeviceStatus.GetValuesFrom(other.QDeviceStatus, modifiedOnly);
            QCurrentDeviceDiagnostics.GetValuesFrom(other.QCurrentDeviceDiagnostics, modifiedOnly);
            QCumulativeDiagnosticsForCurrentMetrologicalDay.GetValuesFrom(other.QCumulativeDiagnosticsForCurrentMetrologicalDay, modifiedOnly);
            QExecLastID.GetValuesFrom(other.QExecLastID, modifiedOnly);
            QLastPostCardReason.GetValuesFrom(other.QLastPostCardReason, modifiedOnly);
            QBatteryPercent.GetValuesFrom(other.QBatteryPercent, modifiedOnly);
            QUnused.GetValuesFrom(other.QUnused, modifiedOnly);
        }

        public override string ToString()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("DeviceStatus = {0}", QDeviceStatus.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("CurrentDeviceDiagnostics = {0}", QCurrentDeviceDiagnostics.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("CumulativeDiagnosticsForCurrentMetrologicalDay = {0}", QCumulativeDiagnosticsForCurrentMetrologicalDay.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("ExecLastID = {0}", QExecLastID.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("LastPostCardReason = {0}", QLastPostCardReason.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("BatteryPercent = {0}", QBatteryPercent.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("Unused with values {0}", QUnused.Value.ValueToString());

                return sb.ToString();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return base.ToString();
            }
        }
    }
}
