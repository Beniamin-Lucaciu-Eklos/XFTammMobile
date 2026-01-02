using TammMobile.Comm.Enigma.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Enigma.Types.DroneKompact
{
    public class LoginStructure : IEnigmaStructure<LoginStructure>
    {
        public byte User { get; set; }

        private const int PasswordLength = 16;
        public byte[] Password { get; set; }

        public void ReadFrom(Stream src)
        {
            try
            {
                User = (byte)src.ReadByte();
                // Password = src.ReadBytes(PasswordLength);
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
                dst.WriteByte(User);
                // dst.WriteBytes(Password, PasswordLength);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void GetValuesFrom(LoginStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(LoginStructure other, bool modifiedOnly)
        {
            if (!modifiedOnly || other.User != User)
                User = other.User;

            if (!modifiedOnly || other.Password != Password)
                Password = other.Password;
        }

        public override string ToString()
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendFormat("User = {0}", User.ValueToString())
                    .Append(", ")
                    .AppendFormat("Password = {0}", Password.ValueToString());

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