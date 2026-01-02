using System.Collections;
using System.Collections.Generic;
using Terranova.WebApi.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.ClientApplications.ClientApplicationsConstants;

namespace Terranova.EIP.Plugin.MDM.Abstractions.ClientApplications
{
    public class MdmClients : IEnumerable<KeyValuePair<string, TrnClientAppInfo>>
    {
        private Dictionary<string, TrnClientAppInfo> _items;

        public MdmClients()
        {
            Initialize();
        }

        private void Initialize()
        {
            _items = new Dictionary<string, TrnClientAppInfo>();

            _items.Add(EipApplicationTamm, new TrnClientAppInfo()
            {
                EipApplication = EipApplicationTamm,
                Kind = MmdClientKindWeb,
                Application = MmdClientApplicationTamm
            });

            _items.Add(EipApplicationTammMobile, new TrnClientAppInfo()
            {
                EipApplication = EipApplicationTammMobile,
                Kind = MmdClientKindMobile,
                Application = MmdClientApplicationTammMobile
            });

            _items.Add(EipApplicationTammSac, new TrnClientAppInfo()
            {
                EipApplication = EipApplicationTammSac,
                Kind = MmdClientKindHes,
                Application = MmdClientApplicationTammSac
            });
        }

        public IEnumerator<KeyValuePair<string, TrnClientAppInfo>> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _items.GetEnumerator();
        }
    }
}