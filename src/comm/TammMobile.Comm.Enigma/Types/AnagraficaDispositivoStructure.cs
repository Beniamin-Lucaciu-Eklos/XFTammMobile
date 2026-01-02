using TammMobile.Comm.Enigma.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Enigma.Types
{
    public class AnagraficaDispositivoStructure : IEnigmaStructure<AnagraficaDispositivoStructure>
    {
        public readonly QualifiedString QDeviceFamilyCode = new QualifiedString(3);
        public const int FirmwareVersionLength = 6;
        public readonly QualifiedByteArray QFirmwareVersion = new QualifiedByteArray(FirmwareVersionLength);
        public const int Unused1Length = 15;
        public byte[] Unused1 { get; set; }
        public readonly QualifiedString QSerialNumber = new QualifiedString(8);
        public readonly QualifiedByte QEndOfMetrologicDay = new QualifiedByte();
        public readonly QualifiedString QAuthorityCode = new QualifiedString(25);
        public readonly QualifiedByteArray QDisco = new QualifiedByteArray(4);
        public readonly QualifiedField<GeoCoord> QGEOCoord = new QualifiedField<GeoCoord>((s) => new GeoCoord(s), (s, v) => v.WriteTo(s));
        public readonly QualifiedByteArray QCustomerCode = new QualifiedByteArray(4);

        public void ReadFrom(Stream src)
        {
            try
            {
                QDeviceFamilyCode.ReadFrom(src);
                QFirmwareVersion.ReadFrom(src);
                // Unused1 = src.ReadBytes(Unused1Length);
                QSerialNumber.ReadFrom(src);
                QEndOfMetrologicDay.ReadFrom(src);
                QAuthorityCode.ReadFrom(src);
                QDisco.ReadFrom(src);
                QGEOCoord.ReadFrom(src);

                try
                {
                    QCustomerCode.ReadFrom(src);
                }
                catch (EndOfStreamException)
                {
                    //optional field
                }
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
                QDeviceFamilyCode.WriteTo(dst);
                QFirmwareVersion.WriteTo(dst);
                //dst.WriteBytes(Unused1, Unused1Length);
                QSerialNumber.WriteTo(dst);
                QEndOfMetrologicDay.WriteTo(dst);
                QAuthorityCode.WriteTo(dst);
                QDisco.WriteTo(dst);
                QGEOCoord.WriteTo(dst);
                QCustomerCode.WriteTo(dst);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void GetValuesFrom(AnagraficaDispositivoStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(AnagraficaDispositivoStructure other, bool modifiedOnly)
        {
            QDeviceFamilyCode.GetValuesFrom(other.QDeviceFamilyCode, modifiedOnly);
            QFirmwareVersion.GetValuesFrom(other.QFirmwareVersion, modifiedOnly);
            Unused1 = new List<byte>(other.Unused1).ToArray();
            QSerialNumber.GetValuesFrom(other.QSerialNumber, modifiedOnly);
            QEndOfMetrologicDay.GetValuesFrom(other.QEndOfMetrologicDay, modifiedOnly);
            QAuthorityCode.GetValuesFrom(other.QAuthorityCode, modifiedOnly);
            QDisco.GetValuesFrom(other.QDisco, modifiedOnly);
            QGEOCoord.GetValuesFrom(other.QGEOCoord, modifiedOnly);
            QCustomerCode.GetValuesFrom(other.QCustomerCode, modifiedOnly);
        }

        public override string ToString()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("DeviceFamilyCode = {0}", QDeviceFamilyCode.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("FirmwareVersion = {0}", QFirmwareVersion.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("Unused = {0}", Unused1.ValueToString())
                  .Append(", ")
                  .AppendFormat("SerialNumber = {0}", QSerialNumber.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("EndOfMetrologicDay = {0}", QEndOfMetrologicDay.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("AuthorityCode = {0}", QAuthorityCode.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("Disco = {0}", QDisco.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("GEOCoord Latitude = {0}, Longitude = {1} ", QGEOCoord.Value.Latitude.ValueToString(), QGEOCoord.Value.Longitude.ValueToString())
                  .Append(", ")
                  .AppendFormat("CustomerCode = {0}", QCustomerCode.Value.ValueToString());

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