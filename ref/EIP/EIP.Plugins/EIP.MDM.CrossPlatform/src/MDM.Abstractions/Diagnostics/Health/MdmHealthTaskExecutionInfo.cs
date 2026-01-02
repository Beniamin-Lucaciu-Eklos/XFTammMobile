using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public class MdmHealthTaskExecutionInfo
    {
        private object _lock = new object();

        private DateTime? _lastExecution;

        public MdmHealthTaskExecutionInfo(DateTime? lastExecution)
        {
            _lastExecution = lastExecution;
        }

        public DateTime? LastExecution
        {
            get
            {
                DateTime? result;
                lock (_lock)
                {
                    result = _lastExecution;
                }
                return result;
            }

            set
            {
                lock (_lock)
                {
                    _lastExecution = value;
                }
            }
        }
    }
}
