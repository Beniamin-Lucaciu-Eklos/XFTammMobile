using SharedDataStore;
using System;
using System.IO;
using Tsm.TShield;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class ConfigBleStruct : EnigmaStructure
    {
        byte qualifier;
        byte passwordRequired; //0-1 sostituire con boolean
        string pwdProduction;  //lunghezza 15 caratteri
        string pwdMaintenance; //lunghezza 15 caratteri
        string pwdUser;        //lunghezza 15 caratteri

        private readonly int pwdLen = 15;

        public ConfigBleStruct(EnigmaDeviceType devType) : base(EnigmaStructID.ConfigBLE, devType)
        {
        }


        public override void ReadFrom(Stream src)
        {
            //Leggo il qualifier
            int temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            qualifier = (byte)temp;

            //Leggo l'abilitazione della missione
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            passwordRequired = (byte)temp;

            //Leggo la password di production
            pwdProduction = src.ReadString(pwdLen);

            //Leggo la password di maintenance
            pwdMaintenance = src.ReadString(pwdLen);

            //Leggo la password di user
            pwdUser = src.ReadString(pwdLen);
        }

        public override void WriteTo(Stream dst)
        {
            //Scrivo il qualifier
            //dst.WriteByte((byte)FieldQualifier.Update);
            dst.WriteByte(qualifier);

            //Scrivo l'abilitazione della missione
            dst.WriteByte(passwordRequired);

            //Scrivo la password di production
            dst.WriteString(pwdLen, pwdProduction);

            //Scrivo la password di maintenance
            dst.WriteString(pwdLen, pwdMaintenance);

            //Scrivo la password di user
            dst.WriteString(pwdLen, pwdUser);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            string pwd;
            qualifier = (byte)TShieldFieldQualifier.Update;
            switch (dkObject)
            {
                case EnigmaObject.PasswordRequired:
                    passwordRequired = (byte)value;
                    break;

                case EnigmaObject.ProductionPassword:
                    pwd = (string)value;
                    if (pwd.Length == pwdLen)
                    {
                        pwdProduction = pwd;
                    }
                    else
                    {
                        throw new Exception("Invalid password length");
                    }
                    break;

                case EnigmaObject.MaintenancePassword:
                    pwd = (string)value;
                    if (pwd.Length == pwdLen)
                    {
                        pwdMaintenance = pwd;
                    }
                    else
                    {
                        throw new Exception("Invalid password length");
                    }
                    break;

                case EnigmaObject.UserPassword:
                    pwd = (string)value;
                    if (pwd.Length == pwdLen)
                    {
                        pwdUser = pwd;
                    }
                    else
                    {
                        throw new Exception("Invalid password length");
                    }
                    break;
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
    }
}
