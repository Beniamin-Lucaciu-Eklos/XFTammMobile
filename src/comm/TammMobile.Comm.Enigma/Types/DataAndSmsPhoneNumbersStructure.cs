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
    public class DataAndSmsPhoneNumbersStructure : IEnigmaStructure<DataAndSmsPhoneNumbersStructure>
    {
        public readonly QualifiedByteArray QPrimaryDataClientNumber = new QualifiedByteArray(14);
        public readonly QualifiedByteArray QBackupDataClientNumber = new QualifiedByteArray(14);
        public readonly QualifiedByteArray QSMSMainClientNumber = new QualifiedByteArray(14);
        public readonly QualifiedByteArray QSMSPostcardsClientNumber = new QualifiedByteArray(14);
        public readonly QualifiedByteArray QSMSAlarmsClientNumber = new QualifiedByteArray(14);

        public void ReadFrom(Stream src)
        {
            try
            {
                QPrimaryDataClientNumber.ReadFrom(src);
                QBackupDataClientNumber.ReadFrom(src);
                QSMSMainClientNumber.ReadFrom(src);
                QSMSPostcardsClientNumber.ReadFrom(src);
                QSMSAlarmsClientNumber.ReadFrom(src);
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
                QPrimaryDataClientNumber.WriteTo(dst);
                QBackupDataClientNumber.WriteTo(dst);
                QSMSMainClientNumber.WriteTo(dst);
                QSMSPostcardsClientNumber.WriteTo(dst);
                QSMSAlarmsClientNumber.WriteTo(dst);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void GetValuesFrom(DataAndSmsPhoneNumbersStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(DataAndSmsPhoneNumbersStructure other, bool modifiedOnly)
        {
            QPrimaryDataClientNumber.GetValuesFrom(other.QPrimaryDataClientNumber, modifiedOnly);
            QBackupDataClientNumber.GetValuesFrom(other.QBackupDataClientNumber, modifiedOnly);
            QSMSMainClientNumber.GetValuesFrom(other.QSMSMainClientNumber, modifiedOnly);
            QSMSPostcardsClientNumber.GetValuesFrom(other.QSMSPostcardsClientNumber, modifiedOnly);
            QSMSAlarmsClientNumber.GetValuesFrom(other.QSMSAlarmsClientNumber, modifiedOnly);
        }

        public override string ToString()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("PrimaryDataClientNumber = {0}", QPrimaryDataClientNumber.Value.ValueToString(true))
                  .Append(", ")
                  .AppendFormat("BackupDataClientNumber = {0}", QBackupDataClientNumber.Value.ValueToString(true))
                  .Append(", ")
                  .AppendFormat("SMSMainClientNumber = {0}", QSMSMainClientNumber.Value.ValueToString(true))
                  .Append(", ")
                  .AppendFormat("SMSPostcardsClientNumber = {0}", QSMSPostcardsClientNumber.Value.ValueToString(true))
                  .Append(", ")
                  .AppendFormat("SMSAlarmsClientNumber = {0}", QSMSAlarmsClientNumber.Value.ValueToString(true));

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