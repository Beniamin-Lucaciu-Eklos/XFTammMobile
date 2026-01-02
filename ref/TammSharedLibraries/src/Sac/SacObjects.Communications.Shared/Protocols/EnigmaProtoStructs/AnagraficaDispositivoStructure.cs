using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.IO;
using System.Linq;
using System.Text;
using Tsm.TShield;
using Tsm.TShield.DataType;

namespace SACObjects.Communications.Protocols
{
    public class AnagraficaDispositivoStructure : EnigmaStructure
    {
        readonly TShieldQualifiedString QDeviceFamilyCode = new TShieldQualifiedString(3);
        readonly TShieldQualifiedByteArray QFirmwareVersion = new TShieldQualifiedByteArray(6);
        readonly TShieldQualifiedByteArray QUnused = new TShieldQualifiedByteArray(14);
        readonly TShieldQualifiedString QSerialNumber = new TShieldQualifiedString(8);
        readonly TShieldQualifiedByte QEndOfMetrologicDay = new TShieldQualifiedByte();
        readonly TShieldQualifiedString QAuthorityCode = new TShieldQualifiedString(25);
        readonly TShieldQualifiedString QDisco = new TShieldQualifiedString(4);
        readonly QualifiedField<TShieldGeoCoord> QGEOCoord = new QualifiedField<TShieldGeoCoord>((s) => new TShieldGeoCoord(s), (s, v) => v.WriteTo(s));
        readonly TShieldQualifiedULong QCustomCode = new TShieldQualifiedULong();

        #region  Per il dump
        public string deviceFamily
        {
            get { return QDeviceFamilyCode.Value; }
        }

        public string firmwareVersion
        {
            get
            {
                IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.Drone);
                ExtractData(sr);
                return sr.MeterInfo.VF;
            }
        }

        public string serialNumber
        {
            get { return QSerialNumber.Value; }
        }

        public byte endOfMetrologicDay
        {
            get { return QEndOfMetrologicDay.Value; }
        }

        public string authorityCode
        {
            get { return QAuthorityCode.Value; }
        }

        public string disco
        {
            get { return QDisco.Value; }
        }

        public string geoCord
        {
            get
            {
                string retVal = "lat: " + QGEOCoord.Value.Latitude + System.Environment.NewLine;
                retVal = retVal + "long: " + QGEOCoord.Value.Longitude; // + System.Environment.NewLine;
                return retVal;
            }
        }

        #endregion

        public AnagraficaDispositivoStructure(EnigmaDeviceType devType) : base(EnigmaStructID.Anagraphic, devType) { }

        public override void ReadFrom(Stream src)
        {
            QDeviceFamilyCode.ReadFrom(src);
            QFirmwareVersion.ReadFrom(src);
            QUnused.ReadFrom(src);
            QSerialNumber.ReadFrom(src);
            QEndOfMetrologicDay.ReadFrom(src);
            QAuthorityCode.ReadFrom(src);
            QDisco.ReadFrom(src);
            QGEOCoord.ReadFrom(src);

            try
            {
                QCustomCode.ReadFrom(src);
            }
            catch (EndOfStreamException)
            {
                //optional field
            }
        }

        public override void WriteTo(Stream dst)
        {
            QDeviceFamilyCode.WriteTo(dst);
            QFirmwareVersion.WriteTo(dst);
            QUnused.WriteTo(dst);
            QSerialNumber.WriteTo(dst);
            QEndOfMetrologicDay.WriteTo(dst);
            QAuthorityCode.WriteTo(dst);
            QDisco.WriteTo(dst);
            QGEOCoord.WriteTo(dst);

            //EX99: verificare se sia ignorato se non previsto dalla periferica
            QCustomCode.WriteTo(dst);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            switch (dkObject)
            {
                case EnigmaObject.DeviceFamily:
                    QDeviceFamilyCode.Value = (string)value;
                    break;

                case EnigmaObject.FirmwareVersion:
                    byte[] fvBa = FirmwareVersionToByteArray((string)value, deviceType);
                    if (fvBa != null)
                        Array.Copy(fvBa, QFirmwareVersion.Value, fvBa.Length);
                    break;

                case EnigmaObject.SerialNumber:
                    QSerialNumber.Value = (string)value;
                    break;

                case EnigmaObject.OFG:
                    QEndOfMetrologicDay.Value = (byte)value;
                    break;

                case EnigmaObject.Pdr:
                    QAuthorityCode.Value = (string)value;
                    break;

                case EnigmaObject.Disco:
                    QDisco.Value = (string)value;
                    break;

                case EnigmaObject.Geo:
                    QGEOCoord.Value = (TShieldGeoCoord)value;
                    break;

            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            //ad.QDeviceFamilyCode non estratto

            //Estraggo prima la matricola, da cui posso capire il device type.
            //Poi, sulla base del deviceType, estraggo la versione firmware
            sr.CurrentDeviceConfiguration.SerialNumber = QSerialNumber.Value.Replace('\0', ' ').Trim();
            EnigmaDeviceType tmp;
            if (EnigmaDataManager.GetDeviceTypeFromDeviceID(sr.CurrentDeviceConfiguration.SerialNumber, out tmp))
            {
                deviceType = tmp;
                ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).deviceType = deviceType;
            }
            else
            {
                throw new Exception("Cannot identify device type)");
            }

            sr.MeterInfo.VF = ExtractFirmwareVersion(QFirmwareVersion.Value, deviceType);

            sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour = QEndOfMetrologicDay.Value;
            sr.CurrentDeviceConfiguration.PDR = string.IsNullOrEmpty(QAuthorityCode.Value) ? string.Empty : QAuthorityCode.Value.Replace('\0', ' ').Trim();
            //ad.QDisco non estratto
            //ad.QGEOCoord non estratto
            return true;
        }

        public byte[] FirmwareVersionToByteArray(string firmwareVersion, EnigmaDeviceType deviceType)
        {
            byte[] retVal = null;
            if (deviceType == EnigmaDeviceType.DK)
            {
                string[] vfArray = firmwareVersion.Split('.');
                if (vfArray.Length != 3)
                    return retVal;

                byte major;
                if (!byte.TryParse(vfArray[0], out major))
                    return retVal;

                byte minor;
                if (!byte.TryParse(vfArray[1], out minor))
                    return retVal;

                uint build;
                if (!uint.TryParse(vfArray[2], out build))
                    return retVal;

                byte[] buildBa = BitConverter.GetBytes(build).Reverse().ToArray();

                retVal = new byte[6];
                retVal[0] = major;
                retVal[1] = minor;
                Array.Copy(buildBa, 0, retVal, 2, buildBa.Length);
            }
            else
            {
                retVal = Encoding.ASCII.GetBytes(firmwareVersion);
            }
            return retVal;
        }

        private string ExtractFirmwareVersion(byte[] bytes, EnigmaDeviceType deviceType)
        {
            string retVal = string.Empty;
            if (deviceType == EnigmaDeviceType.NXT)
            {
                retVal = Encoding.ASCII.GetString(bytes);
            }
            else
            {
                byte major = bytes[0];
                byte minor = bytes[1];
                uint build = UintHelper.ByteArrToUInt(bytes, 2, 4);
                retVal = major.ToString() + "." + minor.ToString() + "." + build.ToString();
            }
            return retVal;
        }
    }
}