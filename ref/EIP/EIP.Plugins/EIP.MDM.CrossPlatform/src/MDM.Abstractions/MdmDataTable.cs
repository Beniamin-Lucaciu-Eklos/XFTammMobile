using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public class MdmDataTable
    {
        public List<string> ColumnsName { get; set; }
        public List<List<object>> Data { get; set; }

    }
}
