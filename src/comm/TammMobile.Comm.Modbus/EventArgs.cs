using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Comm;

namespace TammMobile.Comm.Modbus
{
    public class ConnectionChangedEventArgs : EventArgs
    {
        public ConnectionStatus Status { get; protected set; }
        public int Attempt { get; protected set; }
        public int AttemptCount { get; protected set; }
        public Exception Exception { get; protected set; }
        public string AdditionalInfo { get; protected set; }

        public ConnectionChangedEventArgs(ConnectionStatus status, params string[] additionalInfos)
            : this(status, 0, 0, null, additionalInfos)
        {
        }

        public ConnectionChangedEventArgs(ConnectionStatus status, int attempt, int attemptCount, params string[] additionalInfos)
            : this(status, attempt, attemptCount, null, additionalInfos)
        {
        }

        public ConnectionChangedEventArgs(ConnectionStatus status, Exception exception, params string[] additionalInfos)
            : this(status, 0, 0, exception, additionalInfos)
        {
        }

        public ConnectionChangedEventArgs(ConnectionStatus status, int attempt, int attemptCount, Exception exception, params string[] additionalInfos)
        {
            this.Status = status;
            this.Attempt = attempt;
            this.AttemptCount = attemptCount;
            this.Exception = exception;
            if (additionalInfos != null)
                this.AdditionalInfo = string.Join("", additionalInfos);
        }

        public override string ToString()
        {
            StringBuilder sbInfo = new StringBuilder();

            if (!string.IsNullOrEmpty(AdditionalInfo))
                sbInfo.AppendFormat("{0} ", AdditionalInfo);
            sbInfo.Append(Status);

            if (Attempt > 0)
                sbInfo.AppendFormat(" Attempt {0} of {1}", Attempt, AttemptCount);

            if (Exception != null)
            {
                Exception ex = Exception.InnerException != null ? Exception.GetBaseException() : Exception;
                sbInfo.AppendFormat(", {0}", ex.Message);
            }
            return sbInfo.ToString();
        }
    }
}
