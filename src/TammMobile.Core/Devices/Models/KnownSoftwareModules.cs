using System.Collections;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices
{
    public class KnownSoftwareModules : IEnumerable<string>
    {
        private static readonly KnownSoftwareModules _instance = new KnownSoftwareModules();

        private List<string> _modules;

        static KnownSoftwareModules() { }

        private KnownSoftwareModules()
        {
            _modules = new List<string>(MdmSwSettingConstants.TammMobileCodes);
        }

        public static KnownSoftwareModules Instance { get { return _instance; } }

        public bool Contains(string item)
        {
            return _modules.Contains(item);
        }

        public IEnumerator<string> GetEnumerator()
        {
            return _modules.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }
    }
}
