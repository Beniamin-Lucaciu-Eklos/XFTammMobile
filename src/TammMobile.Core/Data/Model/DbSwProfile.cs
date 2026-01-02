using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Data
{
    public class DbSwProfile
    {
        public string Id { get; set; }

        public string Description { get; set; }

        public TrnApplicationKind? Application { get; set; }

        public MdmSwProfileKind? Kind { get; set; }

        public string CompanyId { get; set; }
    }
}
